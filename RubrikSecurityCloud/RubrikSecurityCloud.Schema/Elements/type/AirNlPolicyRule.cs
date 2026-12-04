// AirNlPolicyRule.cs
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
    #region AirNlPolicyRule
    public class AirNlPolicyRule: BaseType
    {
        #region members

        //      C# -> System.Single? MinConfidence
        // GraphQL -> minConfidence: Float! (scalar)
        [JsonProperty("minConfidence")]
        public System.Single? MinConfidence { get; set; }

        //      C# -> System.Int32? Version
        // GraphQL -> version: Int! (scalar)
        [JsonProperty("version")]
        public System.Int32? Version { get; set; }

        //      C# -> AirStructuredNlPolicy? StructuredPrompt
        // GraphQL -> structuredPrompt: AirStructuredNLPolicy (type)
        [JsonProperty("structuredPrompt")]
        public AirStructuredNlPolicy? StructuredPrompt { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirNLPolicyRule";
    }

    public AirNlPolicyRule Set(
        System.Single? MinConfidence = null,
        System.Int32? Version = null,
        AirStructuredNlPolicy? StructuredPrompt = null
    ) 
    {
        if ( MinConfidence != null ) {
            this.MinConfidence = MinConfidence;
        }
        if ( Version != null ) {
            this.Version = Version;
        }
        if ( StructuredPrompt != null ) {
            this.StructuredPrompt = StructuredPrompt;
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
        //      C# -> System.Single? MinConfidence
        // GraphQL -> minConfidence: Float! (scalar)
        if (this.MinConfidence != null) {
            if (conf.Flat) {
                s += conf.Prefix + "minConfidence\n" ;
            } else {
                s += ind + "minConfidence\n" ;
            }
        }
        //      C# -> System.Int32? Version
        // GraphQL -> version: Int! (scalar)
        if (this.Version != null) {
            if (conf.Flat) {
                s += conf.Prefix + "version\n" ;
            } else {
                s += ind + "version\n" ;
            }
        }
        //      C# -> AirStructuredNlPolicy? StructuredPrompt
        // GraphQL -> structuredPrompt: AirStructuredNLPolicy (type)
        if (this.StructuredPrompt != null) {
            var fspec = this.StructuredPrompt.AsFieldSpec(conf.Child("structuredPrompt"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "structuredPrompt" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Single? MinConfidence
        // GraphQL -> minConfidence: Float! (scalar)
        if (ec.Includes("minConfidence",true))
        {
            if(this.MinConfidence == null) {

                this.MinConfidence = new System.Single();

            } else {


            }
        }
        else if (this.MinConfidence != null && ec.Excludes("minConfidence",true))
        {
            this.MinConfidence = null;
        }
        //      C# -> System.Int32? Version
        // GraphQL -> version: Int! (scalar)
        if (ec.Includes("version",true))
        {
            if(this.Version == null) {

                this.Version = Int32.MinValue;

            } else {


            }
        }
        else if (this.Version != null && ec.Excludes("version",true))
        {
            this.Version = null;
        }
        //      C# -> AirStructuredNlPolicy? StructuredPrompt
        // GraphQL -> structuredPrompt: AirStructuredNLPolicy (type)
        if (ec.Includes("structuredPrompt",false))
        {
            if(this.StructuredPrompt == null) {

                this.StructuredPrompt = new AirStructuredNlPolicy();
                this.StructuredPrompt.ApplyExploratoryFieldSpec(ec.NewChild("structuredPrompt"));

            } else {

                this.StructuredPrompt.ApplyExploratoryFieldSpec(ec.NewChild("structuredPrompt"));

            }
        }
        else if (this.StructuredPrompt != null && ec.Excludes("structuredPrompt",false))
        {
            this.StructuredPrompt = null;
        }
    }


    #endregion

    } // class AirNlPolicyRule
    
    #endregion

    public static class ListAirNlPolicyRuleExtensions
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
            this List<AirNlPolicyRule> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirNlPolicyRule> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirNlPolicyRule> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirNlPolicyRule());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirNlPolicyRule> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types