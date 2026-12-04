### ActiveDirectoryGpoSettingsData
Supported in v9.4+

- data: System.String
  - Required. Supported in v9.4+
v9.4-v9.6: GPO settings data in html or xml format.
v9.7: GPO settings data in html or xml format. This may be a partial chunk of the full settings data, starting at the offset.
- domainSid: System.String
  - Required. Supported in v9.4+
SID of the Active Directory domain.
- gpoId: System.String
  - Required. Supported in v9.4+
ID of the GPO for which settings needs to be retrieved.
- snapshotId: System.String
  - Required. Supported in v9.4+
Snapshot ID of the GPO from which settings are retrieved.
- offset: System.Int32
  - Character offset within the full GPO settings data at which the returned data starts.
- hasMore: System.Boolean
  - Specifies whether more GPO settings data is available after the returned chunk. When true, request the next chunk with offset set to the sum of the returned offset and the length of the returned data.
