// AgentCloudPolicy.cs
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
    #region AgentCloudPolicy
    public class AgentCloudPolicy: BaseType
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
        // GraphQL -> severity: AgentCloudPolicySeverity! (enum)
        [JsonProperty("severity")]
        public AgentCloudPolicySeverity? Severity { get; set; }

        //      C# -> AgentCloudPolicySource? Source
        // GraphQL -> source: AgentCloudPolicySource! (enum)
        [JsonProperty("source")]
        public AgentCloudPolicySource? Source { get; set; }

        //      C# -> AgentCloudPolicyStatus? Status
        // GraphQL -> status: AgentCloudPolicyStatus! (enum)
        [JsonProperty("status")]
        public AgentCloudPolicyStatus? Status { get; set; }

        //      C# -> System.Int32? ActiveAlertCount
        // GraphQL -> activeAlertCount: Int! (scalar)
        [JsonProperty("activeAlertCount")]
        public System.Int32? ActiveAlertCount { get; set; }

        //      C# -> System.Int32? ActiveViolationCount
        // GraphQL -> activeViolationCount: Int! (scalar)
        [JsonProperty("activeViolationCount")]
        public System.Int32? ActiveViolationCount { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.Boolean? DoesProduceViolations
        // GraphQL -> doesProduceViolations: Boolean! (scalar)
        [JsonProperty("doesProduceViolations")]
        public System.Boolean? DoesProduceViolations { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsAddedToAccount
        // GraphQL -> isAddedToAccount: Boolean! (scalar)
        [JsonProperty("isAddedToAccount")]
        public System.Boolean? IsAddedToAccount { get; set; }

        //      C# -> DateTime? LastUpdatedAt
        // GraphQL -> lastUpdatedAt: DateTime (scalar)
        [JsonProperty("lastUpdatedAt")]
        public DateTime? LastUpdatedAt { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> AgentCloudBlockMessage? BlockMessage
        // GraphQL -> blockMessage: AgentCloudBlockMessage (type)
        [JsonProperty("blockMessage")]
        public AgentCloudBlockMessage? BlockMessage { get; set; }

        //      C# -> List<AgentCloudPolicyCategory>? Categories
        // GraphQL -> categories: [AgentCloudPolicyCategory!]! (type)
        [JsonProperty("categories")]
        public List<AgentCloudPolicyCategory>? Categories { get; set; }

        //      C# -> List<AgentCloudEnforcementTypeAvailability>? EnforcementTypeAvailability
        // GraphQL -> enforcementTypeAvailability: [AgentCloudEnforcementTypeAvailability!]! (type)
        [JsonProperty("enforcementTypeAvailability")]
        public List<AgentCloudEnforcementTypeAvailability>? EnforcementTypeAvailability { get; set; }

        //      C# -> List<AgentCloudPolicyFramework>? Frameworks
        // GraphQL -> frameworks: [AgentCloudPolicyFramework!]! (type)
        [JsonProperty("frameworks")]
        public List<AgentCloudPolicyFramework>? Frameworks { get; set; }

        //      C# -> UserSummary? LastUpdatedBy
        // GraphQL -> lastUpdatedBy: UserSummary (type)
        [JsonProperty("lastUpdatedBy")]
        public UserSummary? LastUpdatedBy { get; set; }

        //      C# -> AgentCloudNaturalLanguageRule? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRule (type)
        [JsonProperty("naturalLanguageRule")]
        public AgentCloudNaturalLanguageRule? NaturalLanguageRule { get; set; }

        //      C# -> List<AgentCloudPolicyPackRef>? Packs
        // GraphQL -> packs: [AgentCloudPolicyPackRef!]! (type)
        [JsonProperty("packs")]
        public List<AgentCloudPolicyPackRef>? Packs { get; set; }

        //      C# -> AirPolicyRules? Rules
        // GraphQL -> rules: AirPolicyRules (type)
        [JsonProperty("rules")]
        public AirPolicyRules? Rules { get; set; }

        //      C# -> AgentCloudPolicyScope? Scope
        // GraphQL -> scope: AgentCloudPolicyScope! (type)
        [JsonProperty("scope")]
        public AgentCloudPolicyScope? Scope { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudPolicy";
    }

    public AgentCloudPolicy Set(
        List<AgentCloudPolicySurface>? EnforcedSurfaces = null,
        AgentCloudPolicyEnforcementType? EnforcementType = null,
        List<AgentCloudPolicySurface>? MonitoredSurfaces = null,
        AgentCloudPolicySeverity? Severity = null,
        AgentCloudPolicySource? Source = null,
        AgentCloudPolicyStatus? Status = null,
        System.Int32? ActiveAlertCount = null,
        System.Int32? ActiveViolationCount = null,
        System.String? Description = null,
        System.Boolean? DoesProduceViolations = null,
        System.String? Id = null,
        System.Boolean? IsAddedToAccount = null,
        DateTime? LastUpdatedAt = null,
        System.String? Name = null,
        AgentCloudBlockMessage? BlockMessage = null,
        List<AgentCloudPolicyCategory>? Categories = null,
        List<AgentCloudEnforcementTypeAvailability>? EnforcementTypeAvailability = null,
        List<AgentCloudPolicyFramework>? Frameworks = null,
        UserSummary? LastUpdatedBy = null,
        AgentCloudNaturalLanguageRule? NaturalLanguageRule = null,
        List<AgentCloudPolicyPackRef>? Packs = null,
        AirPolicyRules? Rules = null,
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
        if ( Source != null ) {
            this.Source = Source;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ActiveAlertCount != null ) {
            this.ActiveAlertCount = ActiveAlertCount;
        }
        if ( ActiveViolationCount != null ) {
            this.ActiveViolationCount = ActiveViolationCount;
        }
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( DoesProduceViolations != null ) {
            this.DoesProduceViolations = DoesProduceViolations;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsAddedToAccount != null ) {
            this.IsAddedToAccount = IsAddedToAccount;
        }
        if ( LastUpdatedAt != null ) {
            this.LastUpdatedAt = LastUpdatedAt;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( BlockMessage != null ) {
            this.BlockMessage = BlockMessage;
        }
        if ( Categories != null ) {
            this.Categories = Categories;
        }
        if ( EnforcementTypeAvailability != null ) {
            this.EnforcementTypeAvailability = EnforcementTypeAvailability;
        }
        if ( Frameworks != null ) {
            this.Frameworks = Frameworks;
        }
        if ( LastUpdatedBy != null ) {
            this.LastUpdatedBy = LastUpdatedBy;
        }
        if ( NaturalLanguageRule != null ) {
            this.NaturalLanguageRule = NaturalLanguageRule;
        }
        if ( Packs != null ) {
            this.Packs = Packs;
        }
        if ( Rules != null ) {
            this.Rules = Rules;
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
        // GraphQL -> severity: AgentCloudPolicySeverity! (enum)
        if (this.Severity != null) {
            if (conf.Flat) {
                s += conf.Prefix + "severity\n" ;
            } else {
                s += ind + "severity\n" ;
            }
        }
        //      C# -> AgentCloudPolicySource? Source
        // GraphQL -> source: AgentCloudPolicySource! (enum)
        if (this.Source != null) {
            if (conf.Flat) {
                s += conf.Prefix + "source\n" ;
            } else {
                s += ind + "source\n" ;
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
        //      C# -> System.Int32? ActiveAlertCount
        // GraphQL -> activeAlertCount: Int! (scalar)
        if (this.ActiveAlertCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "activeAlertCount\n" ;
            } else {
                s += ind + "activeAlertCount\n" ;
            }
        }
        //      C# -> System.Int32? ActiveViolationCount
        // GraphQL -> activeViolationCount: Int! (scalar)
        if (this.ActiveViolationCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "activeViolationCount\n" ;
            } else {
                s += ind + "activeViolationCount\n" ;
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
        //      C# -> System.Boolean? DoesProduceViolations
        // GraphQL -> doesProduceViolations: Boolean! (scalar)
        if (this.DoesProduceViolations != null) {
            if (conf.Flat) {
                s += conf.Prefix + "doesProduceViolations\n" ;
            } else {
                s += ind + "doesProduceViolations\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Boolean? IsAddedToAccount
        // GraphQL -> isAddedToAccount: Boolean! (scalar)
        if (this.IsAddedToAccount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isAddedToAccount\n" ;
            } else {
                s += ind + "isAddedToAccount\n" ;
            }
        }
        //      C# -> DateTime? LastUpdatedAt
        // GraphQL -> lastUpdatedAt: DateTime (scalar)
        if (this.LastUpdatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastUpdatedAt\n" ;
            } else {
                s += ind + "lastUpdatedAt\n" ;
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
        //      C# -> List<AgentCloudPolicyCategory>? Categories
        // GraphQL -> categories: [AgentCloudPolicyCategory!]! (type)
        if (this.Categories != null) {
            var fspec = this.Categories.AsFieldSpec(conf.Child("categories"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "categories" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<AgentCloudEnforcementTypeAvailability>? EnforcementTypeAvailability
        // GraphQL -> enforcementTypeAvailability: [AgentCloudEnforcementTypeAvailability!]! (type)
        if (this.EnforcementTypeAvailability != null) {
            var fspec = this.EnforcementTypeAvailability.AsFieldSpec(conf.Child("enforcementTypeAvailability"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "enforcementTypeAvailability" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<AgentCloudPolicyFramework>? Frameworks
        // GraphQL -> frameworks: [AgentCloudPolicyFramework!]! (type)
        if (this.Frameworks != null) {
            var fspec = this.Frameworks.AsFieldSpec(conf.Child("frameworks"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "frameworks" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> UserSummary? LastUpdatedBy
        // GraphQL -> lastUpdatedBy: UserSummary (type)
        if (this.LastUpdatedBy != null) {
            var fspec = this.LastUpdatedBy.AsFieldSpec(conf.Child("lastUpdatedBy"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "lastUpdatedBy" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudNaturalLanguageRule? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRule (type)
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
        //      C# -> List<AgentCloudPolicyPackRef>? Packs
        // GraphQL -> packs: [AgentCloudPolicyPackRef!]! (type)
        if (this.Packs != null) {
            var fspec = this.Packs.AsFieldSpec(conf.Child("packs"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "packs" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AirPolicyRules? Rules
        // GraphQL -> rules: AirPolicyRules (type)
        if (this.Rules != null) {
            var fspec = this.Rules.AsFieldSpec(conf.Child("rules"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "rules" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AgentCloudPolicyScope? Scope
        // GraphQL -> scope: AgentCloudPolicyScope! (type)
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
        // GraphQL -> severity: AgentCloudPolicySeverity! (enum)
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
        //      C# -> AgentCloudPolicySource? Source
        // GraphQL -> source: AgentCloudPolicySource! (enum)
        if (ec.Includes("source",true))
        {
            if(this.Source == null) {

                this.Source = new AgentCloudPolicySource();

            } else {


            }
        }
        else if (this.Source != null && ec.Excludes("source",true))
        {
            this.Source = null;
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
        //      C# -> System.Int32? ActiveAlertCount
        // GraphQL -> activeAlertCount: Int! (scalar)
        if (ec.Includes("activeAlertCount",true))
        {
            if(this.ActiveAlertCount == null) {

                this.ActiveAlertCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ActiveAlertCount != null && ec.Excludes("activeAlertCount",true))
        {
            this.ActiveAlertCount = null;
        }
        //      C# -> System.Int32? ActiveViolationCount
        // GraphQL -> activeViolationCount: Int! (scalar)
        if (ec.Includes("activeViolationCount",true))
        {
            if(this.ActiveViolationCount == null) {

                this.ActiveViolationCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ActiveViolationCount != null && ec.Excludes("activeViolationCount",true))
        {
            this.ActiveViolationCount = null;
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
        //      C# -> System.Boolean? DoesProduceViolations
        // GraphQL -> doesProduceViolations: Boolean! (scalar)
        if (ec.Includes("doesProduceViolations",true))
        {
            if(this.DoesProduceViolations == null) {

                this.DoesProduceViolations = true;

            } else {


            }
        }
        else if (this.DoesProduceViolations != null && ec.Excludes("doesProduceViolations",true))
        {
            this.DoesProduceViolations = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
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
        //      C# -> System.Boolean? IsAddedToAccount
        // GraphQL -> isAddedToAccount: Boolean! (scalar)
        if (ec.Includes("isAddedToAccount",true))
        {
            if(this.IsAddedToAccount == null) {

                this.IsAddedToAccount = true;

            } else {


            }
        }
        else if (this.IsAddedToAccount != null && ec.Excludes("isAddedToAccount",true))
        {
            this.IsAddedToAccount = null;
        }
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
        //      C# -> List<AgentCloudPolicyCategory>? Categories
        // GraphQL -> categories: [AgentCloudPolicyCategory!]! (type)
        if (ec.Includes("categories",false))
        {
            if(this.Categories == null) {

                this.Categories = new List<AgentCloudPolicyCategory>();
                this.Categories.ApplyExploratoryFieldSpec(ec.NewChild("categories"));

            } else {

                this.Categories.ApplyExploratoryFieldSpec(ec.NewChild("categories"));

            }
        }
        else if (this.Categories != null && ec.Excludes("categories",false))
        {
            this.Categories = null;
        }
        //      C# -> List<AgentCloudEnforcementTypeAvailability>? EnforcementTypeAvailability
        // GraphQL -> enforcementTypeAvailability: [AgentCloudEnforcementTypeAvailability!]! (type)
        if (ec.Includes("enforcementTypeAvailability",false))
        {
            if(this.EnforcementTypeAvailability == null) {

                this.EnforcementTypeAvailability = new List<AgentCloudEnforcementTypeAvailability>();
                this.EnforcementTypeAvailability.ApplyExploratoryFieldSpec(ec.NewChild("enforcementTypeAvailability"));

            } else {

                this.EnforcementTypeAvailability.ApplyExploratoryFieldSpec(ec.NewChild("enforcementTypeAvailability"));

            }
        }
        else if (this.EnforcementTypeAvailability != null && ec.Excludes("enforcementTypeAvailability",false))
        {
            this.EnforcementTypeAvailability = null;
        }
        //      C# -> List<AgentCloudPolicyFramework>? Frameworks
        // GraphQL -> frameworks: [AgentCloudPolicyFramework!]! (type)
        if (ec.Includes("frameworks",false))
        {
            if(this.Frameworks == null) {

                this.Frameworks = new List<AgentCloudPolicyFramework>();
                this.Frameworks.ApplyExploratoryFieldSpec(ec.NewChild("frameworks"));

            } else {

                this.Frameworks.ApplyExploratoryFieldSpec(ec.NewChild("frameworks"));

            }
        }
        else if (this.Frameworks != null && ec.Excludes("frameworks",false))
        {
            this.Frameworks = null;
        }
        //      C# -> UserSummary? LastUpdatedBy
        // GraphQL -> lastUpdatedBy: UserSummary (type)
        if (ec.Includes("lastUpdatedBy",false))
        {
            if(this.LastUpdatedBy == null) {

                this.LastUpdatedBy = new UserSummary();
                this.LastUpdatedBy.ApplyExploratoryFieldSpec(ec.NewChild("lastUpdatedBy"));

            } else {

                this.LastUpdatedBy.ApplyExploratoryFieldSpec(ec.NewChild("lastUpdatedBy"));

            }
        }
        else if (this.LastUpdatedBy != null && ec.Excludes("lastUpdatedBy",false))
        {
            this.LastUpdatedBy = null;
        }
        //      C# -> AgentCloudNaturalLanguageRule? NaturalLanguageRule
        // GraphQL -> naturalLanguageRule: AgentCloudNaturalLanguageRule (type)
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
        //      C# -> List<AgentCloudPolicyPackRef>? Packs
        // GraphQL -> packs: [AgentCloudPolicyPackRef!]! (type)
        if (ec.Includes("packs",false))
        {
            if(this.Packs == null) {

                this.Packs = new List<AgentCloudPolicyPackRef>();
                this.Packs.ApplyExploratoryFieldSpec(ec.NewChild("packs"));

            } else {

                this.Packs.ApplyExploratoryFieldSpec(ec.NewChild("packs"));

            }
        }
        else if (this.Packs != null && ec.Excludes("packs",false))
        {
            this.Packs = null;
        }
        //      C# -> AirPolicyRules? Rules
        // GraphQL -> rules: AirPolicyRules (type)
        if (ec.Includes("rules",false))
        {
            if(this.Rules == null) {

                this.Rules = new AirPolicyRules();
                this.Rules.ApplyExploratoryFieldSpec(ec.NewChild("rules"));

            } else {

                this.Rules.ApplyExploratoryFieldSpec(ec.NewChild("rules"));

            }
        }
        else if (this.Rules != null && ec.Excludes("rules",false))
        {
            this.Rules = null;
        }
        //      C# -> AgentCloudPolicyScope? Scope
        // GraphQL -> scope: AgentCloudPolicyScope! (type)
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

    } // class AgentCloudPolicy
    
    #endregion

    public static class ListAgentCloudPolicyExtensions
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
            this List<AgentCloudPolicy> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudPolicy> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudPolicy> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudPolicy());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudPolicy> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types