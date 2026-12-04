### SlaProtection
Supported in v9.7
How the Rubrik object is protected, computed by the Rubrik cluster from the stored effective SLA Domain of the object.

- effectiveSlaDomainId: System.String
  - Supported in v9.7
The ID of the SLA Domain that protects the Rubrik object. Set only when the status is PROTECTED.
- effectiveSlaDomainName: System.String
  - Supported in v9.7
The name of the SLA Domain that protects the Rubrik object. Set only when the status is PROTECTED.
- status: SlaProtectionStatus
  - Required. Supported in v9.7
The protection status of the Rubrik object.
