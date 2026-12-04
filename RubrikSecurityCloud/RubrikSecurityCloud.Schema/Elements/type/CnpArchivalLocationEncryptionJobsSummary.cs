// CnpArchivalLocationEncryptionJobsSummary.cs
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
    #region CnpArchivalLocationEncryptionJobsSummary
    public class CnpArchivalLocationEncryptionJobsSummary: BaseType
    {
        #region members

        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastKeyRotationStatus
        // GraphQL -> lastKeyRotationStatus: CnpArchivalLocationEncryptionJobInfo (type)
        [JsonProperty("lastKeyRotationStatus")]
        public CnpArchivalLocationEncryptionJobInfo? LastKeyRotationStatus { get; set; }

        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastMasterKeyRekeyStatus
        // GraphQL -> lastMasterKeyRekeyStatus: CnpArchivalLocationEncryptionJobInfo (type)
        [JsonProperty("lastMasterKeyRekeyStatus")]
        public CnpArchivalLocationEncryptionJobInfo? LastMasterKeyRekeyStatus { get; set; }

        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastRootKekRekeyStatus
        // GraphQL -> lastRootKekRekeyStatus: CnpArchivalLocationEncryptionJobInfo (type)
        [JsonProperty("lastRootKekRekeyStatus")]
        public CnpArchivalLocationEncryptionJobInfo? LastRootKekRekeyStatus { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "CnpArchivalLocationEncryptionJobsSummary";
    }

    public CnpArchivalLocationEncryptionJobsSummary Set(
        CnpArchivalLocationEncryptionJobInfo? LastKeyRotationStatus = null,
        CnpArchivalLocationEncryptionJobInfo? LastMasterKeyRekeyStatus = null,
        CnpArchivalLocationEncryptionJobInfo? LastRootKekRekeyStatus = null
    ) 
    {
        if ( LastKeyRotationStatus != null ) {
            this.LastKeyRotationStatus = LastKeyRotationStatus;
        }
        if ( LastMasterKeyRekeyStatus != null ) {
            this.LastMasterKeyRekeyStatus = LastMasterKeyRekeyStatus;
        }
        if ( LastRootKekRekeyStatus != null ) {
            this.LastRootKekRekeyStatus = LastRootKekRekeyStatus;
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
        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastKeyRotationStatus
        // GraphQL -> lastKeyRotationStatus: CnpArchivalLocationEncryptionJobInfo (type)
        if (this.LastKeyRotationStatus != null) {
            var fspec = this.LastKeyRotationStatus.AsFieldSpec(conf.Child("lastKeyRotationStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "lastKeyRotationStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastMasterKeyRekeyStatus
        // GraphQL -> lastMasterKeyRekeyStatus: CnpArchivalLocationEncryptionJobInfo (type)
        if (this.LastMasterKeyRekeyStatus != null) {
            var fspec = this.LastMasterKeyRekeyStatus.AsFieldSpec(conf.Child("lastMasterKeyRekeyStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "lastMasterKeyRekeyStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastRootKekRekeyStatus
        // GraphQL -> lastRootKekRekeyStatus: CnpArchivalLocationEncryptionJobInfo (type)
        if (this.LastRootKekRekeyStatus != null) {
            var fspec = this.LastRootKekRekeyStatus.AsFieldSpec(conf.Child("lastRootKekRekeyStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "lastRootKekRekeyStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastKeyRotationStatus
        // GraphQL -> lastKeyRotationStatus: CnpArchivalLocationEncryptionJobInfo (type)
        if (ec.Includes("lastKeyRotationStatus",false))
        {
            if(this.LastKeyRotationStatus == null) {

                this.LastKeyRotationStatus = new CnpArchivalLocationEncryptionJobInfo();
                this.LastKeyRotationStatus.ApplyExploratoryFieldSpec(ec.NewChild("lastKeyRotationStatus"));

            } else {

                this.LastKeyRotationStatus.ApplyExploratoryFieldSpec(ec.NewChild("lastKeyRotationStatus"));

            }
        }
        else if (this.LastKeyRotationStatus != null && ec.Excludes("lastKeyRotationStatus",false))
        {
            this.LastKeyRotationStatus = null;
        }
        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastMasterKeyRekeyStatus
        // GraphQL -> lastMasterKeyRekeyStatus: CnpArchivalLocationEncryptionJobInfo (type)
        if (ec.Includes("lastMasterKeyRekeyStatus",false))
        {
            if(this.LastMasterKeyRekeyStatus == null) {

                this.LastMasterKeyRekeyStatus = new CnpArchivalLocationEncryptionJobInfo();
                this.LastMasterKeyRekeyStatus.ApplyExploratoryFieldSpec(ec.NewChild("lastMasterKeyRekeyStatus"));

            } else {

                this.LastMasterKeyRekeyStatus.ApplyExploratoryFieldSpec(ec.NewChild("lastMasterKeyRekeyStatus"));

            }
        }
        else if (this.LastMasterKeyRekeyStatus != null && ec.Excludes("lastMasterKeyRekeyStatus",false))
        {
            this.LastMasterKeyRekeyStatus = null;
        }
        //      C# -> CnpArchivalLocationEncryptionJobInfo? LastRootKekRekeyStatus
        // GraphQL -> lastRootKekRekeyStatus: CnpArchivalLocationEncryptionJobInfo (type)
        if (ec.Includes("lastRootKekRekeyStatus",false))
        {
            if(this.LastRootKekRekeyStatus == null) {

                this.LastRootKekRekeyStatus = new CnpArchivalLocationEncryptionJobInfo();
                this.LastRootKekRekeyStatus.ApplyExploratoryFieldSpec(ec.NewChild("lastRootKekRekeyStatus"));

            } else {

                this.LastRootKekRekeyStatus.ApplyExploratoryFieldSpec(ec.NewChild("lastRootKekRekeyStatus"));

            }
        }
        else if (this.LastRootKekRekeyStatus != null && ec.Excludes("lastRootKekRekeyStatus",false))
        {
            this.LastRootKekRekeyStatus = null;
        }
    }


    #endregion

    } // class CnpArchivalLocationEncryptionJobsSummary
    
    #endregion

    public static class ListCnpArchivalLocationEncryptionJobsSummaryExtensions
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
            this List<CnpArchivalLocationEncryptionJobsSummary> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<CnpArchivalLocationEncryptionJobsSummary> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<CnpArchivalLocationEncryptionJobsSummary> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new CnpArchivalLocationEncryptionJobsSummary());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<CnpArchivalLocationEncryptionJobsSummary> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types