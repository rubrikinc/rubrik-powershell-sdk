### ThreatHuntDetailsV2
Details for the threat hunt.

- totalObjectFids: System.Int64
  - Total number of object FIDs.
- startTime: DateTime
  - Start time of the threat hunt.
- endTime: DateTime
  - End time of the threat hunt.
- status: ThreatHuntStatus
  - Status of the threat hunt.
- totalMatchedSnapshots: System.Int64
  - Total number of snapshots with at least one file or Windows registry key
match where the hunt succeeded, partially succeeded, or is in progress.
- totalScannedSnapshots: System.Int64
  - Total number of snapshots across all objects selected for scan.
- totalUniqueFileMatches: System.Int64
  - Total number of unique paths for which malware was found.
- hasFileVersionInfo: System.Boolean
  - Specifies whether the hunt has file version information.
- hashCatalogLimitExceeded: System.Boolean
  - Flag indicating if the hash catalog hits limit has been breached for
the threat hunt. This can be used to provide a warning for turbo threat
hunts that the hunt is not conclusive.
- baseConfig: ThreatHuntBaseConfig
  - The configuration of the threat hunt.
- totalRegistryKeyMatches: System.Int64
  - Total number of Windows registry key matches.
- hiddenObjectCount: System.Int64
  - Number of hunt objects or targets hidden because the caller cannot view
them. Populated only when selected.
- objectFids: list of System.Strings
  - Object FIDs the Deep hunt scanned that the caller can view, plus FIDs of
objects that no longer exist. Populated only when selected.
- scanTargets: list of ThreatHuntScanTargets
  - Turbo hunt targets, filtered by the caller's ViewInventory permission.
Populated only when selected.
- clusters: list of Clusters
  - The Rubrik clusters associated with the threat hunt.
