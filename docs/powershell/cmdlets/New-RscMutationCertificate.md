# New-RscMutationCertificate
## Subcommands
### add
Imports a certificate into RSC certificate management and returns the ID of the new certificate. Pass the
private key, or the ID of the certificate signing request (CSR) that RSC generated for it with generateCsr.

- There are 5 arguments.
    - name - System.String: Certificate name.
    - description - System.String: Certificate description.
    - csrId - System.Int64: ID of the certificate signing request from generateCsr; omit when passing privateKey.
    - privateKey - System.String: Certificate private key.
    - certificate - System.String: Certificate.
- Returns System.Int64.
### addclustercertificate
Imports a certificate into a Rubrik cluster. Requires Rubrik cluster version 5.1 or later.

- There is a single argument of type AddClusterCertificateInput.
- Returns AddClusterCertificateReply.
### addglobalcertificate
Add a global certificate.

- There is a single argument of type AddGlobalCertificateInput.
- Returns AddGlobalCertificateReply.
### delete
Delete Certificate.

- There is a single argument of type System.Int64.
- Returns System.Boolean.
### deletecsr
Delete Certificate Signing Request.

- There is a single argument of type DeleteCsrInput.
- Returns System.String.
### deleteglobalcertificate
Delete an existing global certificate.

- There is a single argument of type DeleteGlobalCertificateInput.
- Returns DeleteGlobalCertificateReply.
### generatecsr
Generates a certificate signing request (CSR) and its private key in RSC for the given subject details.
Use the CSR to get a signed certificate, then import it with addCertificate.

- There are 11 arguments.
    - name - System.String: Name for your CSR.
    - hostnames - list of System.Strings: Hostnames for your CSR.
    - organization - System.String: Organization for your CSR.
    - organizationUnit - System.String: Organization unit for your CSR.
    - country - System.String: Country for your CSR.
    - state - System.String: State for your CSR.
    - city - System.String: City for your CSR.
    - email - System.String: Email for your CSR.
    - surname - System.String: Surname for your CSR.
    - userId - System.String: User ID for your CSR.
    - keyGenerationParams - KeyGenerationParamsInput: Key generation parameters for the CSR (key type and strength).
- Returns Csr.
### markagentsecondary
Mark a certificate to be added to agents

Supported in v5.3+
Mark a secondary cluster certificate to be asynchronously synced to all Rubrik Backup Service instances for which this cluster is the primary.

- There is a single argument of type MarkAgentSecondaryCertificateInput.
- Returns MarkAgentSecondaryCertificateReply.
### setsso
Sets a certificate you uploaded as the single sign-on (SSO) signing or encryption certificate for the
caller's organization.

- There is a single argument of type SetSsoCertificateInput.
- Returns System.String.
### setwebsigned
Sets a signed certificate for the web server on every node of a Rubrik cluster. Runs asynchronously and returns a request status.

- There is a single argument of type SetWebSignedCertificateInput.
- Returns AsyncRequestStatus.
### update
Edit Certificate.

- There are 4 arguments.
    - certificateId - System.Int64: Certificate ID.
    - name - System.String: Certificate name.
    - description - System.String: Certificate description.
    - certificate - System.String: Certificate.
- Returns System.Boolean.
### updateauthoritysettings
Updates the account's Rubrik certificate authority settings and pushes them to connected Rubrik clusters:
certificate lifetime and renewal lead time, in days.

- There is a single argument of type UpdateCertificateAuthoritySettingsInput.
- Returns System.String.
### updateglobalcertificate
Edit an existing global certificate.

- There is a single argument of type UpdateGlobalCertificateInput.
- Returns UpdateGlobalCertificateReply.
### updatehost
Update the certificate for a single host.

- There is a single argument of type UpdateCertificateHostInput.
- Returns UpdateCertificateHostReply.
