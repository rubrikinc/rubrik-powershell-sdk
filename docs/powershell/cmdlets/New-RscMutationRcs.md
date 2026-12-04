# New-RscMutationRcs
## Subcommands
### createautomaticrcstargetmapping
Creates an automatic Rubrik Cloud Vault Azure archival group.

- There is a single argument of type CreateAutomaticRcsTargetMappingInput.
- Returns TargetMapping.
### creatercsreadertarget
Creates a reader location on a Rubrik cluster for an existing Rubrik Cloud Vault Azure archival location, so the cluster can read and recover data another cluster archived there.

- There is a single argument of type CreateRcsReaderTargetInput.
- Returns Target.
### creatercstarget
Creates a Rubrik Cloud Vault Azure archival location on a Rubrik cluster.

- There is a single argument of type CreateRcsTargetInput.
- Returns Target.
### updatercsautomatictargetmapping
Updates an automatic Rubrik Cloud Vault Azure archival group. The ID must belong to a Rubrik Cloud Vault Azure archival group, and an omitted name keeps the current name.

- There is a single argument of type UpdateRcsAutomaticTargetMappingInput.
- Returns TargetMapping.
