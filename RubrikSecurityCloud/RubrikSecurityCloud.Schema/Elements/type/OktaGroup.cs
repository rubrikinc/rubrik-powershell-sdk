// OktaGroup.cs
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
    #region OktaGroup
 
    public class OktaGroup: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaGroupType? GroupType
        // GraphQL -> groupType: OktaGroupType! (enum)
        [JsonProperty("groupType")]
        public OktaGroupType? GroupType { get; set; }

        //      C# -> System.Int32? AssignedApplicationCount
        // GraphQL -> assignedApplicationCount: Int! (scalar)
        [JsonProperty("assignedApplicationCount")]
        public System.Int32? AssignedApplicationCount { get; set; }

        //      C# -> System.Int32? AssignedRoleCount
        // GraphQL -> assignedRoleCount: Int! (scalar)
        [JsonProperty("assignedRoleCount")]
        public System.Int32? AssignedRoleCount { get; set; }

        //      C# -> System.Int32? GroupRulesCount
        // GraphQL -> groupRulesCount: Int! (scalar)
        [JsonProperty("groupRulesCount")]
        public System.Int32? GroupRulesCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Int32? MemberCount
        // GraphQL -> memberCount: Int! (scalar)
        [JsonProperty("memberCount")]
        public System.Int32? MemberCount { get; set; }

        //      C# -> OktaGroupProfile? Profile
        // GraphQL -> profile: OktaGroupProfile (type)
        [JsonProperty("profile")]
        public OktaGroupProfile? Profile { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaGroup";
    }

    public OktaGroup Set(
        OktaGroupType? GroupType = null,
        System.Int32? AssignedApplicationCount = null,
        System.Int32? AssignedRoleCount = null,
        System.Int32? GroupRulesCount = null,
        System.String? Id = null,
        System.Int32? MemberCount = null,
        OktaGroupProfile? Profile = null
    ) 
    {
        if ( GroupType != null ) {
            this.GroupType = GroupType;
        }
        if ( AssignedApplicationCount != null ) {
            this.AssignedApplicationCount = AssignedApplicationCount;
        }
        if ( AssignedRoleCount != null ) {
            this.AssignedRoleCount = AssignedRoleCount;
        }
        if ( GroupRulesCount != null ) {
            this.GroupRulesCount = GroupRulesCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( MemberCount != null ) {
            this.MemberCount = MemberCount;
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
        //      C# -> OktaGroupType? GroupType
        // GraphQL -> groupType: OktaGroupType! (enum)
        if (this.GroupType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "groupType\n" ;
            } else {
                s += ind + "groupType\n" ;
            }
        }
        //      C# -> System.Int32? AssignedApplicationCount
        // GraphQL -> assignedApplicationCount: Int! (scalar)
        if (this.AssignedApplicationCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "assignedApplicationCount\n" ;
            } else {
                s += ind + "assignedApplicationCount\n" ;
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
        //      C# -> System.Int32? GroupRulesCount
        // GraphQL -> groupRulesCount: Int! (scalar)
        if (this.GroupRulesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "groupRulesCount\n" ;
            } else {
                s += ind + "groupRulesCount\n" ;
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
        //      C# -> System.Int32? MemberCount
        // GraphQL -> memberCount: Int! (scalar)
        if (this.MemberCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "memberCount\n" ;
            } else {
                s += ind + "memberCount\n" ;
            }
        }
        //      C# -> OktaGroupProfile? Profile
        // GraphQL -> profile: OktaGroupProfile (type)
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
        //      C# -> OktaGroupType? GroupType
        // GraphQL -> groupType: OktaGroupType! (enum)
        if (ec.Includes("groupType",true))
        {
            if(this.GroupType == null) {

                this.GroupType = new OktaGroupType();

            } else {


            }
        }
        else if (this.GroupType != null && ec.Excludes("groupType",true))
        {
            this.GroupType = null;
        }
        //      C# -> System.Int32? AssignedApplicationCount
        // GraphQL -> assignedApplicationCount: Int! (scalar)
        if (ec.Includes("assignedApplicationCount",true))
        {
            if(this.AssignedApplicationCount == null) {

                this.AssignedApplicationCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AssignedApplicationCount != null && ec.Excludes("assignedApplicationCount",true))
        {
            this.AssignedApplicationCount = null;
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
        //      C# -> System.Int32? GroupRulesCount
        // GraphQL -> groupRulesCount: Int! (scalar)
        if (ec.Includes("groupRulesCount",true))
        {
            if(this.GroupRulesCount == null) {

                this.GroupRulesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.GroupRulesCount != null && ec.Excludes("groupRulesCount",true))
        {
            this.GroupRulesCount = null;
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
        //      C# -> System.Int32? MemberCount
        // GraphQL -> memberCount: Int! (scalar)
        if (ec.Includes("memberCount",true))
        {
            if(this.MemberCount == null) {

                this.MemberCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.MemberCount != null && ec.Excludes("memberCount",true))
        {
            this.MemberCount = null;
        }
        //      C# -> OktaGroupProfile? Profile
        // GraphQL -> profile: OktaGroupProfile (type)
        if (ec.Includes("profile",false))
        {
            if(this.Profile == null) {

                this.Profile = new OktaGroupProfile();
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

    } // class OktaGroup
    
    #endregion

    public static class ListOktaGroupExtensions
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
            this List<OktaGroup> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaGroup> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaGroup> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaGroup());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaGroup> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types