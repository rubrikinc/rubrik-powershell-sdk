### GetGcpExocomputePrivateContainerRegistryReply
Details of the Private Container Registry (PCR) of the GCP Exocompute project.

- exocomputeCloudAccountId: System.String
  - Cloud account ID of the Exocompute project, empty when Exocompute is
unconfigured.
- pcrDetail: GcpPrivateContainerRegistryDetail
  - PCR registered for the Exocompute project, unset when none is registered.
- bundleStatus: ExocomputeBundleStatus
  - Status of the PCR's approved bundle version against the latest bundle
version. BUNDLE_STATUS_UNKNOWN when no PCR is registered or either version
is unavailable.
- latestBundleVersion: System.String
  - Latest Exocompute image bundle version available for GCP. Empty when no
PCR is registered or the version is unavailable.
