### ActivityClassificationSource
One piece of evidence behind an activity's classification.

- source: ActivityClassificationSourceType
  - The source that produced the evidence.
- evidenceUrl: System.String
  - A link to the evidence outside RSC. Empty when the evidence lives in
RSC or no link is available.
- evidenceId: System.String
  - The evidence id as stored: the RSC alert id for CrowdStrike and
Microsoft Defender, the ingested event id for SailPoint and Workday,
the file id for IoC and legitimate IP files.
- fileName: System.String
  - The uploaded file name, for IoC and legitimate IP sources only.
