// ActiveDirectorySnapshotComparisonJobConnection.cs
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
    #region ActiveDirectorySnapshotComparisonJobConnection
    public class ActiveDirectorySnapshotComparisonJobConnection: BaseType
    {
        #region members

        //      C# -> System.Int64? CompletedCount
        // GraphQL -> completedCount: Long! (scalar)
        [JsonProperty("completedCount")]
        public System.Int64? CompletedCount { get; set; }

        //      C# -> System.Int32? Count
        // GraphQL -> count: Int! (scalar)
        [JsonProperty("count")]
        public System.Int32? Count { get; set; }

        //      C# -> System.Int64? FailedCount
        // GraphQL -> failedCount: Long! (scalar)
        [JsonProperty("failedCount")]
        public System.Int64? FailedCount { get; set; }

        //      C# -> System.Int64? InProgressCount
        // GraphQL -> inProgressCount: Long! (scalar)
        [JsonProperty("inProgressCount")]
        public System.Int64? InProgressCount { get; set; }

        //      C# -> List<ActiveDirectorySnapshotComparisonJobEdge>? Edges
        // GraphQL -> edges: [ActiveDirectorySnapshotComparisonJobEdge!]! (type)
        [JsonProperty("edges")]
        public List<ActiveDirectorySnapshotComparisonJobEdge>? Edges { get; set; }

        //      C# -> List<ActiveDirectorySnapshotComparisonJob>? Nodes
        // GraphQL -> nodes: [ActiveDirectorySnapshotComparisonJob!]! (type)
        [JsonProperty("nodes")]
        public List<ActiveDirectorySnapshotComparisonJob>? Nodes { get; set; }

        //      C# -> PageInfo? PageInfo
        // GraphQL -> pageInfo: PageInfo! (type)
        [JsonProperty("pageInfo")]
        public PageInfo? PageInfo { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectorySnapshotComparisonJobConnection";
    }

    public ActiveDirectorySnapshotComparisonJobConnection Set(
        System.Int64? CompletedCount = null,
        System.Int32? Count = null,
        System.Int64? FailedCount = null,
        System.Int64? InProgressCount = null,
        List<ActiveDirectorySnapshotComparisonJobEdge>? Edges = null,
        List<ActiveDirectorySnapshotComparisonJob>? Nodes = null,
        PageInfo? PageInfo = null
    ) 
    {
        if ( CompletedCount != null ) {
            this.CompletedCount = CompletedCount;
        }
        if ( Count != null ) {
            this.Count = Count;
        }
        if ( FailedCount != null ) {
            this.FailedCount = FailedCount;
        }
        if ( InProgressCount != null ) {
            this.InProgressCount = InProgressCount;
        }
        if ( Edges != null ) {
            this.Edges = Edges;
        }
        if ( Nodes != null ) {
            this.Nodes = Nodes;
        }
        if ( PageInfo != null ) {
            this.PageInfo = PageInfo;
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
        //      C# -> System.Int64? CompletedCount
        // GraphQL -> completedCount: Long! (scalar)
        if (this.CompletedCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "completedCount\n" ;
            } else {
                s += ind + "completedCount\n" ;
            }
        }
        //      C# -> System.Int32? Count
        // GraphQL -> count: Int! (scalar)
        if (this.Count != null) {
            if (conf.Flat) {
                s += conf.Prefix + "count\n" ;
            } else {
                s += ind + "count\n" ;
            }
        }
        //      C# -> System.Int64? FailedCount
        // GraphQL -> failedCount: Long! (scalar)
        if (this.FailedCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "failedCount\n" ;
            } else {
                s += ind + "failedCount\n" ;
            }
        }
        //      C# -> System.Int64? InProgressCount
        // GraphQL -> inProgressCount: Long! (scalar)
        if (this.InProgressCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inProgressCount\n" ;
            } else {
                s += ind + "inProgressCount\n" ;
            }
        }
        //      C# -> List<ActiveDirectorySnapshotComparisonJobEdge>? Edges
        // GraphQL -> edges: [ActiveDirectorySnapshotComparisonJobEdge!]! (type)
        if (this.Edges != null) {
            var fspec = this.Edges.AsFieldSpec(conf.Child("edges"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "edges" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<ActiveDirectorySnapshotComparisonJob>? Nodes
        // GraphQL -> nodes: [ActiveDirectorySnapshotComparisonJob!]! (type)
        if (this.Nodes != null) {
            var fspec = this.Nodes.AsFieldSpec(conf.Child("nodes"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "nodes" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> PageInfo? PageInfo
        // GraphQL -> pageInfo: PageInfo! (type)
        if (this.PageInfo != null) {
            var fspec = this.PageInfo.AsFieldSpec(conf.Child("pageInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "pageInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int64? CompletedCount
        // GraphQL -> completedCount: Long! (scalar)
        if (ec.Includes("completedCount",true))
        {
            if(this.CompletedCount == null) {

                this.CompletedCount = new System.Int64();

            } else {


            }
        }
        else if (this.CompletedCount != null && ec.Excludes("completedCount",true))
        {
            this.CompletedCount = null;
        }
        //      C# -> System.Int32? Count
        // GraphQL -> count: Int! (scalar)
        if (ec.Includes("count",true))
        {
            if(this.Count == null) {

                this.Count = Int32.MinValue;

            } else {


            }
        }
        else if (this.Count != null && ec.Excludes("count",true))
        {
            this.Count = null;
        }
        //      C# -> System.Int64? FailedCount
        // GraphQL -> failedCount: Long! (scalar)
        if (ec.Includes("failedCount",true))
        {
            if(this.FailedCount == null) {

                this.FailedCount = new System.Int64();

            } else {


            }
        }
        else if (this.FailedCount != null && ec.Excludes("failedCount",true))
        {
            this.FailedCount = null;
        }
        //      C# -> System.Int64? InProgressCount
        // GraphQL -> inProgressCount: Long! (scalar)
        if (ec.Includes("inProgressCount",true))
        {
            if(this.InProgressCount == null) {

                this.InProgressCount = new System.Int64();

            } else {


            }
        }
        else if (this.InProgressCount != null && ec.Excludes("inProgressCount",true))
        {
            this.InProgressCount = null;
        }
        //      C# -> List<ActiveDirectorySnapshotComparisonJobEdge>? Edges
        // GraphQL -> edges: [ActiveDirectorySnapshotComparisonJobEdge!]! (type)
        if (ec.Includes("edges",false))
        {
            if(this.Edges == null) {

                this.Edges = new List<ActiveDirectorySnapshotComparisonJobEdge>();
                this.Edges.ApplyExploratoryFieldSpec(ec.NewChild("edges"));

            } else {

                this.Edges.ApplyExploratoryFieldSpec(ec.NewChild("edges"));

            }
        }
        else if (this.Edges != null && ec.Excludes("edges",false))
        {
            this.Edges = null;
        }
        //      C# -> List<ActiveDirectorySnapshotComparisonJob>? Nodes
        // GraphQL -> nodes: [ActiveDirectorySnapshotComparisonJob!]! (type)
        if (ec.Includes("nodes",false))
        {
            if(this.Nodes == null) {

                this.Nodes = new List<ActiveDirectorySnapshotComparisonJob>();
                this.Nodes.ApplyExploratoryFieldSpec(ec.NewChild("nodes"));

            } else {

                this.Nodes.ApplyExploratoryFieldSpec(ec.NewChild("nodes"));

            }
        }
        else if (this.Nodes != null && ec.Excludes("nodes",false))
        {
            this.Nodes = null;
        }
        //      C# -> PageInfo? PageInfo
        // GraphQL -> pageInfo: PageInfo! (type)
        if (ec.Includes("pageInfo",false))
        {
            if(this.PageInfo == null) {

                this.PageInfo = new PageInfo();
                this.PageInfo.ApplyExploratoryFieldSpec(ec.NewChild("pageInfo"));

            } else {

                this.PageInfo.ApplyExploratoryFieldSpec(ec.NewChild("pageInfo"));

            }
        }
        else if (this.PageInfo != null && ec.Excludes("pageInfo",false))
        {
            this.PageInfo = null;
        }
    }


    #endregion

    } // class ActiveDirectorySnapshotComparisonJobConnection
    
    #endregion

    public static class ListActiveDirectorySnapshotComparisonJobConnectionExtensions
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
            this List<ActiveDirectorySnapshotComparisonJobConnection> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectorySnapshotComparisonJobConnection> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectorySnapshotComparisonJobConnection> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectorySnapshotComparisonJobConnection());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectorySnapshotComparisonJobConnection> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types