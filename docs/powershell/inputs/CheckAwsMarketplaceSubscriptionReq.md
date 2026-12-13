### CheckAwsMarketplaceSubscriptionReq
Request to check AWS marketplace subscription status.

- cloudAccountId: System.String
  - AWS cloud account ID in RSC.
- region: System.String
  - AWS region.
- cdmVersion: System.String
  - CDM version to check subscription for.
- accountCredentials: AwsAccountCredentials
  - Optional AWS account credentials
(if not provided, will use cloud account credentials).
- subnetId: System.String
  - AWS subnet ID.
- clusterUuid: System.String
  - The cloud cluster that nodes are being added to. The launch subnet and
security groups are derived from this cluster's existing instances, and a
check that cannot be verified returns is_verification_inconclusive. When
empty, the server checks with subnet_id instead and returns failures as
errors.
