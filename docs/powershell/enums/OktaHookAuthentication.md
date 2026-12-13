### OktaHookAuthentication
How a backed-up hook authenticates to its external endpoint. Shared by event
hooks and inline hooks.

- HOOK_AUTHENTICATION_UNSPECIFIED - Unspecified authentication.
- HOOK_AUTHENTICATION_HTTP_HEADERS - Authenticated with an HTTP authorization header.
- HOOK_AUTHENTICATION_OAUTH2 - Authenticated with OAuth 2.0 (inline hooks only).
- HOOK_AUTHENTICATION_UNAUTHENTICATED - No authentication on the hook channel.
