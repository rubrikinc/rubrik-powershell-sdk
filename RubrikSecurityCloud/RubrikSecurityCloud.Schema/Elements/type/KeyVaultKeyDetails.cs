// KeyVaultKeyDetails.cs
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
    #region KeyVaultKeyDetails
    public class KeyVaultKeyDetails: BaseType
    {
        #region members

        //      C# -> AzureKeyVaultKeyDetails? AkvKey
        // GraphQL -> akvKey: AzureKeyVaultKeyDetails (type)
        [JsonProperty("akvKey")]
        public AzureKeyVaultKeyDetails? AkvKey { get; set; }

        //      C# -> AwsKmsKeyDetails? AwsKmsKey
        // GraphQL -> awsKmsKey: AwsKmsKeyDetails (type)
        [JsonProperty("awsKmsKey")]
        public AwsKmsKeyDetails? AwsKmsKey { get; set; }

        //      C# -> GcpKmsKeyDetails? GcpKmsKey
        // GraphQL -> gcpKmsKey: GcpKmsKeyDetails (type)
        [JsonProperty("gcpKmsKey")]
        public GcpKmsKeyDetails? GcpKmsKey { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "KeyVaultKeyDetails";
    }

    public KeyVaultKeyDetails Set(
        AzureKeyVaultKeyDetails? AkvKey = null,
        AwsKmsKeyDetails? AwsKmsKey = null,
        GcpKmsKeyDetails? GcpKmsKey = null
    ) 
    {
        if ( AkvKey != null ) {
            this.AkvKey = AkvKey;
        }
        if ( AwsKmsKey != null ) {
            this.AwsKmsKey = AwsKmsKey;
        }
        if ( GcpKmsKey != null ) {
            this.GcpKmsKey = GcpKmsKey;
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
        //      C# -> AzureKeyVaultKeyDetails? AkvKey
        // GraphQL -> akvKey: AzureKeyVaultKeyDetails (type)
        if (this.AkvKey != null) {
            var fspec = this.AkvKey.AsFieldSpec(conf.Child("akvKey"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "akvKey" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AwsKmsKeyDetails? AwsKmsKey
        // GraphQL -> awsKmsKey: AwsKmsKeyDetails (type)
        if (this.AwsKmsKey != null) {
            var fspec = this.AwsKmsKey.AsFieldSpec(conf.Child("awsKmsKey"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "awsKmsKey" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> GcpKmsKeyDetails? GcpKmsKey
        // GraphQL -> gcpKmsKey: GcpKmsKeyDetails (type)
        if (this.GcpKmsKey != null) {
            var fspec = this.GcpKmsKey.AsFieldSpec(conf.Child("gcpKmsKey"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "gcpKmsKey" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AzureKeyVaultKeyDetails? AkvKey
        // GraphQL -> akvKey: AzureKeyVaultKeyDetails (type)
        if (ec.Includes("akvKey",false))
        {
            if(this.AkvKey == null) {

                this.AkvKey = new AzureKeyVaultKeyDetails();
                this.AkvKey.ApplyExploratoryFieldSpec(ec.NewChild("akvKey"));

            } else {

                this.AkvKey.ApplyExploratoryFieldSpec(ec.NewChild("akvKey"));

            }
        }
        else if (this.AkvKey != null && ec.Excludes("akvKey",false))
        {
            this.AkvKey = null;
        }
        //      C# -> AwsKmsKeyDetails? AwsKmsKey
        // GraphQL -> awsKmsKey: AwsKmsKeyDetails (type)
        if (ec.Includes("awsKmsKey",false))
        {
            if(this.AwsKmsKey == null) {

                this.AwsKmsKey = new AwsKmsKeyDetails();
                this.AwsKmsKey.ApplyExploratoryFieldSpec(ec.NewChild("awsKmsKey"));

            } else {

                this.AwsKmsKey.ApplyExploratoryFieldSpec(ec.NewChild("awsKmsKey"));

            }
        }
        else if (this.AwsKmsKey != null && ec.Excludes("awsKmsKey",false))
        {
            this.AwsKmsKey = null;
        }
        //      C# -> GcpKmsKeyDetails? GcpKmsKey
        // GraphQL -> gcpKmsKey: GcpKmsKeyDetails (type)
        if (ec.Includes("gcpKmsKey",false))
        {
            if(this.GcpKmsKey == null) {

                this.GcpKmsKey = new GcpKmsKeyDetails();
                this.GcpKmsKey.ApplyExploratoryFieldSpec(ec.NewChild("gcpKmsKey"));

            } else {

                this.GcpKmsKey.ApplyExploratoryFieldSpec(ec.NewChild("gcpKmsKey"));

            }
        }
        else if (this.GcpKmsKey != null && ec.Excludes("gcpKmsKey",false))
        {
            this.GcpKmsKey = null;
        }
    }


    #endregion

    } // class KeyVaultKeyDetails
    
    #endregion

    public static class ListKeyVaultKeyDetailsExtensions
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
            this List<KeyVaultKeyDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<KeyVaultKeyDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<KeyVaultKeyDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new KeyVaultKeyDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<KeyVaultKeyDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types