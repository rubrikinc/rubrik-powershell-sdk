// RecoverOktaTenantInput.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region RecoverOktaTenantInput

    public class RecoverOktaTenantInput: IInput
    {
        #region members

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: UUID! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("snapshotId")]
        public System.String? SnapshotId { get; set; }

        //      C# -> List<System.String>? UserIds
        // GraphQL -> userIds: [String!] (scalar)
        [JsonProperty("userIds")]
        public List<System.String>? UserIds { get; set; }

        //      C# -> List<System.String>? GroupIds
        // GraphQL -> groupIds: [String!] (scalar)
        [JsonProperty("groupIds")]
        public List<System.String>? GroupIds { get; set; }

        //      C# -> List<System.String>? ApplicationIds
        // GraphQL -> applicationIds: [String!] (scalar)
        [JsonProperty("applicationIds")]
        public List<System.String>? ApplicationIds { get; set; }

        //      C# -> List<System.String>? PolicyIds
        // GraphQL -> policyIds: [String!] (scalar)
        [JsonProperty("policyIds")]
        public List<System.String>? PolicyIds { get; set; }

        //      C# -> List<System.String>? DependentUserIds
        // GraphQL -> dependentUserIds: [String!] (scalar)
        [JsonProperty("dependentUserIds")]
        public List<System.String>? DependentUserIds { get; set; }

        //      C# -> List<System.String>? DependentGroupIds
        // GraphQL -> dependentGroupIds: [String!] (scalar)
        [JsonProperty("dependentGroupIds")]
        public List<System.String>? DependentGroupIds { get; set; }

        //      C# -> List<System.String>? DependentApplicationIds
        // GraphQL -> dependentApplicationIds: [String!] (scalar)
        [JsonProperty("dependentApplicationIds")]
        public List<System.String>? DependentApplicationIds { get; set; }

        //      C# -> List<System.String>? DependentPolicyIds
        // GraphQL -> dependentPolicyIds: [String!] (scalar)
        [JsonProperty("dependentPolicyIds")]
        public List<System.String>? DependentPolicyIds { get; set; }

        //      C# -> List<System.String>? NetworkZoneIds
        // GraphQL -> networkZoneIds: [String!] (scalar)
        [JsonProperty("networkZoneIds")]
        public List<System.String>? NetworkZoneIds { get; set; }

        //      C# -> List<System.String>? DependentNetworkZoneIds
        // GraphQL -> dependentNetworkZoneIds: [String!] (scalar)
        [JsonProperty("dependentNetworkZoneIds")]
        public List<System.String>? DependentNetworkZoneIds { get; set; }

        //      C# -> List<System.String>? AuthServerIds
        // GraphQL -> authServerIds: [String!] (scalar)
        [JsonProperty("authServerIds")]
        public List<System.String>? AuthServerIds { get; set; }

        //      C# -> List<System.String>? IdentityProviderIds
        // GraphQL -> identityProviderIds: [String!] (scalar)
        [JsonProperty("identityProviderIds")]
        public List<System.String>? IdentityProviderIds { get; set; }

        //      C# -> List<System.String>? DependentIdentityProviderIds
        // GraphQL -> dependentIdentityProviderIds: [String!] (scalar)
        [JsonProperty("dependentIdentityProviderIds")]
        public List<System.String>? DependentIdentityProviderIds { get; set; }

        //      C# -> OktaRecoveryType? RecoveryType
        // GraphQL -> recoveryType: OktaRecoveryType (enum)
        [JsonProperty("recoveryType")]
        public OktaRecoveryType? RecoveryType { get; set; }

        //      C# -> OktaMultivaluedPropertiesBehavior? MultivaluedPropertiesBehavior
        // GraphQL -> multivaluedPropertiesBehavior: OktaMultivaluedPropertiesBehavior (enum)
        [JsonProperty("multivaluedPropertiesBehavior")]
        public OktaMultivaluedPropertiesBehavior? MultivaluedPropertiesBehavior { get; set; }

        //      C# -> OktaPasswordResetStrategy? PasswordResetStrategy
        // GraphQL -> passwordResetStrategy: OktaPasswordResetStrategy (enum)
        [JsonProperty("passwordResetStrategy")]
        public OktaPasswordResetStrategy? PasswordResetStrategy { get; set; }

        //      C# -> List<OktaUserPasswordMapping>? UserPasswordMappings
        // GraphQL -> userPasswordMappings: [OktaUserPasswordMapping!] (input)
        [JsonProperty("userPasswordMappings")]
        public List<OktaUserPasswordMapping>? UserPasswordMappings { get; set; }

        //      C# -> System.Boolean? ResetAllAuthenticators
        // GraphQL -> resetAllAuthenticators: Boolean (scalar)
        [JsonProperty("resetAllAuthenticators")]
        public System.Boolean? ResetAllAuthenticators { get; set; }

        //      C# -> System.String? DestinationOrgId
        // GraphQL -> destinationOrgId: UUID (scalar)
        [JsonProperty("destinationOrgId")]
        public System.String? DestinationOrgId { get; set; }

        //      C# -> OktaStagedUserRecoveryStrategy? StagedUserRecoveryStrategy
        // GraphQL -> stagedUserRecoveryStrategy: OktaStagedUserRecoveryStrategy (enum)
        [JsonProperty("stagedUserRecoveryStrategy")]
        public OktaStagedUserRecoveryStrategy? StagedUserRecoveryStrategy { get; set; }

        //      C# -> List<System.String>? GroupRuleIds
        // GraphQL -> groupRuleIds: [String!] (scalar)
        [JsonProperty("groupRuleIds")]
        public List<System.String>? GroupRuleIds { get; set; }

        //      C# -> List<System.String>? WorkflowIds
        // GraphQL -> workflowIds: [String!] (scalar)
        [JsonProperty("workflowIds")]
        public List<System.String>? WorkflowIds { get; set; }

        //      C# -> List<System.String>? EventHookIds
        // GraphQL -> eventHookIds: [String!] (scalar)
        [JsonProperty("eventHookIds")]
        public List<System.String>? EventHookIds { get; set; }

        //      C# -> List<System.String>? InlineHookIds
        // GraphQL -> inlineHookIds: [String!] (scalar)
        [JsonProperty("inlineHookIds")]
        public List<System.String>? InlineHookIds { get; set; }

        //      C# -> List<System.String>? DependentEventHookIds
        // GraphQL -> dependentEventHookIds: [String!] (scalar)
        [JsonProperty("dependentEventHookIds")]
        public List<System.String>? DependentEventHookIds { get; set; }

        //      C# -> List<System.String>? DependentInlineHookIds
        // GraphQL -> dependentInlineHookIds: [String!] (scalar)
        [JsonProperty("dependentInlineHookIds")]
        public List<System.String>? DependentInlineHookIds { get; set; }

        //      C# -> System.Boolean? ShouldKeepLiveAuthConfig
        // GraphQL -> shouldKeepLiveAuthConfig: Boolean (scalar)
        [JsonProperty("shouldKeepLiveAuthConfig")]
        public System.Boolean? ShouldKeepLiveAuthConfig { get; set; }

        //      C# -> List<OktaGroupMemberRestoreInput>? MemberRestoreGroups
        // GraphQL -> memberRestoreGroups: [OktaGroupMemberRestoreInput!] (input)
        [JsonProperty("memberRestoreGroups")]
        public List<OktaGroupMemberRestoreInput>? MemberRestoreGroups { get; set; }

        //      C# -> List<System.String>? AuthenticatorIds
        // GraphQL -> authenticatorIds: [String!] (scalar)
        [JsonProperty("authenticatorIds")]
        public List<System.String>? AuthenticatorIds { get; set; }

        //      C# -> List<System.String>? DependentAuthenticatorIds
        // GraphQL -> dependentAuthenticatorIds: [String!] (scalar)
        [JsonProperty("dependentAuthenticatorIds")]
        public List<System.String>? DependentAuthenticatorIds { get; set; }

        //      C# -> List<System.String>? AdminRoleIds
        // GraphQL -> adminRoleIds: [String!] (scalar)
        [JsonProperty("adminRoleIds")]
        public List<System.String>? AdminRoleIds { get; set; }

        //      C# -> List<System.String>? ResourceSetIds
        // GraphQL -> resourceSetIds: [String!] (scalar)
        [JsonProperty("resourceSetIds")]
        public List<System.String>? ResourceSetIds { get; set; }

        //      C# -> List<System.String>? BehaviorDetectionIds
        // GraphQL -> behaviorDetectionIds: [String!] (scalar)
        [JsonProperty("behaviorDetectionIds")]
        public List<System.String>? BehaviorDetectionIds { get; set; }

        //      C# -> List<System.String>? DependentBehaviorDetectionIds
        // GraphQL -> dependentBehaviorDetectionIds: [String!] (scalar)
        [JsonProperty("dependentBehaviorDetectionIds")]
        public List<System.String>? DependentBehaviorDetectionIds { get; set; }

        //      C# -> List<System.String>? GeneralSecuritySettingIds
        // GraphQL -> generalSecuritySettingIds: [String!] (scalar)
        [JsonProperty("generalSecuritySettingIds")]
        public List<System.String>? GeneralSecuritySettingIds { get; set; }

        //      C# -> List<System.String>? LinkedObjectIds
        // GraphQL -> linkedObjectIds: [String!] (scalar)
        [JsonProperty("linkedObjectIds")]
        public List<System.String>? LinkedObjectIds { get; set; }

        //      C# -> List<System.String>? GeneralSecuritySettingTypes
        // GraphQL -> generalSecuritySettingTypes: [String!] (scalar)
        [JsonProperty("generalSecuritySettingTypes")]
        public List<System.String>? GeneralSecuritySettingTypes { get; set; }

        //      C# -> List<System.String>? DeviceAssurancePolicyIds
        // GraphQL -> deviceAssurancePolicyIds: [String!] (scalar)
        [JsonProperty("deviceAssurancePolicyIds")]
        public List<System.String>? DeviceAssurancePolicyIds { get; set; }

        //      C# -> List<System.String>? DependentDeviceAssurancePolicyIds
        // GraphQL -> dependentDeviceAssurancePolicyIds: [String!] (scalar)
        [JsonProperty("dependentDeviceAssurancePolicyIds")]
        public List<System.String>? DependentDeviceAssurancePolicyIds { get; set; }

        //      C# -> List<System.String>? UserTypeIds
        // GraphQL -> userTypeIds: [String!] (scalar)
        [JsonProperty("userTypeIds")]
        public List<System.String>? UserTypeIds { get; set; }

        //      C# -> List<System.String>? GroupSchemaIds
        // GraphQL -> groupSchemaIds: [String!] (scalar)
        [JsonProperty("groupSchemaIds")]
        public List<System.String>? GroupSchemaIds { get; set; }

        //      C# -> List<System.String>? AppSchemaIds
        // GraphQL -> appSchemaIds: [String!] (scalar)
        [JsonProperty("appSchemaIds")]
        public List<System.String>? AppSchemaIds { get; set; }

        //      C# -> List<System.String>? StandardAdminRoleTypes
        // GraphQL -> standardAdminRoleTypes: [String!] (scalar)
        [JsonProperty("standardAdminRoleTypes")]
        public List<System.String>? StandardAdminRoleTypes { get; set; }


        #endregion

    
        #region methods
        public dynamic GetInputObject()
        {
            IDictionary<string, object> d = new System.Dynamic.ExpandoObject();

            var properties = GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            foreach (var propertyInfo in properties)
            {
                var value = propertyInfo.GetValue(this);
                var defaultValue = propertyInfo.PropertyType.IsValueType ? Activator.CreateInstance(propertyInfo.PropertyType) : null;

                var requiredProp = propertyInfo.GetCustomAttributes(typeof(JsonRequiredAttribute), false).Length > 0;

                if (requiredProp || value != defaultValue)
                {
                    d[propertyInfo.Name] = value;
                }
            }
            return d;
        }
        #endregion

    } // class RecoverOktaTenantInput
    #endregion

} // namespace RubrikSecurityCloud.Types