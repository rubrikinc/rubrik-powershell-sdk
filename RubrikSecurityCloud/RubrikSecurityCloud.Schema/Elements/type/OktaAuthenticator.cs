// OktaAuthenticator.cs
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
    #region OktaAuthenticator
 
    public class OktaAuthenticator: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> List<OktaAuthenticatorMethodType>? Methods
        // GraphQL -> methods: [OktaAuthenticatorMethodType!]! (enum)
        [JsonProperty("methods")]
        public List<OktaAuthenticatorMethodType>? Methods { get; set; }

        //      C# -> OktaAuthenticatorStatus? Status
        // GraphQL -> status: OktaAuthenticatorStatus! (enum)
        [JsonProperty("status")]
        public OktaAuthenticatorStatus? Status { get; set; }

        //      C# -> OktaAuthenticatorType? Type
        // GraphQL -> type: OktaAuthenticatorType! (enum)
        [JsonProperty("type")]
        public OktaAuthenticatorType? Type { get; set; }

        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int! (scalar)
        [JsonProperty("applicationsCount")]
        public System.Int32? ApplicationsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Int32? IdentityProvidersCount
        // GraphQL -> identityProvidersCount: Int! (scalar)
        [JsonProperty("identityProvidersCount")]
        public System.Int32? IdentityProvidersCount { get; set; }

        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        [JsonProperty("key")]
        public System.String? Key { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int! (scalar)
        [JsonProperty("policiesCount")]
        public System.Int32? PoliciesCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaAuthenticator";
    }

    public OktaAuthenticator Set(
        List<OktaAuthenticatorMethodType>? Methods = null,
        OktaAuthenticatorStatus? Status = null,
        OktaAuthenticatorType? Type = null,
        System.Int32? ApplicationsCount = null,
        System.String? Id = null,
        System.Int32? IdentityProvidersCount = null,
        System.String? Key = null,
        System.String? Name = null,
        System.Int32? PoliciesCount = null
    ) 
    {
        if ( Methods != null ) {
            this.Methods = Methods;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Type != null ) {
            this.Type = Type;
        }
        if ( ApplicationsCount != null ) {
            this.ApplicationsCount = ApplicationsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IdentityProvidersCount != null ) {
            this.IdentityProvidersCount = IdentityProvidersCount;
        }
        if ( Key != null ) {
            this.Key = Key;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( PoliciesCount != null ) {
            this.PoliciesCount = PoliciesCount;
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
        //      C# -> List<OktaAuthenticatorMethodType>? Methods
        // GraphQL -> methods: [OktaAuthenticatorMethodType!]! (enum)
        if (this.Methods != null) {
            if (conf.Flat) {
                s += conf.Prefix + "methods\n" ;
            } else {
                s += ind + "methods\n" ;
            }
        }
        //      C# -> OktaAuthenticatorStatus? Status
        // GraphQL -> status: OktaAuthenticatorStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaAuthenticatorType? Type
        // GraphQL -> type: OktaAuthenticatorType! (enum)
        if (this.Type != null) {
            if (conf.Flat) {
                s += conf.Prefix + "type\n" ;
            } else {
                s += ind + "type\n" ;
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
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Int32? IdentityProvidersCount
        // GraphQL -> identityProvidersCount: Int! (scalar)
        if (this.IdentityProvidersCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "identityProvidersCount\n" ;
            } else {
                s += ind + "identityProvidersCount\n" ;
            }
        }
        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        if (this.Key != null) {
            if (conf.Flat) {
                s += conf.Prefix + "key\n" ;
            } else {
                s += ind + "key\n" ;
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
        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int! (scalar)
        if (this.PoliciesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policiesCount\n" ;
            } else {
                s += ind + "policiesCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<OktaAuthenticatorMethodType>? Methods
        // GraphQL -> methods: [OktaAuthenticatorMethodType!]! (enum)
        if (ec.Includes("methods",true))
        {
            if(this.Methods == null) {

                this.Methods = new List<OktaAuthenticatorMethodType>();

            } else {


            }
        }
        else if (this.Methods != null && ec.Excludes("methods",true))
        {
            this.Methods = null;
        }
        //      C# -> OktaAuthenticatorStatus? Status
        // GraphQL -> status: OktaAuthenticatorStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaAuthenticatorStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaAuthenticatorType? Type
        // GraphQL -> type: OktaAuthenticatorType! (enum)
        if (ec.Includes("type",true))
        {
            if(this.Type == null) {

                this.Type = new OktaAuthenticatorType();

            } else {


            }
        }
        else if (this.Type != null && ec.Excludes("type",true))
        {
            this.Type = null;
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
        //      C# -> System.Int32? IdentityProvidersCount
        // GraphQL -> identityProvidersCount: Int! (scalar)
        if (ec.Includes("identityProvidersCount",true))
        {
            if(this.IdentityProvidersCount == null) {

                this.IdentityProvidersCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IdentityProvidersCount != null && ec.Excludes("identityProvidersCount",true))
        {
            this.IdentityProvidersCount = null;
        }
        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        if (ec.Includes("key",true))
        {
            if(this.Key == null) {

                this.Key = "FETCH";

            } else {


            }
        }
        else if (this.Key != null && ec.Excludes("key",true))
        {
            this.Key = null;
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
    }


    #endregion

    } // class OktaAuthenticator
    
    #endregion

    public static class ListOktaAuthenticatorExtensions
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
            this List<OktaAuthenticator> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaAuthenticator> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaAuthenticator> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaAuthenticator());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaAuthenticator> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types