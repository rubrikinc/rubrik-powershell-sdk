// UpdateAgentCloudPoliciesReply.cs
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
    #region UpdateAgentCloudPoliciesReply
    public class UpdateAgentCloudPoliciesReply: BaseType
    {
        #region members

        //      C# -> System.Int32? DismissedAlertCount
        // GraphQL -> dismissedAlertCount: Int! (scalar)
        [JsonProperty("dismissedAlertCount")]
        public System.Int32? DismissedAlertCount { get; set; }

        //      C# -> System.Int32? DismissedViolationCount
        // GraphQL -> dismissedViolationCount: Int! (scalar)
        [JsonProperty("dismissedViolationCount")]
        public System.Int32? DismissedViolationCount { get; set; }

        //      C# -> System.Boolean? IsEnforcementPending
        // GraphQL -> isEnforcementPending: Boolean! (scalar)
        [JsonProperty("isEnforcementPending")]
        public System.Boolean? IsEnforcementPending { get; set; }

        //      C# -> List<AgentCloudPolicyResult>? Results
        // GraphQL -> results: [AgentCloudPolicyResult!]! (type)
        [JsonProperty("results")]
        public List<AgentCloudPolicyResult>? Results { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "UpdateAgentCloudPoliciesReply";
    }

    public UpdateAgentCloudPoliciesReply Set(
        System.Int32? DismissedAlertCount = null,
        System.Int32? DismissedViolationCount = null,
        System.Boolean? IsEnforcementPending = null,
        List<AgentCloudPolicyResult>? Results = null
    ) 
    {
        if ( DismissedAlertCount != null ) {
            this.DismissedAlertCount = DismissedAlertCount;
        }
        if ( DismissedViolationCount != null ) {
            this.DismissedViolationCount = DismissedViolationCount;
        }
        if ( IsEnforcementPending != null ) {
            this.IsEnforcementPending = IsEnforcementPending;
        }
        if ( Results != null ) {
            this.Results = Results;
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
        //      C# -> System.Int32? DismissedAlertCount
        // GraphQL -> dismissedAlertCount: Int! (scalar)
        if (this.DismissedAlertCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dismissedAlertCount\n" ;
            } else {
                s += ind + "dismissedAlertCount\n" ;
            }
        }
        //      C# -> System.Int32? DismissedViolationCount
        // GraphQL -> dismissedViolationCount: Int! (scalar)
        if (this.DismissedViolationCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dismissedViolationCount\n" ;
            } else {
                s += ind + "dismissedViolationCount\n" ;
            }
        }
        //      C# -> System.Boolean? IsEnforcementPending
        // GraphQL -> isEnforcementPending: Boolean! (scalar)
        if (this.IsEnforcementPending != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isEnforcementPending\n" ;
            } else {
                s += ind + "isEnforcementPending\n" ;
            }
        }
        //      C# -> List<AgentCloudPolicyResult>? Results
        // GraphQL -> results: [AgentCloudPolicyResult!]! (type)
        if (this.Results != null) {
            var fspec = this.Results.AsFieldSpec(conf.Child("results"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "results" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? DismissedAlertCount
        // GraphQL -> dismissedAlertCount: Int! (scalar)
        if (ec.Includes("dismissedAlertCount",true))
        {
            if(this.DismissedAlertCount == null) {

                this.DismissedAlertCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.DismissedAlertCount != null && ec.Excludes("dismissedAlertCount",true))
        {
            this.DismissedAlertCount = null;
        }
        //      C# -> System.Int32? DismissedViolationCount
        // GraphQL -> dismissedViolationCount: Int! (scalar)
        if (ec.Includes("dismissedViolationCount",true))
        {
            if(this.DismissedViolationCount == null) {

                this.DismissedViolationCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.DismissedViolationCount != null && ec.Excludes("dismissedViolationCount",true))
        {
            this.DismissedViolationCount = null;
        }
        //      C# -> System.Boolean? IsEnforcementPending
        // GraphQL -> isEnforcementPending: Boolean! (scalar)
        if (ec.Includes("isEnforcementPending",true))
        {
            if(this.IsEnforcementPending == null) {

                this.IsEnforcementPending = true;

            } else {


            }
        }
        else if (this.IsEnforcementPending != null && ec.Excludes("isEnforcementPending",true))
        {
            this.IsEnforcementPending = null;
        }
        //      C# -> List<AgentCloudPolicyResult>? Results
        // GraphQL -> results: [AgentCloudPolicyResult!]! (type)
        if (ec.Includes("results",false))
        {
            if(this.Results == null) {

                this.Results = new List<AgentCloudPolicyResult>();
                this.Results.ApplyExploratoryFieldSpec(ec.NewChild("results"));

            } else {

                this.Results.ApplyExploratoryFieldSpec(ec.NewChild("results"));

            }
        }
        else if (this.Results != null && ec.Excludes("results",false))
        {
            this.Results = null;
        }
    }


    #endregion

    } // class UpdateAgentCloudPoliciesReply
    
    #endregion

    public static class ListUpdateAgentCloudPoliciesReplyExtensions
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
            this List<UpdateAgentCloudPoliciesReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<UpdateAgentCloudPoliciesReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<UpdateAgentCloudPoliciesReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new UpdateAgentCloudPoliciesReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<UpdateAgentCloudPoliciesReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types