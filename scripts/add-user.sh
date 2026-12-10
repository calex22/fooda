#!/usr/bin/env bash
# Create a user in an environment's user pool and put them in a household (ADR-0017).
#   scripts/add-user.sh <staging|prod> <email> [household-id]
# Without household-id a new household is created; pass an existing id to add a second member.
# Cognito emails the user a temporary password. Needs admin AWS credentials (AWS_PROFILE).
set -euo pipefail

env="${1:?usage: add-user.sh <staging|prod> <email> [household-id]}"
email="${2:?usage: add-user.sh <staging|prod> <email> [household-id]}"
household="${3:-}"

pool_id=$(aws cognito-idp list-user-pools --max-results 60 \
  --query "UserPools[?Name=='fooda-${env}'].Id | [0]" --output text)
[ "$pool_id" != "None" ] || { echo "No user pool fooda-${env}" >&2; exit 1; }

if [ -z "$household" ]; then
  # UUIDv7 (time-ordered, like all Fooda ids).
  household=$(python3 -c 'import os,time;b=bytearray(int(time.time()*1000).to_bytes(6,"big")+os.urandom(10));b[6]=(b[6]&0x0F)|0x70;b[8]=(b[8]&0x3F)|0x80;h=b.hex();print(f"{h[:8]}-{h[8:12]}-{h[12:16]}-{h[16:20]}-{h[20:]}")')
  aws cognito-idp create-group --user-pool-id "$pool_id" --group-name "hh-${household}" \
    --description "Household ${household}" >/dev/null
  echo "Created household ${household}"
fi

aws cognito-idp admin-create-user --user-pool-id "$pool_id" --username "$email" \
  --user-attributes Name=email,Value="$email" Name=email_verified,Value=true \
  --desired-delivery-mediums EMAIL >/dev/null
aws cognito-idp admin-add-user-to-group --user-pool-id "$pool_id" --username "$email" \
  --group-name "hh-${household}"

echo "Added ${email} to household ${household} in ${env}. A temporary password was emailed."
