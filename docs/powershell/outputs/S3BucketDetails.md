### S3BucketDetails
Details of S3 Bucket containing name, region, ARN and, when requested, tags.

- name: System.String
  - Name of the S3 bucket.
- region: System.String
  - Region the bucket resides in.
- arn: System.String
  - ARN of the S3 bucket.
- regionEnum: AwsCloudAccountRegion
  - Enum representation of bucket region.
- tags: list of Tags
  - AWS tags of the bucket. Populated only when the listing request sets
include_tags. A bucket whose tags could not be read is returned without
tags.
