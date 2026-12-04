### EmailDomainAllowlistEntryConnection
Paginated list of EmailDomainAllowlistEntry objects. Each page of the results includes at most 1000 entries. Query the `pageInfo.hasNextPage` field to know whether all objects were returned.

- edges: list of EmailDomainAllowlistEntryEdges
  - List of EmailDomainAllowlistEntry objects with additional pagination information. Use `nodes` if per-object cursors are not needed.
- nodes: list of EmailDomainAllowlistEntrys
  - List of EmailDomainAllowlistEntry objects.
- pageInfo: PageInfo
  - General information about this result page.
- count: System.Int32
  - Total number of EmailDomainAllowlistEntry objects matching the request arguments.
- isEnabled: System.Boolean
  - Whether the email domain allowlist is enabled.
- domainCount: System.Int32
  - Total number of domain entries.
- emailCount: System.Int32
  - Total number of email entries.
