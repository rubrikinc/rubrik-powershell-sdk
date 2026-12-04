// AzureKeyVaultInfo.cs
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
    #region AzureKeyVaultInfo
 
    public class AzureKeyVaultInfo: BaseType, KeyVaultInfo
    {
        #region members

        //      C# -> KmsType? KeyVaultType
        // GraphQL -> keyVaultType: KmsType! (enum)
        [JsonProperty("keyVaultType")]
        public KmsType? KeyVaultType { get; set; }

        //      C# -> ProvisioningMethod? ProvisioningMethod
        // GraphQL -> provisioningMethod: ProvisioningMethod! (enum)
        [JsonProperty("provisioningMethod")]
        public ProvisioningMethod? ProvisioningMethod { get; set; }

        //      C# -> AzureCloudAccountRegion? Region
        // GraphQL -> region: AzureCloudAccountRegion (enum)
        [JsonProperty("region")]
        public AzureCloudAccountRegion? Region { get; set; }

        //      C# -> System.String? ClientId
        // GraphQL -> clientId: String! (scalar)
        [JsonProperty("clientId")]
        public System.String? ClientId { get; set; }

        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String (scalar)
        [JsonProperty("cloudAccountId")]
        public System.String? CloudAccountId { get; set; }

        //      C# -> System.Boolean? IsRscConnectivityRestricted
        // GraphQL -> isRscConnectivityRestricted: Boolean! (scalar)
        [JsonProperty("isRscConnectivityRestricted")]
        public System.Boolean? IsRscConnectivityRestricted { get; set; }

        //      C# -> System.String? KeyVaultUrl
        // GraphQL -> keyVaultUrl: String! (scalar)
        [JsonProperty("keyVaultUrl")]
        public System.String? KeyVaultUrl { get; set; }

        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: UUID! (scalar)
        [JsonProperty("kmsKeyVaultId")]
        public System.String? KmsKeyVaultId { get; set; }

        //      C# -> System.String? KmsSubscriptionId
        // GraphQL -> kmsSubscriptionId: String (scalar)
        [JsonProperty("kmsSubscriptionId")]
        public System.String? KmsSubscriptionId { get; set; }

        //      C# -> System.String? ResourceGroupName
        // GraphQL -> resourceGroupName: String (scalar)
        [JsonProperty("resourceGroupName")]
        public System.String? ResourceGroupName { get; set; }

        //      C# -> System.String? TenantId
        // GraphQL -> tenantId: String! (scalar)
        [JsonProperty("tenantId")]
        public System.String? TenantId { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AzureKeyVaultInfo";
    }

    public AzureKeyVaultInfo Set(
        KmsType? KeyVaultType = null,
        ProvisioningMethod? ProvisioningMethod = null,
        AzureCloudAccountRegion? Region = null,
        System.String? ClientId = null,
        System.String? CloudAccountId = null,
        System.Boolean? IsRscConnectivityRestricted = null,
        System.String? KeyVaultUrl = null,
        System.String? KmsKeyVaultId = null,
        System.String? KmsSubscriptionId = null,
        System.String? ResourceGroupName = null,
        System.String? TenantId = null
    ) 
    {
        if ( KeyVaultType != null ) {
            this.KeyVaultType = KeyVaultType;
        }
        if ( ProvisioningMethod != null ) {
            this.ProvisioningMethod = ProvisioningMethod;
        }
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( ClientId != null ) {
            this.ClientId = ClientId;
        }
        if ( CloudAccountId != null ) {
            this.CloudAccountId = CloudAccountId;
        }
        if ( IsRscConnectivityRestricted != null ) {
            this.IsRscConnectivityRestricted = IsRscConnectivityRestricted;
        }
        if ( KeyVaultUrl != null ) {
            this.KeyVaultUrl = KeyVaultUrl;
        }
        if ( KmsKeyVaultId != null ) {
            this.KmsKeyVaultId = KmsKeyVaultId;
        }
        if ( KmsSubscriptionId != null ) {
            this.KmsSubscriptionId = KmsSubscriptionId;
        }
        if ( ResourceGroupName != null ) {
            this.ResourceGroupName = ResourceGroupName;
        }
        if ( TenantId != null ) {
            this.TenantId = TenantId;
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
        //      C# -> KmsType? KeyVaultType
        // GraphQL -> keyVaultType: KmsType! (enum)
        if (this.KeyVaultType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyVaultType\n" ;
            } else {
                s += ind + "keyVaultType\n" ;
            }
        }
        //      C# -> ProvisioningMethod? ProvisioningMethod
        // GraphQL -> provisioningMethod: ProvisioningMethod! (enum)
        if (this.ProvisioningMethod != null) {
            if (conf.Flat) {
                s += conf.Prefix + "provisioningMethod\n" ;
            } else {
                s += ind + "provisioningMethod\n" ;
            }
        }
        //      C# -> AzureCloudAccountRegion? Region
        // GraphQL -> region: AzureCloudAccountRegion (enum)
        if (this.Region != null) {
            if (conf.Flat) {
                s += conf.Prefix + "region\n" ;
            } else {
                s += ind + "region\n" ;
            }
        }
        //      C# -> System.String? ClientId
        // GraphQL -> clientId: String! (scalar)
        if (this.ClientId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clientId\n" ;
            } else {
                s += ind + "clientId\n" ;
            }
        }
        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String (scalar)
        if (this.CloudAccountId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "cloudAccountId\n" ;
            } else {
                s += ind + "cloudAccountId\n" ;
            }
        }
        //      C# -> System.Boolean? IsRscConnectivityRestricted
        // GraphQL -> isRscConnectivityRestricted: Boolean! (scalar)
        if (this.IsRscConnectivityRestricted != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isRscConnectivityRestricted\n" ;
            } else {
                s += ind + "isRscConnectivityRestricted\n" ;
            }
        }
        //      C# -> System.String? KeyVaultUrl
        // GraphQL -> keyVaultUrl: String! (scalar)
        if (this.KeyVaultUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyVaultUrl\n" ;
            } else {
                s += ind + "keyVaultUrl\n" ;
            }
        }
        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: UUID! (scalar)
        if (this.KmsKeyVaultId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsKeyVaultId\n" ;
            } else {
                s += ind + "kmsKeyVaultId\n" ;
            }
        }
        //      C# -> System.String? KmsSubscriptionId
        // GraphQL -> kmsSubscriptionId: String (scalar)
        if (this.KmsSubscriptionId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsSubscriptionId\n" ;
            } else {
                s += ind + "kmsSubscriptionId\n" ;
            }
        }
        //      C# -> System.String? ResourceGroupName
        // GraphQL -> resourceGroupName: String (scalar)
        if (this.ResourceGroupName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "resourceGroupName\n" ;
            } else {
                s += ind + "resourceGroupName\n" ;
            }
        }
        //      C# -> System.String? TenantId
        // GraphQL -> tenantId: String! (scalar)
        if (this.TenantId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "tenantId\n" ;
            } else {
                s += ind + "tenantId\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> KmsType? KeyVaultType
        // GraphQL -> keyVaultType: KmsType! (enum)
        if (ec.Includes("keyVaultType",true))
        {
            if(this.KeyVaultType == null) {

                this.KeyVaultType = new KmsType();

            } else {


            }
        }
        else if (this.KeyVaultType != null && ec.Excludes("keyVaultType",true))
        {
            this.KeyVaultType = null;
        }
        //      C# -> ProvisioningMethod? ProvisioningMethod
        // GraphQL -> provisioningMethod: ProvisioningMethod! (enum)
        if (ec.Includes("provisioningMethod",true))
        {
            if(this.ProvisioningMethod == null) {

                this.ProvisioningMethod = new ProvisioningMethod();

            } else {


            }
        }
        else if (this.ProvisioningMethod != null && ec.Excludes("provisioningMethod",true))
        {
            this.ProvisioningMethod = null;
        }
        //      C# -> AzureCloudAccountRegion? Region
        // GraphQL -> region: AzureCloudAccountRegion (enum)
        if (ec.Includes("region",true))
        {
            if(this.Region == null) {

                this.Region = new AzureCloudAccountRegion();

            } else {


            }
        }
        else if (this.Region != null && ec.Excludes("region",true))
        {
            this.Region = null;
        }
        //      C# -> System.String? ClientId
        // GraphQL -> clientId: String! (scalar)
        if (ec.Includes("clientId",true))
        {
            if(this.ClientId == null) {

                this.ClientId = "FETCH";

            } else {


            }
        }
        else if (this.ClientId != null && ec.Excludes("clientId",true))
        {
            this.ClientId = null;
        }
        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String (scalar)
        if (ec.Includes("cloudAccountId",true))
        {
            if(this.CloudAccountId == null) {

                this.CloudAccountId = "FETCH";

            } else {


            }
        }
        else if (this.CloudAccountId != null && ec.Excludes("cloudAccountId",true))
        {
            this.CloudAccountId = null;
        }
        //      C# -> System.Boolean? IsRscConnectivityRestricted
        // GraphQL -> isRscConnectivityRestricted: Boolean! (scalar)
        if (ec.Includes("isRscConnectivityRestricted",true))
        {
            if(this.IsRscConnectivityRestricted == null) {

                this.IsRscConnectivityRestricted = true;

            } else {


            }
        }
        else if (this.IsRscConnectivityRestricted != null && ec.Excludes("isRscConnectivityRestricted",true))
        {
            this.IsRscConnectivityRestricted = null;
        }
        //      C# -> System.String? KeyVaultUrl
        // GraphQL -> keyVaultUrl: String! (scalar)
        if (ec.Includes("keyVaultUrl",true))
        {
            if(this.KeyVaultUrl == null) {

                this.KeyVaultUrl = "FETCH";

            } else {


            }
        }
        else if (this.KeyVaultUrl != null && ec.Excludes("keyVaultUrl",true))
        {
            this.KeyVaultUrl = null;
        }
        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: UUID! (scalar)
        if (ec.Includes("kmsKeyVaultId",true))
        {
            if(this.KmsKeyVaultId == null) {

                this.KmsKeyVaultId = "FETCH";

            } else {


            }
        }
        else if (this.KmsKeyVaultId != null && ec.Excludes("kmsKeyVaultId",true))
        {
            this.KmsKeyVaultId = null;
        }
        //      C# -> System.String? KmsSubscriptionId
        // GraphQL -> kmsSubscriptionId: String (scalar)
        if (ec.Includes("kmsSubscriptionId",true))
        {
            if(this.KmsSubscriptionId == null) {

                this.KmsSubscriptionId = "FETCH";

            } else {


            }
        }
        else if (this.KmsSubscriptionId != null && ec.Excludes("kmsSubscriptionId",true))
        {
            this.KmsSubscriptionId = null;
        }
        //      C# -> System.String? ResourceGroupName
        // GraphQL -> resourceGroupName: String (scalar)
        if (ec.Includes("resourceGroupName",true))
        {
            if(this.ResourceGroupName == null) {

                this.ResourceGroupName = "FETCH";

            } else {


            }
        }
        else if (this.ResourceGroupName != null && ec.Excludes("resourceGroupName",true))
        {
            this.ResourceGroupName = null;
        }
        //      C# -> System.String? TenantId
        // GraphQL -> tenantId: String! (scalar)
        if (ec.Includes("tenantId",true))
        {
            if(this.TenantId == null) {

                this.TenantId = "FETCH";

            } else {


            }
        }
        else if (this.TenantId != null && ec.Excludes("tenantId",true))
        {
            this.TenantId = null;
        }
    }


    #endregion

    } // class AzureKeyVaultInfo
    
    #endregion

    public static class ListAzureKeyVaultInfoExtensions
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
            this List<AzureKeyVaultInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AzureKeyVaultInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AzureKeyVaultInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AzureKeyVaultInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AzureKeyVaultInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types