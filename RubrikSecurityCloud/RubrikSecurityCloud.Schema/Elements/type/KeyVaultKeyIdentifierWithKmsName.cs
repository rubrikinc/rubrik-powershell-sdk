// KeyVaultKeyIdentifierWithKmsName.cs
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
    #region KeyVaultKeyIdentifierWithKmsName
    public class KeyVaultKeyIdentifierWithKmsName: BaseType
    {
        #region members

        //      C# -> KmsType? KmsType
        // GraphQL -> kmsType: KmsType! (enum)
        [JsonProperty("kmsType")]
        public KmsType? KmsType { get; set; }

        //      C# -> System.String? KeyVaultId
        // GraphQL -> keyVaultId: String! (scalar)
        [JsonProperty("keyVaultId")]
        public System.String? KeyVaultId { get; set; }

        //      C# -> System.String? KeyVaultName
        // GraphQL -> keyVaultName: String! (scalar)
        [JsonProperty("keyVaultName")]
        public System.String? KeyVaultName { get; set; }

        //      C# -> KeyVaultKeyDetails? Key
        // GraphQL -> key: KeyVaultKeyDetails (type)
        [JsonProperty("key")]
        public KeyVaultKeyDetails? Key { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "KeyVaultKeyIdentifierWithKmsName";
    }

    public KeyVaultKeyIdentifierWithKmsName Set(
        KmsType? KmsType = null,
        System.String? KeyVaultId = null,
        System.String? KeyVaultName = null,
        KeyVaultKeyDetails? Key = null
    ) 
    {
        if ( KmsType != null ) {
            this.KmsType = KmsType;
        }
        if ( KeyVaultId != null ) {
            this.KeyVaultId = KeyVaultId;
        }
        if ( KeyVaultName != null ) {
            this.KeyVaultName = KeyVaultName;
        }
        if ( Key != null ) {
            this.Key = Key;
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
        //      C# -> KmsType? KmsType
        // GraphQL -> kmsType: KmsType! (enum)
        if (this.KmsType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsType\n" ;
            } else {
                s += ind + "kmsType\n" ;
            }
        }
        //      C# -> System.String? KeyVaultId
        // GraphQL -> keyVaultId: String! (scalar)
        if (this.KeyVaultId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyVaultId\n" ;
            } else {
                s += ind + "keyVaultId\n" ;
            }
        }
        //      C# -> System.String? KeyVaultName
        // GraphQL -> keyVaultName: String! (scalar)
        if (this.KeyVaultName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyVaultName\n" ;
            } else {
                s += ind + "keyVaultName\n" ;
            }
        }
        //      C# -> KeyVaultKeyDetails? Key
        // GraphQL -> key: KeyVaultKeyDetails (type)
        if (this.Key != null) {
            var fspec = this.Key.AsFieldSpec(conf.Child("key"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "key" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> KmsType? KmsType
        // GraphQL -> kmsType: KmsType! (enum)
        if (ec.Includes("kmsType",true))
        {
            if(this.KmsType == null) {

                this.KmsType = new KmsType();

            } else {


            }
        }
        else if (this.KmsType != null && ec.Excludes("kmsType",true))
        {
            this.KmsType = null;
        }
        //      C# -> System.String? KeyVaultId
        // GraphQL -> keyVaultId: String! (scalar)
        if (ec.Includes("keyVaultId",true))
        {
            if(this.KeyVaultId == null) {

                this.KeyVaultId = "FETCH";

            } else {


            }
        }
        else if (this.KeyVaultId != null && ec.Excludes("keyVaultId",true))
        {
            this.KeyVaultId = null;
        }
        //      C# -> System.String? KeyVaultName
        // GraphQL -> keyVaultName: String! (scalar)
        if (ec.Includes("keyVaultName",true))
        {
            if(this.KeyVaultName == null) {

                this.KeyVaultName = "FETCH";

            } else {


            }
        }
        else if (this.KeyVaultName != null && ec.Excludes("keyVaultName",true))
        {
            this.KeyVaultName = null;
        }
        //      C# -> KeyVaultKeyDetails? Key
        // GraphQL -> key: KeyVaultKeyDetails (type)
        if (ec.Includes("key",false))
        {
            if(this.Key == null) {

                this.Key = new KeyVaultKeyDetails();
                this.Key.ApplyExploratoryFieldSpec(ec.NewChild("key"));

            } else {

                this.Key.ApplyExploratoryFieldSpec(ec.NewChild("key"));

            }
        }
        else if (this.Key != null && ec.Excludes("key",false))
        {
            this.Key = null;
        }
    }


    #endregion

    } // class KeyVaultKeyIdentifierWithKmsName
    
    #endregion

    public static class ListKeyVaultKeyIdentifierWithKmsNameExtensions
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
            this List<KeyVaultKeyIdentifierWithKmsName> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<KeyVaultKeyIdentifierWithKmsName> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<KeyVaultKeyIdentifierWithKmsName> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new KeyVaultKeyIdentifierWithKmsName());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<KeyVaultKeyIdentifierWithKmsName> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types