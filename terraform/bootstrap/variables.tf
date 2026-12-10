variable "region" {
  type    = string
  default = "eu-north-1"
}

variable "github_oidc_sub_prefix" {
  description = <<-EOT
    Prefix of the GitHub OIDC `sub` claim for the repository allowed to assume the CI roles.
    GitHub uses immutable subjects (owner/repo ids, so a renamed or re-created repo can't inherit access):
      gh api repos/<owner>/<repo>/actions/oidc/customization/sub --jq .sub_claim_prefix
    e.g. repo:calex22@2474806/fooda@1491582779
  EOT
  type        = string
}

variable "environments" {
  description = "Deployment environment (resource prefix fooda-<key>) => GitHub environment name (OIDC trust, case-sensitive)."
  type        = map(string)
  default = {
    staging = "Staging"
    prod    = "Production"
  }
}
