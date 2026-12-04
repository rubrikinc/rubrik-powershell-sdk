### GcpTargetTemplate
Specific info for GCP Target Template.

- bucketPrefix: System.String
  - GCP target bucket prefix.
- region: GcpRegion
  - GCP target region.
- storageClass: GcpStorageClass
  - GCP target storage class.
- encryptionType: TargetEncryptionTypeEnum
  - Encryption type for the GCP location template.
- cloudNativeLocTemplateType: CloudNativeLocTemplateType
  - Cloud native template type.
- cmkInfo: list of GcpCmks
  - List of Customer managed key ring and key information for a region.
- bucketNetworkAccess: GcpBucketNetworkAccess
  - Network access setting for the GCP bucket.
- cloudAccount: CloudAccount
  - Cloud Account information of the GCP target.
- labels: list of TagObjects
  - GCP target bucket labels.
- customPlacement: GcpCustomPlacement
  - The two regions of a custom dual-region bucket. Unset otherwise.
The region field holds the location the pair resolves to.
- locationType: GcpBucketLocationType
  - How Google Cloud Storage places the data of the bucket. Unset for the
source region template type, or a country code region without a custom
placement.
- locationId: System.String
  - The Google Cloud location code of the bucket, for example us-east1,
eur4 or us. Unset for the source region template type.
- targetType: TargetType
  - The type of this Target.
- templateLocationId: System.String
  - The internal ID of the template archival location.
- sourceWorkloadCloud: SourceWorkloadCloud
  - Specifies the source workload cloud of this template. This field is optional.
