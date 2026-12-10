# Sign-in (ADR-0009). Users are created by an admin and put in their household group (ADR-0017):
# scripts/add-user.sh. Managed login domain + Sign in with Apple come with the iOS app.

resource "aws_cognito_user_pool" "main" {
  name                     = local.name
  user_pool_tier           = "ESSENTIALS"
  username_attributes      = ["email"]
  auto_verified_attributes = ["email"]
  mfa_configuration        = "OPTIONAL"
  deletion_protection      = "ACTIVE"

  admin_create_user_config {
    allow_admin_create_user_only = true
  }

  password_policy {
    minimum_length                   = 12
    require_lowercase                = true
    require_uppercase                = true
    require_numbers                  = true
    require_symbols                  = false
    temporary_password_validity_days = 7
  }

  software_token_mfa_configuration {
    enabled = true
  }

  account_recovery_setting {
    recovery_mechanism {
      name     = "verified_email"
      priority = 1
    }
  }
}

locals {
  token_validity = {
    access_token  = 60 # minutes
    id_token      = 60 # minutes
    refresh_token = 30 # days
  }
}

# Native iOS app: authorization code + PKCE through managed login (no secret).
resource "aws_cognito_user_pool_client" "ios" {
  name                                 = "ios"
  user_pool_id                         = aws_cognito_user_pool.main.id
  generate_secret                      = false
  allowed_oauth_flows_user_pool_client = true
  allowed_oauth_flows                  = ["code"]
  allowed_oauth_scopes                 = ["openid", "email"]
  supported_identity_providers         = ["COGNITO"]
  callback_urls                        = ["fooda://auth/callback"]
  logout_urls                          = ["fooda://auth/signout"]
  explicit_auth_flows                  = ["ALLOW_REFRESH_TOKEN_AUTH"]
  prevent_user_existence_errors        = "ENABLED"
  enable_token_revocation              = true
  access_token_validity                = local.token_validity.access_token
  id_token_validity                    = local.token_validity.id_token
  refresh_token_validity               = local.token_validity.refresh_token

  token_validity_units {
    access_token  = "minutes"
    id_token      = "minutes"
    refresh_token = "days"
  }
}

# Staging only: username/password sign-in for manual testing from a terminal (ADR-0016).
resource "aws_cognito_user_pool_client" "dev" {
  count                         = var.environment == "staging" ? 1 : 0
  name                          = "dev"
  user_pool_id                  = aws_cognito_user_pool.main.id
  generate_secret               = false
  explicit_auth_flows           = ["ALLOW_USER_PASSWORD_AUTH", "ALLOW_REFRESH_TOKEN_AUTH"]
  prevent_user_existence_errors = "ENABLED"
  enable_token_revocation       = true
  access_token_validity         = local.token_validity.access_token
  id_token_validity             = local.token_validity.id_token
  refresh_token_validity        = 1

  token_validity_units {
    access_token  = "minutes"
    id_token      = "minutes"
    refresh_token = "days"
  }
}
