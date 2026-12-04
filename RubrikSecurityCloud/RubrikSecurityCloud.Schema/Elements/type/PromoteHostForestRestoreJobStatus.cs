// PromoteHostForestRestoreJobStatus.cs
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
    #region PromoteHostForestRestoreJobStatus
    public class PromoteHostForestRestoreJobStatus: BaseType
    {
        #region members

        //      C# -> DateTime? LastUpdatedAt
        // GraphQL -> lastUpdatedAt: DateTime (scalar)
        [JsonProperty("lastUpdatedAt")]
        public DateTime? LastUpdatedAt { get; set; }

        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: String! (scalar)
        [JsonProperty("snapshotId")]
        public System.String? SnapshotId { get; set; }

        //      C# -> ActiveDirectoryDomain? Domain
        // GraphQL -> domain: ActiveDirectoryDomain! (type)
        [JsonProperty("domain")]
        public ActiveDirectoryDomain? Domain { get; set; }

        //      C# -> List<FailureAcknowledgedStep>? FailureAcknowledgedSteps
        // GraphQL -> failureAcknowledgedSteps: [FailureAcknowledgedStep!]! (type)
        [JsonProperty("failureAcknowledgedSteps")]
        public List<FailureAcknowledgedStep>? FailureAcknowledgedSteps { get; set; }

        //      C# -> PhysicalHost? Host
        // GraphQL -> host: PhysicalHost! (type)
        [JsonProperty("host")]
        public PhysicalHost? Host { get; set; }

        //      C# -> List<JobRetryStatus>? RetryStatus
        // GraphQL -> retryStatus: [JobRetryStatus!]! (type)
        [JsonProperty("retryStatus")]
        public List<JobRetryStatus>? RetryStatus { get; set; }

        //      C# -> ActiveDirectoryForestRestoreStatus? Status
        // GraphQL -> status: ActiveDirectoryForestRestoreStatus! (type)
        [JsonProperty("status")]
        public ActiveDirectoryForestRestoreStatus? Status { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "PromoteHostForestRestoreJobStatus";
    }

    public PromoteHostForestRestoreJobStatus Set(
        DateTime? LastUpdatedAt = null,
        System.String? SnapshotId = null,
        ActiveDirectoryDomain? Domain = null,
        List<FailureAcknowledgedStep>? FailureAcknowledgedSteps = null,
        PhysicalHost? Host = null,
        List<JobRetryStatus>? RetryStatus = null,
        ActiveDirectoryForestRestoreStatus? Status = null
    ) 
    {
        if ( LastUpdatedAt != null ) {
            this.LastUpdatedAt = LastUpdatedAt;
        }
        if ( SnapshotId != null ) {
            this.SnapshotId = SnapshotId;
        }
        if ( Domain != null ) {
            this.Domain = Domain;
        }
        if ( FailureAcknowledgedSteps != null ) {
            this.FailureAcknowledgedSteps = FailureAcknowledgedSteps;
        }
        if ( Host != null ) {
            this.Host = Host;
        }
        if ( RetryStatus != null ) {
            this.RetryStatus = RetryStatus;
        }
        if ( Status != null ) {
            this.Status = Status;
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
        //      C# -> DateTime? LastUpdatedAt
        // GraphQL -> lastUpdatedAt: DateTime (scalar)
        if (this.LastUpdatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastUpdatedAt\n" ;
            } else {
                s += ind + "lastUpdatedAt\n" ;
            }
        }
        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: String! (scalar)
        if (this.SnapshotId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "snapshotId\n" ;
            } else {
                s += ind + "snapshotId\n" ;
            }
        }
        //      C# -> ActiveDirectoryDomain? Domain
        // GraphQL -> domain: ActiveDirectoryDomain! (type)
        if (this.Domain != null) {
            var fspec = this.Domain.AsFieldSpec(conf.Child("domain"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "domain" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<FailureAcknowledgedStep>? FailureAcknowledgedSteps
        // GraphQL -> failureAcknowledgedSteps: [FailureAcknowledgedStep!]! (type)
        if (this.FailureAcknowledgedSteps != null) {
            var fspec = this.FailureAcknowledgedSteps.AsFieldSpec(conf.Child("failureAcknowledgedSteps"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "failureAcknowledgedSteps" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> PhysicalHost? Host
        // GraphQL -> host: PhysicalHost! (type)
        if (this.Host != null) {
            var fspec = this.Host.AsFieldSpec(conf.Child("host"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "host" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<JobRetryStatus>? RetryStatus
        // GraphQL -> retryStatus: [JobRetryStatus!]! (type)
        if (this.RetryStatus != null) {
            var fspec = this.RetryStatus.AsFieldSpec(conf.Child("retryStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "retryStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectoryForestRestoreStatus? Status
        // GraphQL -> status: ActiveDirectoryForestRestoreStatus! (type)
        if (this.Status != null) {
            var fspec = this.Status.AsFieldSpec(conf.Child("status"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "status" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> DateTime? LastUpdatedAt
        // GraphQL -> lastUpdatedAt: DateTime (scalar)
        if (ec.Includes("lastUpdatedAt",true))
        {
            if(this.LastUpdatedAt == null) {

                this.LastUpdatedAt = new DateTime();

            } else {


            }
        }
        else if (this.LastUpdatedAt != null && ec.Excludes("lastUpdatedAt",true))
        {
            this.LastUpdatedAt = null;
        }
        //      C# -> System.String? SnapshotId
        // GraphQL -> snapshotId: String! (scalar)
        if (ec.Includes("snapshotId",true))
        {
            if(this.SnapshotId == null) {

                this.SnapshotId = "FETCH";

            } else {


            }
        }
        else if (this.SnapshotId != null && ec.Excludes("snapshotId",true))
        {
            this.SnapshotId = null;
        }
        //      C# -> ActiveDirectoryDomain? Domain
        // GraphQL -> domain: ActiveDirectoryDomain! (type)
        if (ec.Includes("domain",false))
        {
            if(this.Domain == null) {

                this.Domain = new ActiveDirectoryDomain();
                this.Domain.ApplyExploratoryFieldSpec(ec.NewChild("domain"));

            } else {

                this.Domain.ApplyExploratoryFieldSpec(ec.NewChild("domain"));

            }
        }
        else if (this.Domain != null && ec.Excludes("domain",false))
        {
            this.Domain = null;
        }
        //      C# -> List<FailureAcknowledgedStep>? FailureAcknowledgedSteps
        // GraphQL -> failureAcknowledgedSteps: [FailureAcknowledgedStep!]! (type)
        if (ec.Includes("failureAcknowledgedSteps",false))
        {
            if(this.FailureAcknowledgedSteps == null) {

                this.FailureAcknowledgedSteps = new List<FailureAcknowledgedStep>();
                this.FailureAcknowledgedSteps.ApplyExploratoryFieldSpec(ec.NewChild("failureAcknowledgedSteps"));

            } else {

                this.FailureAcknowledgedSteps.ApplyExploratoryFieldSpec(ec.NewChild("failureAcknowledgedSteps"));

            }
        }
        else if (this.FailureAcknowledgedSteps != null && ec.Excludes("failureAcknowledgedSteps",false))
        {
            this.FailureAcknowledgedSteps = null;
        }
        //      C# -> PhysicalHost? Host
        // GraphQL -> host: PhysicalHost! (type)
        if (ec.Includes("host",false))
        {
            if(this.Host == null) {

                this.Host = new PhysicalHost();
                this.Host.ApplyExploratoryFieldSpec(ec.NewChild("host"));

            } else {

                this.Host.ApplyExploratoryFieldSpec(ec.NewChild("host"));

            }
        }
        else if (this.Host != null && ec.Excludes("host",false))
        {
            this.Host = null;
        }
        //      C# -> List<JobRetryStatus>? RetryStatus
        // GraphQL -> retryStatus: [JobRetryStatus!]! (type)
        if (ec.Includes("retryStatus",false))
        {
            if(this.RetryStatus == null) {

                this.RetryStatus = new List<JobRetryStatus>();
                this.RetryStatus.ApplyExploratoryFieldSpec(ec.NewChild("retryStatus"));

            } else {

                this.RetryStatus.ApplyExploratoryFieldSpec(ec.NewChild("retryStatus"));

            }
        }
        else if (this.RetryStatus != null && ec.Excludes("retryStatus",false))
        {
            this.RetryStatus = null;
        }
        //      C# -> ActiveDirectoryForestRestoreStatus? Status
        // GraphQL -> status: ActiveDirectoryForestRestoreStatus! (type)
        if (ec.Includes("status",false))
        {
            if(this.Status == null) {

                this.Status = new ActiveDirectoryForestRestoreStatus();
                this.Status.ApplyExploratoryFieldSpec(ec.NewChild("status"));

            } else {

                this.Status.ApplyExploratoryFieldSpec(ec.NewChild("status"));

            }
        }
        else if (this.Status != null && ec.Excludes("status",false))
        {
            this.Status = null;
        }
    }


    #endregion

    } // class PromoteHostForestRestoreJobStatus
    
    #endregion

    public static class ListPromoteHostForestRestoreJobStatusExtensions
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
            this List<PromoteHostForestRestoreJobStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<PromoteHostForestRestoreJobStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<PromoteHostForestRestoreJobStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new PromoteHostForestRestoreJobStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<PromoteHostForestRestoreJobStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types