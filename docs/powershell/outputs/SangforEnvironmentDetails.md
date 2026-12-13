### SangforEnvironmentDetails
Details of a Sangfor Cloud Platform (SCP) environment.

- sangforScpId: System.String
  - ID of the Sangfor Cloud Platform on Rubrik CDM.
- hostName: System.String
  - Hostname of the Sangfor Cloud Platform endpoint.
- ipAddress: System.String
  - IP address of the Sangfor Cloud Platform endpoint.
- port: System.Int32
  - Port of the Sangfor Cloud Platform endpoint.
- username: System.String
  - Username Rubrik uses to connect to the Sangfor Cloud Platform.
- connectionStatus: RefreshableObjectConnectionStatus
  - Connection status of the Sangfor Cloud Platform.
- isRefreshed: System.Boolean
  - Whether the Sangfor Cloud Platform has been refreshed.
- lastRefreshTime: DateTime
  - Last refresh time of the Sangfor Cloud Platform.
- version: System.String
  - Version the Sangfor Cloud Platform reported to its last CDM refresh, for
example "SCP6.11.3". Null until CDM records one.
