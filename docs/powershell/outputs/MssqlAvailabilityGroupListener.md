### MssqlAvailabilityGroupListener
Listener of a SQL Server availability group.

- dnsName: System.String
  - Network name of the listener.
- port: System.Int32
  - TCP port of the listener; 0 when not reported.
- ipAddresses: list of System.Strings
  - IP addresses of the listener, sorted; one per subnet for a multi-subnet
listener.
