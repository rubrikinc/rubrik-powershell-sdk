### GenerateEdgeRegistrationCodesReply
Reply containing the generated Rubrik Edge registration codes and download links.

- cdmOvaLink: System.String
  - Link to download Rubrik CDM OVA for virtual cluster.
- registrationCodes: list of OauthAccessTokens
  - Single-use OAuth registration codes, one for each requested Rubrik Edge.
- windowsToolLink: System.String
  - Link to the Windows tool used to package, bootstrap, and register Rubrik Edge.
