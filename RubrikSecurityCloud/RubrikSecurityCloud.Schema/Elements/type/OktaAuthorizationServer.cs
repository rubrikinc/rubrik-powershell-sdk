// OktaAuthorizationServer.cs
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
    #region OktaAuthorizationServer
    public class OktaAuthorizationServer: BaseType
    {
        #region members

        //      C# -> OktaAuthServerStatus? Status
        // GraphQL -> status: OktaAuthServerStatus! (enum)
        [JsonProperty("status")]
        public OktaAuthServerStatus? Status { get; set; }

        //      C# -> System.Int32? AccessPoliciesCount
        // GraphQL -> accessPoliciesCount: Int! (scalar)
        [JsonProperty("accessPoliciesCount")]
        public System.Int32? AccessPoliciesCount { get; set; }

        //      C# -> System.String? Audience
        // GraphQL -> audience: String! (scalar)
        [JsonProperty("audience")]
        public System.String? Audience { get; set; }

        //      C# -> System.Int32? ClaimsCount
        // GraphQL -> claimsCount: Int! (scalar)
        [JsonProperty("claimsCount")]
        public System.Int32? ClaimsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? IssuerUrl
        // GraphQL -> issuerUrl: String! (scalar)
        [JsonProperty("issuerUrl")]
        public System.String? IssuerUrl { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? ScopesCount
        // GraphQL -> scopesCount: Int! (scalar)
        [JsonProperty("scopesCount")]
        public System.Int32? ScopesCount { get; set; }

        //      C# -> System.Int32? TrustedServersCount
        // GraphQL -> trustedServersCount: Int! (scalar)
        [JsonProperty("trustedServersCount")]
        public System.Int32? TrustedServersCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaAuthorizationServer";
    }

    public OktaAuthorizationServer Set(
        OktaAuthServerStatus? Status = null,
        System.Int32? AccessPoliciesCount = null,
        System.String? Audience = null,
        System.Int32? ClaimsCount = null,
        System.String? Id = null,
        System.String? IssuerUrl = null,
        System.String? Name = null,
        System.Int32? ScopesCount = null,
        System.Int32? TrustedServersCount = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( AccessPoliciesCount != null ) {
            this.AccessPoliciesCount = AccessPoliciesCount;
        }
        if ( Audience != null ) {
            this.Audience = Audience;
        }
        if ( ClaimsCount != null ) {
            this.ClaimsCount = ClaimsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IssuerUrl != null ) {
            this.IssuerUrl = IssuerUrl;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( ScopesCount != null ) {
            this.ScopesCount = ScopesCount;
        }
        if ( TrustedServersCount != null ) {
            this.TrustedServersCount = TrustedServersCount;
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
        //      C# -> OktaAuthServerStatus? Status
        // GraphQL -> status: OktaAuthServerStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.Int32? AccessPoliciesCount
        // GraphQL -> accessPoliciesCount: Int! (scalar)
        if (this.AccessPoliciesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "accessPoliciesCount\n" ;
            } else {
                s += ind + "accessPoliciesCount\n" ;
            }
        }
        //      C# -> System.String? Audience
        // GraphQL -> audience: String! (scalar)
        if (this.Audience != null) {
            if (conf.Flat) {
                s += conf.Prefix + "audience\n" ;
            } else {
                s += ind + "audience\n" ;
            }
        }
        //      C# -> System.Int32? ClaimsCount
        // GraphQL -> claimsCount: Int! (scalar)
        if (this.ClaimsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "claimsCount\n" ;
            } else {
                s += ind + "claimsCount\n" ;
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
        //      C# -> System.String? IssuerUrl
        // GraphQL -> issuerUrl: String! (scalar)
        if (this.IssuerUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "issuerUrl\n" ;
            } else {
                s += ind + "issuerUrl\n" ;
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
        //      C# -> System.Int32? ScopesCount
        // GraphQL -> scopesCount: Int! (scalar)
        if (this.ScopesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "scopesCount\n" ;
            } else {
                s += ind + "scopesCount\n" ;
            }
        }
        //      C# -> System.Int32? TrustedServersCount
        // GraphQL -> trustedServersCount: Int! (scalar)
        if (this.TrustedServersCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "trustedServersCount\n" ;
            } else {
                s += ind + "trustedServersCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaAuthServerStatus? Status
        // GraphQL -> status: OktaAuthServerStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaAuthServerStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.Int32? AccessPoliciesCount
        // GraphQL -> accessPoliciesCount: Int! (scalar)
        if (ec.Includes("accessPoliciesCount",true))
        {
            if(this.AccessPoliciesCount == null) {

                this.AccessPoliciesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AccessPoliciesCount != null && ec.Excludes("accessPoliciesCount",true))
        {
            this.AccessPoliciesCount = null;
        }
        //      C# -> System.String? Audience
        // GraphQL -> audience: String! (scalar)
        if (ec.Includes("audience",true))
        {
            if(this.Audience == null) {

                this.Audience = "FETCH";

            } else {


            }
        }
        else if (this.Audience != null && ec.Excludes("audience",true))
        {
            this.Audience = null;
        }
        //      C# -> System.Int32? ClaimsCount
        // GraphQL -> claimsCount: Int! (scalar)
        if (ec.Includes("claimsCount",true))
        {
            if(this.ClaimsCount == null) {

                this.ClaimsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ClaimsCount != null && ec.Excludes("claimsCount",true))
        {
            this.ClaimsCount = null;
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
        //      C# -> System.String? IssuerUrl
        // GraphQL -> issuerUrl: String! (scalar)
        if (ec.Includes("issuerUrl",true))
        {
            if(this.IssuerUrl == null) {

                this.IssuerUrl = "FETCH";

            } else {


            }
        }
        else if (this.IssuerUrl != null && ec.Excludes("issuerUrl",true))
        {
            this.IssuerUrl = null;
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
        //      C# -> System.Int32? TrustedServersCount
        // GraphQL -> trustedServersCount: Int! (scalar)
        if (ec.Includes("trustedServersCount",true))
        {
            if(this.TrustedServersCount == null) {

                this.TrustedServersCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.TrustedServersCount != null && ec.Excludes("trustedServersCount",true))
        {
            this.TrustedServersCount = null;
        }
    }


    #endregion

    } // class OktaAuthorizationServer
    
    #endregion

    public static class ListOktaAuthorizationServerExtensions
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
            this List<OktaAuthorizationServer> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaAuthorizationServer> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaAuthorizationServer> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaAuthorizationServer());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaAuthorizationServer> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types