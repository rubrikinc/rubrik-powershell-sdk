### OktaInlineHook
Inline hook information for the object picker. Endpoint URL, authentication,
and the custom-header count are derived from the DAO's Channel JSON blob and
flat columns. No secret material is present.

- id: System.String
  - The inline hook's ID.
- name: System.String
  - The inline hook's name.
- type: OktaInlineHookType
  - The inline hook's type.
- status: OktaInlineHookStatus
  - The inline hook's status.
- endpointUrl: System.String
  - The external endpoint the hook calls (channel.config.uri).
- authentication: OktaHookAuthentication
  - How the hook authenticates to its endpoint.
- customHeaderCount: System.Int32
  - The number of custom request headers on the hook channel.
