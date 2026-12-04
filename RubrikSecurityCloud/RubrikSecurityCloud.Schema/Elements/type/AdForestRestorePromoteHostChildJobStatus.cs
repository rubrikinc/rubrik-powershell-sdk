// AdForestRestorePromoteHostChildJobStatus.cs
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
    #region AdForestRestorePromoteHostChildJobStatus
    public class AdForestRestorePromoteHostChildJobStatus: BaseType
    {
        #region members

        //      C# -> ForestRestoreJobPhase? Phase
        // GraphQL -> phase: ForestRestoreJobPhase! (enum)
        [JsonProperty("phase")]
        public ForestRestoreJobPhase? Phase { get; set; }

        //      C# -> System.String? FinalRecoveryStatus
        // GraphQL -> finalRecoveryStatus: String! (scalar)
        [JsonProperty("finalRecoveryStatus")]
        public System.String? FinalRecoveryStatus { get; set; }

        //      C# -> System.String? TaskchainUuid
        // GraphQL -> taskchainUuid: String! (scalar)
        [JsonProperty("taskchainUuid")]
        public System.String? TaskchainUuid { get; set; }

        //      C# -> TaskchainInfoReply? AdHocTaskchainInfo
        // GraphQL -> adHocTaskchainInfo: TaskchainInfoReply (type)
        [JsonProperty("adHocTaskchainInfo")]
        public TaskchainInfoReply? AdHocTaskchainInfo { get; set; }

        //      C# -> List<AdForestRestorePromoteHostJobStatus>? PromoteHostsStatus
        // GraphQL -> promoteHostsStatus: [AdForestRestorePromoteHostJobStatus!]! (type)
        [JsonProperty("promoteHostsStatus")]
        public List<AdForestRestorePromoteHostJobStatus>? PromoteHostsStatus { get; set; }

        //      C# -> List<SnapshotDownloadStatus>? SnapshotDownloadStatuses
        // GraphQL -> snapshotDownloadStatuses: [SnapshotDownloadStatus!]! (type)
        [JsonProperty("snapshotDownloadStatuses")]
        public List<SnapshotDownloadStatus>? SnapshotDownloadStatuses { get; set; }

        //      C# -> TaskchainInfoReply? TaskchainInfo
        // GraphQL -> taskchainInfo: TaskchainInfoReply! (type)
        [JsonProperty("taskchainInfo")]
        public TaskchainInfoReply? TaskchainInfo { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AdForestRestorePromoteHostChildJobStatus";
    }

    public AdForestRestorePromoteHostChildJobStatus Set(
        ForestRestoreJobPhase? Phase = null,
        System.String? FinalRecoveryStatus = null,
        System.String? TaskchainUuid = null,
        TaskchainInfoReply? AdHocTaskchainInfo = null,
        List<AdForestRestorePromoteHostJobStatus>? PromoteHostsStatus = null,
        List<SnapshotDownloadStatus>? SnapshotDownloadStatuses = null,
        TaskchainInfoReply? TaskchainInfo = null
    ) 
    {
        if ( Phase != null ) {
            this.Phase = Phase;
        }
        if ( FinalRecoveryStatus != null ) {
            this.FinalRecoveryStatus = FinalRecoveryStatus;
        }
        if ( TaskchainUuid != null ) {
            this.TaskchainUuid = TaskchainUuid;
        }
        if ( AdHocTaskchainInfo != null ) {
            this.AdHocTaskchainInfo = AdHocTaskchainInfo;
        }
        if ( PromoteHostsStatus != null ) {
            this.PromoteHostsStatus = PromoteHostsStatus;
        }
        if ( SnapshotDownloadStatuses != null ) {
            this.SnapshotDownloadStatuses = SnapshotDownloadStatuses;
        }
        if ( TaskchainInfo != null ) {
            this.TaskchainInfo = TaskchainInfo;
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
        //      C# -> ForestRestoreJobPhase? Phase
        // GraphQL -> phase: ForestRestoreJobPhase! (enum)
        if (this.Phase != null) {
            if (conf.Flat) {
                s += conf.Prefix + "phase\n" ;
            } else {
                s += ind + "phase\n" ;
            }
        }
        //      C# -> System.String? FinalRecoveryStatus
        // GraphQL -> finalRecoveryStatus: String! (scalar)
        if (this.FinalRecoveryStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "finalRecoveryStatus\n" ;
            } else {
                s += ind + "finalRecoveryStatus\n" ;
            }
        }
        //      C# -> System.String? TaskchainUuid
        // GraphQL -> taskchainUuid: String! (scalar)
        if (this.TaskchainUuid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "taskchainUuid\n" ;
            } else {
                s += ind + "taskchainUuid\n" ;
            }
        }
        //      C# -> TaskchainInfoReply? AdHocTaskchainInfo
        // GraphQL -> adHocTaskchainInfo: TaskchainInfoReply (type)
        if (this.AdHocTaskchainInfo != null) {
            var fspec = this.AdHocTaskchainInfo.AsFieldSpec(conf.Child("adHocTaskchainInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "adHocTaskchainInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<AdForestRestorePromoteHostJobStatus>? PromoteHostsStatus
        // GraphQL -> promoteHostsStatus: [AdForestRestorePromoteHostJobStatus!]! (type)
        if (this.PromoteHostsStatus != null) {
            var fspec = this.PromoteHostsStatus.AsFieldSpec(conf.Child("promoteHostsStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "promoteHostsStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<SnapshotDownloadStatus>? SnapshotDownloadStatuses
        // GraphQL -> snapshotDownloadStatuses: [SnapshotDownloadStatus!]! (type)
        if (this.SnapshotDownloadStatuses != null) {
            var fspec = this.SnapshotDownloadStatuses.AsFieldSpec(conf.Child("snapshotDownloadStatuses"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "snapshotDownloadStatuses" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> TaskchainInfoReply? TaskchainInfo
        // GraphQL -> taskchainInfo: TaskchainInfoReply! (type)
        if (this.TaskchainInfo != null) {
            var fspec = this.TaskchainInfo.AsFieldSpec(conf.Child("taskchainInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "taskchainInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ForestRestoreJobPhase? Phase
        // GraphQL -> phase: ForestRestoreJobPhase! (enum)
        if (ec.Includes("phase",true))
        {
            if(this.Phase == null) {

                this.Phase = new ForestRestoreJobPhase();

            } else {


            }
        }
        else if (this.Phase != null && ec.Excludes("phase",true))
        {
            this.Phase = null;
        }
        //      C# -> System.String? FinalRecoveryStatus
        // GraphQL -> finalRecoveryStatus: String! (scalar)
        if (ec.Includes("finalRecoveryStatus",true))
        {
            if(this.FinalRecoveryStatus == null) {

                this.FinalRecoveryStatus = "FETCH";

            } else {


            }
        }
        else if (this.FinalRecoveryStatus != null && ec.Excludes("finalRecoveryStatus",true))
        {
            this.FinalRecoveryStatus = null;
        }
        //      C# -> System.String? TaskchainUuid
        // GraphQL -> taskchainUuid: String! (scalar)
        if (ec.Includes("taskchainUuid",true))
        {
            if(this.TaskchainUuid == null) {

                this.TaskchainUuid = "FETCH";

            } else {


            }
        }
        else if (this.TaskchainUuid != null && ec.Excludes("taskchainUuid",true))
        {
            this.TaskchainUuid = null;
        }
        //      C# -> TaskchainInfoReply? AdHocTaskchainInfo
        // GraphQL -> adHocTaskchainInfo: TaskchainInfoReply (type)
        if (ec.Includes("adHocTaskchainInfo",false))
        {
            if(this.AdHocTaskchainInfo == null) {

                this.AdHocTaskchainInfo = new TaskchainInfoReply();
                this.AdHocTaskchainInfo.ApplyExploratoryFieldSpec(ec.NewChild("adHocTaskchainInfo"));

            } else {

                this.AdHocTaskchainInfo.ApplyExploratoryFieldSpec(ec.NewChild("adHocTaskchainInfo"));

            }
        }
        else if (this.AdHocTaskchainInfo != null && ec.Excludes("adHocTaskchainInfo",false))
        {
            this.AdHocTaskchainInfo = null;
        }
        //      C# -> List<AdForestRestorePromoteHostJobStatus>? PromoteHostsStatus
        // GraphQL -> promoteHostsStatus: [AdForestRestorePromoteHostJobStatus!]! (type)
        if (ec.Includes("promoteHostsStatus",false))
        {
            if(this.PromoteHostsStatus == null) {

                this.PromoteHostsStatus = new List<AdForestRestorePromoteHostJobStatus>();
                this.PromoteHostsStatus.ApplyExploratoryFieldSpec(ec.NewChild("promoteHostsStatus"));

            } else {

                this.PromoteHostsStatus.ApplyExploratoryFieldSpec(ec.NewChild("promoteHostsStatus"));

            }
        }
        else if (this.PromoteHostsStatus != null && ec.Excludes("promoteHostsStatus",false))
        {
            this.PromoteHostsStatus = null;
        }
        //      C# -> List<SnapshotDownloadStatus>? SnapshotDownloadStatuses
        // GraphQL -> snapshotDownloadStatuses: [SnapshotDownloadStatus!]! (type)
        if (ec.Includes("snapshotDownloadStatuses",false))
        {
            if(this.SnapshotDownloadStatuses == null) {

                this.SnapshotDownloadStatuses = new List<SnapshotDownloadStatus>();
                this.SnapshotDownloadStatuses.ApplyExploratoryFieldSpec(ec.NewChild("snapshotDownloadStatuses"));

            } else {

                this.SnapshotDownloadStatuses.ApplyExploratoryFieldSpec(ec.NewChild("snapshotDownloadStatuses"));

            }
        }
        else if (this.SnapshotDownloadStatuses != null && ec.Excludes("snapshotDownloadStatuses",false))
        {
            this.SnapshotDownloadStatuses = null;
        }
        //      C# -> TaskchainInfoReply? TaskchainInfo
        // GraphQL -> taskchainInfo: TaskchainInfoReply! (type)
        if (ec.Includes("taskchainInfo",false))
        {
            if(this.TaskchainInfo == null) {

                this.TaskchainInfo = new TaskchainInfoReply();
                this.TaskchainInfo.ApplyExploratoryFieldSpec(ec.NewChild("taskchainInfo"));

            } else {

                this.TaskchainInfo.ApplyExploratoryFieldSpec(ec.NewChild("taskchainInfo"));

            }
        }
        else if (this.TaskchainInfo != null && ec.Excludes("taskchainInfo",false))
        {
            this.TaskchainInfo = null;
        }
    }


    #endregion

    } // class AdForestRestorePromoteHostChildJobStatus
    
    #endregion

    public static class ListAdForestRestorePromoteHostChildJobStatusExtensions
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
            this List<AdForestRestorePromoteHostChildJobStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AdForestRestorePromoteHostChildJobStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AdForestRestorePromoteHostChildJobStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AdForestRestorePromoteHostChildJobStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AdForestRestorePromoteHostChildJobStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types