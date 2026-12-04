# New-RscQueryCertificate
## Subcommands
### assignableglobalcertificates
Global certificates that can be assigned to an organization.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - GlobalCertificateSortBy: Field on which to sort the certificates.
    - input - GlobalCertificatesQueryInput: Input to list global certificates.
- Returns GlobalCertificateConnection.
### authoritysettings
Returns the account's Rubrik certificate authority settings: how many days issued Rubrik Backup Service
certificates stay valid, and how many days before expiry they renew.

- The authoritysettings subcommand takes no arguments.
- Returns CertificateAuthoritySettingsReply.
### certificates
Browse certificates.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - CertMgmtSortBy: Certificate manager argument to sort by.
    - searchTerm - System.String: Search for a certificate.
- Returns CertificateConnection.
### certificateswithkey
Certificates having private key.

- There are 4 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
- Returns CertificateConnection.
### clustercertificates
Lists the certificates stored on a Rubrik cluster.

- There is a single argument of type QueryCertificatesInput.
- Returns CertificateSummaryListResponse.
### clustercsr
Get the cluster certificate signing request

Supported in v7.0+
Returns the certificate signing request generated from the private key of the Rubrik cluster.

- There is a single argument of type GetClusterCsrInput.
- Returns ClusterCsr.
### clusterwebsigned
Get the signed certificate for Web server

Supported in v5.2+
If the web server uses a signed certificate, fetch it.

- There is a single argument of type ClusterWebSignedCertificateInput.
- Returns ClusterWebSignedCertificateReply.
### globalcertificate
Global certificate.

- There is a single argument of type System.String.
- Returns GlobalCertificate.
### globalcertificates
Global certificates.

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - GlobalCertificateSortBy: Field on which to sort the certificates.
    - input - GlobalCertificatesQueryInput: Input to list global certificates.
- Returns GlobalCertificateConnection.
### info
Metadata of a certificate.

- There is a single argument of type GetCertificateInfoInput.
- Returns GetCertificateInfoReply.
### runrotationprechecks
Run pre-checks for certificate rotation.

- There is a single argument of type RunCertificateRotationPrechecksInput.
- Returns RunCertificateRotationPrechecksReply.
### signingrequest
Get Certificate Signing Request (CSR).

- There is a single argument of type GetCsrInput.
- Returns Csr.
### signingrequests
Browse Certificate Signing Requests (CSRs).

- There are 7 arguments.
    - first - System.Int32: Returns the first n elements from the list.
    - after - System.String: An opaque cursor returned from a previous query's endCursor field. Pass this value verbatim to retrieve the next page of results.
    - last - System.Int32: Returns the last n elements from the list.
    - before - System.String: An opaque cursor returned from a previous query's startCursor field. Pass this value verbatim to retrieve the previous page of results.
    - sortOrder - SortOrder: Sorts the order of results.
    - sortBy - CertMgmtSortBy: Certificate manager argument to sort by.
    - searchTerm - System.String: Search for a CSR.
- Returns CsrConnection.
### validate
Checks that a PEM certificate matches its private key, or a certificate signing request from generateCsr,
and that its name is not already used.

- There is a single argument of type ValidateCertificateInput.
- Returns ValidateCertificateReply.
