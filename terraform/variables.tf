variable "region" {
  type    = string
  default = "eu-north-1"
}

variable "environment" {
  description = "staging (deployed from main) or prod (deployed from releases)."
  type        = string
  validation {
    condition     = contains(["staging", "prod"], var.environment)
    error_message = "environment must be staging or prod."
  }
}

variable "lambda_zip" {
  description = "Path to the Native AOT Lambda package (zip containing `bootstrap`)."
  type        = string
  default     = "lambda.zip"
}

variable "lambda_memory_mb" {
  type    = number
  default = 256
}

variable "log_retention_days" {
  type    = number
  default = 14
}

# Public endpoint: throttle hard to cap cost and abuse until auth is in place.
variable "api_throttle_rate" {
  description = "Steady-state requests per second for the HTTP API."
  type        = number
  default     = 5
}

variable "api_throttle_burst" {
  type    = number
  default = 10
}
