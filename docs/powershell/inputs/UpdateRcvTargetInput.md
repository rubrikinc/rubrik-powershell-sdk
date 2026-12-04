### UpdateRcvTargetInput
Input for the Rubrik Cloud Vault Azure update request.

- id: System.String
  - ID of the RCV Azure archival location.
- name: System.String
  - New name for the RCV Azure archival location.
- lockDurationDays: System.Int64
  - Lock duration for the immutable location, in days. A value of 0 keeps the current lock duration.
- ipMapping: IpMappingInput
  - List of allowed IP addresses for the Rubrik Cloud Vault Azure archival location. Replaces the existing list; if omitted, the list is cleared.
- shouldBypassProxy: System.Boolean
  - Specifies whether the proxy settings must be bypassed for the RCV Azure archival target.
- redundancy: RcvRedundancy
  - New redundancy for RCV Azure location.
- proxySettings: ProxySettingsInput
  - Proxy configuration. If omitted, the location's custom proxy is removed.
- shouldBypassProxyForDatapaths: System.Boolean
  - When set, blob storage (data path) traffic bypasses the configured proxy while Azure AD authentication traffic continues to use it. If omitted, the existing value is preserved.
