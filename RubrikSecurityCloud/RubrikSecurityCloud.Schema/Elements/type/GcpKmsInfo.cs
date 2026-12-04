// GcpKmsInfo.cs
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
    #region GcpKmsInfo
 
    public class GcpKmsInfo: BaseType, KeyVaultInfo
    {
        #region members

        //      C# -> KmsType? KeyVaultType
        // GraphQL -> keyVaultType: KmsType! (enum)
        [JsonProperty("keyVaultType")]
        public KmsType? KeyVaultType { get; set; }

        //      C# -> GcpKmsLocation? Location
        // GraphQL -> location: GcpKmsLocation (enum)
        [JsonProperty("location")]
        public GcpKmsLocation? Location { get; set; }

        //      C# -> ProvisioningMethod? ProvisioningMethod
        // GraphQL -> provisioningMethod: ProvisioningMethod! (enum)
        [JsonProperty("provisioningMethod")]
        public ProvisioningMethod? ProvisioningMethod { get; set; }

        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String (scalar)
        [JsonProperty("cloudAccountId")]
        public System.String? CloudAccountId { get; set; }

        //      C# -> System.String? DisplayLocationName
        // GraphQL -> displayLocationName: String! (scalar)
        [JsonProperty("displayLocationName")]
        public System.String? DisplayLocationName { get; set; }

        //      C# -> System.String? KeyRing
        // GraphQL -> keyRing: String! (scalar)
        [JsonProperty("keyRing")]
        public System.String? KeyRing { get; set; }

        //      C# -> System.String? KmsId
        // GraphQL -> kmsId: UUID! (scalar)
        [JsonProperty("kmsId")]
        public System.String? KmsId { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpKmsInfo";
    }

    public GcpKmsInfo Set(
        KmsType? KeyVaultType = null,
        GcpKmsLocation? Location = null,
        ProvisioningMethod? ProvisioningMethod = null,
        System.String? CloudAccountId = null,
        System.String? DisplayLocationName = null,
        System.String? KeyRing = null,
        System.String? KmsId = null
    ) 
    {
        if ( KeyVaultType != null ) {
            this.KeyVaultType = KeyVaultType;
        }
        if ( Location != null ) {
            this.Location = Location;
        }
        if ( ProvisioningMethod != null ) {
            this.ProvisioningMethod = ProvisioningMethod;
        }
        if ( CloudAccountId != null ) {
            this.CloudAccountId = CloudAccountId;
        }
        if ( DisplayLocationName != null ) {
            this.DisplayLocationName = DisplayLocationName;
        }
        if ( KeyRing != null ) {
            this.KeyRing = KeyRing;
        }
        if ( KmsId != null ) {
            this.KmsId = KmsId;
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
        //      C# -> GcpKmsLocation? Location
        // GraphQL -> location: GcpKmsLocation (enum)
        if (this.Location != null) {
            if (conf.Flat) {
                s += conf.Prefix + "location\n" ;
            } else {
                s += ind + "location\n" ;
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
        //      C# -> System.String? CloudAccountId
        // GraphQL -> cloudAccountId: String (scalar)
        if (this.CloudAccountId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "cloudAccountId\n" ;
            } else {
                s += ind + "cloudAccountId\n" ;
            }
        }
        //      C# -> System.String? DisplayLocationName
        // GraphQL -> displayLocationName: String! (scalar)
        if (this.DisplayLocationName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "displayLocationName\n" ;
            } else {
                s += ind + "displayLocationName\n" ;
            }
        }
        //      C# -> System.String? KeyRing
        // GraphQL -> keyRing: String! (scalar)
        if (this.KeyRing != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyRing\n" ;
            } else {
                s += ind + "keyRing\n" ;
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
        //      C# -> GcpKmsLocation? Location
        // GraphQL -> location: GcpKmsLocation (enum)
        if (ec.Includes("location",true))
        {
            if(this.Location == null) {

                this.Location = new GcpKmsLocation();

            } else {


            }
        }
        else if (this.Location != null && ec.Excludes("location",true))
        {
            this.Location = null;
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
        //      C# -> System.String? DisplayLocationName
        // GraphQL -> displayLocationName: String! (scalar)
        if (ec.Includes("displayLocationName",true))
        {
            if(this.DisplayLocationName == null) {

                this.DisplayLocationName = "FETCH";

            } else {


            }
        }
        else if (this.DisplayLocationName != null && ec.Excludes("displayLocationName",true))
        {
            this.DisplayLocationName = null;
        }
        //      C# -> System.String? KeyRing
        // GraphQL -> keyRing: String! (scalar)
        if (ec.Includes("keyRing",true))
        {
            if(this.KeyRing == null) {

                this.KeyRing = "FETCH";

            } else {


            }
        }
        else if (this.KeyRing != null && ec.Excludes("keyRing",true))
        {
            this.KeyRing = null;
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
    }


    #endregion

    } // class GcpKmsInfo
    
    #endregion

    public static class ListGcpKmsInfoExtensions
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
            this List<GcpKmsInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpKmsInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpKmsInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpKmsInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpKmsInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types