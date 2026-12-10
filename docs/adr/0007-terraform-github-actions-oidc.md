# ADR-0007: Deploy with Terraform and GitHub Actions using OIDC

- **Status:** Accepted
- **Date:** 2026-12-10

## Context
The repo is public. Long-lived AWS keys in GitHub would be a standing risk, and staging and prod must not be able to affect each other.

## Decision
Terraform for all infrastructure (`terraform/`), with a one-time `terraform/bootstrap` stack for the state bucket, the GitHub OIDC provider and the CI roles. CI assumes roles via OIDC: a read-only plan role for pull requests and one deploy role per environment, scoped to `fooda-<env>*` resources and its own state file. Merge to `main` deploys to Staging; a published (non pre-release) GitHub release deploys to Production.

## Consequences
- No AWS secrets in GitHub, only role ARNs and the bucket name as variables.
- Prod rebuilds from the release tag instead of promoting the staging artifact (AOT output isn't byte-identical between builds).
- Bootstrap changes are applied locally by an admin.
