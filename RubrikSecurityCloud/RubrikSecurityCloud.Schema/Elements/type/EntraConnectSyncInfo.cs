// EntraConnectSyncInfo.cs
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
    #region EntraConnectSyncInfo
    public class EntraConnectSyncInfo: BaseType
    {
        #region members

        //      C# -> System.String? EcVersion
        // GraphQL -> ecVersion: String (scalar)
        [JsonProperty("ecVersion")]
        public System.String? EcVersion { get; set; }

        //      C# -> System.Boolean? IsStagingMode
        // GraphQL -> isStagingMode: Boolean (scalar)
        [JsonProperty("isStagingMode")]
        public System.Boolean? IsStagingMode { get; set; }

        //      C# -> System.Boolean? IsSyncCycleEnabled
        // GraphQL -> isSyncCycleEnabled: Boolean (scalar)
        [JsonProperty("isSyncCycleEnabled")]
        public System.Boolean? IsSyncCycleEnabled { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "EntraConnectSyncInfo";
    }

    public EntraConnectSyncInfo Set(
        System.String? EcVersion = null,
        System.Boolean? IsStagingMode = null,
        System.Boolean? IsSyncCycleEnabled = null
    ) 
    {
        if ( EcVersion != null ) {
            this.EcVersion = EcVersion;
        }
        if ( IsStagingMode != null ) {
            this.IsStagingMode = IsStagingMode;
        }
        if ( IsSyncCycleEnabled != null ) {
            this.IsSyncCycleEnabled = IsSyncCycleEnabled;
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
        //      C# -> System.String? EcVersion
        // GraphQL -> ecVersion: String (scalar)
        if (this.EcVersion != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ecVersion\n" ;
            } else {
                s += ind + "ecVersion\n" ;
            }
        }
        //      C# -> System.Boolean? IsStagingMode
        // GraphQL -> isStagingMode: Boolean (scalar)
        if (this.IsStagingMode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isStagingMode\n" ;
            } else {
                s += ind + "isStagingMode\n" ;
            }
        }
        //      C# -> System.Boolean? IsSyncCycleEnabled
        // GraphQL -> isSyncCycleEnabled: Boolean (scalar)
        if (this.IsSyncCycleEnabled != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isSyncCycleEnabled\n" ;
            } else {
                s += ind + "isSyncCycleEnabled\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? EcVersion
        // GraphQL -> ecVersion: String (scalar)
        if (ec.Includes("ecVersion",true))
        {
            if(this.EcVersion == null) {

                this.EcVersion = "FETCH";

            } else {


            }
        }
        else if (this.EcVersion != null && ec.Excludes("ecVersion",true))
        {
            this.EcVersion = null;
        }
        //      C# -> System.Boolean? IsStagingMode
        // GraphQL -> isStagingMode: Boolean (scalar)
        if (ec.Includes("isStagingMode",true))
        {
            if(this.IsStagingMode == null) {

                this.IsStagingMode = true;

            } else {


            }
        }
        else if (this.IsStagingMode != null && ec.Excludes("isStagingMode",true))
        {
            this.IsStagingMode = null;
        }
        //      C# -> System.Boolean? IsSyncCycleEnabled
        // GraphQL -> isSyncCycleEnabled: Boolean (scalar)
        if (ec.Includes("isSyncCycleEnabled",true))
        {
            if(this.IsSyncCycleEnabled == null) {

                this.IsSyncCycleEnabled = true;

            } else {


            }
        }
        else if (this.IsSyncCycleEnabled != null && ec.Excludes("isSyncCycleEnabled",true))
        {
            this.IsSyncCycleEnabled = null;
        }
    }


    #endregion

    } // class EntraConnectSyncInfo
    
    #endregion

    public static class ListEntraConnectSyncInfoExtensions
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
            this List<EntraConnectSyncInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<EntraConnectSyncInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<EntraConnectSyncInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new EntraConnectSyncInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<EntraConnectSyncInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types