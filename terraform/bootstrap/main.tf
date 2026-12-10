# One-time setup, applied locally with admin credentials. Creates the Terraform state bucket,
# the GitHub OIDC provider and the CI roles. Its own state lives in that same bucket
# (key bootstrap/terraform.tfstate – the CI roles can't read it).
#
# Already bootstrapped (normal use):
#   terraform -chdir=terraform/bootstrap init -backend-config="bucket=fooda-tfstate-<account-id>"
#   terraform -chdir=terraform/bootstrap apply \
#     -var github_oidc_sub_prefix="$(gh api repos/<owner>/fooda/actions/oidc/customization/sub --jq .sub_claim_prefix)"
#
# From scratch (new account): the bucket doesn't exist yet, so start with local state –
#   comment out the backend block, init + apply as above, restore the block, then
#   terraform -chdir=terraform/bootstrap init -migrate-state -backend-config="bucket=<state_bucket output>"

terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }
  }

  # Partial config – bucket comes from -backend-config (see header).
  backend "s3" {
    key          = "bootstrap/terraform.tfstate"
    region       = "eu-north-1"
    encrypt      = true
    use_lockfile = true
  }
}

provider "aws" {
  region = var.region
  default_tags {
    tags = { project = "fooda", managed_by = "terraform-bootstrap" }
  }
}

data "aws_caller_identity" "current" {}

locals {
  account_id   = data.aws_caller_identity.current.account_id
  state_bucket = "fooda-tfstate-${local.account_id}"
  oidc_host    = "token.actions.githubusercontent.com"
}

# ---------- Terraform state bucket ----------

resource "aws_s3_bucket" "state" {
  bucket = local.state_bucket
  lifecycle { prevent_destroy = true }
}

resource "aws_s3_bucket_versioning" "state" {
  bucket = aws_s3_bucket.state.id
  versioning_configuration { status = "Enabled" }
}

resource "aws_s3_bucket_server_side_encryption_configuration" "state" {
  bucket = aws_s3_bucket.state.id
  rule {
    apply_server_side_encryption_by_default { sse_algorithm = "AES256" }
  }
}

resource "aws_s3_bucket_public_access_block" "state" {
  bucket                  = aws_s3_bucket.state.id
  block_public_acls       = true
  block_public_policy     = true
  ignore_public_acls      = true
  restrict_public_buckets = true
}

# ---------- GitHub OIDC ----------

resource "aws_iam_openid_connect_provider" "github" {
  url            = "https://${local.oidc_host}"
  client_id_list = ["sts.amazonaws.com"]
}

data "aws_iam_policy_document" "trust_plan" {
  statement {
    actions = ["sts:AssumeRoleWithWebIdentity"]
    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }
    condition {
      test     = "StringEquals"
      variable = "${local.oidc_host}:aud"
      values   = ["sts.amazonaws.com"]
    }
    # PRs only. GitHub does not issue OIDC tokens to PRs from forks.
    condition {
      test     = "StringEquals"
      variable = "${local.oidc_host}:sub"
      values   = ["${var.github_oidc_sub_prefix}:pull_request"]
    }
  }
}

# Plan role: read state (PR plans run with -lock=false, so no writes needed).
data "aws_iam_policy_document" "plan_state" {
  statement {
    actions   = ["s3:ListBucket"]
    resources = [aws_s3_bucket.state.arn]
  }
  statement {
    actions   = ["s3:GetObject"]
    resources = ["${aws_s3_bucket.state.arn}/fooda/*"]
  }
}

# ---------- Plan role (pull requests) ----------

resource "aws_iam_role" "plan" {
  name               = "fooda-gha-plan"
  assume_role_policy = data.aws_iam_policy_document.trust_plan.json
}

resource "aws_iam_role_policy_attachment" "plan_readonly" {
  role       = aws_iam_role.plan.name
  policy_arn = "arn:aws:iam::aws:policy/ReadOnlyAccess"
}

resource "aws_iam_role_policy" "plan_state" {
  name   = "terraform-state"
  role   = aws_iam_role.plan.id
  policy = data.aws_iam_policy_document.plan_state.json
}

# ---------- Deploy roles: one per environment ----------
# staging: assumed by jobs in GitHub environment `Staging` (push to main)
# prod:    assumed by jobs in GitHub environment `Production` (published releases)
# Each role can only touch resources named fooda-<env>* and its own state file.

data "aws_iam_policy_document" "trust_deploy" {
  for_each = var.environments
  statement {
    actions = ["sts:AssumeRoleWithWebIdentity"]
    principals {
      type        = "Federated"
      identifiers = [aws_iam_openid_connect_provider.github.arn]
    }
    condition {
      test     = "StringEquals"
      variable = "${local.oidc_host}:aud"
      values   = ["sts.amazonaws.com"]
    }
    condition {
      test     = "StringEquals"
      variable = "${local.oidc_host}:sub"
      values   = ["${var.github_oidc_sub_prefix}:environment:${each.value}"]
    }
  }
}

