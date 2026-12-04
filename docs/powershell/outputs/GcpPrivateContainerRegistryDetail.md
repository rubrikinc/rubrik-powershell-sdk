### GcpPrivateContainerRegistryDetail
Details of Private Container Registry (PCR) registered for a GCP Exocompute project.

- registryUrl: System.String
  - URL of the customer's Artifact Registry repository that Exocompute pulls
images from.
- serviceAccountEmail: System.String
  - Email of the customer service account permitted to pull images from
Rubrik's Artifact Registry.
- latestApprovedBundleVersion: System.String
  - Latest Exocompute image bundle version approved for the registry. Empty
when no bundle version is approved.
