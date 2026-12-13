// OktaApplication.cs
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
    #region OktaApplication
 
    public class OktaApplication: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        [JsonProperty("profileMappingStatus")]
        public OktaProfileMappingStatus? ProfileMappingStatus { get; set; }

        //      C# -> OktaProvisioningStatus? ProvisioningStatus
        // GraphQL -> provisioningStatus: OktaProvisioningStatus! (enum)
        [JsonProperty("provisioningStatus")]
        public OktaProvisioningStatus? ProvisioningStatus { get; set; }

        //      C# -> OktaApplicationSignOnMode? SignOnMode
        // GraphQL -> signOnMode: OktaApplicationSignOnMode! (enum)
        [JsonProperty("signOnMode")]
        public OktaApplicationSignOnMode? SignOnMode { get; set; }

        //      C# -> OktaApplicationStatus? Status
        // GraphQL -> status: OktaApplicationStatus! (enum)
        [JsonProperty("status")]
        public OktaApplicationStatus? Status { get; set; }

        //      C# -> System.Int32? AssignedRoleCount
        // GraphQL -> assignedRoleCount: Int! (scalar)
        [JsonProperty("assignedRoleCount")]
        public System.Int32? AssignedRoleCount { get; set; }

        //      C# -> System.Int32? GroupPushMappingsCount
        // GraphQL -> groupPushMappingsCount: Int! (scalar)
        [JsonProperty("groupPushMappingsCount")]
        public System.Int32? GroupPushMappingsCount { get; set; }

        //      C# -> System.Int32? GroupsCount
        // GraphQL -> groupsCount: Int! (scalar)
        [JsonProperty("groupsCount")]
        public System.Int32? GroupsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Label
        // GraphQL -> label: String! (scalar)
        [JsonProperty("label")]
        public System.String? Label { get; set; }

        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int! (scalar)
        [JsonProperty("policiesCount")]
        public System.Int32? PoliciesCount { get; set; }

        //      C# -> System.Int32? UsersCount
        // GraphQL -> usersCount: Int! (scalar)
        [JsonProperty("usersCount")]
        public System.Int32? UsersCount { get; set; }

        //      C# -> OktaApplicationSchema? ApplicationSchema
        // GraphQL -> applicationSchema: OktaApplicationSchema (type)
        [JsonProperty("applicationSchema")]
        public OktaApplicationSchema? ApplicationSchema { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaApplication";
    }

    public OktaApplication Set(
        OktaProfileMappingStatus? ProfileMappingStatus = null,
        OktaProvisioningStatus? ProvisioningStatus = null,
        OktaApplicationSignOnMode? SignOnMode = null,
        OktaApplicationStatus? Status = null,
        System.Int32? AssignedRoleCount = null,
        System.Int32? GroupPushMappingsCount = null,
        System.Int32? GroupsCount = null,
        System.String? Id = null,
        System.String? Label = null,
        System.Int32? PoliciesCount = null,
        System.Int32? UsersCount = null,
        OktaApplicationSchema? ApplicationSchema = null
    ) 
    {
        if ( ProfileMappingStatus != null ) {
            this.ProfileMappingStatus = ProfileMappingStatus;
        }
        if ( ProvisioningStatus != null ) {
            this.ProvisioningStatus = ProvisioningStatus;
        }
        if ( SignOnMode != null ) {
            this.SignOnMode = SignOnMode;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( AssignedRoleCount != null ) {
            this.AssignedRoleCount = AssignedRoleCount;
        }
        if ( GroupPushMappingsCount != null ) {
            this.GroupPushMappingsCount = GroupPushMappingsCount;
        }
        if ( GroupsCount != null ) {
            this.GroupsCount = GroupsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Label != null ) {
            this.Label = Label;
        }
        if ( PoliciesCount != null ) {
            this.PoliciesCount = PoliciesCount;
        }
        if ( UsersCount != null ) {
            this.UsersCount = UsersCount;
        }
        if ( ApplicationSchema != null ) {
            this.ApplicationSchema = ApplicationSchema;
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
        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        if (this.ProfileMappingStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "profileMappingStatus\n" ;
            } else {
                s += ind + "profileMappingStatus\n" ;
            }
        }
        //      C# -> OktaProvisioningStatus? ProvisioningStatus
        // GraphQL -> provisioningStatus: OktaProvisioningStatus! (enum)
        if (this.ProvisioningStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "provisioningStatus\n" ;
            } else {
                s += ind + "provisioningStatus\n" ;
            }
        }
        //      C# -> OktaApplicationSignOnMode? SignOnMode
        // GraphQL -> signOnMode: OktaApplicationSignOnMode! (enum)
        if (this.SignOnMode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "signOnMode\n" ;
            } else {
                s += ind + "signOnMode\n" ;
            }
        }
        //      C# -> OktaApplicationStatus? Status
        // GraphQL -> status: OktaApplicationStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.Int32? AssignedRoleCount
        // GraphQL -> assignedRoleCount: Int! (scalar)
        if (this.AssignedRoleCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "assignedRoleCount\n" ;
            } else {
                s += ind + "assignedRoleCount\n" ;
            }
        }
        //      C# -> System.Int32? GroupPushMappingsCount
        // GraphQL -> groupPushMappingsCount: Int! (scalar)
        if (this.GroupPushMappingsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "groupPushMappingsCount\n" ;
            } else {
                s += ind + "groupPushMappingsCount\n" ;
            }
        }
        //      C# -> System.Int32? GroupsCount
        // GraphQL -> groupsCount: Int! (scalar)
        if (this.GroupsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "groupsCount\n" ;
            } else {
                s += ind + "groupsCount\n" ;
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
        //      C# -> System.String? Label
        // GraphQL -> label: String! (scalar)
        if (this.Label != null) {
            if (conf.Flat) {
                s += conf.Prefix + "label\n" ;
            } else {
                s += ind + "label\n" ;
            }
        }
        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int! (scalar)
        if (this.PoliciesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policiesCount\n" ;
            } else {
                s += ind + "policiesCount\n" ;
            }
        }
        //      C# -> System.Int32? UsersCount
        // GraphQL -> usersCount: Int! (scalar)
        if (this.UsersCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "usersCount\n" ;
            } else {
                s += ind + "usersCount\n" ;
            }
        }
        //      C# -> OktaApplicationSchema? ApplicationSchema
        // GraphQL -> applicationSchema: OktaApplicationSchema (type)
        if (this.ApplicationSchema != null) {
            var fspec = this.ApplicationSchema.AsFieldSpec(conf.Child("applicationSchema"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "applicationSchema" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        if (ec.Includes("profileMappingStatus",true))
        {
            if(this.ProfileMappingStatus == null) {

                this.ProfileMappingStatus = new OktaProfileMappingStatus();

            } else {


            }
        }
        else if (this.ProfileMappingStatus != null && ec.Excludes("profileMappingStatus",true))
        {
            this.ProfileMappingStatus = null;
        }
        //      C# -> OktaProvisioningStatus? ProvisioningStatus
        // GraphQL -> provisioningStatus: OktaProvisioningStatus! (enum)
        if (ec.Includes("provisioningStatus",true))
        {
            if(this.ProvisioningStatus == null) {

                this.ProvisioningStatus = new OktaProvisioningStatus();

            } else {


            }
        }
        else if (this.ProvisioningStatus != null && ec.Excludes("provisioningStatus",true))
        {
            this.ProvisioningStatus = null;
        }
        //      C# -> OktaApplicationSignOnMode? SignOnMode
        // GraphQL -> signOnMode: OktaApplicationSignOnMode! (enum)
        if (ec.Includes("signOnMode",true))
        {
            if(this.SignOnMode == null) {

                this.SignOnMode = new OktaApplicationSignOnMode();

            } else {


            }
        }
        else if (this.SignOnMode != null && ec.Excludes("signOnMode",true))
        {
            this.SignOnMode = null;
        }
        //      C# -> OktaApplicationStatus? Status
        // GraphQL -> status: OktaApplicationStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaApplicationStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.Int32? AssignedRoleCount
        // GraphQL -> assignedRoleCount: Int! (scalar)
        if (ec.Includes("assignedRoleCount",true))
        {
            if(this.AssignedRoleCount == null) {

                this.AssignedRoleCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AssignedRoleCount != null && ec.Excludes("assignedRoleCount",true))
        {
            this.AssignedRoleCount = null;
        }
        //      C# -> System.Int32? GroupPushMappingsCount
        // GraphQL -> groupPushMappingsCount: Int! (scalar)
        if (ec.Includes("groupPushMappingsCount",true))
        {
            if(this.GroupPushMappingsCount == null) {

                this.GroupPushMappingsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.GroupPushMappingsCount != null && ec.Excludes("groupPushMappingsCount",true))
        {
            this.GroupPushMappingsCount = null;
        }
        //      C# -> System.Int32? GroupsCount
        // GraphQL -> groupsCount: Int! (scalar)
        if (ec.Includes("groupsCount",true))
        {
            if(this.GroupsCount == null) {

                this.GroupsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.GroupsCount != null && ec.Excludes("groupsCount",true))
        {
            this.GroupsCount = null;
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
        //      C# -> System.String? Label
        // GraphQL -> label: String! (scalar)
        if (ec.Includes("label",true))
        {
            if(this.Label == null) {

                this.Label = "FETCH";

            } else {


            }
        }
        else if (this.Label != null && ec.Excludes("label",true))
        {
            this.Label = null;
        }
        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int! (scalar)
        if (ec.Includes("policiesCount",true))
        {
            if(this.PoliciesCount == null) {

                this.PoliciesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.PoliciesCount != null && ec.Excludes("policiesCount",true))
        {
            this.PoliciesCount = null;
        }
        //      C# -> System.Int32? UsersCount
        // GraphQL -> usersCount: Int! (scalar)
        if (ec.Includes("usersCount",true))
        {
            if(this.UsersCount == null) {

                this.UsersCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.UsersCount != null && ec.Excludes("usersCount",true))
        {
            this.UsersCount = null;
        }
        //      C# -> OktaApplicationSchema? ApplicationSchema
        // GraphQL -> applicationSchema: OktaApplicationSchema (type)
        if (ec.Includes("applicationSchema",false))
        {
            if(this.ApplicationSchema == null) {

                this.ApplicationSchema = new OktaApplicationSchema();
                this.ApplicationSchema.ApplyExploratoryFieldSpec(ec.NewChild("applicationSchema"));

            } else {

                this.ApplicationSchema.ApplyExploratoryFieldSpec(ec.NewChild("applicationSchema"));

            }
        }
        else if (this.ApplicationSchema != null && ec.Excludes("applicationSchema",false))
        {
            this.ApplicationSchema = null;
        }
    }


    #endregion

    } // class OktaApplication
    
    #endregion

    public static class ListOktaApplicationExtensions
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
            this List<OktaApplication> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaApplication> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaApplication> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaApplication());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaApplication> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types