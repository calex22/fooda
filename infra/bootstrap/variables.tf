variable "region" {
  type    = string
  default = "eu-north-1"
}

variable "github_repo" {
  description = "GitHub repository allowed to assume the CI roles, as <owner>/<name>."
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
