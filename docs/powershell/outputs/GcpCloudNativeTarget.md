### GcpCloudNativeTarget
GCP cloud native archival specific fields for GCP Target Template.
GraphQL view that uses CloudAccountV2 and TagObject instead of
CloudAccount and map<string, string>.

- cloudAccount: CloudAccount
  - Cloud account details of the target.
- labels: list of TagObjects
  - Labels for the GCP bucket.
- cmkInfo: list of GcpCmks
  - List of configured customer managed keys per region.
- cloudNativeLocTemplateType: CloudNativeLocTemplateType
  - Template type of the storage settings. Must be either SOURCE_REGION or SPECIFIC_REGION.
- customPlacement: GcpCustomPlacement
  - The two regions of a custom dual-region bucket. Unset otherwise.
- locationType: GcpBucketLocationType
  - How Google Cloud Storage places the data of the bucket. Unset when the
location has no region, or a country code region without a custom
placement.
- locationId: System.String
  - The Google Cloud location code of the bucket, for example us-east1,
eur4 or us. Unset when the location has no region.
