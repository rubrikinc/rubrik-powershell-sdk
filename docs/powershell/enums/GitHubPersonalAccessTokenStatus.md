### GitHubPersonalAccessTokenStatus
Outcome of the latest check of a GitHub organization's personal access
token for GitHub Packages protection.

- GITHUB_PAT_STATUS_UNSPECIFIED - No personal access token is set for the organization.
- GITHUB_PAT_STATUS_ACTIVE - The token can be used for GitHub Packages protection.
- GITHUB_PAT_STATUS_INVALID - GitHub rejects the token, for example because it was deleted or revoked.
- GITHUB_PAT_STATUS_EXPIRED - The token has passed its expiry.
- GITHUB_PAT_STATUS_MISSING_SCOPES - The token lacks scopes that GitHub Packages protection requires.
- GITHUB_PAT_STATUS_SSO_NOT_AUTHORIZED - The organization enforces SAML single sign-on and the token is not
authorized for it.
