// AirPolicyRules.cs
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
    #region AirPolicyRules
    public class AirPolicyRules: BaseType
    {
        #region members

        //      C# -> PolicyEffect? Effect
        // GraphQL -> effect: PolicyEffect! (enum)
        [JsonProperty("effect")]
        public PolicyEffect? Effect { get; set; }

        //      C# -> List<AirPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AirPolicySurface!]! (enum)
        [JsonProperty("enforcedSurfaces")]
        public List<AirPolicySurface>? EnforcedSurfaces { get; set; }

        //      C# -> List<AirPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AirPolicySurface!]! (enum)
        [JsonProperty("monitoredSurfaces")]
        public List<AirPolicySurface>? MonitoredSurfaces { get; set; }

        //      C# -> AirBlockMessageConfig? BlockMessage
        // GraphQL -> blockMessage: AirBlockMessageConfig (type)
        [JsonProperty("blockMessage")]
        public AirBlockMessageConfig? BlockMessage { get; set; }

        //      C# -> List<AirPolicyRule>? Exceptions
        // GraphQL -> exceptions: [AirPolicyRule!]! (type)
        [JsonProperty("exceptions")]
        public List<AirPolicyRule>? Exceptions { get; set; }

        //      C# -> List<AirPolicyRule>? Rules
        // GraphQL -> rules: [AirPolicyRule!]! (type)
        [JsonProperty("rules")]
        public List<AirPolicyRule>? Rules { get; set; }

        //      C# -> List<AirPolicyRule>? Scope
        // GraphQL -> scope: [AirPolicyRule!]! (type)
        [JsonProperty("scope")]
        public List<AirPolicyRule>? Scope { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirPolicyRules";
    }

    public AirPolicyRules Set(
        PolicyEffect? Effect = null,
        List<AirPolicySurface>? EnforcedSurfaces = null,
        List<AirPolicySurface>? MonitoredSurfaces = null,
        AirBlockMessageConfig? BlockMessage = null,
        List<AirPolicyRule>? Exceptions = null,
        List<AirPolicyRule>? Rules = null,
        List<AirPolicyRule>? Scope = null
    ) 
    {
        if ( Effect != null ) {
            this.Effect = Effect;
        }
        if ( EnforcedSurfaces != null ) {
            this.EnforcedSurfaces = EnforcedSurfaces;
        }
        if ( MonitoredSurfaces != null ) {
            this.MonitoredSurfaces = MonitoredSurfaces;
        }
        if ( BlockMessage != null ) {
            this.BlockMessage = BlockMessage;
        }
        if ( Exceptions != null ) {
            this.Exceptions = Exceptions;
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
        //      C# -> PolicyEffect? Effect
        // GraphQL -> effect: PolicyEffect! (enum)
        if (this.Effect != null) {
            if (conf.Flat) {
                s += conf.Prefix + "effect\n" ;
            } else {
                s += ind + "effect\n" ;
            }
        }
        //      C# -> List<AirPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AirPolicySurface!]! (enum)
        if (this.EnforcedSurfaces != null) {
            if (conf.Flat) {
                s += conf.Prefix + "enforcedSurfaces\n" ;
            } else {
                s += ind + "enforcedSurfaces\n" ;
            }
        }
        //      C# -> List<AirPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AirPolicySurface!]! (enum)
        if (this.MonitoredSurfaces != null) {
            if (conf.Flat) {
                s += conf.Prefix + "monitoredSurfaces\n" ;
            } else {
                s += ind + "monitoredSurfaces\n" ;
            }
        }
        //      C# -> AirBlockMessageConfig? BlockMessage
        // GraphQL -> blockMessage: AirBlockMessageConfig (type)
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
        //      C# -> List<AirPolicyRule>? Exceptions
        // GraphQL -> exceptions: [AirPolicyRule!]! (type)
        if (this.Exceptions != null) {
            var fspec = this.Exceptions.AsFieldSpec(conf.Child("exceptions"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "exceptions" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<AirPolicyRule>? Rules
        // GraphQL -> rules: [AirPolicyRule!]! (type)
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
        //      C# -> List<AirPolicyRule>? Scope
        // GraphQL -> scope: [AirPolicyRule!]! (type)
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
        //      C# -> PolicyEffect? Effect
        // GraphQL -> effect: PolicyEffect! (enum)
        if (ec.Includes("effect",true))
        {
            if(this.Effect == null) {

                this.Effect = new PolicyEffect();

            } else {


            }
        }
        else if (this.Effect != null && ec.Excludes("effect",true))
        {
            this.Effect = null;
        }
        //      C# -> List<AirPolicySurface>? EnforcedSurfaces
        // GraphQL -> enforcedSurfaces: [AirPolicySurface!]! (enum)
        if (ec.Includes("enforcedSurfaces",true))
        {
            if(this.EnforcedSurfaces == null) {

                this.EnforcedSurfaces = new List<AirPolicySurface>();

            } else {


            }
        }
        else if (this.EnforcedSurfaces != null && ec.Excludes("enforcedSurfaces",true))
        {
            this.EnforcedSurfaces = null;
        }
        //      C# -> List<AirPolicySurface>? MonitoredSurfaces
        // GraphQL -> monitoredSurfaces: [AirPolicySurface!]! (enum)
        if (ec.Includes("monitoredSurfaces",true))
        {
            if(this.MonitoredSurfaces == null) {

                this.MonitoredSurfaces = new List<AirPolicySurface>();

            } else {


            }
        }
        else if (this.MonitoredSurfaces != null && ec.Excludes("monitoredSurfaces",true))
        {
            this.MonitoredSurfaces = null;
        }
        //      C# -> AirBlockMessageConfig? BlockMessage
        // GraphQL -> blockMessage: AirBlockMessageConfig (type)
        if (ec.Includes("blockMessage",false))
        {
            if(this.BlockMessage == null) {

                this.BlockMessage = new AirBlockMessageConfig();
                this.BlockMessage.ApplyExploratoryFieldSpec(ec.NewChild("blockMessage"));

            } else {

                this.BlockMessage.ApplyExploratoryFieldSpec(ec.NewChild("blockMessage"));

            }
        }
        else if (this.BlockMessage != null && ec.Excludes("blockMessage",false))
        {
            this.BlockMessage = null;
        }
        //      C# -> List<AirPolicyRule>? Exceptions
        // GraphQL -> exceptions: [AirPolicyRule!]! (type)
        if (ec.Includes("exceptions",false))
        {
            if(this.Exceptions == null) {

                this.Exceptions = new List<AirPolicyRule>();
                this.Exceptions.ApplyExploratoryFieldSpec(ec.NewChild("exceptions"));

            } else {

                this.Exceptions.ApplyExploratoryFieldSpec(ec.NewChild("exceptions"));

            }
        }
        else if (this.Exceptions != null && ec.Excludes("exceptions",false))
        {
            this.Exceptions = null;
        }
        //      C# -> List<AirPolicyRule>? Rules
        // GraphQL -> rules: [AirPolicyRule!]! (type)
        if (ec.Includes("rules",false))
        {
            if(this.Rules == null) {

                this.Rules = new List<AirPolicyRule>();
                this.Rules.ApplyExploratoryFieldSpec(ec.NewChild("rules"));

            } else {

                this.Rules.ApplyExploratoryFieldSpec(ec.NewChild("rules"));

            }
        }
        else if (this.Rules != null && ec.Excludes("rules",false))
        {
            this.Rules = null;
        }
        //      C# -> List<AirPolicyRule>? Scope
        // GraphQL -> scope: [AirPolicyRule!]! (type)
        if (ec.Includes("scope",false))
        {
            if(this.Scope == null) {

                this.Scope = new List<AirPolicyRule>();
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

    } // class AirPolicyRules
    
    #endregion

    public static class ListAirPolicyRulesExtensions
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
            this List<AirPolicyRules> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirPolicyRules> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirPolicyRules> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirPolicyRules());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirPolicyRules> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types