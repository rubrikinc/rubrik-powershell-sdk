// ActiveDirectorySnapshotComparisonJobSummary.cs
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
    #region ActiveDirectorySnapshotComparisonJobSummary
    public class ActiveDirectorySnapshotComparisonJobSummary: BaseType
    {
        #region members

        //      C# -> System.Int64? AddedCount
        // GraphQL -> addedCount: Long! (scalar)
        [JsonProperty("addedCount")]
        public System.Int64? AddedCount { get; set; }

        //      C# -> System.Int64? DeletedCount
        // GraphQL -> deletedCount: Long! (scalar)
        [JsonProperty("deletedCount")]
        public System.Int64? DeletedCount { get; set; }

        //      C# -> System.Int64? ModifiedCount
        // GraphQL -> modifiedCount: Long! (scalar)
        [JsonProperty("modifiedCount")]
        public System.Int64? ModifiedCount { get; set; }

        //      C# -> System.Int64? MovedCount
        // GraphQL -> movedCount: Long! (scalar)
        [JsonProperty("movedCount")]
        public System.Int64? MovedCount { get; set; }

        //      C# -> System.Int64? TotalChanges
        // GraphQL -> totalChanges: Long! (scalar)
        [JsonProperty("totalChanges")]
        public System.Int64? TotalChanges { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectorySnapshotComparisonJobSummary";
    }

    public ActiveDirectorySnapshotComparisonJobSummary Set(
        System.Int64? AddedCount = null,
        System.Int64? DeletedCount = null,
        System.Int64? ModifiedCount = null,
        System.Int64? MovedCount = null,
        System.Int64? TotalChanges = null
    ) 
    {
        if ( AddedCount != null ) {
            this.AddedCount = AddedCount;
        }
        if ( DeletedCount != null ) {
            this.DeletedCount = DeletedCount;
        }
        if ( ModifiedCount != null ) {
            this.ModifiedCount = ModifiedCount;
        }
        if ( MovedCount != null ) {
            this.MovedCount = MovedCount;
        }
        if ( TotalChanges != null ) {
            this.TotalChanges = TotalChanges;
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
        //      C# -> System.Int64? AddedCount
        // GraphQL -> addedCount: Long! (scalar)
        if (this.AddedCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "addedCount\n" ;
            } else {
                s += ind + "addedCount\n" ;
            }
        }
        //      C# -> System.Int64? DeletedCount
        // GraphQL -> deletedCount: Long! (scalar)
        if (this.DeletedCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deletedCount\n" ;
            } else {
                s += ind + "deletedCount\n" ;
            }
        }
        //      C# -> System.Int64? ModifiedCount
        // GraphQL -> modifiedCount: Long! (scalar)
        if (this.ModifiedCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "modifiedCount\n" ;
            } else {
                s += ind + "modifiedCount\n" ;
            }
        }
        //      C# -> System.Int64? MovedCount
        // GraphQL -> movedCount: Long! (scalar)
        if (this.MovedCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "movedCount\n" ;
            } else {
                s += ind + "movedCount\n" ;
            }
        }
        //      C# -> System.Int64? TotalChanges
        // GraphQL -> totalChanges: Long! (scalar)
        if (this.TotalChanges != null) {
            if (conf.Flat) {
                s += conf.Prefix + "totalChanges\n" ;
            } else {
                s += ind + "totalChanges\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int64? AddedCount
        // GraphQL -> addedCount: Long! (scalar)
        if (ec.Includes("addedCount",true))
        {
            if(this.AddedCount == null) {

                this.AddedCount = new System.Int64();

            } else {


            }
        }
        else if (this.AddedCount != null && ec.Excludes("addedCount",true))
        {
            this.AddedCount = null;
        }
        //      C# -> System.Int64? DeletedCount
        // GraphQL -> deletedCount: Long! (scalar)
        if (ec.Includes("deletedCount",true))
        {
            if(this.DeletedCount == null) {

                this.DeletedCount = new System.Int64();

            } else {


            }
        }
        else if (this.DeletedCount != null && ec.Excludes("deletedCount",true))
        {
            this.DeletedCount = null;
        }
        //      C# -> System.Int64? ModifiedCount
        // GraphQL -> modifiedCount: Long! (scalar)
        if (ec.Includes("modifiedCount",true))
        {
            if(this.ModifiedCount == null) {

                this.ModifiedCount = new System.Int64();

            } else {


            }
        }
        else if (this.ModifiedCount != null && ec.Excludes("modifiedCount",true))
        {
            this.ModifiedCount = null;
        }
        //      C# -> System.Int64? MovedCount
        // GraphQL -> movedCount: Long! (scalar)
        if (ec.Includes("movedCount",true))
        {
            if(this.MovedCount == null) {

                this.MovedCount = new System.Int64();

            } else {


            }
        }
        else if (this.MovedCount != null && ec.Excludes("movedCount",true))
        {
            this.MovedCount = null;
        }
        //      C# -> System.Int64? TotalChanges
        // GraphQL -> totalChanges: Long! (scalar)
        if (ec.Includes("totalChanges",true))
        {
            if(this.TotalChanges == null) {

                this.TotalChanges = new System.Int64();

            } else {


            }
        }
        else if (this.TotalChanges != null && ec.Excludes("totalChanges",true))
        {
            this.TotalChanges = null;
        }
    }


    #endregion

    } // class ActiveDirectorySnapshotComparisonJobSummary
    
    #endregion

    public static class ListActiveDirectorySnapshotComparisonJobSummaryExtensions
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
            this List<ActiveDirectorySnapshotComparisonJobSummary> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectorySnapshotComparisonJobSummary> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectorySnapshotComparisonJobSummary> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectorySnapshotComparisonJobSummary());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectorySnapshotComparisonJobSummary> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types