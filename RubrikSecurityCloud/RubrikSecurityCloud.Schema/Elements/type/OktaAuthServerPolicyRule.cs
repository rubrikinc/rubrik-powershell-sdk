// OktaAuthServerPolicyRule.cs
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
    #region OktaAuthServerPolicyRule
    public class OktaAuthServerPolicyRule: BaseType
    {
        #region members

        //      C# -> List<OktaAuthServerGrantType>? GrantTypes
        // GraphQL -> grantTypes: [OktaAuthServerGrantType!]! (enum)
        [JsonProperty("grantTypes")]
        public List<OktaAuthServerGrantType>? GrantTypes { get; set; }

        //      C# -> OktaAuthServerPolicyRuleStatus? Status
        // GraphQL -> status: OktaAuthServerPolicyRuleStatus! (enum)
        [JsonProperty("status")]
        public OktaAuthServerPolicyRuleStatus? Status { get; set; }

        //      C# -> System.Int32? GroupsCount
        // GraphQL -> groupsCount: Int! (scalar)
        [JsonProperty("groupsCount")]
        public System.Int32? GroupsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        [JsonProperty("priority")]
        public System.Int32? Priority { get; set; }

        //      C# -> System.Int32? ScopesCount
        // GraphQL -> scopesCount: Int! (scalar)
        [JsonProperty("scopesCount")]
        public System.Int32? ScopesCount { get; set; }

        //      C# -> System.Int32? UsersCount
        // GraphQL -> usersCount: Int! (scalar)
        [JsonProperty("usersCount")]
        public System.Int32? UsersCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaAuthServerPolicyRule";
    }

    public OktaAuthServerPolicyRule Set(
        List<OktaAuthServerGrantType>? GrantTypes = null,
        OktaAuthServerPolicyRuleStatus? Status = null,
        System.Int32? GroupsCount = null,
        System.String? Id = null,
        System.String? Name = null,
        System.Int32? Priority = null,
        System.Int32? ScopesCount = null,
        System.Int32? UsersCount = null
    ) 
    {
        if ( GrantTypes != null ) {
            this.GrantTypes = GrantTypes;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( GroupsCount != null ) {
            this.GroupsCount = GroupsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( Priority != null ) {
            this.Priority = Priority;
        }
        if ( ScopesCount != null ) {
            this.ScopesCount = ScopesCount;
        }
        if ( UsersCount != null ) {
            this.UsersCount = UsersCount;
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
        //      C# -> List<OktaAuthServerGrantType>? GrantTypes
        // GraphQL -> grantTypes: [OktaAuthServerGrantType!]! (enum)
        if (this.GrantTypes != null) {
            if (conf.Flat) {
                s += conf.Prefix + "grantTypes\n" ;
            } else {
                s += ind + "grantTypes\n" ;
            }
        }
        //      C# -> OktaAuthServerPolicyRuleStatus? Status
        // GraphQL -> status: OktaAuthServerPolicyRuleStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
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
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (this.Priority != null) {
            if (conf.Flat) {
                s += conf.Prefix + "priority\n" ;
            } else {
                s += ind + "priority\n" ;
            }
        }
        //      C# -> System.Int32? ScopesCount
        // GraphQL -> scopesCount: Int! (scalar)
        if (this.ScopesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "scopesCount\n" ;
            } else {
                s += ind + "scopesCount\n" ;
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
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<OktaAuthServerGrantType>? GrantTypes
        // GraphQL -> grantTypes: [OktaAuthServerGrantType!]! (enum)
        if (ec.Includes("grantTypes",true))
        {
            if(this.GrantTypes == null) {

                this.GrantTypes = new List<OktaAuthServerGrantType>();

            } else {


            }
        }
        else if (this.GrantTypes != null && ec.Excludes("grantTypes",true))
        {
            this.GrantTypes = null;
        }
        //      C# -> OktaAuthServerPolicyRuleStatus? Status
        // GraphQL -> status: OktaAuthServerPolicyRuleStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaAuthServerPolicyRuleStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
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
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (ec.Includes("priority",true))
        {
            if(this.Priority == null) {

                this.Priority = Int32.MinValue;

            } else {


            }
        }
        else if (this.Priority != null && ec.Excludes("priority",true))
        {
            this.Priority = null;
        }
        //      C# -> System.Int32? ScopesCount
        // GraphQL -> scopesCount: Int! (scalar)
        if (ec.Includes("scopesCount",true))
        {
            if(this.ScopesCount == null) {

                this.ScopesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ScopesCount != null && ec.Excludes("scopesCount",true))
        {
            this.ScopesCount = null;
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
    }


    #endregion

    } // class OktaAuthServerPolicyRule
    
    #endregion

    public static class ListOktaAuthServerPolicyRuleExtensions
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
            this List<OktaAuthServerPolicyRule> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaAuthServerPolicyRule> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaAuthServerPolicyRule> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaAuthServerPolicyRule());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaAuthServerPolicyRule> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types