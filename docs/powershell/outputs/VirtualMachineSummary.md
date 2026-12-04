### VirtualMachineSummary
Supported in v5.0+

- agentStatus: CdmAgentStatus
  - Supported in v5.0+
The status of the Rubrik Backup Service agent for virtual machines.
- cloudInstantiationSpec: CloudInstantiationSpec
  - Supported in v5.0+
Cloud instantiation specification for the selected virtual machine.
- clusterName: System.String
  - Supported in v5.0+
- folderPath: list of VmPathPoints
  - Required. Supported in v5.0+
Brief info of all the objects in the folder path to this VM.
- guestCredentialAuthorizationStatus: System.String
  - Required. Supported in v5.0+
Status of authentication with a specific virtual machine using guest credentials. Possible values are: SUCCESSFUL, PENDING, or FAILED.
- guestOsName: System.String
  - Supported in v5.0+
- hostId: System.String
  - Supported in v5.0+
- hostName: System.String
  - Supported in v5.0+
- infraPath: list of VmPathPoints
  - Required. Supported in v5.0+
Brief info of all the objects in the infrastructure path to this VM.
- ipAddress: System.String
  - Required. Supported in v5.0+
- isRelic: System.Boolean
  - Required. Supported in v5.0+
- isReplicationEnabled: System.Boolean
  - Required. Supported in v5.0+
- moid: System.String
  - Required. Supported in v5.0+
- parentAppInfo: ParentAppInfo
  - Supported in v5.0+
Configuration information for the vApp that manages a specified virtual machine.
- powerStatus: System.String
  - Supported in v5.0+
The power status of VM(ON,OFF,SLEEP etc.).
- protectionDate: DateTime
  - Supported in v5.0+
- snapshotConsistencyMandate: VirtualMachineSummarySnapshotConsistencyMandate
  - Required. Supported in v5.0+
Consistency level mandated for this VM or empty string for none.
- toolsInstalled: System.Boolean
  - Supported in v5.0+
- vcenterId: System.String
  - Supported in v5.0+
- vmwareToolsInstalled: System.Boolean
  - Required. Supported in v5.0+
- advancedSummary: AdvancedVirtualMachineSummary
  - Supported in v7.0+
- instanceUuid: System.String
  - Supported in v8.0+
- snappable: CdmWorkload
- templateType: VirtualMachineTemplateType
  - Virtual Machine Template summary.
- slaProtection: SlaProtection
  - Supported in v9.7
How the virtual machine is protected, computed by the Rubrik cluster from the effective SLA Domain of the virtual machine, including an SLA Domain inherited from a parent object. Use this, not effectiveSlaDomainId or configuredSlaDomainId, to display the protection of the virtual machine.
- isVmServiceVm: System.Boolean
  - Supported in v9.7
Specifies whether the virtual machine is managed by a vSphere Supervisor.
- vsphereNamespaceId: System.String
  - Supported in v9.7
The ID of the vSphere Namespace that a Supervisor-managed virtual machine belongs to. Absent for other virtual machines.
