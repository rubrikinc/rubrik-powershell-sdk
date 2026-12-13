# New-RscMutationPolicy
## Subcommands
### addagentcloudpolicypacks
Add policy packs to the account, 1 to 100 pack IDs per call. Adding a pack
turns on all its policies; a pack the account already has is left
unchanged. The call is all or nothing: an ID that names no pack available
to the account fails the call, and no pack is added.

- There is a single argument of type AddAgentCloudPolicyPacksInput.
- Returns AddAgentCloudPolicyPacksReply.
### addpolicyobjects
Add policies to objects.

- There are 4 arguments.
    - policyIds - list of System.Strings: Identifiers of the classification policies to add objects to.
    - objectIds - list of System.Strings: Identifiers of the hierarchy objects to add to the policies.
    - objectRootIds - list of System.Strings: List of supported root IDs.
    - clusterIds - list of System.Strings: List of Rubrik cluster IDs.
- Returns System.String.
### bulkupdatepolicyviolations
Bulk update policy violations' status.

- There is a single argument of type BulkUpdatePolicyViolationsInput.
- Returns System.String.
### createagentcloudpolicies
Create custom policies, 1 to 100 per call. Each item succeeds or fails on
its own and has a result. When no item succeeds, including in a batch of
one, the call fails instead of returning results: the error lists each
item's failure, except that a failure inside the service is reported as a
generic server error. A saved policy whose enforcement is delayed still
succeeds; see isEnforcementPending.

- There is a single argument of type CreateAgentCloudPoliciesInput.
- Returns CreateAgentCloudPoliciesReply.
### createpolicy
Create a classification policy.

- There is a single argument of type CreatePolicyInput.
- Returns ClassificationPolicyDetail.
### createsecuritypolicy
Create a security policy.

- There is a single argument of type CreateSecurityPolicyInput.
- Returns CreateSecurityPolicyReply.
### createtprpolicy
Creates a quorum authorization (two-person rule) policy.

- There is a single argument of type CreateTprPolicyInput.
- Returns CreateTprPolicyReply.
### deactivatepolicy
Deactivate a classification policy.

- There are 3 arguments.
    - policyId - System.String: Identifier of the classification policy to deactivate.
    - runAsync - System.Boolean: Determines whether to run this asynchronously.
    - disableDataCategory - System.Boolean: Disable data category.
- Returns list of System.Strings.
### deleteagentcloudpolicies
Delete custom policies, 1 to 100 per call. Deleting a policy archives it:
its alerts are dismissed, it can no longer be changed, and it is found only
by a get with shouldIncludeArchived. Built-in policies cannot be deleted.
Each item succeeds or fails on its own and has a result. When no item
succeeds, including in a batch of one, the call fails instead of returning
results: the error lists each item's failure, except that a failure inside
the service is reported as a generic server error. A deletion whose
enforcement is delayed still succeeds; see isEnforcementPending.

- There is a single argument of type DeleteAgentCloudPoliciesInput.
- Returns DeleteAgentCloudPoliciesReply.
### deletesecuritypolicy
Delete an existing policy.

- There are 3 arguments.
    - policyId - System.String: Policy ID.
    - policyType - PolicyType: Policy type.
    - keepViolationsOpenArg - System.Boolean: Whether to keep related violations open if the policy is closed.
- Returns System.String.
### deletetprpolicy
Deletes a quorum authorization (two-person rule) policy.

- There is a single argument of type DeleteTprPolicyInput.
- Returns System.String.
### exportpolicyviolationscsv
Trigger an asynchronous CSV export of policy violations matching the
provided filters. Returns an identifier that can be used to poll for
export status and retrieve the final download link.

- There is a single argument of type ExportPolicyViolationsCsvInput.
- Returns ExportPolicyViolationsCsvReply.
### failoverhapolicy
Failover a failover group

Supported in v9.5+
Starts an asynchronous request to failover a failover group when issued to a secondary cluster.

