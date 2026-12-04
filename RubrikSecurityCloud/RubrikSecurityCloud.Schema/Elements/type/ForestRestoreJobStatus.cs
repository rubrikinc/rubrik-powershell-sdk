// ForestRestoreJobStatus.cs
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
    #region ForestRestoreJobStatus
    public class ForestRestoreJobStatus: BaseType
    {
        #region members

        //      C# -> ForestRestoreJobPhase? JobPhase
        // GraphQL -> jobPhase: ForestRestoreJobPhase! (enum)
        [JsonProperty("jobPhase")]
        public ForestRestoreJobPhase? JobPhase { get; set; }

        //      C# -> System.String? FinalRecoveryStatus
        // GraphQL -> finalRecoveryStatus: String! (scalar)
        [JsonProperty("finalRecoveryStatus")]
        public System.String? FinalRecoveryStatus { get; set; }

        //      C# -> System.String? ForestName
        // GraphQL -> forestName: String! (scalar)
        [JsonProperty("forestName")]
        public System.String? ForestName { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> DateTime? RecoveryPointInTime
        // GraphQL -> recoveryPointInTime: DateTime (scalar)
        [JsonProperty("recoveryPointInTime")]
        public DateTime? RecoveryPointInTime { get; set; }

        //      C# -> TaskchainInfoReply? AdHocTaskchainInfo
        // GraphQL -> adHocTaskchainInfo: TaskchainInfoReply (type)
        [JsonProperty("adHocTaskchainInfo")]
        public TaskchainInfoReply? AdHocTaskchainInfo { get; set; }

        //      C# -> List<DomainControllerForestRestoreJobStatus>? DomainControllers
        // GraphQL -> domainControllers: [DomainControllerForestRestoreJobStatus!]! (type)
        [JsonProperty("domainControllers")]
        public List<DomainControllerForestRestoreJobStatus>? DomainControllers { get; set; }

        //      C# -> List<PromoteHostForestRestoreJobStatus>? PromoteHosts
        // GraphQL -> promoteHosts: [PromoteHostForestRestoreJobStatus!]! (type)
        [JsonProperty("promoteHosts")]
        public List<PromoteHostForestRestoreJobStatus>? PromoteHosts { get; set; }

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
        return "ForestRestoreJobStatus";
    }

    public ForestRestoreJobStatus Set(
        ForestRestoreJobPhase? JobPhase = null,
        System.String? FinalRecoveryStatus = null,
        System.String? ForestName = null,
        System.String? Id = null,
        DateTime? RecoveryPointInTime = null,
        TaskchainInfoReply? AdHocTaskchainInfo = null,
        List<DomainControllerForestRestoreJobStatus>? DomainControllers = null,
        List<PromoteHostForestRestoreJobStatus>? PromoteHosts = null,
        List<SnapshotDownloadStatus>? SnapshotDownloadStatuses = null,
        TaskchainInfoReply? TaskchainInfo = null
    ) 
    {
        if ( JobPhase != null ) {
            this.JobPhase = JobPhase;
        }
        if ( FinalRecoveryStatus != null ) {
            this.FinalRecoveryStatus = FinalRecoveryStatus;
        }
        if ( ForestName != null ) {
            this.ForestName = ForestName;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( RecoveryPointInTime != null ) {
            this.RecoveryPointInTime = RecoveryPointInTime;
        }
        if ( AdHocTaskchainInfo != null ) {
            this.AdHocTaskchainInfo = AdHocTaskchainInfo;
        }
        if ( DomainControllers != null ) {
            this.DomainControllers = DomainControllers;
        }
        if ( PromoteHosts != null ) {
            this.PromoteHosts = PromoteHosts;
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
        //      C# -> ForestRestoreJobPhase? JobPhase
        // GraphQL -> jobPhase: ForestRestoreJobPhase! (enum)
        if (this.JobPhase != null) {
            if (conf.Flat) {
                s += conf.Prefix + "jobPhase\n" ;
            } else {
                s += ind + "jobPhase\n" ;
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
        //      C# -> System.String? ForestName
        // GraphQL -> forestName: String! (scalar)
        if (this.ForestName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "forestName\n" ;
            } else {
                s += ind + "forestName\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> DateTime? RecoveryPointInTime
        // GraphQL -> recoveryPointInTime: DateTime (scalar)
        if (this.RecoveryPointInTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "recoveryPointInTime\n" ;
            } else {
                s += ind + "recoveryPointInTime\n" ;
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
        //      C# -> List<DomainControllerForestRestoreJobStatus>? DomainControllers
        // GraphQL -> domainControllers: [DomainControllerForestRestoreJobStatus!]! (type)
        if (this.DomainControllers != null) {
            var fspec = this.DomainControllers.AsFieldSpec(conf.Child("domainControllers"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "domainControllers" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<PromoteHostForestRestoreJobStatus>? PromoteHosts
        // GraphQL -> promoteHosts: [PromoteHostForestRestoreJobStatus!]! (type)
        if (this.PromoteHosts != null) {
            var fspec = this.PromoteHosts.AsFieldSpec(conf.Child("promoteHosts"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "promoteHosts" + " " + "{\n" + fspec + ind + "}\n" ;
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
        //      C# -> ForestRestoreJobPhase? JobPhase
        // GraphQL -> jobPhase: ForestRestoreJobPhase! (enum)
        if (ec.Includes("jobPhase",true))
        {
            if(this.JobPhase == null) {

                this.JobPhase = new ForestRestoreJobPhase();

            } else {


            }
        }
        else if (this.JobPhase != null && ec.Excludes("jobPhase",true))
        {
            this.JobPhase = null;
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
        //      C# -> System.String? ForestName
        // GraphQL -> forestName: String! (scalar)
        if (ec.Includes("forestName",true))
        {
            if(this.ForestName == null) {

                this.ForestName = "FETCH";

            } else {


            }
        }
        else if (this.ForestName != null && ec.Excludes("forestName",true))
        {
            this.ForestName = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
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
        //      C# -> DateTime? RecoveryPointInTime
        // GraphQL -> recoveryPointInTime: DateTime (scalar)
        if (ec.Includes("recoveryPointInTime",true))
        {
            if(this.RecoveryPointInTime == null) {

                this.RecoveryPointInTime = new DateTime();

            } else {


            }
        }
        else if (this.RecoveryPointInTime != null && ec.Excludes("recoveryPointInTime",true))
        {
            this.RecoveryPointInTime = null;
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
        //      C# -> List<DomainControllerForestRestoreJobStatus>? DomainControllers
        // GraphQL -> domainControllers: [DomainControllerForestRestoreJobStatus!]! (type)
        if (ec.Includes("domainControllers",false))
        {
            if(this.DomainControllers == null) {

                this.DomainControllers = new List<DomainControllerForestRestoreJobStatus>();
                this.DomainControllers.ApplyExploratoryFieldSpec(ec.NewChild("domainControllers"));

            } else {

                this.DomainControllers.ApplyExploratoryFieldSpec(ec.NewChild("domainControllers"));

            }
        }
        else if (this.DomainControllers != null && ec.Excludes("domainControllers",false))
        {
            this.DomainControllers = null;
        }
        //      C# -> List<PromoteHostForestRestoreJobStatus>? PromoteHosts
        // GraphQL -> promoteHosts: [PromoteHostForestRestoreJobStatus!]! (type)
        if (ec.Includes("promoteHosts",false))
        {
            if(this.PromoteHosts == null) {

                this.PromoteHosts = new List<PromoteHostForestRestoreJobStatus>();
                this.PromoteHosts.ApplyExploratoryFieldSpec(ec.NewChild("promoteHosts"));

            } else {

                this.PromoteHosts.ApplyExploratoryFieldSpec(ec.NewChild("promoteHosts"));

            }
        }
        else if (this.PromoteHosts != null && ec.Excludes("promoteHosts",false))
        {
            this.PromoteHosts = null;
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

    } // class ForestRestoreJobStatus
    
    #endregion

    public static class ListForestRestoreJobStatusExtensions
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
            this List<ForestRestoreJobStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ForestRestoreJobStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ForestRestoreJobStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ForestRestoreJobStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ForestRestoreJobStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types