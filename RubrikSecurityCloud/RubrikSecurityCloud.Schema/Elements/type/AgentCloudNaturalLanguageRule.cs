// AgentCloudNaturalLanguageRule.cs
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
    #region AgentCloudNaturalLanguageRule
    public class AgentCloudNaturalLanguageRule: BaseType
    {
        #region members

        //      C# -> System.String? Definitions
        // GraphQL -> definitions: String (scalar)
        [JsonProperty("definitions")]
        public System.String? Definitions { get; set; }

        //      C# -> System.String? Instructions
        // GraphQL -> instructions: String! (scalar)
        [JsonProperty("instructions")]
        public System.String? Instructions { get; set; }

        //      C# -> System.String? Safe
        // GraphQL -> safe: String (scalar)
        [JsonProperty("safe")]
        public System.String? Safe { get; set; }

        //      C# -> System.String? Violates
        // GraphQL -> violates: String (scalar)
        [JsonProperty("violates")]
        public System.String? Violates { get; set; }

        //      C# -> List<AgentCloudNaturalLanguageExample>? Examples
        // GraphQL -> examples: [AgentCloudNaturalLanguageExample!]! (type)
        [JsonProperty("examples")]
        public List<AgentCloudNaturalLanguageExample>? Examples { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudNaturalLanguageRule";
    }

    public AgentCloudNaturalLanguageRule Set(
        System.String? Definitions = null,
        System.String? Instructions = null,
        System.String? Safe = null,
        System.String? Violates = null,
        List<AgentCloudNaturalLanguageExample>? Examples = null
    ) 
    {
        if ( Definitions != null ) {
            this.Definitions = Definitions;
        }
        if ( Instructions != null ) {
            this.Instructions = Instructions;
        }
        if ( Safe != null ) {
            this.Safe = Safe;
        }
        if ( Violates != null ) {
            this.Violates = Violates;
        }
        if ( Examples != null ) {
            this.Examples = Examples;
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
        //      C# -> System.String? Definitions
        // GraphQL -> definitions: String (scalar)
        if (this.Definitions != null) {
            if (conf.Flat) {
                s += conf.Prefix + "definitions\n" ;
            } else {
                s += ind + "definitions\n" ;
            }
        }
        //      C# -> System.String? Instructions
        // GraphQL -> instructions: String! (scalar)
        if (this.Instructions != null) {
            if (conf.Flat) {
                s += conf.Prefix + "instructions\n" ;
            } else {
                s += ind + "instructions\n" ;
            }
        }
        //      C# -> System.String? Safe
        // GraphQL -> safe: String (scalar)
        if (this.Safe != null) {
            if (conf.Flat) {
                s += conf.Prefix + "safe\n" ;
            } else {
                s += ind + "safe\n" ;
            }
        }
        //      C# -> System.String? Violates
        // GraphQL -> violates: String (scalar)
        if (this.Violates != null) {
            if (conf.Flat) {
                s += conf.Prefix + "violates\n" ;
            } else {
                s += ind + "violates\n" ;
            }
        }
        //      C# -> List<AgentCloudNaturalLanguageExample>? Examples
        // GraphQL -> examples: [AgentCloudNaturalLanguageExample!]! (type)
        if (this.Examples != null) {
            var fspec = this.Examples.AsFieldSpec(conf.Child("examples"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "examples" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Definitions
        // GraphQL -> definitions: String (scalar)
        if (ec.Includes("definitions",true))
        {
            if(this.Definitions == null) {

                this.Definitions = "FETCH";

            } else {


            }
        }
        else if (this.Definitions != null && ec.Excludes("definitions",true))
        {
            this.Definitions = null;
        }
        //      C# -> System.String? Instructions
        // GraphQL -> instructions: String! (scalar)
        if (ec.Includes("instructions",true))
        {
            if(this.Instructions == null) {

                this.Instructions = "FETCH";

            } else {


            }
        }
        else if (this.Instructions != null && ec.Excludes("instructions",true))
        {
            this.Instructions = null;
        }
        //      C# -> System.String? Safe
        // GraphQL -> safe: String (scalar)
        if (ec.Includes("safe",true))
        {
            if(this.Safe == null) {

                this.Safe = "FETCH";

            } else {


            }
        }
        else if (this.Safe != null && ec.Excludes("safe",true))
        {
            this.Safe = null;
        }
        //      C# -> System.String? Violates
        // GraphQL -> violates: String (scalar)
        if (ec.Includes("violates",true))
        {
            if(this.Violates == null) {

                this.Violates = "FETCH";

            } else {


            }
        }
        else if (this.Violates != null && ec.Excludes("violates",true))
        {
            this.Violates = null;
        }
        //      C# -> List<AgentCloudNaturalLanguageExample>? Examples
        // GraphQL -> examples: [AgentCloudNaturalLanguageExample!]! (type)
        if (ec.Includes("examples",false))
        {
            if(this.Examples == null) {

                this.Examples = new List<AgentCloudNaturalLanguageExample>();
                this.Examples.ApplyExploratoryFieldSpec(ec.NewChild("examples"));

            } else {

                this.Examples.ApplyExploratoryFieldSpec(ec.NewChild("examples"));

            }
        }
        else if (this.Examples != null && ec.Excludes("examples",false))
        {
            this.Examples = null;
        }
    }


    #endregion

    } // class AgentCloudNaturalLanguageRule
    
    #endregion

    public static class ListAgentCloudNaturalLanguageRuleExtensions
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
            this List<AgentCloudNaturalLanguageRule> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudNaturalLanguageRule> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudNaturalLanguageRule> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudNaturalLanguageRule());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudNaturalLanguageRule> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types