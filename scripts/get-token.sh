#!/usr/bin/env bash
# Print a staging access token using the staging-only dev client (ADR-0016).
#   TOKEN=$(scripts/get-token.sh you@example.com)
#   curl -H "Authorization: Bearer $TOKEN" "$API_URL/v1/me"
# First sign-in with a temporary password asks for a new one. Needs AWS credentials (AWS_PROFILE)
# only to look up the client id.
set -euo pipefail

email="${1:?usage: get-token.sh <email>}"

pool_id=$(aws cognito-idp list-user-pools --max-results 60 \
  --query "UserPools[?Name=='fooda-staging'].Id | [0]" --output text)
client_id=$(aws cognito-idp list-user-pool-clients --user-pool-id "$pool_id" \
  --query "UserPoolClients[?ClientName=='dev'].ClientId | [0]" --output text)

read -r -s -p "Password for ${email}: " password; echo >&2
result=$(aws cognito-idp initiate-auth --client-id "$client_id" --auth-flow USER_PASSWORD_AUTH \
  --auth-parameters USERNAME="$email",PASSWORD="$password" --output json)

if [ "$(jq -r '.ChallengeName // empty' <<<"$result")" = "NEW_PASSWORD_REQUIRED" ]; then
  read -r -s -p "Choose a new password: " new_password; echo >&2
  result=$(aws cognito-idp respond-to-auth-challenge --client-id "$client_id" \
    --challenge-name NEW_PASSWORD_REQUIRED --session "$(jq -r .Session <<<"$result")" \
    --challenge-responses USERNAME="$email",NEW_PASSWORD="$new_password" --output json)
fi

jq -r '.AuthenticationResult.AccessToken' <<<"$result"
