// ActiveDirectoryForestRestoreStepProgress.cs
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
    #region ActiveDirectoryForestRestoreStepProgress
    public class ActiveDirectoryForestRestoreStepProgress: BaseType
    {
        #region members

        //      C# -> ForestRecoveryStep? ForestRecoveryStep
        // GraphQL -> forestRecoveryStep: ForestRecoveryStep! (enum)
        [JsonProperty("forestRecoveryStep")]
        public ForestRecoveryStep? ForestRecoveryStep { get; set; }

        //      C# -> ForestRecoveryStep? ParentStep
        // GraphQL -> parentStep: ForestRecoveryStep (enum)
        [JsonProperty("parentStep")]
        public ForestRecoveryStep? ParentStep { get; set; }

        //      C# -> ForestRecoveryStepStatus? Status
        // GraphQL -> status: ForestRecoveryStepStatus! (enum)
        [JsonProperty("status")]
        public ForestRecoveryStepStatus? Status { get; set; }

        //      C# -> DateTime? EndTime
        // GraphQL -> endTime: DateTime (scalar)
        [JsonProperty("endTime")]
        public DateTime? EndTime { get; set; }

        //      C# -> System.Boolean? IsSubStep
        // GraphQL -> isSubStep: Boolean (scalar)
        [JsonProperty("isSubStep")]
        public System.Boolean? IsSubStep { get; set; }

        //      C# -> System.Single? ProgressPercentage
        // GraphQL -> progressPercentage: Float! (scalar)
        [JsonProperty("progressPercentage")]
        public System.Single? ProgressPercentage { get; set; }

        //      C# -> System.Boolean? ShouldIgnoreFailure
        // GraphQL -> shouldIgnoreFailure: Boolean! (scalar)
        [JsonProperty("shouldIgnoreFailure")]
        public System.Boolean? ShouldIgnoreFailure { get; set; }

        //      C# -> DateTime? StartTime
        // GraphQL -> startTime: DateTime (scalar)
        [JsonProperty("startTime")]
        public DateTime? StartTime { get; set; }

        //      C# -> System.String? StatusMessage
        // GraphQL -> statusMessage: String (scalar)
        [JsonProperty("statusMessage")]
        public System.String? StatusMessage { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectoryForestRestoreStepProgress";
    }

    public ActiveDirectoryForestRestoreStepProgress Set(
        ForestRecoveryStep? ForestRecoveryStep = null,
        ForestRecoveryStep? ParentStep = null,
        ForestRecoveryStepStatus? Status = null,
        DateTime? EndTime = null,
        System.Boolean? IsSubStep = null,
        System.Single? ProgressPercentage = null,
        System.Boolean? ShouldIgnoreFailure = null,
        DateTime? StartTime = null,
        System.String? StatusMessage = null
    ) 
    {
        if ( ForestRecoveryStep != null ) {
            this.ForestRecoveryStep = ForestRecoveryStep;
        }
        if ( ParentStep != null ) {
            this.ParentStep = ParentStep;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( EndTime != null ) {
            this.EndTime = EndTime;
        }
        if ( IsSubStep != null ) {
            this.IsSubStep = IsSubStep;
        }
        if ( ProgressPercentage != null ) {
            this.ProgressPercentage = ProgressPercentage;
        }
        if ( ShouldIgnoreFailure != null ) {
            this.ShouldIgnoreFailure = ShouldIgnoreFailure;
        }
        if ( StartTime != null ) {
            this.StartTime = StartTime;
        }
        if ( StatusMessage != null ) {
            this.StatusMessage = StatusMessage;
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
        //      C# -> ForestRecoveryStep? ForestRecoveryStep
        // GraphQL -> forestRecoveryStep: ForestRecoveryStep! (enum)
        if (this.ForestRecoveryStep != null) {
            if (conf.Flat) {
                s += conf.Prefix + "forestRecoveryStep\n" ;
            } else {
                s += ind + "forestRecoveryStep\n" ;
            }
        }
        //      C# -> ForestRecoveryStep? ParentStep
        // GraphQL -> parentStep: ForestRecoveryStep (enum)
        if (this.ParentStep != null) {
            if (conf.Flat) {
                s += conf.Prefix + "parentStep\n" ;
            } else {
                s += ind + "parentStep\n" ;
            }
        }
        //      C# -> ForestRecoveryStepStatus? Status
        // GraphQL -> status: ForestRecoveryStepStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> DateTime? EndTime
        // GraphQL -> endTime: DateTime (scalar)
        if (this.EndTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "endTime\n" ;
            } else {
                s += ind + "endTime\n" ;
            }
        }
        //      C# -> System.Boolean? IsSubStep
        // GraphQL -> isSubStep: Boolean (scalar)
        if (this.IsSubStep != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isSubStep\n" ;
            } else {
                s += ind + "isSubStep\n" ;
            }
        }
        //      C# -> System.Single? ProgressPercentage
        // GraphQL -> progressPercentage: Float! (scalar)
        if (this.ProgressPercentage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "progressPercentage\n" ;
            } else {
                s += ind + "progressPercentage\n" ;
            }
        }
        //      C# -> System.Boolean? ShouldIgnoreFailure
        // GraphQL -> shouldIgnoreFailure: Boolean! (scalar)
        if (this.ShouldIgnoreFailure != null) {
            if (conf.Flat) {
                s += conf.Prefix + "shouldIgnoreFailure\n" ;
            } else {
                s += ind + "shouldIgnoreFailure\n" ;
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
        //      C# -> System.String? StatusMessage
        // GraphQL -> statusMessage: String (scalar)
        if (this.StatusMessage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "statusMessage\n" ;
            } else {
                s += ind + "statusMessage\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ForestRecoveryStep? ForestRecoveryStep
        // GraphQL -> forestRecoveryStep: ForestRecoveryStep! (enum)
        if (ec.Includes("forestRecoveryStep",true))
        {
            if(this.ForestRecoveryStep == null) {

                this.ForestRecoveryStep = new ForestRecoveryStep();

            } else {


            }
        }
        else if (this.ForestRecoveryStep != null && ec.Excludes("forestRecoveryStep",true))
        {
            this.ForestRecoveryStep = null;
        }
        //      C# -> ForestRecoveryStep? ParentStep
        // GraphQL -> parentStep: ForestRecoveryStep (enum)
        if (ec.Includes("parentStep",true))
        {
            if(this.ParentStep == null) {

                this.ParentStep = new ForestRecoveryStep();

            } else {


            }
        }
        else if (this.ParentStep != null && ec.Excludes("parentStep",true))
        {
            this.ParentStep = null;
        }
        //      C# -> ForestRecoveryStepStatus? Status
        // GraphQL -> status: ForestRecoveryStepStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new ForestRecoveryStepStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> DateTime? EndTime
        // GraphQL -> endTime: DateTime (scalar)
        if (ec.Includes("endTime",true))
        {
            if(this.EndTime == null) {

                this.EndTime = new DateTime();

            } else {


            }
        }
        else if (this.EndTime != null && ec.Excludes("endTime",true))
        {
            this.EndTime = null;
        }
        //      C# -> System.Boolean? IsSubStep
        // GraphQL -> isSubStep: Boolean (scalar)
        if (ec.Includes("isSubStep",true))
        {
            if(this.IsSubStep == null) {

                this.IsSubStep = true;

            } else {


            }
        }
        else if (this.IsSubStep != null && ec.Excludes("isSubStep",true))
        {
            this.IsSubStep = null;
        }
        //      C# -> System.Single? ProgressPercentage
        // GraphQL -> progressPercentage: Float! (scalar)
        if (ec.Includes("progressPercentage",true))
        {
            if(this.ProgressPercentage == null) {

                this.ProgressPercentage = new System.Single();

            } else {


            }
        }
        else if (this.ProgressPercentage != null && ec.Excludes("progressPercentage",true))
        {
            this.ProgressPercentage = null;
        }
        //      C# -> System.Boolean? ShouldIgnoreFailure
        // GraphQL -> shouldIgnoreFailure: Boolean! (scalar)
        if (ec.Includes("shouldIgnoreFailure",true))
        {
            if(this.ShouldIgnoreFailure == null) {

                this.ShouldIgnoreFailure = true;

            } else {


            }
        }
        else if (this.ShouldIgnoreFailure != null && ec.Excludes("shouldIgnoreFailure",true))
        {
            this.ShouldIgnoreFailure = null;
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
    }


    #endregion

    } // class ActiveDirectoryForestRestoreStepProgress
    
    #endregion

    public static class ListActiveDirectoryForestRestoreStepProgressExtensions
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
            this List<ActiveDirectoryForestRestoreStepProgress> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectoryForestRestoreStepProgress> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectoryForestRestoreStepProgress> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectoryForestRestoreStepProgress());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectoryForestRestoreStepProgress> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types