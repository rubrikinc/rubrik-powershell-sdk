// EntraIdAuthorizationPolicy.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Reflection;
using System.Text.RegularExpressions;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region EntraIdAuthorizationPolicy
    public class EntraIdAuthorizationPolicy: BaseType
    {
        #region members

        //      C# -> EntraIdAllowInvitesFrom? AllowInvitesFrom
        // GraphQL -> allowInvitesFrom: EntraIdAllowInvitesFrom (enum)
        [JsonProperty("allowInvitesFrom")]
        public EntraIdAllowInvitesFrom? AllowInvitesFrom { get; set; }

        //      C# -> EntraIdGuestUserRole? GuestUserRole
        // GraphQL -> guestUserRole: EntraIdGuestUserRole (enum)
        [JsonProperty("guestUserRole")]
        public EntraIdGuestUserRole? GuestUserRole { get; set; }

        //      C# -> System.Boolean? AllowEmailVerifiedUsersToJoinOrganization
        // GraphQL -> allowEmailVerifiedUsersToJoinOrganization: Boolean (scalar)
        [JsonProperty("allowEmailVerifiedUsersToJoinOrganization")]
        public System.Boolean? AllowEmailVerifiedUsersToJoinOrganization { get; set; }

        //      C# -> System.Boolean? AllowUserConsentForRiskyApps
        // GraphQL -> allowUserConsentForRiskyApps: Boolean (scalar)
        [JsonProperty("allowUserConsentForRiskyApps")]
        public System.Boolean? AllowUserConsentForRiskyApps { get; set; }

        //      C# -> System.Boolean? AllowedToCreateApps
        // GraphQL -> allowedToCreateApps: Boolean (scalar)
        [JsonProperty("allowedToCreateApps")]
        public System.Boolean? AllowedToCreateApps { get; set; }

        //      C# -> System.Boolean? AllowedToCreateSecurityGroups
        // GraphQL -> allowedToCreateSecurityGroups: Boolean (scalar)
        [JsonProperty("allowedToCreateSecurityGroups")]
        public System.Boolean? AllowedToCreateSecurityGroups { get; set; }

        //      C# -> System.Boolean? AllowedToCreateTenants
        // GraphQL -> allowedToCreateTenants: Boolean (scalar)
        [JsonProperty("allowedToCreateTenants")]
        public System.Boolean? AllowedToCreateTenants { get; set; }

        //      C# -> System.Boolean? AllowedToReadOtherUsers
        // GraphQL -> allowedToReadOtherUsers: Boolean (scalar)
        [JsonProperty("allowedToReadOtherUsers")]
        public System.Boolean? AllowedToReadOtherUsers { get; set; }

        //      C# -> System.Boolean? AllowedToSignUpEmailBasedSubscriptions
        // GraphQL -> allowedToSignUpEmailBasedSubscriptions: Boolean (scalar)
        [JsonProperty("allowedToSignUpEmailBasedSubscriptions")]
        public System.Boolean? AllowedToSignUpEmailBasedSubscriptions { get; set; }

        //      C# -> System.Boolean? AllowedToUseSspr
        // GraphQL -> allowedToUseSspr: Boolean (scalar)
        [JsonProperty("allowedToUseSspr")]
        public System.Boolean? AllowedToUseSspr { get; set; }

        //      C# -> System.Boolean? BlockMsolPowerShell
        // GraphQL -> blockMsolPowerShell: Boolean (scalar)
        [JsonProperty("blockMsolPowerShell")]
        public System.Boolean? BlockMsolPowerShell { get; set; }

        //      C# -> System.Int32? GroupOwnerConsentPolicyCount
        // GraphQL -> groupOwnerConsentPolicyCount: Int! (scalar)
        [JsonProperty("groupOwnerConsentPolicyCount")]
        public System.Int32? GroupOwnerConsentPolicyCount { get; set; }

        //      C# -> System.Boolean? HasEnabledPreviewFeatures
        // GraphQL -> hasEnabledPreviewFeatures: Boolean! (scalar)
        [JsonProperty("hasEnabledPreviewFeatures")]
        public System.Boolean? HasEnabledPreviewFeatures { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Int32? UserConsentPolicyCount
        // GraphQL -> userConsentPolicyCount: Int! (scalar)
        [JsonProperty("userConsentPolicyCount")]
        public System.Int32? UserConsentPolicyCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "EntraIdAuthorizationPolicy";
    }

    public EntraIdAuthorizationPolicy Set(
        EntraIdAllowInvitesFrom? AllowInvitesFrom = null,
        EntraIdGuestUserRole? GuestUserRole = null,
        System.Boolean? AllowEmailVerifiedUsersToJoinOrganization = null,
        System.Boolean? AllowUserConsentForRiskyApps = null,
        System.Boolean? AllowedToCreateApps = null,
        System.Boolean? AllowedToCreateSecurityGroups = null,
        System.Boolean? AllowedToCreateTenants = null,
        System.Boolean? AllowedToReadOtherUsers = null,
        System.Boolean? AllowedToSignUpEmailBasedSubscriptions = null,
        System.Boolean? AllowedToUseSspr = null,
        System.Boolean? BlockMsolPowerShell = null,
        System.Int32? GroupOwnerConsentPolicyCount = null,
        System.Boolean? HasEnabledPreviewFeatures = null,
        System.String? Id = null,
        System.Int32? UserConsentPolicyCount = null
    ) 
    {
        if ( AllowInvitesFrom != null ) {
            this.AllowInvitesFrom = AllowInvitesFrom;
        }
        if ( GuestUserRole != null ) {
            this.GuestUserRole = GuestUserRole;
        }
        if ( AllowEmailVerifiedUsersToJoinOrganization != null ) {
            this.AllowEmailVerifiedUsersToJoinOrganization = AllowEmailVerifiedUsersToJoinOrganization;
        }
        if ( AllowUserConsentForRiskyApps != null ) {
            this.AllowUserConsentForRiskyApps = AllowUserConsentForRiskyApps;
        }
        if ( AllowedToCreateApps != null ) {
            this.AllowedToCreateApps = AllowedToCreateApps;
        }
        if ( AllowedToCreateSecurityGroups != null ) {
            this.AllowedToCreateSecurityGroups = AllowedToCreateSecurityGroups;
        }
        if ( AllowedToCreateTenants != null ) {
            this.AllowedToCreateTenants = AllowedToCreateTenants;
        }
        if ( AllowedToReadOtherUsers != null ) {
            this.AllowedToReadOtherUsers = AllowedToReadOtherUsers;
        }
        if ( AllowedToSignUpEmailBasedSubscriptions != null ) {
            this.AllowedToSignUpEmailBasedSubscriptions = AllowedToSignUpEmailBasedSubscriptions;
        }
        if ( AllowedToUseSspr != null ) {
            this.AllowedToUseSspr = AllowedToUseSspr;
        }
        if ( BlockMsolPowerShell != null ) {
            this.BlockMsolPowerShell = BlockMsolPowerShell;
        }
        if ( GroupOwnerConsentPolicyCount != null ) {
            this.GroupOwnerConsentPolicyCount = GroupOwnerConsentPolicyCount;
        }
        if ( HasEnabledPreviewFeatures != null ) {
            this.HasEnabledPreviewFeatures = HasEnabledPreviewFeatures;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( UserConsentPolicyCount != null ) {
            this.UserConsentPolicyCount = UserConsentPolicyCount;
        }
        return this;
    }

        //[JsonIgnore]
    // AsFieldSpec returns a string that denotes what
    // fields are not null, recursively for non-scalar fields.
    public override string AsFieldSpec(FieldSpecConfig? conf=null)
    {
        conf=(conf==null)?new FieldSpecConfig():conf;
        if (this.IsComposite() && ! conf.IgnoreComposition) {
            return InterfaceHelper.CompositeAsFieldSpec((BaseType)this, conf);
        }
        string ind = conf.IndentStr();
        string s = "";
        //      C# -> EntraIdAllowInvitesFrom? AllowInvitesFrom
        // GraphQL -> allowInvitesFrom: EntraIdAllowInvitesFrom (enum)
        if (this.AllowInvitesFrom != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowInvitesFrom\n" ;
            } else {
                s += ind + "allowInvitesFrom\n" ;
            }
        }
        //      C# -> EntraIdGuestUserRole? GuestUserRole
        // GraphQL -> guestUserRole: EntraIdGuestUserRole (enum)
        if (this.GuestUserRole != null) {
            if (conf.Flat) {
                s += conf.Prefix + "guestUserRole\n" ;
            } else {
                s += ind + "guestUserRole\n" ;
            }
        }
        //      C# -> System.Boolean? AllowEmailVerifiedUsersToJoinOrganization
        // GraphQL -> allowEmailVerifiedUsersToJoinOrganization: Boolean (scalar)
        if (this.AllowEmailVerifiedUsersToJoinOrganization != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowEmailVerifiedUsersToJoinOrganization\n" ;
            } else {
                s += ind + "allowEmailVerifiedUsersToJoinOrganization\n" ;
            }
        }
        //      C# -> System.Boolean? AllowUserConsentForRiskyApps
        // GraphQL -> allowUserConsentForRiskyApps: Boolean (scalar)
        if (this.AllowUserConsentForRiskyApps != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowUserConsentForRiskyApps\n" ;
            } else {
                s += ind + "allowUserConsentForRiskyApps\n" ;
            }
        }
        //      C# -> System.Boolean? AllowedToCreateApps
        // GraphQL -> allowedToCreateApps: Boolean (scalar)
        if (this.AllowedToCreateApps != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowedToCreateApps\n" ;
            } else {
                s += ind + "allowedToCreateApps\n" ;
            }
        }
        //      C# -> System.Boolean? AllowedToCreateSecurityGroups
        // GraphQL -> allowedToCreateSecurityGroups: Boolean (scalar)
        if (this.AllowedToCreateSecurityGroups != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowedToCreateSecurityGroups\n" ;
            } else {
                s += ind + "allowedToCreateSecurityGroups\n" ;
            }
        }
        //      C# -> System.Boolean? AllowedToCreateTenants
        // GraphQL -> allowedToCreateTenants: Boolean (scalar)
        if (this.AllowedToCreateTenants != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowedToCreateTenants\n" ;
            } else {
                s += ind + "allowedToCreateTenants\n" ;
            }
        }
        //      C# -> System.Boolean? AllowedToReadOtherUsers
        // GraphQL -> allowedToReadOtherUsers: Boolean (scalar)
        if (this.AllowedToReadOtherUsers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowedToReadOtherUsers\n" ;
            } else {
                s += ind + "allowedToReadOtherUsers\n" ;
            }
        }
        //      C# -> System.Boolean? AllowedToSignUpEmailBasedSubscriptions
        // GraphQL -> allowedToSignUpEmailBasedSubscriptions: Boolean (scalar)
        if (this.AllowedToSignUpEmailBasedSubscriptions != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowedToSignUpEmailBasedSubscriptions\n" ;
            } else {
                s += ind + "allowedToSignUpEmailBasedSubscriptions\n" ;
            }
        }
        //      C# -> System.Boolean? AllowedToUseSspr
        // GraphQL -> allowedToUseSspr: Boolean (scalar)
        if (this.AllowedToUseSspr != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowedToUseSspr\n" ;
            } else {
                s += ind + "allowedToUseSspr\n" ;
            }
        }
        //      C# -> System.Boolean? BlockMsolPowerShell
        // GraphQL -> blockMsolPowerShell: Boolean (scalar)
        if (this.BlockMsolPowerShell != null) {
            if (conf.Flat) {
                s += conf.Prefix + "blockMsolPowerShell\n" ;
            } else {
                s += ind + "blockMsolPowerShell\n" ;
            }
        }
        //      C# -> System.Int32? GroupOwnerConsentPolicyCount
        // GraphQL -> groupOwnerConsentPolicyCount: Int! (scalar)
        if (this.GroupOwnerConsentPolicyCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "groupOwnerConsentPolicyCount\n" ;
            } else {
                s += ind + "groupOwnerConsentPolicyCount\n" ;
            }
        }
        //      C# -> System.Boolean? HasEnabledPreviewFeatures
        // GraphQL -> hasEnabledPreviewFeatures: Boolean! (scalar)
        if (this.HasEnabledPreviewFeatures != null) {
            if (conf.Flat) {
                s += conf.Prefix + "hasEnabledPreviewFeatures\n" ;
            } else {
                s += ind + "hasEnabledPreviewFeatures\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Int32? UserConsentPolicyCount
        // GraphQL -> userConsentPolicyCount: Int! (scalar)
        if (this.UserConsentPolicyCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "userConsentPolicyCount\n" ;
            } else {
                s += ind + "userConsentPolicyCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> EntraIdAllowInvitesFrom? AllowInvitesFrom
        // GraphQL -> allowInvitesFrom: EntraIdAllowInvitesFrom (enum)
        if (ec.Includes("allowInvitesFrom",true))
        {
            if(this.AllowInvitesFrom == null) {

                this.AllowInvitesFrom = new EntraIdAllowInvitesFrom();

            } else {


            }
        }
        else if (this.AllowInvitesFrom != null && ec.Excludes("allowInvitesFrom",true))
        {
            this.AllowInvitesFrom = null;
        }
        //      C# -> EntraIdGuestUserRole? GuestUserRole
        // GraphQL -> guestUserRole: EntraIdGuestUserRole (enum)
        if (ec.Includes("guestUserRole",true))
        {
            if(this.GuestUserRole == null) {

                this.GuestUserRole = new EntraIdGuestUserRole();

            } else {


            }
        }
        else if (this.GuestUserRole != null && ec.Excludes("guestUserRole",true))
        {
            this.GuestUserRole = null;
        }
        //      C# -> System.Boolean? AllowEmailVerifiedUsersToJoinOrganization
        // GraphQL -> allowEmailVerifiedUsersToJoinOrganization: Boolean (scalar)
        if (ec.Includes("allowEmailVerifiedUsersToJoinOrganization",true))
        {
            if(this.AllowEmailVerifiedUsersToJoinOrganization == null) {

                this.AllowEmailVerifiedUsersToJoinOrganization = true;

            } else {


            }
        }
        else if (this.AllowEmailVerifiedUsersToJoinOrganization != null && ec.Excludes("allowEmailVerifiedUsersToJoinOrganization",true))
        {
            this.AllowEmailVerifiedUsersToJoinOrganization = null;
        }
        //      C# -> System.Boolean? AllowUserConsentForRiskyApps
        // GraphQL -> allowUserConsentForRiskyApps: Boolean (scalar)
        if (ec.Includes("allowUserConsentForRiskyApps",true))
        {
            if(this.AllowUserConsentForRiskyApps == null) {

                this.AllowUserConsentForRiskyApps = true;

            } else {


            }
        }
        else if (this.AllowUserConsentForRiskyApps != null && ec.Excludes("allowUserConsentForRiskyApps",true))
        {
            this.AllowUserConsentForRiskyApps = null;
        }
        //      C# -> System.Boolean? AllowedToCreateApps
        // GraphQL -> allowedToCreateApps: Boolean (scalar)
        if (ec.Includes("allowedToCreateApps",true))
        {
            if(this.AllowedToCreateApps == null) {

                this.AllowedToCreateApps = true;

            } else {


            }
        }
        else if (this.AllowedToCreateApps != null && ec.Excludes("allowedToCreateApps",true))
        {
            this.AllowedToCreateApps = null;
        }
        //      C# -> System.Boolean? AllowedToCreateSecurityGroups
        // GraphQL -> allowedToCreateSecurityGroups: Boolean (scalar)
        if (ec.Includes("allowedToCreateSecurityGroups",true))
        {
            if(this.AllowedToCreateSecurityGroups == null) {

                this.AllowedToCreateSecurityGroups = true;

            } else {


            }
        }
        else if (this.AllowedToCreateSecurityGroups != null && ec.Excludes("allowedToCreateSecurityGroups",true))
        {
            this.AllowedToCreateSecurityGroups = null;
        }
        //      C# -> System.Boolean? AllowedToCreateTenants
        // GraphQL -> allowedToCreateTenants: Boolean (scalar)
        if (ec.Includes("allowedToCreateTenants",true))
        {
            if(this.AllowedToCreateTenants == null) {

                this.AllowedToCreateTenants = true;

            } else {


            }
        }
        else if (this.AllowedToCreateTenants != null && ec.Excludes("allowedToCreateTenants",true))
        {
            this.AllowedToCreateTenants = null;
        }
        //      C# -> System.Boolean? AllowedToReadOtherUsers
        // GraphQL -> allowedToReadOtherUsers: Boolean (scalar)
        if (ec.Includes("allowedToReadOtherUsers",true))
        {
            if(this.AllowedToReadOtherUsers == null) {

                this.AllowedToReadOtherUsers = true;

            } else {


            }
        }
        else if (this.AllowedToReadOtherUsers != null && ec.Excludes("allowedToReadOtherUsers",true))
        {
            this.AllowedToReadOtherUsers = null;
        }
        //      C# -> System.Boolean? AllowedToSignUpEmailBasedSubscriptions
        // GraphQL -> allowedToSignUpEmailBasedSubscriptions: Boolean (scalar)
        if (ec.Includes("allowedToSignUpEmailBasedSubscriptions",true))
        {
            if(this.AllowedToSignUpEmailBasedSubscriptions == null) {

                this.AllowedToSignUpEmailBasedSubscriptions = true;

            } else {


            }
        }
        else if (this.AllowedToSignUpEmailBasedSubscriptions != null && ec.Excludes("allowedToSignUpEmailBasedSubscriptions",true))
        {
            this.AllowedToSignUpEmailBasedSubscriptions = null;
        }
        //      C# -> System.Boolean? AllowedToUseSspr
        // GraphQL -> allowedToUseSspr: Boolean (scalar)
        if (ec.Includes("allowedToUseSspr",true))
        {
            if(this.AllowedToUseSspr == null) {

                this.AllowedToUseSspr = true;

            } else {


            }
        }
        else if (this.AllowedToUseSspr != null && ec.Excludes("allowedToUseSspr",true))
        {
            this.AllowedToUseSspr = null;
        }
        //      C# -> System.Boolean? BlockMsolPowerShell
        // GraphQL -> blockMsolPowerShell: Boolean (scalar)
        if (ec.Includes("blockMsolPowerShell",true))
        {
            if(this.BlockMsolPowerShell == null) {

                this.BlockMsolPowerShell = true;

            } else {


            }
        }
        else if (this.BlockMsolPowerShell != null && ec.Excludes("blockMsolPowerShell",true))
        {
            this.BlockMsolPowerShell = null;
        }
        //      C# -> System.Int32? GroupOwnerConsentPolicyCount
        // GraphQL -> groupOwnerConsentPolicyCount: Int! (scalar)
        if (ec.Includes("groupOwnerConsentPolicyCount",true))
        {
            if(this.GroupOwnerConsentPolicyCount == null) {

                this.GroupOwnerConsentPolicyCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.GroupOwnerConsentPolicyCount != null && ec.Excludes("groupOwnerConsentPolicyCount",true))
        {
            this.GroupOwnerConsentPolicyCount = null;
        }
        //      C# -> System.Boolean? HasEnabledPreviewFeatures
        // GraphQL -> hasEnabledPreviewFeatures: Boolean! (scalar)
        if (ec.Includes("hasEnabledPreviewFeatures",true))
        {
            if(this.HasEnabledPreviewFeatures == null) {

                this.HasEnabledPreviewFeatures = true;

            } else {


            }
        }
        else if (this.HasEnabledPreviewFeatures != null && ec.Excludes("hasEnabledPreviewFeatures",true))
        {
            this.HasEnabledPreviewFeatures = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
        }
        //      C# -> System.Int32? UserConsentPolicyCount
        // GraphQL -> userConsentPolicyCount: Int! (scalar)
        if (ec.Includes("userConsentPolicyCount",true))
        {
            if(this.UserConsentPolicyCount == null) {

                this.UserConsentPolicyCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.UserConsentPolicyCount != null && ec.Excludes("userConsentPolicyCount",true))
        {
            this.UserConsentPolicyCount = null;
        }
    }


    #endregion

    } // class EntraIdAuthorizationPolicy
    
    #endregion

    public static class ListEntraIdAuthorizationPolicyExtensions
    {
        // This SDK uses the convention of defining field specs as
        // the collection of properties that are not null in an object.
        // When creating a field spec for an object, we look at whether
        // the object is a list or not, and whether it implements an interface
        // or not. The following are the possible combinations:
        // S or L: single object or list object
        // SD or II: self-defined or interface-implementing
        // | S/L | SD/II | How fied spec is created
        // |-----|-------|-------------------------
        // | S   | SD    | all properties (including nested objects) that are not null are included in the field spec.
        // | L   | SD    | the field spec of the first item in the list is used. Other items are ignored.
        // | S   | II    | same as S-SD if object is not composite. If object is composite, the field spec of each item in the composition is included as an inline fragment (... on)
        // | L   | II    | the field spec of each item in the list is included as an inline fragment (... on)
        //
        // Note that L-II means that each item in the list is II (not the list itself).
        // This function handles L-SD and L-II cases.
        public static string AsFieldSpec(
            this List<EntraIdAuthorizationPolicy> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<EntraIdAuthorizationPolicy> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<EntraIdAuthorizationPolicy> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new EntraIdAuthorizationPolicy());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<EntraIdAuthorizationPolicy> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types