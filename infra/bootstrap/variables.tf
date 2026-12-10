variable "region" {
  type    = string
  default = "eu-north-1"
}

variable "github_repo" {
  description = "GitHub repository allowed to assume the CI roles, as <owner>/<name>."
  type        = string
}

variable "environments" {
  description = "Deployment environments; each gets its own deploy role and GitHub environment."
  type        = set(string)
  default     = ["staging", "prod"]
}
