### GpoAlertDetailsReply
GetGpoAlertDetailsReply is the response type to get the GPO alert details.

- gpoId: System.String
  - GPO ID.
- eventTime: DateTime
  - Event timestamp of the GPO change event.
- source: System.String
  - Source Domain.
- gpoStatus: GpoStatus
  - GPO status.
- linkedOus: list of GpoLinkedOuss
  - Linked OUs for the GPO.
- linkedOusCount: System.Int32
  - Count of linked OUs.
