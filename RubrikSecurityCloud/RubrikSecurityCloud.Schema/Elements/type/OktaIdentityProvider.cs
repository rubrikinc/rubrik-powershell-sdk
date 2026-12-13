// OktaIdentityProvider.cs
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
    #region OktaIdentityProvider
 
    public class OktaIdentityProvider: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        [JsonProperty("profileMappingStatus")]
        public OktaProfileMappingStatus? ProfileMappingStatus { get; set; }

        //      C# -> OktaIdpProvisioningAction? ProvisioningAction
        // GraphQL -> provisioningAction: OktaIdpProvisioningAction! (enum)
        [JsonProperty("provisioningAction")]
        public OktaIdpProvisioningAction? ProvisioningAction { get; set; }

        //      C# -> OktaIdpStatus? Status
        // GraphQL -> status: OktaIdpStatus! (enum)
        [JsonProperty("status")]
        public OktaIdpStatus? Status { get; set; }

        //      C# -> OktaIdpType? Type
        // GraphQL -> type: OktaIdpType! (enum)
        [JsonProperty("type")]
        public OktaIdpType? Type { get; set; }

        //      C# -> System.Int32? AssignedGroupsCount
        // GraphQL -> assignedGroupsCount: Int! (scalar)
        [JsonProperty("assignedGroupsCount")]
        public System.Int32? AssignedGroupsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? MatchAttribute
        // GraphQL -> matchAttribute: String! (scalar)
        [JsonProperty("matchAttribute")]
        public System.String? MatchAttribute { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? RoutingRulesCount
        // GraphQL -> routingRulesCount: Int! (scalar)
        [JsonProperty("routingRulesCount")]
        public System.Int32? RoutingRulesCount { get; set; }

        //      C# -> System.String? SsoUrl
        // GraphQL -> ssoUrl: String! (scalar)
        [JsonProperty("ssoUrl")]
        public System.String? SsoUrl { get; set; }

        //      C# -> OktaApplicationSchema? IdentityProviderSchema
        // GraphQL -> identityProviderSchema: OktaApplicationSchema (type)
        [JsonProperty("identityProviderSchema")]
        public OktaApplicationSchema? IdentityProviderSchema { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaIdentityProvider";
    }

    public OktaIdentityProvider Set(
        OktaProfileMappingStatus? ProfileMappingStatus = null,
        OktaIdpProvisioningAction? ProvisioningAction = null,
        OktaIdpStatus? Status = null,
        OktaIdpType? Type = null,
        System.Int32? AssignedGroupsCount = null,
        System.String? Id = null,
        System.String? MatchAttribute = null,
        System.String? Name = null,
        System.Int32? RoutingRulesCount = null,
        System.String? SsoUrl = null,
        OktaApplicationSchema? IdentityProviderSchema = null
    ) 
    {
        if ( ProfileMappingStatus != null ) {
            this.ProfileMappingStatus = ProfileMappingStatus;
        }
        if ( ProvisioningAction != null ) {
            this.ProvisioningAction = ProvisioningAction;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Type != null ) {
            this.Type = Type;
        }
        if ( AssignedGroupsCount != null ) {
            this.AssignedGroupsCount = AssignedGroupsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( MatchAttribute != null ) {
            this.MatchAttribute = MatchAttribute;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( RoutingRulesCount != null ) {
            this.RoutingRulesCount = RoutingRulesCount;
        }
        if ( SsoUrl != null ) {
            this.SsoUrl = SsoUrl;
        }
        if ( IdentityProviderSchema != null ) {
            this.IdentityProviderSchema = IdentityProviderSchema;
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
        //      C# -> OktaIdpProvisioningAction? ProvisioningAction
        // GraphQL -> provisioningAction: OktaIdpProvisioningAction! (enum)
        if (this.ProvisioningAction != null) {
            if (conf.Flat) {
                s += conf.Prefix + "provisioningAction\n" ;
            } else {
                s += ind + "provisioningAction\n" ;
            }
        }
        //      C# -> OktaIdpStatus? Status
        // GraphQL -> status: OktaIdpStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaIdpType? Type
        // GraphQL -> type: OktaIdpType! (enum)
        if (this.Type != null) {
            if (conf.Flat) {
                s += conf.Prefix + "type\n" ;
            } else {
                s += ind + "type\n" ;
            }
        }
        //      C# -> System.Int32? AssignedGroupsCount
        // GraphQL -> assignedGroupsCount: Int! (scalar)
        if (this.AssignedGroupsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "assignedGroupsCount\n" ;
            } else {
                s += ind + "assignedGroupsCount\n" ;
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
        //      C# -> System.String? MatchAttribute
        // GraphQL -> matchAttribute: String! (scalar)
        if (this.MatchAttribute != null) {
            if (conf.Flat) {
                s += conf.Prefix + "matchAttribute\n" ;
            } else {
                s += ind + "matchAttribute\n" ;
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
        //      C# -> System.Int32? RoutingRulesCount
        // GraphQL -> routingRulesCount: Int! (scalar)
        if (this.RoutingRulesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "routingRulesCount\n" ;
            } else {
                s += ind + "routingRulesCount\n" ;
            }
        }
        //      C# -> System.String? SsoUrl
        // GraphQL -> ssoUrl: String! (scalar)
        if (this.SsoUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ssoUrl\n" ;
            } else {
                s += ind + "ssoUrl\n" ;
            }
        }
        //      C# -> OktaApplicationSchema? IdentityProviderSchema
        // GraphQL -> identityProviderSchema: OktaApplicationSchema (type)
        if (this.IdentityProviderSchema != null) {
            var fspec = this.IdentityProviderSchema.AsFieldSpec(conf.Child("identityProviderSchema"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "identityProviderSchema" + " " + "{\n" + fspec + ind + "}\n" ;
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
        //      C# -> OktaIdpProvisioningAction? ProvisioningAction
        // GraphQL -> provisioningAction: OktaIdpProvisioningAction! (enum)
        if (ec.Includes("provisioningAction",true))
        {
            if(this.ProvisioningAction == null) {

                this.ProvisioningAction = new OktaIdpProvisioningAction();

            } else {


            }
        }
        else if (this.ProvisioningAction != null && ec.Excludes("provisioningAction",true))
        {
            this.ProvisioningAction = null;
        }
        //      C# -> OktaIdpStatus? Status
        // GraphQL -> status: OktaIdpStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaIdpStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaIdpType? Type
        // GraphQL -> type: OktaIdpType! (enum)
        if (ec.Includes("type",true))
        {
            if(this.Type == null) {

                this.Type = new OktaIdpType();

            } else {


            }
        }
        else if (this.Type != null && ec.Excludes("type",true))
        {
            this.Type = null;
        }
        //      C# -> System.Int32? AssignedGroupsCount
        // GraphQL -> assignedGroupsCount: Int! (scalar)
        if (ec.Includes("assignedGroupsCount",true))
        {
            if(this.AssignedGroupsCount == null) {

                this.AssignedGroupsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AssignedGroupsCount != null && ec.Excludes("assignedGroupsCount",true))
        {
            this.AssignedGroupsCount = null;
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
        //      C# -> System.String? MatchAttribute
        // GraphQL -> matchAttribute: String! (scalar)
        if (ec.Includes("matchAttribute",true))
        {
            if(this.MatchAttribute == null) {

                this.MatchAttribute = "FETCH";

            } else {


            }
        }
        else if (this.MatchAttribute != null && ec.Excludes("matchAttribute",true))
        {
            this.MatchAttribute = null;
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
        //      C# -> System.Int32? RoutingRulesCount
        // GraphQL -> routingRulesCount: Int! (scalar)
        if (ec.Includes("routingRulesCount",true))
        {
            if(this.RoutingRulesCount == null) {

                this.RoutingRulesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.RoutingRulesCount != null && ec.Excludes("routingRulesCount",true))
        {
            this.RoutingRulesCount = null;
        }
        //      C# -> System.String? SsoUrl
        // GraphQL -> ssoUrl: String! (scalar)
        if (ec.Includes("ssoUrl",true))
        {
            if(this.SsoUrl == null) {

                this.SsoUrl = "FETCH";

            } else {


            }
        }
        else if (this.SsoUrl != null && ec.Excludes("ssoUrl",true))
        {
            this.SsoUrl = null;
        }
        //      C# -> OktaApplicationSchema? IdentityProviderSchema
        // GraphQL -> identityProviderSchema: OktaApplicationSchema (type)
        if (ec.Includes("identityProviderSchema",false))
        {
            if(this.IdentityProviderSchema == null) {

                this.IdentityProviderSchema = new OktaApplicationSchema();
                this.IdentityProviderSchema.ApplyExploratoryFieldSpec(ec.NewChild("identityProviderSchema"));

            } else {

                this.IdentityProviderSchema.ApplyExploratoryFieldSpec(ec.NewChild("identityProviderSchema"));

            }
        }
        else if (this.IdentityProviderSchema != null && ec.Excludes("identityProviderSchema",false))
        {
            this.IdentityProviderSchema = null;
        }
    }


    #endregion

    } // class OktaIdentityProvider
    
    #endregion

    public static class ListOktaIdentityProviderExtensions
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
            this List<OktaIdentityProvider> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaIdentityProvider> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaIdentityProvider> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaIdentityProvider());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaIdentityProvider> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types