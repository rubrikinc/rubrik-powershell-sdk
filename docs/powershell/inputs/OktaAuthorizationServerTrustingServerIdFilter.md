### OktaAuthorizationServerTrustingServerIdFilter
Trusting-server filter for Okta authorization servers (inverse lookup):
given a trusting server's ID, returns the set of authorization servers it
trusts (i.e. the IDs listed in that server's trusted_server_ids array).
Named to avoid confusion with the response field trusted_servers_count.

- values: list of System.Strings
  - Trusting authorization server IDs to filter by.
