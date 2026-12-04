### DnsDelegationConfigInput
Supported in v9.2+

- nameserverStaticIp: System.String
  - Supported in v9.3+
If recovering to alt host, this should be IP address of the nameserver if DC was assigned with static IP.
- nameserverFqdn: System.String
  - Required. Supported in v9.2+
FQDN of the server part of the zone.
- zoneName: System.String
  - Required. Supported in v9.2+
Name of the delegation zone.
- nameserverIp: System.String
  - Required. Supported in v9.2+
IP address of the nameserver.
