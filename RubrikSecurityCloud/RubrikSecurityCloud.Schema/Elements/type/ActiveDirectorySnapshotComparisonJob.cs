// ActiveDirectorySnapshotComparisonJob.cs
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
    #region ActiveDirectorySnapshotComparisonJob
    public class ActiveDirectorySnapshotComparisonJob: BaseType
    {
        #region members

        //      C# -> ActiveDirectorySnapshotComparisonPhase? Phase
        // GraphQL -> phase: ActiveDirectorySnapshotComparisonPhase! (enum)
        [JsonProperty("phase")]
        public ActiveDirectorySnapshotComparisonPhase? Phase { get; set; }

        //      C# -> TaskchainState? Status
        // GraphQL -> status: TaskchainState! (enum)
        [JsonProperty("status")]
        public TaskchainState? Status { get; set; }

        //      C# -> System.String? DcId
        // GraphQL -> dcId: String! (scalar)
        [JsonProperty("dcId")]
        public System.String? DcId { get; set; }

        //      C# -> System.Int64? SessionId
        // GraphQL -> sessionId: Long! (scalar)
        [JsonProperty("sessionId")]
        public System.Int64? SessionId { get; set; }

        //      C# -> DateTime? StartTime
        // GraphQL -> startTime: DateTime (scalar)
        [JsonProperty("startTime")]
        public DateTime? StartTime { get; set; }

        //      C# -> ActiveDirectoryComparisonSnapshotInfo? SourceSnapshot
        // GraphQL -> sourceSnapshot: ActiveDirectoryComparisonSnapshotInfo (type)
        [JsonProperty("sourceSnapshot")]
        public ActiveDirectoryComparisonSnapshotInfo? SourceSnapshot { get; set; }

        //      C# -> ActiveDirectoryComparisonSnapshotInfo? TargetSnapshot
        // GraphQL -> targetSnapshot: ActiveDirectoryComparisonSnapshotInfo (type)
        [JsonProperty("targetSnapshot")]
        public ActiveDirectoryComparisonSnapshotInfo? TargetSnapshot { get; set; }

        //      C# -> TaskchainInfoReply? TaskChainInfo
        // GraphQL -> taskChainInfo: TaskchainInfoReply (type)
        [JsonProperty("taskChainInfo")]
        public TaskchainInfoReply? TaskChainInfo { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectorySnapshotComparisonJob";
    }

    public ActiveDirectorySnapshotComparisonJob Set(
        ActiveDirectorySnapshotComparisonPhase? Phase = null,
        TaskchainState? Status = null,
        System.String? DcId = null,
        System.Int64? SessionId = null,
        DateTime? StartTime = null,
        ActiveDirectoryComparisonSnapshotInfo? SourceSnapshot = null,
        ActiveDirectoryComparisonSnapshotInfo? TargetSnapshot = null,
        TaskchainInfoReply? TaskChainInfo = null
    ) 
    {
        if ( Phase != null ) {
            this.Phase = Phase;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( DcId != null ) {
            this.DcId = DcId;
        }
        if ( SessionId != null ) {
            this.SessionId = SessionId;
        }
        if ( StartTime != null ) {
            this.StartTime = StartTime;
        }
        if ( SourceSnapshot != null ) {
            this.SourceSnapshot = SourceSnapshot;
        }
        if ( TargetSnapshot != null ) {
            this.TargetSnapshot = TargetSnapshot;
        }
        if ( TaskChainInfo != null ) {
            this.TaskChainInfo = TaskChainInfo;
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
        //      C# -> ActiveDirectorySnapshotComparisonPhase? Phase
        // GraphQL -> phase: ActiveDirectorySnapshotComparisonPhase! (enum)
        if (this.Phase != null) {
            if (conf.Flat) {
                s += conf.Prefix + "phase\n" ;
            } else {
                s += ind + "phase\n" ;
            }
        }
        //      C# -> TaskchainState? Status
        // GraphQL -> status: TaskchainState! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? DcId
        // GraphQL -> dcId: String! (scalar)
        if (this.DcId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dcId\n" ;
            } else {
                s += ind + "dcId\n" ;
            }
        }
        //      C# -> System.Int64? SessionId
        // GraphQL -> sessionId: Long! (scalar)
        if (this.SessionId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sessionId\n" ;
            } else {
                s += ind + "sessionId\n" ;
            }
        }
        //      C# -> DateTime? StartTime
        // GraphQL -> startTime: DateTime (scalar)
        if (this.StartTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "startTime\n" ;
            } else {
                s += ind + "startTime\n" ;
            }
        }
        //      C# -> ActiveDirectoryComparisonSnapshotInfo? SourceSnapshot
        // GraphQL -> sourceSnapshot: ActiveDirectoryComparisonSnapshotInfo (type)
        if (this.SourceSnapshot != null) {
            var fspec = this.SourceSnapshot.AsFieldSpec(conf.Child("sourceSnapshot"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "sourceSnapshot" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectoryComparisonSnapshotInfo? TargetSnapshot
        // GraphQL -> targetSnapshot: ActiveDirectoryComparisonSnapshotInfo (type)
        if (this.TargetSnapshot != null) {
            var fspec = this.TargetSnapshot.AsFieldSpec(conf.Child("targetSnapshot"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "targetSnapshot" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> TaskchainInfoReply? TaskChainInfo
        // GraphQL -> taskChainInfo: TaskchainInfoReply (type)
        if (this.TaskChainInfo != null) {
            var fspec = this.TaskChainInfo.AsFieldSpec(conf.Child("taskChainInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "taskChainInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ActiveDirectorySnapshotComparisonPhase? Phase
        // GraphQL -> phase: ActiveDirectorySnapshotComparisonPhase! (enum)
        if (ec.Includes("phase",true))
        {
            if(this.Phase == null) {

                this.Phase = new ActiveDirectorySnapshotComparisonPhase();

            } else {


            }
        }
        else if (this.Phase != null && ec.Excludes("phase",true))
        {
            this.Phase = null;
        }
        //      C# -> TaskchainState? Status
        // GraphQL -> status: TaskchainState! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new TaskchainState();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? DcId
        // GraphQL -> dcId: String! (scalar)
        if (ec.Includes("dcId",true))
        {
            if(this.DcId == null) {

                this.DcId = "FETCH";

            } else {


            }
        }
        else if (this.DcId != null && ec.Excludes("dcId",true))
        {
            this.DcId = null;
        }
        //      C# -> System.Int64? SessionId
        // GraphQL -> sessionId: Long! (scalar)
        if (ec.Includes("sessionId",true))
        {
            if(this.SessionId == null) {

                this.SessionId = new System.Int64();

            } else {


            }
        }
        else if (this.SessionId != null && ec.Excludes("sessionId",true))
        {
            this.SessionId = null;
        }
        //      C# -> DateTime? StartTime
        // GraphQL -> startTime: DateTime (scalar)
        if (ec.Includes("startTime",true))
        {
            if(this.StartTime == null) {

                this.StartTime = new DateTime();

            } else {


            }
        }
        else if (this.StartTime != null && ec.Excludes("startTime",true))
        {
            this.StartTime = null;
        }
        //      C# -> ActiveDirectoryComparisonSnapshotInfo? SourceSnapshot
        // GraphQL -> sourceSnapshot: ActiveDirectoryComparisonSnapshotInfo (type)
        if (ec.Includes("sourceSnapshot",false))
        {
            if(this.SourceSnapshot == null) {

                this.SourceSnapshot = new ActiveDirectoryComparisonSnapshotInfo();
                this.SourceSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("sourceSnapshot"));

            } else {

                this.SourceSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("sourceSnapshot"));

            }
        }
        else if (this.SourceSnapshot != null && ec.Excludes("sourceSnapshot",false))
        {
            this.SourceSnapshot = null;
        }
        //      C# -> ActiveDirectoryComparisonSnapshotInfo? TargetSnapshot
        // GraphQL -> targetSnapshot: ActiveDirectoryComparisonSnapshotInfo (type)
        if (ec.Includes("targetSnapshot",false))
        {
            if(this.TargetSnapshot == null) {

                this.TargetSnapshot = new ActiveDirectoryComparisonSnapshotInfo();
                this.TargetSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("targetSnapshot"));

            } else {

                this.TargetSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("targetSnapshot"));

            }
        }
        else if (this.TargetSnapshot != null && ec.Excludes("targetSnapshot",false))
        {
            this.TargetSnapshot = null;
        }
        //      C# -> TaskchainInfoReply? TaskChainInfo
        // GraphQL -> taskChainInfo: TaskchainInfoReply (type)
        if (ec.Includes("taskChainInfo",false))
        {
            if(this.TaskChainInfo == null) {

                this.TaskChainInfo = new TaskchainInfoReply();
                this.TaskChainInfo.ApplyExploratoryFieldSpec(ec.NewChild("taskChainInfo"));

            } else {

                this.TaskChainInfo.ApplyExploratoryFieldSpec(ec.NewChild("taskChainInfo"));

            }
        }
        else if (this.TaskChainInfo != null && ec.Excludes("taskChainInfo",false))
        {
            this.TaskChainInfo = null;
        }
    }


    #endregion

    } // class ActiveDirectorySnapshotComparisonJob
    
    #endregion

    public static class ListActiveDirectorySnapshotComparisonJobExtensions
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
            this List<ActiveDirectorySnapshotComparisonJob> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectorySnapshotComparisonJob> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectorySnapshotComparisonJob> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectorySnapshotComparisonJob());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectorySnapshotComparisonJob> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types