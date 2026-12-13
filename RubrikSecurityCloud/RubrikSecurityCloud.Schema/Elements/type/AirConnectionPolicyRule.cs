// AirConnectionPolicyRule.cs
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
    #region AirConnectionPolicyRule
    public class AirConnectionPolicyRule: BaseType
    {
        #region members

        //      C# -> PolicyOperator? Operator
        // GraphQL -> operator: PolicyOperator! (enum)
        [JsonProperty("operator")]
        public PolicyOperator? Operator { get; set; }

        //      C# -> System.Boolean? ShouldNegateOperator
        // GraphQL -> shouldNegateOperator: Boolean! (scalar)
        [JsonProperty("shouldNegateOperator")]
        public System.Boolean? ShouldNegateOperator { get; set; }

        //      C# -> AirConnectionPolicyRuleAttribute? Attribute
        // GraphQL -> attribute: AirConnectionPolicyRuleAttribute (type)
        [JsonProperty("attribute")]
        public AirConnectionPolicyRuleAttribute? Attribute { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirConnectionPolicyRule";
    }

    public AirConnectionPolicyRule Set(
        PolicyOperator? Operator = null,
        System.Boolean? ShouldNegateOperator = null,
        AirConnectionPolicyRuleAttribute? Attribute = null
    ) 
    {
        if ( Operator != null ) {
            this.Operator = Operator;
        }
        if ( ShouldNegateOperator != null ) {
            this.ShouldNegateOperator = ShouldNegateOperator;
        }
        if ( Attribute != null ) {
            this.Attribute = Attribute;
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
        //      C# -> PolicyOperator? Operator
        // GraphQL -> operator: PolicyOperator! (enum)
        if (this.Operator != null) {
            if (conf.Flat) {
                s += conf.Prefix + "operator\n" ;
            } else {
                s += ind + "operator\n" ;
            }
        }
        //      C# -> System.Boolean? ShouldNegateOperator
        // GraphQL -> shouldNegateOperator: Boolean! (scalar)
        if (this.ShouldNegateOperator != null) {
            if (conf.Flat) {
                s += conf.Prefix + "shouldNegateOperator\n" ;
            } else {
                s += ind + "shouldNegateOperator\n" ;
            }
        }
        //      C# -> AirConnectionPolicyRuleAttribute? Attribute
        // GraphQL -> attribute: AirConnectionPolicyRuleAttribute (type)
        if (this.Attribute != null) {
            var fspec = this.Attribute.AsFieldSpec(conf.Child("attribute"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "attribute" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> PolicyOperator? Operator
        // GraphQL -> operator: PolicyOperator! (enum)
        if (ec.Includes("operator",true))
        {
            if(this.Operator == null) {

                this.Operator = new PolicyOperator();

            } else {


            }
        }
        else if (this.Operator != null && ec.Excludes("operator",true))
        {
            this.Operator = null;
        }
        //      C# -> System.Boolean? ShouldNegateOperator
        // GraphQL -> shouldNegateOperator: Boolean! (scalar)
        if (ec.Includes("shouldNegateOperator",true))
        {
            if(this.ShouldNegateOperator == null) {

                this.ShouldNegateOperator = true;

            } else {


            }
        }
        else if (this.ShouldNegateOperator != null && ec.Excludes("shouldNegateOperator",true))
        {
            this.ShouldNegateOperator = null;
        }
        //      C# -> AirConnectionPolicyRuleAttribute? Attribute
        // GraphQL -> attribute: AirConnectionPolicyRuleAttribute (type)
        if (ec.Includes("attribute",false))
        {
            if(this.Attribute == null) {

                this.Attribute = new AirConnectionPolicyRuleAttribute();
                this.Attribute.ApplyExploratoryFieldSpec(ec.NewChild("attribute"));

            } else {

                this.Attribute.ApplyExploratoryFieldSpec(ec.NewChild("attribute"));

            }
        }
        else if (this.Attribute != null && ec.Excludes("attribute",false))
        {
            this.Attribute = null;
        }
    }


    #endregion

    } // class AirConnectionPolicyRule
    
    #endregion

    public static class ListAirConnectionPolicyRuleExtensions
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
            this List<AirConnectionPolicyRule> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirConnectionPolicyRule> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirConnectionPolicyRule> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirConnectionPolicyRule());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirConnectionPolicyRule> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types