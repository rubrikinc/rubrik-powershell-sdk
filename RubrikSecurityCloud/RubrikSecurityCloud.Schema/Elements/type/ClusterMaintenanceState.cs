// ClusterMaintenanceState.cs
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
    #region ClusterMaintenanceState
    public class ClusterMaintenanceState: BaseType
    {
        #region members

        //      C# -> MaintenanceModeNodeStage? InProgressNodeStage
        // GraphQL -> inProgressNodeStage: MaintenanceModeNodeStage! (enum)
        [JsonProperty("inProgressNodeStage")]
        public MaintenanceModeNodeStage? InProgressNodeStage { get; set; }

        //      C# -> MaintenanceModeType? Mode
        // GraphQL -> mode: MaintenanceModeType! (enum)
        [JsonProperty("mode")]
        public MaintenanceModeType? Mode { get; set; }

        //      C# -> MaintenanceModeSessionStatus? Status
        // GraphQL -> status: MaintenanceModeSessionStatus! (enum)
        [JsonProperty("status")]
        public MaintenanceModeSessionStatus? Status { get; set; }

        //      C# -> System.String? ClusterName
        // GraphQL -> clusterName: String! (scalar)
        [JsonProperty("clusterName")]
        public System.String? ClusterName { get; set; }

        //      C# -> System.String? ClusterUuid
        // GraphQL -> clusterUuid: UUID! (scalar)
        [JsonProperty("clusterUuid")]
        public System.String? ClusterUuid { get; set; }

        //      C# -> System.Int32? CompletedNodeCount
        // GraphQL -> completedNodeCount: Int! (scalar)
        [JsonProperty("completedNodeCount")]
        public System.Int32? CompletedNodeCount { get; set; }

        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        [JsonProperty("createdAt")]
        public DateTime? CreatedAt { get; set; }

        //      C# -> System.String? InProgressNodeId
        // GraphQL -> inProgressNodeId: String! (scalar)
        [JsonProperty("inProgressNodeId")]
        public System.String? InProgressNodeId { get; set; }

        //      C# -> DateTime? LastObservedAt
        // GraphQL -> lastObservedAt: DateTime (scalar)
        [JsonProperty("lastObservedAt")]
        public DateTime? LastObservedAt { get; set; }

        //      C# -> System.Int32? TotalNodeCount
        // GraphQL -> totalNodeCount: Int! (scalar)
        [JsonProperty("totalNodeCount")]
        public System.Int32? TotalNodeCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ClusterMaintenanceState";
    }

    public ClusterMaintenanceState Set(
        MaintenanceModeNodeStage? InProgressNodeStage = null,
        MaintenanceModeType? Mode = null,
        MaintenanceModeSessionStatus? Status = null,
        System.String? ClusterName = null,
        System.String? ClusterUuid = null,
        System.Int32? CompletedNodeCount = null,
        DateTime? CreatedAt = null,
        System.String? InProgressNodeId = null,
        DateTime? LastObservedAt = null,
        System.Int32? TotalNodeCount = null
    ) 
    {
        if ( InProgressNodeStage != null ) {
            this.InProgressNodeStage = InProgressNodeStage;
        }
        if ( Mode != null ) {
            this.Mode = Mode;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ClusterName != null ) {
            this.ClusterName = ClusterName;
        }
        if ( ClusterUuid != null ) {
            this.ClusterUuid = ClusterUuid;
        }
        if ( CompletedNodeCount != null ) {
            this.CompletedNodeCount = CompletedNodeCount;
        }
        if ( CreatedAt != null ) {
            this.CreatedAt = CreatedAt;
        }
        if ( InProgressNodeId != null ) {
            this.InProgressNodeId = InProgressNodeId;
        }
        if ( LastObservedAt != null ) {
            this.LastObservedAt = LastObservedAt;
        }
        if ( TotalNodeCount != null ) {
            this.TotalNodeCount = TotalNodeCount;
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
        //      C# -> MaintenanceModeNodeStage? InProgressNodeStage
        // GraphQL -> inProgressNodeStage: MaintenanceModeNodeStage! (enum)
        if (this.InProgressNodeStage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inProgressNodeStage\n" ;
            } else {
                s += ind + "inProgressNodeStage\n" ;
            }
        }
        //      C# -> MaintenanceModeType? Mode
        // GraphQL -> mode: MaintenanceModeType! (enum)
        if (this.Mode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "mode\n" ;
            } else {
                s += ind + "mode\n" ;
            }
        }
        //      C# -> MaintenanceModeSessionStatus? Status
        // GraphQL -> status: MaintenanceModeSessionStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? ClusterName
        // GraphQL -> clusterName: String! (scalar)
        if (this.ClusterName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clusterName\n" ;
            } else {
                s += ind + "clusterName\n" ;
            }
        }
        //      C# -> System.String? ClusterUuid
        // GraphQL -> clusterUuid: UUID! (scalar)
        if (this.ClusterUuid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "clusterUuid\n" ;
            } else {
                s += ind + "clusterUuid\n" ;
            }
        }
        //      C# -> System.Int32? CompletedNodeCount
        // GraphQL -> completedNodeCount: Int! (scalar)
        if (this.CompletedNodeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "completedNodeCount\n" ;
            } else {
                s += ind + "completedNodeCount\n" ;
            }
        }
        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        if (this.CreatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "createdAt\n" ;
            } else {
                s += ind + "createdAt\n" ;
            }
        }
        //      C# -> System.String? InProgressNodeId
        // GraphQL -> inProgressNodeId: String! (scalar)
        if (this.InProgressNodeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inProgressNodeId\n" ;
            } else {
                s += ind + "inProgressNodeId\n" ;
            }
        }
        //      C# -> DateTime? LastObservedAt
        // GraphQL -> lastObservedAt: DateTime (scalar)
        if (this.LastObservedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastObservedAt\n" ;
            } else {
                s += ind + "lastObservedAt\n" ;
            }
        }
        //      C# -> System.Int32? TotalNodeCount
        // GraphQL -> totalNodeCount: Int! (scalar)
        if (this.TotalNodeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "totalNodeCount\n" ;
            } else {
                s += ind + "totalNodeCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> MaintenanceModeNodeStage? InProgressNodeStage
        // GraphQL -> inProgressNodeStage: MaintenanceModeNodeStage! (enum)
        if (ec.Includes("inProgressNodeStage",true))
        {
            if(this.InProgressNodeStage == null) {

                this.InProgressNodeStage = new MaintenanceModeNodeStage();

            } else {


            }
        }
        else if (this.InProgressNodeStage != null && ec.Excludes("inProgressNodeStage",true))
        {
            this.InProgressNodeStage = null;
        }
        //      C# -> MaintenanceModeType? Mode
        // GraphQL -> mode: MaintenanceModeType! (enum)
        if (ec.Includes("mode",true))
        {
            if(this.Mode == null) {

                this.Mode = new MaintenanceModeType();

            } else {


            }
        }
        else if (this.Mode != null && ec.Excludes("mode",true))
        {
            this.Mode = null;
        }
        //      C# -> MaintenanceModeSessionStatus? Status
        // GraphQL -> status: MaintenanceModeSessionStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new MaintenanceModeSessionStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? ClusterName
        // GraphQL -> clusterName: String! (scalar)
        if (ec.Includes("clusterName",true))
        {
            if(this.ClusterName == null) {

                this.ClusterName = "FETCH";

            } else {


            }
        }
        else if (this.ClusterName != null && ec.Excludes("clusterName",true))
        {
            this.ClusterName = null;
        }
        //      C# -> System.String? ClusterUuid
        // GraphQL -> clusterUuid: UUID! (scalar)
        if (ec.Includes("clusterUuid",true))
        {
            if(this.ClusterUuid == null) {

                this.ClusterUuid = "FETCH";

            } else {


            }
        }
        else if (this.ClusterUuid != null && ec.Excludes("clusterUuid",true))
        {
            this.ClusterUuid = null;
        }
        //      C# -> System.Int32? CompletedNodeCount
        // GraphQL -> completedNodeCount: Int! (scalar)
        if (ec.Includes("completedNodeCount",true))
        {
            if(this.CompletedNodeCount == null) {

                this.CompletedNodeCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.CompletedNodeCount != null && ec.Excludes("completedNodeCount",true))
        {
            this.CompletedNodeCount = null;
        }
        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        if (ec.Includes("createdAt",true))
        {
            if(this.CreatedAt == null) {

                this.CreatedAt = new DateTime();

            } else {


            }
        }
        else if (this.CreatedAt != null && ec.Excludes("createdAt",true))
        {
            this.CreatedAt = null;
        }
        //      C# -> System.String? InProgressNodeId
        // GraphQL -> inProgressNodeId: String! (scalar)
        if (ec.Includes("inProgressNodeId",true))
        {
            if(this.InProgressNodeId == null) {

                this.InProgressNodeId = "FETCH";

            } else {


            }
        }
        else if (this.InProgressNodeId != null && ec.Excludes("inProgressNodeId",true))
        {
            this.InProgressNodeId = null;
        }
        //      C# -> DateTime? LastObservedAt
        // GraphQL -> lastObservedAt: DateTime (scalar)
        if (ec.Includes("lastObservedAt",true))
        {
            if(this.LastObservedAt == null) {

                this.LastObservedAt = new DateTime();

            } else {


            }
        }
        else if (this.LastObservedAt != null && ec.Excludes("lastObservedAt",true))
        {
            this.LastObservedAt = null;
        }
        //      C# -> System.Int32? TotalNodeCount
        // GraphQL -> totalNodeCount: Int! (scalar)
        if (ec.Includes("totalNodeCount",true))
        {
            if(this.TotalNodeCount == null) {

                this.TotalNodeCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.TotalNodeCount != null && ec.Excludes("totalNodeCount",true))
        {
            this.TotalNodeCount = null;
        }
    }


    #endregion

    } // class ClusterMaintenanceState
    
    #endregion

    public static class ListClusterMaintenanceStateExtensions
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
            this List<ClusterMaintenanceState> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ClusterMaintenanceState> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ClusterMaintenanceState> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ClusterMaintenanceState());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ClusterMaintenanceState> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types