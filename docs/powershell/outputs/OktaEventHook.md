### OktaEventHook
Event hook information for the object picker. Endpoint URL, authentication,
and the subscribed-event / custom-header counts are derived from the DAO's
Events and Channel JSON blobs. No secret material is present.

- id: System.String
  - The event hook's ID.
- name: System.String
  - The event hook's name.
- status: OktaEventHookStatus
  - The event hook's status.
- verificationStatus: OktaEventHookVerificationStatus
  - The event hook's verification status.
- endpointUrl: System.String
  - The external endpoint the hook calls (channel.config.uri).
- subscribedEventCount: System.Int32
  - The number of subscribed events.
- firstSubscribedEventName: System.String
  - The first subscribed event name. GraphQL-null when the hook has no
subscribed events.
- authentication: OktaHookAuthentication
  - How the hook authenticates to its endpoint.
- customHeaderCount: System.Int32
  - The number of custom request headers on the hook channel.
