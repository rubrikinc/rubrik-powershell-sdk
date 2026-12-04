// M365ConfigsWorkloadStats.cs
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
    #region M365ConfigsWorkloadStats
    public class M365ConfigsWorkloadStats: BaseType
    {
        #region members

        //      C# -> M365ConfigWorkload? Workload
        // GraphQL -> workload: M365ConfigWorkload! (enum)
        [JsonProperty("workload")]
        public M365ConfigWorkload? Workload { get; set; }

        //      C# -> System.Int64? ActivityCount
        // GraphQL -> activityCount: Long! (scalar)
        [JsonProperty("activityCount")]
        public System.Int64? ActivityCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> DateTime? LastBackupTime
        // GraphQL -> lastBackupTime: DateTime (scalar)
        [JsonProperty("lastBackupTime")]
        public DateTime? LastBackupTime { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "M365ConfigsWorkloadStats";
    }

    public M365ConfigsWorkloadStats Set(
        M365ConfigWorkload? Workload = null,
        System.Int64? ActivityCount = null,
        System.String? Id = null,
        DateTime? LastBackupTime = null
    ) 
    {
        if ( Workload != null ) {
            this.Workload = Workload;
        }
        if ( ActivityCount != null ) {
            this.ActivityCount = ActivityCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( LastBackupTime != null ) {
            this.LastBackupTime = LastBackupTime;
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
        //      C# -> M365ConfigWorkload? Workload
        // GraphQL -> workload: M365ConfigWorkload! (enum)
        if (this.Workload != null) {
            if (conf.Flat) {
                s += conf.Prefix + "workload\n" ;
            } else {
                s += ind + "workload\n" ;
            }
        }
        //      C# -> System.Int64? ActivityCount
        // GraphQL -> activityCount: Long! (scalar)
        if (this.ActivityCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "activityCount\n" ;
            } else {
                s += ind + "activityCount\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> DateTime? LastBackupTime
        // GraphQL -> lastBackupTime: DateTime (scalar)
        if (this.LastBackupTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastBackupTime\n" ;
            } else {
                s += ind + "lastBackupTime\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> M365ConfigWorkload? Workload
        // GraphQL -> workload: M365ConfigWorkload! (enum)
        if (ec.Includes("workload",true))
        {
            if(this.Workload == null) {

                this.Workload = new M365ConfigWorkload();

            } else {


            }
        }
        else if (this.Workload != null && ec.Excludes("workload",true))
        {
            this.Workload = null;
        }
        //      C# -> System.Int64? ActivityCount
        // GraphQL -> activityCount: Long! (scalar)
        if (ec.Includes("activityCount",true))
        {
            if(this.ActivityCount == null) {

                this.ActivityCount = new System.Int64();

            } else {


            }
        }
        else if (this.ActivityCount != null && ec.Excludes("activityCount",true))
        {
            this.ActivityCount = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
        }
        //      C# -> DateTime? LastBackupTime
        // GraphQL -> lastBackupTime: DateTime (scalar)
        if (ec.Includes("lastBackupTime",true))
        {
            if(this.LastBackupTime == null) {

                this.LastBackupTime = new DateTime();

            } else {


            }
        }
        else if (this.LastBackupTime != null && ec.Excludes("lastBackupTime",true))
        {
            this.LastBackupTime = null;
        }
    }


    #endregion

    } // class M365ConfigsWorkloadStats
    
    #endregion

    public static class ListM365ConfigsWorkloadStatsExtensions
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
            this List<M365ConfigsWorkloadStats> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<M365ConfigsWorkloadStats> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<M365ConfigsWorkloadStats> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new M365ConfigsWorkloadStats());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<M365ConfigsWorkloadStats> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types