### HypervVirtualMachineSummary
Supported in v5.0+

- cloudInstantiationSpec: CloudInstantiationSpec
  - Supported in v5.0+
Cloud instantiation specification for the selected virtual machine.
- hostId: System.String
  - Required. Supported in v5.0+
The ID of the Hyper-V host.
- id: System.String
  - Required. Supported in v5.0+
- infraPath: list of ManagedHierarchyObjectAncestors
  - Required. Supported in v5.0+
Brief info of all the objects in the infrastructure path to this VM.
- isRelic: System.Boolean
  - Required. Supported in v5.0+
- name: System.String
  - Required. Supported in v5.0+
- pendingSlaDomain: ManagedObjectPendingSlaInfo
  - Supported in v5.3+
Describes any pending SLA Domain assignment on this object.
- forceFull: System.Boolean
  - Supported in v6.0+
Indicates if the Hyper-V virtual machine is configured to perform a full snapshot for the next backup.
- agentStatus: CdmAgentStatus
  - Supported in v9.0+
The status of the Rubrik Backup Service agent for virtual machines.
- snappable: CdmWorkload
- agentConnectStatus: AgentConnectStatus
  - Supported in v9.2+
The agent connection status.
- protectionDate: DateTime
  - UTC timestamp for when the Hyper-V virtual machine became protected by its current SLA Domain. Omitted if no SLA Domain has been assigned. The value resets every time the SLA Domain changes, including a reassignment to Unprotected.
- slaProtection: SlaProtection
  - How the Hyper-V virtual machine is protected, computed by the Rubrik cluster from the effective SLA Domain of the virtual machine, including an SLA Domain inherited from a parent object. Use this, not effectiveSlaDomainId or configuredSlaDomainId, to display the protection of the virtual machine.
