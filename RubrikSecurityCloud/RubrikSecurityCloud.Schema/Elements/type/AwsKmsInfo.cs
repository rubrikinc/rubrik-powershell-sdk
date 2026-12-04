// AwsKmsInfo.cs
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
    #region AwsKmsInfo
 
    public class AwsKmsInfo: BaseType, KeyVaultInfo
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

        //      C# -> AwsCommonRegion? RegionEnum
        // GraphQL -> regionEnum: AwsCommonRegion (enum)
        [JsonProperty("regionEnum")]
        public AwsCommonRegion? RegionEnum { get; set; }

        //      C# -> System.String? AccessKey
        // GraphQL -> accessKey: String! (scalar)
        [JsonProperty("accessKey")]
        public System.String? AccessKey { get; set; }

        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String (scalar)
        [JsonProperty("cloudAccountId")]
        public System.String? CloudAccountId { get; set; }

        //      C# -> System.String? ExternalId
        // GraphQL -> externalId: String (scalar)
        [JsonProperty("externalId")]
        public System.String? ExternalId { get; set; }

        //      C# -> System.String? IamRoleArn
        // GraphQL -> iamRoleArn: String! (scalar)
        [JsonProperty("iamRoleArn")]
        public System.String? IamRoleArn { get; set; }

        //      C# -> System.String? KmsId
        // GraphQL -> kmsId: UUID! (scalar)
        [JsonProperty("kmsId")]
        public System.String? KmsId { get; set; }

        //      C# -> System.String? KmsRegionEndpoint
        // GraphQL -> kmsRegionEndpoint: String (scalar)
        [JsonProperty("kmsRegionEndpoint")]
        public System.String? KmsRegionEndpoint { get; set; }

        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        [JsonProperty("region")]
        public System.String? Region { get; set; }

        //      C# -> System.String? StsRegionEndpoint
        // GraphQL -> stsRegionEndpoint: String (scalar)
        [JsonProperty("stsRegionEndpoint")]
        public System.String? StsRegionEndpoint { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsKmsInfo";
    }

    public AwsKmsInfo Set(
        KmsType? KeyVaultType = null,
        ProvisioningMethod? ProvisioningMethod = null,
        AwsCommonRegion? RegionEnum = null,
        System.String? AccessKey = null,
        System.String? CloudAccountId = null,
        System.String? ExternalId = null,
        System.String? IamRoleArn = null,
        System.String? KmsId = null,
        System.String? KmsRegionEndpoint = null,
        System.String? Region = null,
        System.String? StsRegionEndpoint = null
    ) 
    {
        if ( KeyVaultType != null ) {
            this.KeyVaultType = KeyVaultType;
        }
        if ( ProvisioningMethod != null ) {
            this.ProvisioningMethod = ProvisioningMethod;
        }
        if ( RegionEnum != null ) {
            this.RegionEnum = RegionEnum;
        }
        if ( AccessKey != null ) {
            this.AccessKey = AccessKey;
        }
        if ( CloudAccountId != null ) {
            this.CloudAccountId = CloudAccountId;
        }
        if ( ExternalId != null ) {
            this.ExternalId = ExternalId;
        }
        if ( IamRoleArn != null ) {
            this.IamRoleArn = IamRoleArn;
        }
        if ( KmsId != null ) {
            this.KmsId = KmsId;
        }
        if ( KmsRegionEndpoint != null ) {
            this.KmsRegionEndpoint = KmsRegionEndpoint;
        }
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( StsRegionEndpoint != null ) {
            this.StsRegionEndpoint = StsRegionEndpoint;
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
        //      C# -> AwsCommonRegion? RegionEnum
        // GraphQL -> regionEnum: AwsCommonRegion (enum)
        if (this.RegionEnum != null) {
            if (conf.Flat) {
                s += conf.Prefix + "regionEnum\n" ;
            } else {
                s += ind + "regionEnum\n" ;
            }
        }
        //      C# -> System.String? AccessKey
        // GraphQL -> accessKey: String! (scalar)
        if (this.AccessKey != null) {
            if (conf.Flat) {
                s += conf.Prefix + "accessKey\n" ;
            } else {
                s += ind + "accessKey\n" ;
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
        //      C# -> System.String? ExternalId
        // GraphQL -> externalId: String (scalar)
        if (this.ExternalId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "externalId\n" ;
            } else {
                s += ind + "externalId\n" ;
            }
        }
        //      C# -> System.String? IamRoleArn
        // GraphQL -> iamRoleArn: String! (scalar)
        if (this.IamRoleArn != null) {
            if (conf.Flat) {
                s += conf.Prefix + "iamRoleArn\n" ;
            } else {
                s += ind + "iamRoleArn\n" ;
            }
        }
        //      C# -> System.String? KmsId
        // GraphQL -> kmsId: UUID! (scalar)
        if (this.KmsId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsId\n" ;
            } else {
                s += ind + "kmsId\n" ;
            }
        }
        //      C# -> System.String? KmsRegionEndpoint
        // GraphQL -> kmsRegionEndpoint: String (scalar)
        if (this.KmsRegionEndpoint != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsRegionEndpoint\n" ;
            } else {
                s += ind + "kmsRegionEndpoint\n" ;
            }
        }
        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        if (this.Region != null) {
            if (conf.Flat) {
                s += conf.Prefix + "region\n" ;
            } else {
                s += ind + "region\n" ;
            }
        }
        //      C# -> System.String? StsRegionEndpoint
        // GraphQL -> stsRegionEndpoint: String (scalar)
        if (this.StsRegionEndpoint != null) {
            if (conf.Flat) {
                s += conf.Prefix + "stsRegionEndpoint\n" ;
            } else {
                s += ind + "stsRegionEndpoint\n" ;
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
        //      C# -> AwsCommonRegion? RegionEnum
        // GraphQL -> regionEnum: AwsCommonRegion (enum)
        if (ec.Includes("regionEnum",true))
        {
            if(this.RegionEnum == null) {

                this.RegionEnum = new AwsCommonRegion();

            } else {


            }
        }
        else if (this.RegionEnum != null && ec.Excludes("regionEnum",true))
        {
            this.RegionEnum = null;
        }
        //      C# -> System.String? AccessKey
        // GraphQL -> accessKey: String! (scalar)
        if (ec.Includes("accessKey",true))
        {
            if(this.AccessKey == null) {

                this.AccessKey = "FETCH";

            } else {


            }
        }
        else if (this.AccessKey != null && ec.Excludes("accessKey",true))
        {
            this.AccessKey = null;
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
        //      C# -> System.String? ExternalId
        // GraphQL -> externalId: String (scalar)
        if (ec.Includes("externalId",true))
        {
            if(this.ExternalId == null) {

                this.ExternalId = "FETCH";

            } else {


            }
        }
        else if (this.ExternalId != null && ec.Excludes("externalId",true))
        {
            this.ExternalId = null;
        }
        //      C# -> System.String? IamRoleArn
        // GraphQL -> iamRoleArn: String! (scalar)
        if (ec.Includes("iamRoleArn",true))
        {
            if(this.IamRoleArn == null) {

                this.IamRoleArn = "FETCH";

            } else {


            }
        }
        else if (this.IamRoleArn != null && ec.Excludes("iamRoleArn",true))
        {
            this.IamRoleArn = null;
        }
        //      C# -> System.String? KmsId
        // GraphQL -> kmsId: UUID! (scalar)
        if (ec.Includes("kmsId",true))
        {
            if(this.KmsId == null) {

                this.KmsId = "FETCH";

            } else {


            }
        }
        else if (this.KmsId != null && ec.Excludes("kmsId",true))
        {
            this.KmsId = null;
        }
        //      C# -> System.String? KmsRegionEndpoint
        // GraphQL -> kmsRegionEndpoint: String (scalar)
        if (ec.Includes("kmsRegionEndpoint",true))
        {
            if(this.KmsRegionEndpoint == null) {

                this.KmsRegionEndpoint = "FETCH";

            } else {


            }
        }
        else if (this.KmsRegionEndpoint != null && ec.Excludes("kmsRegionEndpoint",true))
        {
            this.KmsRegionEndpoint = null;
        }
        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        if (ec.Includes("region",true))
        {
            if(this.Region == null) {

                this.Region = "FETCH";

            } else {


            }
        }
        else if (this.Region != null && ec.Excludes("region",true))
        {
            this.Region = null;
        }
        //      C# -> System.String? StsRegionEndpoint
        // GraphQL -> stsRegionEndpoint: String (scalar)
        if (ec.Includes("stsRegionEndpoint",true))
        {
            if(this.StsRegionEndpoint == null) {

                this.StsRegionEndpoint = "FETCH";

            } else {


            }
        }
        else if (this.StsRegionEndpoint != null && ec.Excludes("stsRegionEndpoint",true))
        {
            this.StsRegionEndpoint = null;
        }
    }


    #endregion

    } // class AwsKmsInfo
    
    #endregion

    public static class ListAwsKmsInfoExtensions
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
            this List<AwsKmsInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsKmsInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsKmsInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsKmsInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsKmsInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types