data "aws_iam_policy_document" "deploy" {
  for_each = var.environments
  statement {
    sid       = "DynamoDb"
    actions   = ["dynamodb:*"]
    resources = ["arn:aws:dynamodb:${var.region}:${local.account_id}:table/fooda-${each.key}*"]
  }
  statement {
    sid       = "Lambda"
    actions   = ["lambda:*"]
    resources = ["arn:aws:lambda:${var.region}:${local.account_id}:function:fooda-${each.key}*"]
  }
  # HTTP API ARNs contain generated ids, not names, so this can't be scoped per environment.
  statement {
    sid       = "ApiGateway"
    actions   = ["apigateway:*"]
    resources = ["arn:aws:apigateway:${var.region}::/*"]
  }
  statement {
    sid     = "Logs"
    actions = ["logs:*"]
    resources = [
      "arn:aws:logs:${var.region}:${local.account_id}:log-group:/aws/lambda/fooda-${each.key}*",
      "arn:aws:logs:${var.region}:${local.account_id}:log-group:/aws/apigateway/fooda-${each.key}*",
    ]
  }
  statement {
    sid = "LogsAccountLevel"
    actions = [
      "logs:DescribeLogGroups", "logs:ListTagsForResource",
      # HTTP API access logging needs log delivery permissions on "*".
      "logs:CreateLogDelivery", "logs:GetLogDelivery", "logs:UpdateLogDelivery",
      "logs:DeleteLogDelivery", "logs:ListLogDeliveries",
      "logs:PutResourcePolicy", "logs:DescribeResourcePolicies",
    ]
    resources = ["*"]
  }
  # App roles only (fooda-app-<env>-*), so a deploy role can't modify the CI roles.
  statement {
    sid = "AppRoles"
    actions = [
      "iam:CreateRole", "iam:DeleteRole", "iam:GetRole", "iam:UpdateRole", "iam:UpdateAssumeRolePolicy",
      "iam:TagRole", "iam:UntagRole", "iam:ListRoleTags",
      "iam:PutRolePolicy", "iam:GetRolePolicy", "iam:DeleteRolePolicy", "iam:ListRolePolicies",
      "iam:AttachRolePolicy", "iam:DetachRolePolicy", "iam:ListAttachedRolePolicies",
      "iam:ListInstanceProfilesForRole",
    ]
    resources = ["arn:aws:iam::${local.account_id}:role/fooda-app-${each.key}-*"]
  }
  statement {
    sid       = "PassAppRoles"
    actions   = ["iam:PassRole"]
    resources = ["arn:aws:iam::${local.account_id}:role/fooda-app-${each.key}-*"]
    condition {
      test     = "StringEquals"
      variable = "iam:PassedToService"
      values   = ["lambda.amazonaws.com"]
    }
  }
  # Cognito ARNs contain generated pool ids, so scope by the `environment` tag that the app stack's
  # default_tags put on every resource: a staging role can't touch the prod user pool.
  statement {
    sid       = "CognitoCreateTagged"
    actions   = ["cognito-idp:CreateUserPool", "cognito-idp:TagResource"]
    resources = ["*"]
    condition {
      test     = "StringEquals"
      variable = "aws:RequestTag/environment"
      values   = [each.key]
    }
  }
  statement {
    sid       = "CognitoManageTagged"
    actions   = ["cognito-idp:*"]
    resources = ["arn:aws:cognito-idp:${var.region}:${local.account_id}:userpool/*"]
    condition {
      test     = "StringEquals"
      variable = "aws:ResourceTag/environment"
      values   = [each.key]
    }
  }
  statement {
    sid       = "CognitoList"
    actions   = ["cognito-idp:ListUserPools"]
    resources = ["*"]
  }
  statement {
    sid       = "StateList"
    actions   = ["s3:ListBucket"]
    resources = [aws_s3_bucket.state.arn]
  }
  statement {
    sid       = "StateObjects"
    actions   = ["s3:GetObject", "s3:PutObject", "s3:DeleteObject"]
    resources = ["${aws_s3_bucket.state.arn}/fooda/${each.key}.tfstate*"]
  }
}

resource "aws_iam_role" "deploy" {
  for_each           = var.environments
  name               = "fooda-gha-deploy-${each.key}"
  assume_role_policy = data.aws_iam_policy_document.trust_deploy[each.key].json
}

resource "aws_iam_role_policy" "deploy" {
  for_each = var.environments
  name     = "deploy"
  role     = aws_iam_role.deploy[each.key].id
  policy   = data.aws_iam_policy_document.deploy[each.key].json
}
