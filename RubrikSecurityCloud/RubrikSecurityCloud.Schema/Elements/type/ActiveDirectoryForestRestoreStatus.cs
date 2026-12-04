// ActiveDirectoryForestRestoreStatus.cs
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
    #region ActiveDirectoryForestRestoreStatus
    public class ActiveDirectoryForestRestoreStatus: BaseType
    {
        #region members

        //      C# -> ForestRecoveryDcStatus? DcStatus
        // GraphQL -> dcStatus: ForestRecoveryDcStatus! (enum)
        [JsonProperty("dcStatus")]
        public ForestRecoveryDcStatus? DcStatus { get; set; }

        //      C# -> ForestRecoveryJobPhase? Phase
        // GraphQL -> phase: ForestRecoveryJobPhase! (enum)
        [JsonProperty("phase")]
        public ForestRecoveryJobPhase? Phase { get; set; }

        //      C# -> System.String? StatusMessage
        // GraphQL -> statusMessage: String (scalar)
        [JsonProperty("statusMessage")]
        public System.String? StatusMessage { get; set; }

        //      C# -> ActiveDirectoryForestRestoreInfo? RestoreInfo
        // GraphQL -> restoreInfo: ActiveDirectoryForestRestoreInfo (type)
        [JsonProperty("restoreInfo")]
        public ActiveDirectoryForestRestoreInfo? RestoreInfo { get; set; }

        //      C# -> AsyncRequestStatus? Status
        // GraphQL -> status: AsyncRequestStatus (type)
        [JsonProperty("status")]
        public AsyncRequestStatus? Status { get; set; }

        //      C# -> List<ActiveDirectoryForestRestoreStepProgress>? Steps
        // GraphQL -> steps: [ActiveDirectoryForestRestoreStepProgress!]! (type)
        [JsonProperty("steps")]
        public List<ActiveDirectoryForestRestoreStepProgress>? Steps { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectoryForestRestoreStatus";
    }

    public ActiveDirectoryForestRestoreStatus Set(
        ForestRecoveryDcStatus? DcStatus = null,
        ForestRecoveryJobPhase? Phase = null,
        System.String? StatusMessage = null,
        ActiveDirectoryForestRestoreInfo? RestoreInfo = null,
        AsyncRequestStatus? Status = null,
        List<ActiveDirectoryForestRestoreStepProgress>? Steps = null
    ) 
    {
        if ( DcStatus != null ) {
            this.DcStatus = DcStatus;
        }
        if ( Phase != null ) {
            this.Phase = Phase;
        }
        if ( StatusMessage != null ) {
            this.StatusMessage = StatusMessage;
        }
        if ( RestoreInfo != null ) {
            this.RestoreInfo = RestoreInfo;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Steps != null ) {
            this.Steps = Steps;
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
        //      C# -> ForestRecoveryDcStatus? DcStatus
        // GraphQL -> dcStatus: ForestRecoveryDcStatus! (enum)
        if (this.DcStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dcStatus\n" ;
            } else {
                s += ind + "dcStatus\n" ;
            }
        }
        //      C# -> ForestRecoveryJobPhase? Phase
        // GraphQL -> phase: ForestRecoveryJobPhase! (enum)
        if (this.Phase != null) {
            if (conf.Flat) {
                s += conf.Prefix + "phase\n" ;
            } else {
                s += ind + "phase\n" ;
            }
        }
        //      C# -> System.String? StatusMessage
        // GraphQL -> statusMessage: String (scalar)
        if (this.StatusMessage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "statusMessage\n" ;
            } else {
                s += ind + "statusMessage\n" ;
            }
        }
        //      C# -> ActiveDirectoryForestRestoreInfo? RestoreInfo
        // GraphQL -> restoreInfo: ActiveDirectoryForestRestoreInfo (type)
        if (this.RestoreInfo != null) {
            var fspec = this.RestoreInfo.AsFieldSpec(conf.Child("restoreInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "restoreInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AsyncRequestStatus? Status
        // GraphQL -> status: AsyncRequestStatus (type)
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
        //      C# -> List<ActiveDirectoryForestRestoreStepProgress>? Steps
        // GraphQL -> steps: [ActiveDirectoryForestRestoreStepProgress!]! (type)
        if (this.Steps != null) {
            var fspec = this.Steps.AsFieldSpec(conf.Child("steps"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "steps" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ForestRecoveryDcStatus? DcStatus
        // GraphQL -> dcStatus: ForestRecoveryDcStatus! (enum)
        if (ec.Includes("dcStatus",true))
        {
            if(this.DcStatus == null) {

                this.DcStatus = new ForestRecoveryDcStatus();

            } else {


            }
        }
        else if (this.DcStatus != null && ec.Excludes("dcStatus",true))
        {
            this.DcStatus = null;
        }
        //      C# -> ForestRecoveryJobPhase? Phase
        // GraphQL -> phase: ForestRecoveryJobPhase! (enum)
        if (ec.Includes("phase",true))
        {
            if(this.Phase == null) {

                this.Phase = new ForestRecoveryJobPhase();

            } else {


            }
        }
        else if (this.Phase != null && ec.Excludes("phase",true))
        {
            this.Phase = null;
        }
        //      C# -> System.String? StatusMessage
        // GraphQL -> statusMessage: String (scalar)
        if (ec.Includes("statusMessage",true))
        {
            if(this.StatusMessage == null) {

                this.StatusMessage = "FETCH";

            } else {


            }
        }
        else if (this.StatusMessage != null && ec.Excludes("statusMessage",true))
        {
            this.StatusMessage = null;
        }
        //      C# -> ActiveDirectoryForestRestoreInfo? RestoreInfo
        // GraphQL -> restoreInfo: ActiveDirectoryForestRestoreInfo (type)
        if (ec.Includes("restoreInfo",false))
        {
            if(this.RestoreInfo == null) {

                this.RestoreInfo = new ActiveDirectoryForestRestoreInfo();
                this.RestoreInfo.ApplyExploratoryFieldSpec(ec.NewChild("restoreInfo"));

            } else {

                this.RestoreInfo.ApplyExploratoryFieldSpec(ec.NewChild("restoreInfo"));

            }
        }
        else if (this.RestoreInfo != null && ec.Excludes("restoreInfo",false))
        {
            this.RestoreInfo = null;
        }
        //      C# -> AsyncRequestStatus? Status
        // GraphQL -> status: AsyncRequestStatus (type)
        if (ec.Includes("status",false))
        {
            if(this.Status == null) {

                this.Status = new AsyncRequestStatus();
                this.Status.ApplyExploratoryFieldSpec(ec.NewChild("status"));

            } else {

                this.Status.ApplyExploratoryFieldSpec(ec.NewChild("status"));

            }
        }
        else if (this.Status != null && ec.Excludes("status",false))
        {
            this.Status = null;
        }
        //      C# -> List<ActiveDirectoryForestRestoreStepProgress>? Steps
        // GraphQL -> steps: [ActiveDirectoryForestRestoreStepProgress!]! (type)
        if (ec.Includes("steps",false))
        {
            if(this.Steps == null) {

                this.Steps = new List<ActiveDirectoryForestRestoreStepProgress>();
                this.Steps.ApplyExploratoryFieldSpec(ec.NewChild("steps"));

            } else {

                this.Steps.ApplyExploratoryFieldSpec(ec.NewChild("steps"));

            }
        }
        else if (this.Steps != null && ec.Excludes("steps",false))
        {
            this.Steps = null;
        }
    }


    #endregion

    } // class ActiveDirectoryForestRestoreStatus
    
    #endregion

    public static class ListActiveDirectoryForestRestoreStatusExtensions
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
            this List<ActiveDirectoryForestRestoreStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectoryForestRestoreStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectoryForestRestoreStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectoryForestRestoreStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectoryForestRestoreStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types