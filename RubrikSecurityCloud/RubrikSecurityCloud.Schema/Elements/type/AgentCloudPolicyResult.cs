// AgentCloudPolicyResult.cs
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
    #region AgentCloudPolicyResult
    public class AgentCloudPolicyResult: BaseType
    {
        #region members

        //      C# -> AgentCloudPolicyErrorType? ErrorType
        // GraphQL -> errorType: AgentCloudPolicyErrorType (enum)
        [JsonProperty("errorType")]
        public AgentCloudPolicyErrorType? ErrorType { get; set; }

        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String (scalar)
        [JsonProperty("errorMessage")]
        public System.String? ErrorMessage { get; set; }

        //      C# -> System.Int32? Index
        // GraphQL -> index: Int! (scalar)
        [JsonProperty("index")]
        public System.Int32? Index { get; set; }

        //      C# -> System.Boolean? IsSuccessful
        // GraphQL -> isSuccessful: Boolean! (scalar)
        [JsonProperty("isSuccessful")]
        public System.Boolean? IsSuccessful { get; set; }

        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: UUID (scalar)
        [JsonProperty("policyId")]
        public System.String? PolicyId { get; set; }

        //      C# -> AgentCloudPolicy? Policy
        // GraphQL -> policy: AgentCloudPolicy (type)
        [JsonProperty("policy")]
        public AgentCloudPolicy? Policy { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudPolicyResult";
    }

    public AgentCloudPolicyResult Set(
        AgentCloudPolicyErrorType? ErrorType = null,
        System.String? ErrorMessage = null,
        System.Int32? Index = null,
        System.Boolean? IsSuccessful = null,
        System.String? PolicyId = null,
        AgentCloudPolicy? Policy = null
    ) 
    {
        if ( ErrorType != null ) {
            this.ErrorType = ErrorType;
        }
        if ( ErrorMessage != null ) {
            this.ErrorMessage = ErrorMessage;
        }
        if ( Index != null ) {
            this.Index = Index;
        }
        if ( IsSuccessful != null ) {
            this.IsSuccessful = IsSuccessful;
        }
        if ( PolicyId != null ) {
            this.PolicyId = PolicyId;
        }
        if ( Policy != null ) {
            this.Policy = Policy;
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
        //      C# -> AgentCloudPolicyErrorType? ErrorType
        // GraphQL -> errorType: AgentCloudPolicyErrorType (enum)
        if (this.ErrorType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "errorType\n" ;
            } else {
                s += ind + "errorType\n" ;
            }
        }
        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String (scalar)
        if (this.ErrorMessage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "errorMessage\n" ;
            } else {
                s += ind + "errorMessage\n" ;
            }
        }
        //      C# -> System.Int32? Index
        // GraphQL -> index: Int! (scalar)
        if (this.Index != null) {
            if (conf.Flat) {
                s += conf.Prefix + "index\n" ;
            } else {
                s += ind + "index\n" ;
            }
        }
        //      C# -> System.Boolean? IsSuccessful
        // GraphQL -> isSuccessful: Boolean! (scalar)
        if (this.IsSuccessful != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isSuccessful\n" ;
            } else {
                s += ind + "isSuccessful\n" ;
            }
        }
        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: UUID (scalar)
        if (this.PolicyId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyId\n" ;
            } else {
                s += ind + "policyId\n" ;
            }
        }
        //      C# -> AgentCloudPolicy? Policy
        // GraphQL -> policy: AgentCloudPolicy (type)
        if (this.Policy != null) {
            var fspec = this.Policy.AsFieldSpec(conf.Child("policy"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "policy" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AgentCloudPolicyErrorType? ErrorType
        // GraphQL -> errorType: AgentCloudPolicyErrorType (enum)
        if (ec.Includes("errorType",true))
        {
            if(this.ErrorType == null) {

                this.ErrorType = new AgentCloudPolicyErrorType();

            } else {


            }
        }
        else if (this.ErrorType != null && ec.Excludes("errorType",true))
        {
            this.ErrorType = null;
        }
        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String (scalar)
        if (ec.Includes("errorMessage",true))
        {
            if(this.ErrorMessage == null) {

                this.ErrorMessage = "FETCH";

            } else {


            }
        }
        else if (this.ErrorMessage != null && ec.Excludes("errorMessage",true))
        {
            this.ErrorMessage = null;
        }
        //      C# -> System.Int32? Index
        // GraphQL -> index: Int! (scalar)
        if (ec.Includes("index",true))
        {
            if(this.Index == null) {

                this.Index = Int32.MinValue;

            } else {


            }
        }
        else if (this.Index != null && ec.Excludes("index",true))
        {
            this.Index = null;
        }
        //      C# -> System.Boolean? IsSuccessful
        // GraphQL -> isSuccessful: Boolean! (scalar)
        if (ec.Includes("isSuccessful",true))
        {
            if(this.IsSuccessful == null) {

                this.IsSuccessful = true;

            } else {


            }
        }
        else if (this.IsSuccessful != null && ec.Excludes("isSuccessful",true))
        {
            this.IsSuccessful = null;
        }
        //      C# -> System.String? PolicyId
        // GraphQL -> policyId: UUID (scalar)
        if (ec.Includes("policyId",true))
        {
            if(this.PolicyId == null) {

                this.PolicyId = "FETCH";

            } else {


            }
        }
        else if (this.PolicyId != null && ec.Excludes("policyId",true))
        {
            this.PolicyId = null;
        }
        //      C# -> AgentCloudPolicy? Policy
        // GraphQL -> policy: AgentCloudPolicy (type)
        if (ec.Includes("policy",false))
        {
            if(this.Policy == null) {

                this.Policy = new AgentCloudPolicy();
                this.Policy.ApplyExploratoryFieldSpec(ec.NewChild("policy"));

            } else {

                this.Policy.ApplyExploratoryFieldSpec(ec.NewChild("policy"));

            }
        }
        else if (this.Policy != null && ec.Excludes("policy",false))
        {
            this.Policy = null;
        }
    }


    #endregion

    } // class AgentCloudPolicyResult
    
    #endregion

    public static class ListAgentCloudPolicyResultExtensions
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
            this List<AgentCloudPolicyResult> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudPolicyResult> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudPolicyResult> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudPolicyResult());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudPolicyResult> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types