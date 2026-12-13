// AgentCloudPolicyDraft.cs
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
    #region AgentCloudPolicyDraft
    public class AgentCloudPolicyDraft: BaseType
    {
        #region members

        //      C# -> List<AgentCloudPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AgentCloudPolicySurface!]! (enum)
        [JsonProperty("enforcedSurfaces")]
        public List<AgentCloudPolicySurface>? EnforcedSurfaces { get; set; }

        //      C# -> AgentCloudPolicyEnforcementType? EnforcementType
        // GraphQL -> enforcementType: AgentCloudPolicyEnforcementType! (enum)
        [JsonProperty("enforcementType")]
        public AgentCloudPolicyEnforcementType? EnforcementType { get; set; }

        //      C# -> List<AgentCloudPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AgentCloudPolicySurface!]! (enum)
        [JsonProperty("monitoredSurfaces")]
        public List<AgentCloudPolicySurface>? MonitoredSurfaces { get; set; }

        //      C# -> AgentCloudPolicySeverity? Severity
        // GraphQL -> severity: AgentCloudPolicySeverity (enum)
        [JsonProperty("severity")]
        public AgentCloudPolicySeverity? Severity { get; set; }

        //      C# -> AgentCloudPolicyStatus? Status
        // GraphQL -> status: AgentCloudPolicyStatus! (enum)
        [JsonProperty("status")]
        public AgentCloudPolicyStatus? Status { get; set; }

        //      C# -> List<System.String>? Categories
        // GraphQL -> categories: [String!]! (scalar)
        [JsonProperty("categories")]
        public List<System.String>? Categories { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> AgentCloudBlockMessage? BlockMessage
        // GraphQL -> blockMessage: AgentCloudBlockMessage (type)
        [JsonProperty("blockMessage")]
        public AgentCloudBlockMessage? BlockMessage { get; set; }

        //      C# -> AgentCloudNaturalLanguageRule? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRule! (type)
        [JsonProperty("naturalLanguageRule")]
        public AgentCloudNaturalLanguageRule? NaturalLanguageRule { get; set; }

        //      C# -> AgentCloudPolicyScope? Scope
        // GraphQL -> scope: AgentCloudPolicyScope (type)
        [JsonProperty("scope")]
        public AgentCloudPolicyScope? Scope { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudPolicyDraft";
    }

    public AgentCloudPolicyDraft Set(
        List<AgentCloudPolicySurface>? EnforcedSurfaces = null,
        AgentCloudPolicyEnforcementType? EnforcementType = null,
        List<AgentCloudPolicySurface>? MonitoredSurfaces = null,
        AgentCloudPolicySeverity? Severity = null,
        AgentCloudPolicyStatus? Status = null,
        List<System.String>? Categories = null,
        System.String? Description = null,
        System.String? Name = null,
        AgentCloudBlockMessage? BlockMessage = null,
        AgentCloudNaturalLanguageRule? NaturalLanguageRule = null,
        AgentCloudPolicyScope? Scope = null
    ) 
    {
        if ( EnforcedSurfaces != null ) {
            this.EnforcedSurfaces = EnforcedSurfaces;
        }
        if ( EnforcementType != null ) {
            this.EnforcementType = EnforcementType;
        }
        if ( MonitoredSurfaces != null ) {
            this.MonitoredSurfaces = MonitoredSurfaces;
        }
        if ( Severity != null ) {
            this.Severity = Severity;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Categories != null ) {
            this.Categories = Categories;
        }
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( BlockMessage != null ) {
            this.BlockMessage = BlockMessage;
        }
        if ( NaturalLanguageRule != null ) {
            this.NaturalLanguageRule = NaturalLanguageRule;
        }
        if ( Scope != null ) {
            this.Scope = Scope;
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
        //      C# -> List<AgentCloudPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AgentCloudPolicySurface!]! (enum)
        if (this.EnforcedSurfaces != null) {
            if (conf.Flat) {
                s += conf.Prefix + "enforcedSurfaces\n" ;
            } else {
                s += ind + "enforcedSurfaces\n" ;
            }
        }
        //      C# -> AgentCloudPolicyEnforcementType? EnforcementType
        // GraphQL -> enforcementType: AgentCloudPolicyEnforcementType! (enum)
        if (this.EnforcementType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "enforcementType\n" ;
            } else {
                s += ind + "enforcementType\n" ;
            }
        }
        //      C# -> List<AgentCloudPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AgentCloudPolicySurface!]! (enum)
        if (this.MonitoredSurfaces != null) {
            if (conf.Flat) {
                s += conf.Prefix + "monitoredSurfaces\n" ;
            } else {
                s += ind + "monitoredSurfaces\n" ;
            }
        }
        //      C# -> AgentCloudPolicySeverity? Severity
        // GraphQL -> severity: AgentCloudPolicySeverity (enum)
        if (this.Severity != null) {
            if (conf.Flat) {
                s += conf.Prefix + "severity\n" ;
            } else {
                s += ind + "severity\n" ;
            }
        }
        //      C# -> AgentCloudPolicyStatus? Status
        // GraphQL -> status: AgentCloudPolicyStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> List<System.String>? Categories
        // GraphQL -> categories: [String!]! (scalar)
        if (this.Categories != null) {
            if (conf.Flat) {
                s += conf.Prefix + "categories\n" ;
            } else {
                s += ind + "categories\n" ;
            }
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (this.Description != null) {
            if (conf.Flat) {
                s += conf.Prefix + "description\n" ;
            } else {
                s += ind + "description\n" ;
            }
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> AgentCloudBlockMessage? BlockMessage
        // GraphQL -> blockMessage: AgentCloudBlockMessage (type)
        if (this.BlockMessage != null) {
            var fspec = this.BlockMessage.AsFieldSpec(conf.Child("blockMessage"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "blockMessage" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudNaturalLanguageRule? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRule! (type)
        if (this.NaturalLanguageRule != null) {
            var fspec = this.NaturalLanguageRule.AsFieldSpec(conf.Child("naturalLanguageRule"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "naturalLanguageRule" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudPolicyScope? Scope
        // GraphQL -> scope: AgentCloudPolicyScope (type)
        if (this.Scope != null) {
            var fspec = this.Scope.AsFieldSpec(conf.Child("scope"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "scope" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<AgentCloudPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AgentCloudPolicySurface!]! (enum)
        if (ec.Includes("enforcedSurfaces",true))
        {
            if(this.EnforcedSurfaces == null) {

                this.EnforcedSurfaces = new List<AgentCloudPolicySurface>();

            } else {


            }
        }
        else if (this.EnforcedSurfaces != null && ec.Excludes("enforcedSurfaces",true))
        {
            this.EnforcedSurfaces = null;
        }
        //      C# -> AgentCloudPolicyEnforcementType? EnforcementType
        // GraphQL -> enforcementType: AgentCloudPolicyEnforcementType! (enum)
        if (ec.Includes("enforcementType",true))
        {
            if(this.EnforcementType == null) {

                this.EnforcementType = new AgentCloudPolicyEnforcementType();

            } else {


            }
        }
        else if (this.EnforcementType != null && ec.Excludes("enforcementType",true))
        {
            this.EnforcementType = null;
        }
        //      C# -> List<AgentCloudPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AgentCloudPolicySurface!]! (enum)
        if (ec.Includes("monitoredSurfaces",true))
        {
            if(this.MonitoredSurfaces == null) {

                this.MonitoredSurfaces = new List<AgentCloudPolicySurface>();

            } else {


            }
        }
        else if (this.MonitoredSurfaces != null && ec.Excludes("monitoredSurfaces",true))
        {
            this.MonitoredSurfaces = null;
        }
        //      C# -> AgentCloudPolicySeverity? Severity
        // GraphQL -> severity: AgentCloudPolicySeverity (enum)
        if (ec.Includes("severity",true))
        {
            if(this.Severity == null) {

                this.Severity = new AgentCloudPolicySeverity();

            } else {


            }
        }
        else if (this.Severity != null && ec.Excludes("severity",true))
        {
            this.Severity = null;
        }
        //      C# -> AgentCloudPolicyStatus? Status
        // GraphQL -> status: AgentCloudPolicyStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new AgentCloudPolicyStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> List<System.String>? Categories
        // GraphQL -> categories: [String!]! (scalar)
        if (ec.Includes("categories",true))
        {
            if(this.Categories == null) {

                this.Categories = new List<System.String>();

            } else {


            }
        }
        else if (this.Categories != null && ec.Excludes("categories",true))
        {
            this.Categories = null;
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (ec.Includes("description",true))
        {
            if(this.Description == null) {

                this.Description = "FETCH";

            } else {


            }
        }
        else if (this.Description != null && ec.Excludes("description",true))
        {
            this.Description = null;
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> AgentCloudBlockMessage? BlockMessage
        // GraphQL -> blockMessage: AgentCloudBlockMessage (type)
        if (ec.Includes("blockMessage",false))
        {
            if(this.BlockMessage == null) {

                this.BlockMessage = new AgentCloudBlockMessage();
                this.BlockMessage.ApplyExploratoryFieldSpec(ec.NewChild("blockMessage"));

            } else {

                this.BlockMessage.ApplyExploratoryFieldSpec(ec.NewChild("blockMessage"));

            }
        }
        else if (this.BlockMessage != null && ec.Excludes("blockMessage",false))
        {
            this.BlockMessage = null;
        }
        //      C# -> AgentCloudNaturalLanguageRule? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRule! (type)
        if (ec.Includes("naturalLanguageRule",false))
        {
            if(this.NaturalLanguageRule == null) {

                this.NaturalLanguageRule = new AgentCloudNaturalLanguageRule();
                this.NaturalLanguageRule.ApplyExploratoryFieldSpec(ec.NewChild("naturalLanguageRule"));

            } else {

                this.NaturalLanguageRule.ApplyExploratoryFieldSpec(ec.NewChild("naturalLanguageRule"));

            }
        }
        else if (this.NaturalLanguageRule != null && ec.Excludes("naturalLanguageRule",false))
        {
            this.NaturalLanguageRule = null;
        }
        //      C# -> AgentCloudPolicyScope? Scope
        // GraphQL -> scope: AgentCloudPolicyScope (type)
        if (ec.Includes("scope",false))
        {
            if(this.Scope == null) {

                this.Scope = new AgentCloudPolicyScope();
                this.Scope.ApplyExploratoryFieldSpec(ec.NewChild("scope"));

            } else {

                this.Scope.ApplyExploratoryFieldSpec(ec.NewChild("scope"));

            }
        }
        else if (this.Scope != null && ec.Excludes("scope",false))
        {
            this.Scope = null;
        }
    }


    #endregion

    } // class AgentCloudPolicyDraft
    
    #endregion

    public static class ListAgentCloudPolicyDraftExtensions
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
            this List<AgentCloudPolicyDraft> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudPolicyDraft> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudPolicyDraft> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudPolicyDraft());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudPolicyDraft> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types