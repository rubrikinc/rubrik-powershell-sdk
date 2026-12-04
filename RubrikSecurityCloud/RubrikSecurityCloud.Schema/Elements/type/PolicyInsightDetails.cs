// PolicyInsightDetails.cs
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
    #region PolicyInsightDetails
    public class PolicyInsightDetails: BaseType
    {
        #region members

        //      C# -> PolicyInsight? PolicyInsight
        // GraphQL -> policyInsight: PolicyInsight! (enum)
        [JsonProperty("policyInsight")]
        public PolicyInsight? PolicyInsight { get; set; }

        //      C# -> List<DiffPath>? Paths
        // GraphQL -> paths: [DiffPath!]! (type)
        [JsonProperty("paths")]
        public List<DiffPath>? Paths { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "PolicyInsightDetails";
    }

    public PolicyInsightDetails Set(
        PolicyInsight? PolicyInsight = null,
        List<DiffPath>? Paths = null
    ) 
    {
        if ( PolicyInsight != null ) {
            this.PolicyInsight = PolicyInsight;
        }
        if ( Paths != null ) {
            this.Paths = Paths;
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
        //      C# -> PolicyInsight? PolicyInsight
        // GraphQL -> policyInsight: PolicyInsight! (enum)
        if (this.PolicyInsight != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyInsight\n" ;
            } else {
                s += ind + "policyInsight\n" ;
            }
        }
        //      C# -> List<DiffPath>? Paths
        // GraphQL -> paths: [DiffPath!]! (type)
        if (this.Paths != null) {
            var fspec = this.Paths.AsFieldSpec(conf.Child("paths"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "paths" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> PolicyInsight? PolicyInsight
        // GraphQL -> policyInsight: PolicyInsight! (enum)
        if (ec.Includes("policyInsight",true))
        {
            if(this.PolicyInsight == null) {

                this.PolicyInsight = new PolicyInsight();

            } else {


            }
        }
        else if (this.PolicyInsight != null && ec.Excludes("policyInsight",true))
        {
            this.PolicyInsight = null;
        }
        //      C# -> List<DiffPath>? Paths
        // GraphQL -> paths: [DiffPath!]! (type)
        if (ec.Includes("paths",false))
        {
            if(this.Paths == null) {

                this.Paths = new List<DiffPath>();
                this.Paths.ApplyExploratoryFieldSpec(ec.NewChild("paths"));

            } else {

                this.Paths.ApplyExploratoryFieldSpec(ec.NewChild("paths"));

            }
        }
        else if (this.Paths != null && ec.Excludes("paths",false))
        {
            this.Paths = null;
        }
    }


    #endregion

    } // class PolicyInsightDetails
    
    #endregion

    public static class ListPolicyInsightDetailsExtensions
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
            this List<PolicyInsightDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<PolicyInsightDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<PolicyInsightDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new PolicyInsightDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<PolicyInsightDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types