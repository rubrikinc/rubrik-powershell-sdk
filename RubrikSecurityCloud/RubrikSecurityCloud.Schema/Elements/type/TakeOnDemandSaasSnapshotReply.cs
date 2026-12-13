// TakeOnDemandSaasSnapshotReply.cs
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
    #region TakeOnDemandSaasSnapshotReply
    public class TakeOnDemandSaasSnapshotReply: BaseType
    {
        #region members

        //      C# -> List<SaasAsyncJobError>? Errors
        // GraphQL -> errors: [SaasAsyncJobError!]! (type)
        [JsonProperty("errors")]
        public List<SaasAsyncJobError>? Errors { get; set; }

        //      C# -> List<SaasAsyncJobInfo>? JobInfos
        // GraphQL -> jobInfos: [SaasAsyncJobInfo!]! (type)
        [JsonProperty("jobInfos")]
        public List<SaasAsyncJobInfo>? JobInfos { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "TakeOnDemandSaasSnapshotReply";
    }

    public TakeOnDemandSaasSnapshotReply Set(
        List<SaasAsyncJobError>? Errors = null,
        List<SaasAsyncJobInfo>? JobInfos = null
    ) 
    {
        if ( Errors != null ) {
            this.Errors = Errors;
        }
        if ( JobInfos != null ) {
            this.JobInfos = JobInfos;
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
        //      C# -> List<SaasAsyncJobError>? Errors
        // GraphQL -> errors: [SaasAsyncJobError!]! (type)
        if (this.Errors != null) {
            var fspec = this.Errors.AsFieldSpec(conf.Child("errors"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "errors" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<SaasAsyncJobInfo>? JobInfos
        // GraphQL -> jobInfos: [SaasAsyncJobInfo!]! (type)
        if (this.JobInfos != null) {
            var fspec = this.JobInfos.AsFieldSpec(conf.Child("jobInfos"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "jobInfos" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<SaasAsyncJobError>? Errors
        // GraphQL -> errors: [SaasAsyncJobError!]! (type)
        if (ec.Includes("errors",false))
        {
            if(this.Errors == null) {

                this.Errors = new List<SaasAsyncJobError>();
                this.Errors.ApplyExploratoryFieldSpec(ec.NewChild("errors"));

            } else {

                this.Errors.ApplyExploratoryFieldSpec(ec.NewChild("errors"));

            }
        }
        else if (this.Errors != null && ec.Excludes("errors",false))
        {
            this.Errors = null;
        }
        //      C# -> List<SaasAsyncJobInfo>? JobInfos
        // GraphQL -> jobInfos: [SaasAsyncJobInfo!]! (type)
        if (ec.Includes("jobInfos",false))
        {
            if(this.JobInfos == null) {

                this.JobInfos = new List<SaasAsyncJobInfo>();
                this.JobInfos.ApplyExploratoryFieldSpec(ec.NewChild("jobInfos"));

            } else {

                this.JobInfos.ApplyExploratoryFieldSpec(ec.NewChild("jobInfos"));

            }
        }
        else if (this.JobInfos != null && ec.Excludes("jobInfos",false))
        {
            this.JobInfos = null;
        }
    }


    #endregion

    } // class TakeOnDemandSaasSnapshotReply
    
    #endregion

    public static class ListTakeOnDemandSaasSnapshotReplyExtensions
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
            this List<TakeOnDemandSaasSnapshotReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<TakeOnDemandSaasSnapshotReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<TakeOnDemandSaasSnapshotReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new TakeOnDemandSaasSnapshotReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<TakeOnDemandSaasSnapshotReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types