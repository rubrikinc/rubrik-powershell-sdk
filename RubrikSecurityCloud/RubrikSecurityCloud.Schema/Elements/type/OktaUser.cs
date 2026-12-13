// OktaUser.cs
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
    #region OktaUser
 
    public class OktaUser: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaUserStatus? Status
        // GraphQL -> status: OktaUserStatus! (enum)
        [JsonProperty("status")]
        public OktaUserStatus? Status { get; set; }

        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int! (scalar)
        [JsonProperty("applicationsCount")]
        public System.Int32? ApplicationsCount { get; set; }

        //      C# -> System.Int32? AssignedRoleCount
        // GraphQL -> assignedRoleCount: Int! (scalar)
        [JsonProperty("assignedRoleCount")]
        public System.Int32? AssignedRoleCount { get; set; }

        //      C# -> System.Int32? GroupsCount
        // GraphQL -> groupsCount: Int! (scalar)
        [JsonProperty("groupsCount")]
        public System.Int32? GroupsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> OktaUserProfile? Profile
        // GraphQL -> profile: OktaUserProfile (type)
        [JsonProperty("profile")]
        public OktaUserProfile? Profile { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaUser";
    }

    public OktaUser Set(
        OktaUserStatus? Status = null,
        System.Int32? ApplicationsCount = null,
        System.Int32? AssignedRoleCount = null,
        System.Int32? GroupsCount = null,
        System.String? Id = null,
        OktaUserProfile? Profile = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ApplicationsCount != null ) {
            this.ApplicationsCount = ApplicationsCount;
        }
        if ( AssignedRoleCount != null ) {
            this.AssignedRoleCount = AssignedRoleCount;
        }
        if ( GroupsCount != null ) {
            this.GroupsCount = GroupsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Profile != null ) {
            this.Profile = Profile;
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
        //      C# -> OktaUserStatus? Status
        // GraphQL -> status: OktaUserStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int! (scalar)
        if (this.ApplicationsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "applicationsCount\n" ;
            } else {
                s += ind + "applicationsCount\n" ;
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
        //      C# -> OktaUserProfile? Profile
        // GraphQL -> profile: OktaUserProfile (type)
        if (this.Profile != null) {
            var fspec = this.Profile.AsFieldSpec(conf.Child("profile"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "profile" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaUserStatus? Status
        // GraphQL -> status: OktaUserStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaUserStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int! (scalar)
        if (ec.Includes("applicationsCount",true))
        {
            if(this.ApplicationsCount == null) {

                this.ApplicationsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ApplicationsCount != null && ec.Excludes("applicationsCount",true))
        {
            this.ApplicationsCount = null;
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
        //      C# -> OktaUserProfile? Profile
        // GraphQL -> profile: OktaUserProfile (type)
        if (ec.Includes("profile",false))
        {
            if(this.Profile == null) {

                this.Profile = new OktaUserProfile();
                this.Profile.ApplyExploratoryFieldSpec(ec.NewChild("profile"));

            } else {

                this.Profile.ApplyExploratoryFieldSpec(ec.NewChild("profile"));

            }
        }
        else if (this.Profile != null && ec.Excludes("profile",false))
        {
            this.Profile = null;
        }
    }


    #endregion

    } // class OktaUser
    
    #endregion

    public static class ListOktaUserExtensions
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
            this List<OktaUser> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaUser> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaUser> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaUser());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaUser> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types