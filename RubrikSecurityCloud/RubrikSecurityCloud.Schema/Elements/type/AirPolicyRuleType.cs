// AirPolicyRuleType.cs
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
    #region AirPolicyRuleType
    public class AirPolicyRuleType: BaseType
    {
        #region members

        //      C# -> AirAgentPolicyRule? AgentRule
        // GraphQL -> agentRule: AirAgentPolicyRule (type)
        [JsonProperty("agentRule")]
        public AirAgentPolicyRule? AgentRule { get; set; }

        //      C# -> AirConnectionPolicyRule? ConnectionRule
        // GraphQL -> connectionRule: AirConnectionPolicyRule (type)
        [JsonProperty("connectionRule")]
        public AirConnectionPolicyRule? ConnectionRule { get; set; }

        //      C# -> AirEvaluationCodePolicyRule? EvaluationCodeRule
        // GraphQL -> evaluationCodeRule: AirEvaluationCodePolicyRule (type)
        [JsonProperty("evaluationCodeRule")]
        public AirEvaluationCodePolicyRule? EvaluationCodeRule { get; set; }

        //      C# -> AirMcpServerPolicyRule? McpServerRule
        // GraphQL -> mcpServerRule: AirMcpServerPolicyRule (type)
        [JsonProperty("mcpServerRule")]
        public AirMcpServerPolicyRule? McpServerRule { get; set; }

        //      C# -> AirModelPolicyRule? ModelRule
        // GraphQL -> modelRule: AirModelPolicyRule (type)
        [JsonProperty("modelRule")]
        public AirModelPolicyRule? ModelRule { get; set; }

        //      C# -> AirNlPolicyRule? NlPolicyRule
        // GraphQL -> nlPolicyRule: AirNLPolicyRule (type)
        [JsonProperty("nlPolicyRule")]
        public AirNlPolicyRule? NlPolicyRule { get; set; }

        //      C# -> AirToolPolicyRule? ToolRule
        // GraphQL -> toolRule: AirToolPolicyRule (type)
        [JsonProperty("toolRule")]
        public AirToolPolicyRule? ToolRule { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirPolicyRuleType";
    }

    public AirPolicyRuleType Set(
        AirAgentPolicyRule? AgentRule = null,
        AirConnectionPolicyRule? ConnectionRule = null,
        AirEvaluationCodePolicyRule? EvaluationCodeRule = null,
        AirMcpServerPolicyRule? McpServerRule = null,
        AirModelPolicyRule? ModelRule = null,
        AirNlPolicyRule? NlPolicyRule = null,
        AirToolPolicyRule? ToolRule = null
    ) 
    {
        if ( AgentRule != null ) {
            this.AgentRule = AgentRule;
        }
        if ( ConnectionRule != null ) {
            this.ConnectionRule = ConnectionRule;
        }
        if ( EvaluationCodeRule != null ) {
            this.EvaluationCodeRule = EvaluationCodeRule;
        }
        if ( McpServerRule != null ) {
            this.McpServerRule = McpServerRule;
        }
        if ( ModelRule != null ) {
            this.ModelRule = ModelRule;
        }
        if ( NlPolicyRule != null ) {
            this.NlPolicyRule = NlPolicyRule;
        }
        if ( ToolRule != null ) {
            this.ToolRule = ToolRule;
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
        //      C# -> AirAgentPolicyRule? AgentRule
        // GraphQL -> agentRule: AirAgentPolicyRule (type)
        if (this.AgentRule != null) {
            var fspec = this.AgentRule.AsFieldSpec(conf.Child("agentRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "agentRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirConnectionPolicyRule? ConnectionRule
        // GraphQL -> connectionRule: AirConnectionPolicyRule (type)
        if (this.ConnectionRule != null) {
            var fspec = this.ConnectionRule.AsFieldSpec(conf.Child("connectionRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "connectionRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirEvaluationCodePolicyRule? EvaluationCodeRule
        // GraphQL -> evaluationCodeRule: AirEvaluationCodePolicyRule (type)
        if (this.EvaluationCodeRule != null) {
            var fspec = this.EvaluationCodeRule.AsFieldSpec(conf.Child("evaluationCodeRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "evaluationCodeRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirMcpServerPolicyRule? McpServerRule
        // GraphQL -> mcpServerRule: AirMcpServerPolicyRule (type)
        if (this.McpServerRule != null) {
            var fspec = this.McpServerRule.AsFieldSpec(conf.Child("mcpServerRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "mcpServerRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirModelPolicyRule? ModelRule
        // GraphQL -> modelRule: AirModelPolicyRule (type)
        if (this.ModelRule != null) {
            var fspec = this.ModelRule.AsFieldSpec(conf.Child("modelRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "modelRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirNlPolicyRule? NlPolicyRule
        // GraphQL -> nlPolicyRule: AirNLPolicyRule (type)
        if (this.NlPolicyRule != null) {
            var fspec = this.NlPolicyRule.AsFieldSpec(conf.Child("nlPolicyRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "nlPolicyRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirToolPolicyRule? ToolRule
        // GraphQL -> toolRule: AirToolPolicyRule (type)
        if (this.ToolRule != null) {
            var fspec = this.ToolRule.AsFieldSpec(conf.Child("toolRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "toolRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AirAgentPolicyRule? AgentRule
        // GraphQL -> agentRule: AirAgentPolicyRule (type)
        if (ec.Includes("agentRule",false))
        {
            if(this.AgentRule == null) {

                this.AgentRule = new AirAgentPolicyRule();
                this.AgentRule.ApplyExploratoryFieldSpec(ec.NewChild("agentRule"));

            } else {

                this.AgentRule.ApplyExploratoryFieldSpec(ec.NewChild("agentRule"));

            }
        }
        else if (this.AgentRule != null && ec.Excludes("agentRule",false))
        {
            this.AgentRule = null;
        }
        //      C# -> AirConnectionPolicyRule? ConnectionRule
        // GraphQL -> connectionRule: AirConnectionPolicyRule (type)
        if (ec.Includes("connectionRule",false))
        {
            if(this.ConnectionRule == null) {

                this.ConnectionRule = new AirConnectionPolicyRule();
                this.ConnectionRule.ApplyExploratoryFieldSpec(ec.NewChild("connectionRule"));

            } else {

                this.ConnectionRule.ApplyExploratoryFieldSpec(ec.NewChild("connectionRule"));

            }
        }
        else if (this.ConnectionRule != null && ec.Excludes("connectionRule",false))
        {
            this.ConnectionRule = null;
        }
        //      C# -> AirEvaluationCodePolicyRule? EvaluationCodeRule
        // GraphQL -> evaluationCodeRule: AirEvaluationCodePolicyRule (type)
        if (ec.Includes("evaluationCodeRule",false))
        {
            if(this.EvaluationCodeRule == null) {

                this.EvaluationCodeRule = new AirEvaluationCodePolicyRule();
                this.EvaluationCodeRule.ApplyExploratoryFieldSpec(ec.NewChild("evaluationCodeRule"));

            } else {

                this.EvaluationCodeRule.ApplyExploratoryFieldSpec(ec.NewChild("evaluationCodeRule"));

            }
        }
        else if (this.EvaluationCodeRule != null && ec.Excludes("evaluationCodeRule",false))
        {
            this.EvaluationCodeRule = null;
        }
        //      C# -> AirMcpServerPolicyRule? McpServerRule
        // GraphQL -> mcpServerRule: AirMcpServerPolicyRule (type)
        if (ec.Includes("mcpServerRule",false))
        {
            if(this.McpServerRule == null) {

                this.McpServerRule = new AirMcpServerPolicyRule();
                this.McpServerRule.ApplyExploratoryFieldSpec(ec.NewChild("mcpServerRule"));

            } else {

                this.McpServerRule.ApplyExploratoryFieldSpec(ec.NewChild("mcpServerRule"));

            }
        }
        else if (this.McpServerRule != null && ec.Excludes("mcpServerRule",false))
        {
            this.McpServerRule = null;
        }
        //      C# -> AirModelPolicyRule? ModelRule
        // GraphQL -> modelRule: AirModelPolicyRule (type)
        if (ec.Includes("modelRule",false))
        {
            if(this.ModelRule == null) {

                this.ModelRule = new AirModelPolicyRule();
                this.ModelRule.ApplyExploratoryFieldSpec(ec.NewChild("modelRule"));

            } else {

                this.ModelRule.ApplyExploratoryFieldSpec(ec.NewChild("modelRule"));

            }
        }
        else if (this.ModelRule != null && ec.Excludes("modelRule",false))
        {
            this.ModelRule = null;
        }
        //      C# -> AirNlPolicyRule? NlPolicyRule
        // GraphQL -> nlPolicyRule: AirNLPolicyRule (type)
        if (ec.Includes("nlPolicyRule",false))
        {
            if(this.NlPolicyRule == null) {

                this.NlPolicyRule = new AirNlPolicyRule();
                this.NlPolicyRule.ApplyExploratoryFieldSpec(ec.NewChild("nlPolicyRule"));

            } else {

                this.NlPolicyRule.ApplyExploratoryFieldSpec(ec.NewChild("nlPolicyRule"));

            }
        }
        else if (this.NlPolicyRule != null && ec.Excludes("nlPolicyRule",false))
        {
            this.NlPolicyRule = null;
        }
        //      C# -> AirToolPolicyRule? ToolRule
        // GraphQL -> toolRule: AirToolPolicyRule (type)
        if (ec.Includes("toolRule",false))
        {
            if(this.ToolRule == null) {

                this.ToolRule = new AirToolPolicyRule();
                this.ToolRule.ApplyExploratoryFieldSpec(ec.NewChild("toolRule"));

            } else {

                this.ToolRule.ApplyExploratoryFieldSpec(ec.NewChild("toolRule"));

            }
        }
        else if (this.ToolRule != null && ec.Excludes("toolRule",false))
        {
            this.ToolRule = null;
        }
    }


    #endregion

    } // class AirPolicyRuleType
    
    #endregion

    public static class ListAirPolicyRuleTypeExtensions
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
            this List<AirPolicyRuleType> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirPolicyRuleType> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirPolicyRuleType> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirPolicyRuleType());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirPolicyRuleType> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types