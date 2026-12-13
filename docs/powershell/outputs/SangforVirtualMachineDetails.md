### SangforVirtualMachineDetails
Details of a Sangfor Cloud Platform virtual machine.

- sangforVmId: System.String
  - ID of the Sangfor virtual machine on Rubrik CDM.
- sangforHostId: System.String
  - ID on Rubrik CDM of the Sangfor host the virtual machine runs on.
- sangforScpId: System.String
  - ID on Rubrik CDM of the Sangfor Cloud Platform the virtual machine
belongs to.
- sangforAvailabilityZoneId: System.String
  - ID on Rubrik CDM of the Sangfor availability zone the virtual machine
belongs to.
- powerState: System.String
  - Power state of the Sangfor virtual machine, as Sangfor reports it.
- osType: System.String
  - Guest operating system type, as Sangfor reports it.
- ipAddresses: list of System.Strings
  - IP addresses of the Sangfor virtual machine.
- snapshotConsistencyMandate: System.String
  - Snapshot consistency mandate configured for the Sangfor virtual machine.
Null when no mandate is configured.
- agentStatus: System.String
  - Connection status of the Rubrik Backup Service (RBS) agent on the Sangfor
virtual machine. Null when CDM has not reported a status.
- guestOsName: System.String
  - Guest operating system the Rubrik Backup Service (RBS) agent reported,
lower-cased (for example "windows"). Null until the agent registers.
