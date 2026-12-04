### DomainPromotionInput
DomainPromotionInput contains the domain admin credentials and the set of
hosts to promote into a single domain.

- domainSid: System.String
  - SID of the domain the hosts are promoted into (Active Directory Security
Identifier, e.g. "S-1-5-21-...").
- username: System.String
  - Domain admin username.
- password: System.String
  - Domain admin password.
- hostPromotionConfigs: list of HostPromotionInputs
  - Hosts to promote to DCs in this domain.
