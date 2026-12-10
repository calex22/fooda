terraform {
  required_version = ">= 1.10"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 6.0"
    }
  }

  # Partial config – bucket and key come from -backend-config:
  #   bucket = vars.TF_STATE_BUCKET, key = "fooda/<environment>.tfstate"
  backend "s3" {
    region       = "eu-north-1"
    encrypt      = true
    use_lockfile = true
  }
}

provider "aws" {
  region = var.region
  default_tags {
    tags = { project = "fooda", environment = var.environment, managed_by = "terraform" }
  }
}

locals {
  # fooda-staging / fooda-prod – the deploy roles are scoped to these prefixes.
  name = "fooda-${var.environment}"
}
