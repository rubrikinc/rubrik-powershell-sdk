// ArchivalLocationAwsKmsAssignmentInfo.cs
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
    #region ArchivalLocationAwsKmsAssignmentInfo
 
    public class ArchivalLocationAwsKmsAssignmentInfo: BaseType, ArchivalLocationKeyVaultAssignmentInfo
    {
        #region members

        //      C# -> System.String? KeyId
        // GraphQL -> keyId: String! (scalar)
        [JsonProperty("keyId")]
        public System.String? KeyId { get; set; }

        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: String! (scalar)
        [JsonProperty("kmsKeyVaultId")]
        public System.String? KmsKeyVaultId { get; set; }

        //      C# -> System.String? KmsKeyVaultName
        // GraphQL -> kmsKeyVaultName: String! (scalar)
        [JsonProperty("kmsKeyVaultName")]
        public System.String? KmsKeyVaultName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ArchivalLocationAwsKmsAssignmentInfo";
    }

    public ArchivalLocationAwsKmsAssignmentInfo Set(
        System.String? KeyId = null,
        System.String? KmsKeyVaultId = null,
        System.String? KmsKeyVaultName = null
    ) 
    {
        if ( KeyId != null ) {
            this.KeyId = KeyId;
        }
        if ( KmsKeyVaultId != null ) {
            this.KmsKeyVaultId = KmsKeyVaultId;
        }
        if ( KmsKeyVaultName != null ) {
            this.KmsKeyVaultName = KmsKeyVaultName;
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
        //      C# -> System.String? KeyId
        // GraphQL -> keyId: String! (scalar)
        if (this.KeyId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyId\n" ;
            } else {
                s += ind + "keyId\n" ;
            }
        }
        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: String! (scalar)
        if (this.KmsKeyVaultId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsKeyVaultId\n" ;
            } else {
                s += ind + "kmsKeyVaultId\n" ;
            }
        }
        //      C# -> System.String? KmsKeyVaultName
        // GraphQL -> kmsKeyVaultName: String! (scalar)
        if (this.KmsKeyVaultName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsKeyVaultName\n" ;
            } else {
                s += ind + "kmsKeyVaultName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? KeyId
        // GraphQL -> keyId: String! (scalar)
        if (ec.Includes("keyId",true))
        {
            if(this.KeyId == null) {

                this.KeyId = "FETCH";

            } else {


            }
        }
        else if (this.KeyId != null && ec.Excludes("keyId",true))
        {
            this.KeyId = null;
        }
        //      C# -> System.String? KmsKeyVaultId
        // GraphQL -> kmsKeyVaultId: String! (scalar)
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
        //      C# -> System.String? KmsKeyVaultName
        // GraphQL -> kmsKeyVaultName: String! (scalar)
        if (ec.Includes("kmsKeyVaultName",true))
        {
            if(this.KmsKeyVaultName == null) {

                this.KmsKeyVaultName = "FETCH";

            } else {


            }
        }
        else if (this.KmsKeyVaultName != null && ec.Excludes("kmsKeyVaultName",true))
        {
            this.KmsKeyVaultName = null;
        }
    }


    #endregion

    } // class ArchivalLocationAwsKmsAssignmentInfo
    
    #endregion

    public static class ListArchivalLocationAwsKmsAssignmentInfoExtensions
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
            this List<ArchivalLocationAwsKmsAssignmentInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ArchivalLocationAwsKmsAssignmentInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ArchivalLocationAwsKmsAssignmentInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ArchivalLocationAwsKmsAssignmentInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ArchivalLocationAwsKmsAssignmentInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types