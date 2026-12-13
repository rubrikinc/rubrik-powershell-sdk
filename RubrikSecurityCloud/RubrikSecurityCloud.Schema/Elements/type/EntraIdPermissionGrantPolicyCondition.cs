// EntraIdPermissionGrantPolicyCondition.cs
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
    #region EntraIdPermissionGrantPolicyCondition
    public class EntraIdPermissionGrantPolicyCondition: BaseType
    {
        #region members

        //      C# -> EntraIdConsentConditionKind? Kind
        // GraphQL -> kind: EntraIdConsentConditionKind! (enum)
        [JsonProperty("kind")]
        public EntraIdConsentConditionKind? Kind { get; set; }

        //      C# -> System.String? ClientAppId
        // GraphQL -> clientAppId: String! (scalar)
        [JsonProperty("clientAppId")]
        public System.String? ClientAppId { get; set; }

        //      C# -> System.String? ClientServicePrincipalId
        // GraphQL -> clientServicePrincipalId: String! (scalar)
        [JsonProperty("clientServicePrincipalId")]
        public System.String? ClientServicePrincipalId { get; set; }

        //      C# -> System.String? ClientServicePrincipalName
        // GraphQL -> clientServicePrincipalName: String! (scalar)
        [JsonProperty("clientServicePrincipalName")]
        public System.String? ClientServicePrincipalName { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: String! (scalar)
        [JsonProperty("policyId")]
        public System.String? PolicyId { get; set; }

        //      C# -> System.String? ResourceAppId
        // GraphQL -> resourceAppId: String! (scalar)
        [JsonProperty("resourceAppId")]
        public System.String? ResourceAppId { get; set; }

        //      C# -> System.String? ResourceServicePrincipalId
        // GraphQL -> resourceServicePrincipalId: String! (scalar)
        [JsonProperty("resourceServicePrincipalId")]
        public System.String? ResourceServicePrincipalId { get; set; }

        //      C# -> System.String? ResourceServicePrincipalName
        // GraphQL -> resourceServicePrincipalName: String! (scalar)
        [JsonProperty("resourceServicePrincipalName")]
        public System.String? ResourceServicePrincipalName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "EntraIdPermissionGrantPolicyCondition";
    }

    public EntraIdPermissionGrantPolicyCondition Set(
        EntraIdConsentConditionKind? Kind = null,
        System.String? ClientAppId = null,
        System.String? ClientServicePrincipalId = null,
        System.String? ClientServicePrincipalName = null,
        System.String? Id = null,
        System.String? PolicyId = null,
        System.String? ResourceAppId = null,
        System.String? ResourceServicePrincipalId = null,
        System.String? ResourceServicePrincipalName = null
    ) 
    {
        if ( Kind != null ) {
            this.Kind = Kind;
        }
        if ( ClientAppId != null ) {
            this.ClientAppId = ClientAppId;
        }
        if ( ClientServicePrincipalId != null ) {
            this.ClientServicePrincipalId = ClientServicePrincipalId;
        }
        if ( ClientServicePrincipalName != null ) {
            this.ClientServicePrincipalName = ClientServicePrincipalName;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( PolicyId != null ) {
            this.PolicyId = PolicyId;
        }
        if ( ResourceAppId != null ) {
            this.ResourceAppId = ResourceAppId;
        }
        if ( ResourceServicePrincipalId != null ) {
            this.ResourceServicePrincipalId = ResourceServicePrincipalId;
        }
        if ( ResourceServicePrincipalName != null ) {
            this.ResourceServicePrincipalName = ResourceServicePrincipalName;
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
        //      C# -> EntraIdConsentConditionKind? Kind
        // GraphQL -> kind: EntraIdConsentConditionKind! (enum)
        if (this.Kind != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kind\n" ;
            } else {
                s += ind + "kind\n" ;
            }
        }
        //      C# -> System.String? ClientAppId
        // GraphQL -> clientAppId: String! (scalar)
        if (this.ClientAppId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clientAppId\n" ;
            } else {
                s += ind + "clientAppId\n" ;
            }
        }
        //      C# -> System.String? ClientServicePrincipalId
        // GraphQL -> clientServicePrincipalId: String! (scalar)
        if (this.ClientServicePrincipalId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clientServicePrincipalId\n" ;
            } else {
                s += ind + "clientServicePrincipalId\n" ;
            }
        }
        //      C# -> System.String? ClientServicePrincipalName
        // GraphQL -> clientServicePrincipalName: String! (scalar)
        if (this.ClientServicePrincipalName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clientServicePrincipalName\n" ;
            } else {
                s += ind + "clientServicePrincipalName\n" ;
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
        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: String! (scalar)
        if (this.PolicyId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyId\n" ;
            } else {
                s += ind + "policyId\n" ;
            }
        }
        //      C# -> System.String? ResourceAppId
        // GraphQL -> resourceAppId: String! (scalar)
        if (this.ResourceAppId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "resourceAppId\n" ;
            } else {
                s += ind + "resourceAppId\n" ;
            }
        }
        //      C# -> System.String? ResourceServicePrincipalId
        // GraphQL -> resourceServicePrincipalId: String! (scalar)
        if (this.ResourceServicePrincipalId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "resourceServicePrincipalId\n" ;
            } else {
                s += ind + "resourceServicePrincipalId\n" ;
            }
        }
        //      C# -> System.String? ResourceServicePrincipalName
        // GraphQL -> resourceServicePrincipalName: String! (scalar)
        if (this.ResourceServicePrincipalName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "resourceServicePrincipalName\n" ;
            } else {
                s += ind + "resourceServicePrincipalName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> EntraIdConsentConditionKind? Kind
        // GraphQL -> kind: EntraIdConsentConditionKind! (enum)
        if (ec.Includes("kind",true))
        {
            if(this.Kind == null) {

                this.Kind = new EntraIdConsentConditionKind();

            } else {


            }
        }
        else if (this.Kind != null && ec.Excludes("kind",true))
        {
            this.Kind = null;
        }
        //      C# -> System.String? ClientAppId
        // GraphQL -> clientAppId: String! (scalar)
        if (ec.Includes("clientAppId",true))
        {
            if(this.ClientAppId == null) {

                this.ClientAppId = "FETCH";

            } else {


            }
        }
        else if (this.ClientAppId != null && ec.Excludes("clientAppId",true))
        {
            this.ClientAppId = null;
        }
        //      C# -> System.String? ClientServicePrincipalId
        // GraphQL -> clientServicePrincipalId: String! (scalar)
        if (ec.Includes("clientServicePrincipalId",true))
        {
            if(this.ClientServicePrincipalId == null) {

                this.ClientServicePrincipalId = "FETCH";

            } else {


            }
        }
        else if (this.ClientServicePrincipalId != null && ec.Excludes("clientServicePrincipalId",true))
        {
            this.ClientServicePrincipalId = null;
        }
        //      C# -> System.String? ClientServicePrincipalName
        // GraphQL -> clientServicePrincipalName: String! (scalar)
        if (ec.Includes("clientServicePrincipalName",true))
        {
            if(this.ClientServicePrincipalName == null) {

                this.ClientServicePrincipalName = "FETCH";

            } else {


            }
        }
        else if (this.ClientServicePrincipalName != null && ec.Excludes("clientServicePrincipalName",true))
        {
            this.ClientServicePrincipalName = null;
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
        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: String! (scalar)
        if (ec.Includes("policyId",true))
        {
            if(this.PolicyId == null) {

                this.PolicyId = "FETCH";

            } else {


            }
        }
        else if (this.PolicyId != null && ec.Excludes("policyId",true))
        {
            this.PolicyId = null;
        }
        //      C# -> System.String? ResourceAppId
        // GraphQL -> resourceAppId: String! (scalar)
        if (ec.Includes("resourceAppId",true))
        {
            if(this.ResourceAppId == null) {

                this.ResourceAppId = "FETCH";

            } else {


            }
        }
        else if (this.ResourceAppId != null && ec.Excludes("resourceAppId",true))
        {
            this.ResourceAppId = null;
        }
        //      C# -> System.String? ResourceServicePrincipalId
        // GraphQL -> resourceServicePrincipalId: String! (scalar)
        if (ec.Includes("resourceServicePrincipalId",true))
        {
            if(this.ResourceServicePrincipalId == null) {

                this.ResourceServicePrincipalId = "FETCH";

            } else {


            }
        }
        else if (this.ResourceServicePrincipalId != null && ec.Excludes("resourceServicePrincipalId",true))
        {
            this.ResourceServicePrincipalId = null;
        }
        //      C# -> System.String? ResourceServicePrincipalName
        // GraphQL -> resourceServicePrincipalName: String! (scalar)
        if (ec.Includes("resourceServicePrincipalName",true))
        {
            if(this.ResourceServicePrincipalName == null) {

                this.ResourceServicePrincipalName = "FETCH";

            } else {


            }
        }
        else if (this.ResourceServicePrincipalName != null && ec.Excludes("resourceServicePrincipalName",true))
        {
            this.ResourceServicePrincipalName = null;
        }
    }


    #endregion

    } // class EntraIdPermissionGrantPolicyCondition
    
    #endregion

    public static class ListEntraIdPermissionGrantPolicyConditionExtensions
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
            this List<EntraIdPermissionGrantPolicyCondition> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<EntraIdPermissionGrantPolicyCondition> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<EntraIdPermissionGrantPolicyCondition> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new EntraIdPermissionGrantPolicyCondition());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<EntraIdPermissionGrantPolicyCondition> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types