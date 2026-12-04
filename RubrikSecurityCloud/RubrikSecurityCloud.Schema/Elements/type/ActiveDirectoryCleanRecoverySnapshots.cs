// ActiveDirectoryCleanRecoverySnapshots.cs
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
    #region ActiveDirectoryCleanRecoverySnapshots
    public class ActiveDirectoryCleanRecoverySnapshots: BaseType
    {
        #region members

        //      C# -> ActiveDirectoryCleanRecoveryConfig? CleanDataPreservation
        // GraphQL -> cleanDataPreservation: ActiveDirectoryCleanRecoveryConfig (type)
        [JsonProperty("cleanDataPreservation")]
        public ActiveDirectoryCleanRecoveryConfig? CleanDataPreservation { get; set; }

        //      C# -> ActiveDirectoryCleanRecoveryConfig? CleanSuccessOptimised
        // GraphQL -> cleanSuccessOptimised: ActiveDirectoryCleanRecoveryConfig (type)
        [JsonProperty("cleanSuccessOptimised")]
        public ActiveDirectoryCleanRecoveryConfig? CleanSuccessOptimised { get; set; }

        //      C# -> ActiveDirectoryCleanRecoveryConfig? RecoverToLatest
        // GraphQL -> recoverToLatest: ActiveDirectoryCleanRecoveryConfig (type)
        [JsonProperty("recoverToLatest")]
        public ActiveDirectoryCleanRecoveryConfig? RecoverToLatest { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectoryCleanRecoverySnapshots";
    }

    public ActiveDirectoryCleanRecoverySnapshots Set(
        ActiveDirectoryCleanRecoveryConfig? CleanDataPreservation = null,
        ActiveDirectoryCleanRecoveryConfig? CleanSuccessOptimised = null,
        ActiveDirectoryCleanRecoveryConfig? RecoverToLatest = null
    ) 
    {
        if ( CleanDataPreservation != null ) {
            this.CleanDataPreservation = CleanDataPreservation;
        }
        if ( CleanSuccessOptimised != null ) {
            this.CleanSuccessOptimised = CleanSuccessOptimised;
        }
        if ( RecoverToLatest != null ) {
            this.RecoverToLatest = RecoverToLatest;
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
        //      C# -> ActiveDirectoryCleanRecoveryConfig? CleanDataPreservation
        // GraphQL -> cleanDataPreservation: ActiveDirectoryCleanRecoveryConfig (type)
        if (this.CleanDataPreservation != null) {
            var fspec = this.CleanDataPreservation.AsFieldSpec(conf.Child("cleanDataPreservation"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "cleanDataPreservation" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectoryCleanRecoveryConfig? CleanSuccessOptimised
        // GraphQL -> cleanSuccessOptimised: ActiveDirectoryCleanRecoveryConfig (type)
        if (this.CleanSuccessOptimised != null) {
            var fspec = this.CleanSuccessOptimised.AsFieldSpec(conf.Child("cleanSuccessOptimised"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "cleanSuccessOptimised" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectoryCleanRecoveryConfig? RecoverToLatest
        // GraphQL -> recoverToLatest: ActiveDirectoryCleanRecoveryConfig (type)
        if (this.RecoverToLatest != null) {
            var fspec = this.RecoverToLatest.AsFieldSpec(conf.Child("recoverToLatest"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "recoverToLatest" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ActiveDirectoryCleanRecoveryConfig? CleanDataPreservation
        // GraphQL -> cleanDataPreservation: ActiveDirectoryCleanRecoveryConfig (type)
        if (ec.Includes("cleanDataPreservation",false))
        {
            if(this.CleanDataPreservation == null) {

                this.CleanDataPreservation = new ActiveDirectoryCleanRecoveryConfig();
                this.CleanDataPreservation.ApplyExploratoryFieldSpec(ec.NewChild("cleanDataPreservation"));

            } else {

                this.CleanDataPreservation.ApplyExploratoryFieldSpec(ec.NewChild("cleanDataPreservation"));

            }
        }
        else if (this.CleanDataPreservation != null && ec.Excludes("cleanDataPreservation",false))
        {
            this.CleanDataPreservation = null;
        }
        //      C# -> ActiveDirectoryCleanRecoveryConfig? CleanSuccessOptimised
        // GraphQL -> cleanSuccessOptimised: ActiveDirectoryCleanRecoveryConfig (type)
        if (ec.Includes("cleanSuccessOptimised",false))
        {
            if(this.CleanSuccessOptimised == null) {

                this.CleanSuccessOptimised = new ActiveDirectoryCleanRecoveryConfig();
                this.CleanSuccessOptimised.ApplyExploratoryFieldSpec(ec.NewChild("cleanSuccessOptimised"));

            } else {

                this.CleanSuccessOptimised.ApplyExploratoryFieldSpec(ec.NewChild("cleanSuccessOptimised"));

            }
        }
        else if (this.CleanSuccessOptimised != null && ec.Excludes("cleanSuccessOptimised",false))
        {
            this.CleanSuccessOptimised = null;
        }
        //      C# -> ActiveDirectoryCleanRecoveryConfig? RecoverToLatest
        // GraphQL -> recoverToLatest: ActiveDirectoryCleanRecoveryConfig (type)
        if (ec.Includes("recoverToLatest",false))
        {
            if(this.RecoverToLatest == null) {

                this.RecoverToLatest = new ActiveDirectoryCleanRecoveryConfig();
                this.RecoverToLatest.ApplyExploratoryFieldSpec(ec.NewChild("recoverToLatest"));

            } else {

                this.RecoverToLatest.ApplyExploratoryFieldSpec(ec.NewChild("recoverToLatest"));

            }
        }
        else if (this.RecoverToLatest != null && ec.Excludes("recoverToLatest",false))
        {
            this.RecoverToLatest = null;
        }
    }


    #endregion

    } // class ActiveDirectoryCleanRecoverySnapshots
    
    #endregion

    public static class ListActiveDirectoryCleanRecoverySnapshotsExtensions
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
            this List<ActiveDirectoryCleanRecoverySnapshots> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectoryCleanRecoverySnapshots> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectoryCleanRecoverySnapshots> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectoryCleanRecoverySnapshots());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectoryCleanRecoverySnapshots> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types