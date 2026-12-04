// CnpArchivalGroupEncryptionDetails.cs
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
    #region CnpArchivalGroupEncryptionDetails
    public class CnpArchivalGroupEncryptionDetails: BaseType
    {
        #region members

        //      C# -> TargetType? CloudType
        // GraphQL -> cloudType: TargetType! (enum)
        [JsonProperty("cloudType")]
        public TargetType? CloudType { get; set; }

        //      C# -> TargetEncryptionTypeEnum? EncryptionType
        // GraphQL -> encryptionType: TargetEncryptionTypeEnum! (enum)
        [JsonProperty("encryptionType")]
        public TargetEncryptionTypeEnum? EncryptionType { get; set; }

        //      C# -> CloudNativeLocTemplateType? RegionType
        // GraphQL -> regionType: CloudNativeLocTemplateType! (enum)
        [JsonProperty("regionType")]
        public CloudNativeLocTemplateType? RegionType { get; set; }

        //      C# -> ArchivalGroupRekeyStatus? RekeyStatus
        // GraphQL -> rekeyStatus: ArchivalGroupRekeyStatus! (enum)
        [JsonProperty("rekeyStatus")]
        public ArchivalGroupRekeyStatus? RekeyStatus { get; set; }

        //      C# -> CloudAccount? CloudAccount
        // GraphQL -> cloudAccount: CloudAccount (interface)
        [JsonProperty("cloudAccount")]
        public CloudAccount? CloudAccount { get; set; }

        //      C# -> System.String? ArchivalGroupId
        // GraphQL -> archivalGroupId: String! (scalar)
        [JsonProperty("archivalGroupId")]
        public System.String? ArchivalGroupId { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> List<CnpArchivalLocationEncryptionDetails>? ArchivalLocations
        // GraphQL -> archivalLocations: [CnpArchivalLocationEncryptionDetails!]! (type)
        [JsonProperty("archivalLocations")]
        public List<CnpArchivalLocationEncryptionDetails>? ArchivalLocations { get; set; }

        //      C# -> KeyVaultKeyIdentifierWithKmsName? KmsKey
        // GraphQL -> kmsKey: KeyVaultKeyIdentifierWithKmsName (type)
        [JsonProperty("kmsKey")]
        public KeyVaultKeyIdentifierWithKmsName? KmsKey { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "CnpArchivalGroupEncryptionDetails";
    }

    public CnpArchivalGroupEncryptionDetails Set(
        TargetType? CloudType = null,
        TargetEncryptionTypeEnum? EncryptionType = null,
        CloudNativeLocTemplateType? RegionType = null,
        ArchivalGroupRekeyStatus? RekeyStatus = null,
        CloudAccount? CloudAccount = null,
        System.String? ArchivalGroupId = null,
        System.String? Name = null,
        List<CnpArchivalLocationEncryptionDetails>? ArchivalLocations = null,
        KeyVaultKeyIdentifierWithKmsName? KmsKey = null
    ) 
    {
        if ( CloudType != null ) {
            this.CloudType = CloudType;
        }
        if ( EncryptionType != null ) {
            this.EncryptionType = EncryptionType;
        }
        if ( RegionType != null ) {
            this.RegionType = RegionType;
        }
        if ( RekeyStatus != null ) {
            this.RekeyStatus = RekeyStatus;
        }
        if ( CloudAccount != null ) {
            this.CloudAccount = CloudAccount;
        }
        if ( ArchivalGroupId != null ) {
            this.ArchivalGroupId = ArchivalGroupId;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( ArchivalLocations != null ) {
            this.ArchivalLocations = ArchivalLocations;
        }
        if ( KmsKey != null ) {
            this.KmsKey = KmsKey;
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
        //      C# -> TargetType? CloudType
        // GraphQL -> cloudType: TargetType! (enum)
        if (this.CloudType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "cloudType\n" ;
            } else {
                s += ind + "cloudType\n" ;
            }
        }
        //      C# -> TargetEncryptionTypeEnum? EncryptionType
        // GraphQL -> encryptionType: TargetEncryptionTypeEnum! (enum)
        if (this.EncryptionType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "encryptionType\n" ;
            } else {
                s += ind + "encryptionType\n" ;
            }
        }
        //      C# -> CloudNativeLocTemplateType? RegionType
        // GraphQL -> regionType: CloudNativeLocTemplateType! (enum)
        if (this.RegionType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "regionType\n" ;
            } else {
                s += ind + "regionType\n" ;
            }
        }
        //      C# -> ArchivalGroupRekeyStatus? RekeyStatus
        // GraphQL -> rekeyStatus: ArchivalGroupRekeyStatus! (enum)
        if (this.RekeyStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rekeyStatus\n" ;
            } else {
                s += ind + "rekeyStatus\n" ;
            }
        }
        //      C# -> CloudAccount? CloudAccount
        // GraphQL -> cloudAccount: CloudAccount (interface)
        if (this.CloudAccount != null) {
                var fspec = InterfaceHelper.CompositeAsFieldSpec((BaseType)this.CloudAccount, conf.Child("cloudAccount"));
            string trimmedFspec = fspec.Replace(" ", "").Replace("\n", "");
            if(trimmedFspec.Length > 0 && !trimmedFspec.Contains("{}")) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "cloudAccount" + " " + "{\n" + fspec + ind + "}\n";
                }
            }
        }
        //      C# -> System.String? ArchivalGroupId
        // GraphQL -> archivalGroupId: String! (scalar)
        if (this.ArchivalGroupId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "archivalGroupId\n" ;
            } else {
                s += ind + "archivalGroupId\n" ;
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
        //      C# -> List<CnpArchivalLocationEncryptionDetails>? ArchivalLocations
        // GraphQL -> archivalLocations: [CnpArchivalLocationEncryptionDetails!]! (type)
        if (this.ArchivalLocations != null) {
            var fspec = this.ArchivalLocations.AsFieldSpec(conf.Child("archivalLocations"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "archivalLocations" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> KeyVaultKeyIdentifierWithKmsName? KmsKey
        // GraphQL -> kmsKey: KeyVaultKeyIdentifierWithKmsName (type)
        if (this.KmsKey != null) {
            var fspec = this.KmsKey.AsFieldSpec(conf.Child("kmsKey"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "kmsKey" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> TargetType? CloudType
        // GraphQL -> cloudType: TargetType! (enum)
        if (ec.Includes("cloudType",true))
        {
            if(this.CloudType == null) {

                this.CloudType = new TargetType();

            } else {


            }
        }
        else if (this.CloudType != null && ec.Excludes("cloudType",true))
        {
            this.CloudType = null;
        }
        //      C# -> TargetEncryptionTypeEnum? EncryptionType
        // GraphQL -> encryptionType: TargetEncryptionTypeEnum! (enum)
        if (ec.Includes("encryptionType",true))
        {
            if(this.EncryptionType == null) {

                this.EncryptionType = new TargetEncryptionTypeEnum();

            } else {


            }
        }
        else if (this.EncryptionType != null && ec.Excludes("encryptionType",true))
        {
            this.EncryptionType = null;
        }
        //      C# -> CloudNativeLocTemplateType? RegionType
        // GraphQL -> regionType: CloudNativeLocTemplateType! (enum)
        if (ec.Includes("regionType",true))
        {
            if(this.RegionType == null) {

                this.RegionType = new CloudNativeLocTemplateType();

            } else {


            }
        }
        else if (this.RegionType != null && ec.Excludes("regionType",true))
        {
            this.RegionType = null;
        }
        //      C# -> ArchivalGroupRekeyStatus? RekeyStatus
        // GraphQL -> rekeyStatus: ArchivalGroupRekeyStatus! (enum)
        if (ec.Includes("rekeyStatus",true))
        {
            if(this.RekeyStatus == null) {

                this.RekeyStatus = new ArchivalGroupRekeyStatus();

            } else {


            }
        }
        else if (this.RekeyStatus != null && ec.Excludes("rekeyStatus",true))
        {
            this.RekeyStatus = null;
        }
        //      C# -> CloudAccount? CloudAccount
        // GraphQL -> cloudAccount: CloudAccount (interface)
        if (ec.Includes("cloudAccount",false))
        {
            if(this.CloudAccount == null) {

                var impls = new List<CloudAccount>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("cloudAccount"));
                this.CloudAccount = (CloudAccount)InterfaceHelper.MakeCompositeFromList(impls);

            } else {

                // NOT IMPLEMENTED: 
                // adding on to an existing composite object
                var impls = new List<CloudAccount>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("cloudAccount"));
                this.CloudAccount = (CloudAccount)InterfaceHelper.MakeCompositeFromList(impls);

            }
        }
        else if (this.CloudAccount != null && ec.Excludes("cloudAccount",false))
        {
            this.CloudAccount = null;
        }
        //      C# -> System.String? ArchivalGroupId
        // GraphQL -> archivalGroupId: String! (scalar)
        if (ec.Includes("archivalGroupId",true))
        {
            if(this.ArchivalGroupId == null) {

                this.ArchivalGroupId = "FETCH";

            } else {


            }
        }
        else if (this.ArchivalGroupId != null && ec.Excludes("archivalGroupId",true))
        {
            this.ArchivalGroupId = null;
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
        //      C# -> List<CnpArchivalLocationEncryptionDetails>? ArchivalLocations
        // GraphQL -> archivalLocations: [CnpArchivalLocationEncryptionDetails!]! (type)
        if (ec.Includes("archivalLocations",false))
        {
            if(this.ArchivalLocations == null) {

                this.ArchivalLocations = new List<CnpArchivalLocationEncryptionDetails>();
                this.ArchivalLocations.ApplyExploratoryFieldSpec(ec.NewChild("archivalLocations"));

            } else {

                this.ArchivalLocations.ApplyExploratoryFieldSpec(ec.NewChild("archivalLocations"));

            }
        }
        else if (this.ArchivalLocations != null && ec.Excludes("archivalLocations",false))
        {
            this.ArchivalLocations = null;
        }
        //      C# -> KeyVaultKeyIdentifierWithKmsName? KmsKey
        // GraphQL -> kmsKey: KeyVaultKeyIdentifierWithKmsName (type)
        if (ec.Includes("kmsKey",false))
        {
            if(this.KmsKey == null) {

                this.KmsKey = new KeyVaultKeyIdentifierWithKmsName();
                this.KmsKey.ApplyExploratoryFieldSpec(ec.NewChild("kmsKey"));

            } else {

                this.KmsKey.ApplyExploratoryFieldSpec(ec.NewChild("kmsKey"));

            }
        }
        else if (this.KmsKey != null && ec.Excludes("kmsKey",false))
        {
            this.KmsKey = null;
        }
    }


    #endregion

    } // class CnpArchivalGroupEncryptionDetails
    
    #endregion

    public static class ListCnpArchivalGroupEncryptionDetailsExtensions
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
            this List<CnpArchivalGroupEncryptionDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<CnpArchivalGroupEncryptionDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<CnpArchivalGroupEncryptionDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new CnpArchivalGroupEncryptionDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<CnpArchivalGroupEncryptionDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types