- There is a single argument of type FailoverHaPolicyInput.
- Returns AsyncRequestStatus.
### gethealthmonitorpolicystatus
Get health monitor policies on the Rubrik cluster.

- There is a single argument of type GetHealthMonitorPolicyStatusInput.
- Returns GetHealthMonitorPolicyStatusReply.
### refreshharmfullifecyclepolicies
Triggers an on-demand recheck of customer-managed lifecycle policies
across all datacenter archival locations in the caller's account. If a
refresh is already in progress for the account, the response indicates
so and no duplicate job is started.

- The refreshharmfullifecyclepolicies subcommand takes no arguments.
- Returns RefreshHarmfulLifecyclePoliciesReply.
### removeagentcloudpolicypacks
Remove policy packs from the account, 1 to 100 pack IDs per call. Policies
that no remaining pack contains are turned off and no longer listed; a pack
the account does not have is left unchanged. The call is all or nothing: an
ID that names no pack fails the call, and no pack is removed.

- There is a single argument of type RemoveAgentCloudPolicyPacksInput.
- Returns RemoveAgentCloudPolicyPacksReply.
### removepolicyobjects
Remove policies from objects.

- There are 5 arguments.
    - policyIds - list of System.Strings: Identifiers of the classification policies to remove objects from.
    - objectIds - list of System.Strings: Identifiers of the hierarchy objects to remove from the policies.
    - objectRootIds - list of System.Strings: List of supported root IDs.
    - clusterIds - list of System.Strings: List of Rubrik cluster IDs.
    - runAsync - System.Boolean: Determines whether to run this asynchronously.
- Returns list of System.Strings.
### seedenabledpolicies
Seed account with enabled policies.

- The seedenabledpolicies subcommand takes no arguments.
- Returns SeedEnabledPoliciesReply.
### seedinitialpolicies
DEPRECATED (use seedEnabledPolicies instead) Seed account with initial policies.

- The seedinitialpolicies subcommand takes no arguments.
- Returns SeedInitialPoliciesReply.
### setpasswordcomplexitypolicy
Set the password complexity policy for the current organization.

- There is a single argument of type SetPasswordComplexityPolicyInput.
- Returns System.String.
### updateagentcloudpolicies
Update policies, 1 to 100 per call. A field left out keeps its value.
Built-in policies accept settings only: status, enforcement type, severity,
surfaces, scope and block message. Each item succeeds or fails on its own
and has a result. When no item succeeds, including in a batch of one, the
call fails instead of returning results: the error lists each item's
failure, except that a failure inside the service is reported as a generic
server error. A saved change whose enforcement is delayed still succeeds;
see isEnforcementPending.

- There is a single argument of type UpdateAgentCloudPoliciesInput.
- Returns UpdateAgentCloudPoliciesReply.
### updateautoenablepolicyclusterconfig
Update Rubrik cluster configuration to enable or not enable the Auto-enabled Data Discovery Policies feature.

- There is a single argument of type UpdateAutoEnablePolicyClusterConfigInput.
- Returns UpdateAutoEnablePolicyClusterConfigReply.
### updatehealthmonitorpolicystatus
Run health monitor policies on the CDM cluster.

- There is a single argument of type UpdateHealthMonitorPolicyStatusInput.
- Returns UpdateHealthMonitorPolicyStatusReply.
### updateorgsecuritypolicy
Update organization security policy.

- There is a single argument of type UpdateOrgSecurityPolicyInput.
- Returns System.String.
### updatepolicy
Update a classification policy.

- There is a single argument of type UpdatePolicyInput.
- Returns ClassificationPolicyDetail.
### updatesecuritypolicy
Update an existing policy.

- There is a single argument of type UpdateDSPMPolicyInput.
- Returns System.String.
### updatetprpolicy
Updates a quorum authorization (two-person rule) policy.

- There is a single argument of type UpdateTprPolicyInput.
- Returns System.String.
