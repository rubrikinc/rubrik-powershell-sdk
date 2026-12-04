// CnpArchivalLocationEncryptionDetails.cs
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
    #region CnpArchivalLocationEncryptionDetails
    public class CnpArchivalLocationEncryptionDetails: BaseType
    {
        #region members

        //      C# -> System.String? ArchivalLocationId
        // GraphQL -> archivalLocationId: String! (scalar)
        [JsonProperty("archivalLocationId")]
        public System.String? ArchivalLocationId { get; set; }

        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        [JsonProperty("region")]
        public System.String? Region { get; set; }

        //      C# -> CnpArchivalLocationEncryptionJobsSummary? EncryptionJobsSummary
        // GraphQL -> encryptionJobsSummary: CnpArchivalLocationEncryptionJobsSummary (type)
        [JsonProperty("encryptionJobsSummary")]
        public CnpArchivalLocationEncryptionJobsSummary? EncryptionJobsSummary { get; set; }

        //      C# -> KeyVaultKeyIdentifierWithKmsName? KmsKey
        // GraphQL -> kmsKey: KeyVaultKeyIdentifierWithKmsName (type)
        [JsonProperty("kmsKey")]
        public KeyVaultKeyIdentifierWithKmsName? KmsKey { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "CnpArchivalLocationEncryptionDetails";
    }

    public CnpArchivalLocationEncryptionDetails Set(
        System.String? ArchivalLocationId = null,
        System.String? Region = null,
        CnpArchivalLocationEncryptionJobsSummary? EncryptionJobsSummary = null,
        KeyVaultKeyIdentifierWithKmsName? KmsKey = null
    ) 
    {
        if ( ArchivalLocationId != null ) {
            this.ArchivalLocationId = ArchivalLocationId;
        }
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( EncryptionJobsSummary != null ) {
            this.EncryptionJobsSummary = EncryptionJobsSummary;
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
        //      C# -> System.String? ArchivalLocationId
        // GraphQL -> archivalLocationId: String! (scalar)
        if (this.ArchivalLocationId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "archivalLocationId\n" ;
            } else {
                s += ind + "archivalLocationId\n" ;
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
        //      C# -> CnpArchivalLocationEncryptionJobsSummary? EncryptionJobsSummary
        // GraphQL -> encryptionJobsSummary: CnpArchivalLocationEncryptionJobsSummary (type)
        if (this.EncryptionJobsSummary != null) {
            var fspec = this.EncryptionJobsSummary.AsFieldSpec(conf.Child("encryptionJobsSummary"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "encryptionJobsSummary" + " " + "{\n" + fspec + ind + "}\n" ;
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
        //      C# -> System.String? ArchivalLocationId
        // GraphQL -> archivalLocationId: String! (scalar)
        if (ec.Includes("archivalLocationId",true))
        {
            if(this.ArchivalLocationId == null) {

                this.ArchivalLocationId = "FETCH";

            } else {


            }
        }
        else if (this.ArchivalLocationId != null && ec.Excludes("archivalLocationId",true))
        {
            this.ArchivalLocationId = null;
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
        //      C# -> CnpArchivalLocationEncryptionJobsSummary? EncryptionJobsSummary
        // GraphQL -> encryptionJobsSummary: CnpArchivalLocationEncryptionJobsSummary (type)
        if (ec.Includes("encryptionJobsSummary",false))
        {
            if(this.EncryptionJobsSummary == null) {

                this.EncryptionJobsSummary = new CnpArchivalLocationEncryptionJobsSummary();
                this.EncryptionJobsSummary.ApplyExploratoryFieldSpec(ec.NewChild("encryptionJobsSummary"));

            } else {

                this.EncryptionJobsSummary.ApplyExploratoryFieldSpec(ec.NewChild("encryptionJobsSummary"));

            }
        }
        else if (this.EncryptionJobsSummary != null && ec.Excludes("encryptionJobsSummary",false))
        {
            this.EncryptionJobsSummary = null;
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

    } // class CnpArchivalLocationEncryptionDetails
    
    #endregion

    public static class ListCnpArchivalLocationEncryptionDetailsExtensions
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
            this List<CnpArchivalLocationEncryptionDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<CnpArchivalLocationEncryptionDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<CnpArchivalLocationEncryptionDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new CnpArchivalLocationEncryptionDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<CnpArchivalLocationEncryptionDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types