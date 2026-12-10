# Copy into GitHub (Settings → Secrets and variables → Actions):
#   repository variables:  TF_STATE_BUCKET, AWS_PLAN_ROLE_ARN
#   environment variable:  AWS_DEPLOY_ROLE_ARN in GitHub environment `Staging` and in `Production`

output "state_bucket" {
  value = aws_s3_bucket.state.bucket
}

output "plan_role_arn" {
  value = aws_iam_role.plan.arn
}

output "deploy_role_arns" {
  value = { for env, role in aws_iam_role.deploy : env => role.arn }
}
