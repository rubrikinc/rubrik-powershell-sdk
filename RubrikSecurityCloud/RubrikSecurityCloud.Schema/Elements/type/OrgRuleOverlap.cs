// OrgRuleOverlap.cs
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
    #region OrgRuleOverlap
    public class OrgRuleOverlap: BaseType
    {
        #region members

        //      C# -> List<ExistingOrgRule>? OverlappingRulesFromAnotherOrg
        // GraphQL -> overlappingRulesFromAnotherOrg: [ExistingOrgRule!]! (type)
        [JsonProperty("overlappingRulesFromAnotherOrg")]
        public List<ExistingOrgRule>? OverlappingRulesFromAnotherOrg { get; set; }

        //      C# -> ObjectWithSnapType? ProposedTargetForCurrentOrg
        // GraphQL -> proposedTargetForCurrentOrg: ObjectWithSnapType (type)
        [JsonProperty("proposedTargetForCurrentOrg")]
        public ObjectWithSnapType? ProposedTargetForCurrentOrg { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OrgRuleOverlap";
    }

    public OrgRuleOverlap Set(
        List<ExistingOrgRule>? OverlappingRulesFromAnotherOrg = null,
        ObjectWithSnapType? ProposedTargetForCurrentOrg = null
    ) 
    {
        if ( OverlappingRulesFromAnotherOrg != null ) {
            this.OverlappingRulesFromAnotherOrg = OverlappingRulesFromAnotherOrg;
        }
        if ( ProposedTargetForCurrentOrg != null ) {
            this.ProposedTargetForCurrentOrg = ProposedTargetForCurrentOrg;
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
        //      C# -> List<ExistingOrgRule>? OverlappingRulesFromAnotherOrg
        // GraphQL -> overlappingRulesFromAnotherOrg: [ExistingOrgRule!]! (type)
        if (this.OverlappingRulesFromAnotherOrg != null) {
            var fspec = this.OverlappingRulesFromAnotherOrg.AsFieldSpec(conf.Child("overlappingRulesFromAnotherOrg"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "overlappingRulesFromAnotherOrg" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ObjectWithSnapType? ProposedTargetForCurrentOrg
        // GraphQL -> proposedTargetForCurrentOrg: ObjectWithSnapType (type)
        if (this.ProposedTargetForCurrentOrg != null) {
            var fspec = this.ProposedTargetForCurrentOrg.AsFieldSpec(conf.Child("proposedTargetForCurrentOrg"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "proposedTargetForCurrentOrg" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<ExistingOrgRule>? OverlappingRulesFromAnotherOrg
        // GraphQL -> overlappingRulesFromAnotherOrg: [ExistingOrgRule!]! (type)
        if (ec.Includes("overlappingRulesFromAnotherOrg",false))
        {
            if(this.OverlappingRulesFromAnotherOrg == null) {

                this.OverlappingRulesFromAnotherOrg = new List<ExistingOrgRule>();
                this.OverlappingRulesFromAnotherOrg.ApplyExploratoryFieldSpec(ec.NewChild("overlappingRulesFromAnotherOrg"));

            } else {

                this.OverlappingRulesFromAnotherOrg.ApplyExploratoryFieldSpec(ec.NewChild("overlappingRulesFromAnotherOrg"));

            }
        }
        else if (this.OverlappingRulesFromAnotherOrg != null && ec.Excludes("overlappingRulesFromAnotherOrg",false))
        {
            this.OverlappingRulesFromAnotherOrg = null;
        }
        //      C# -> ObjectWithSnapType? ProposedTargetForCurrentOrg
        // GraphQL -> proposedTargetForCurrentOrg: ObjectWithSnapType (type)
        if (ec.Includes("proposedTargetForCurrentOrg",false))
        {
            if(this.ProposedTargetForCurrentOrg == null) {

                this.ProposedTargetForCurrentOrg = new ObjectWithSnapType();
                this.ProposedTargetForCurrentOrg.ApplyExploratoryFieldSpec(ec.NewChild("proposedTargetForCurrentOrg"));

            } else {

                this.ProposedTargetForCurrentOrg.ApplyExploratoryFieldSpec(ec.NewChild("proposedTargetForCurrentOrg"));

            }
        }
        else if (this.ProposedTargetForCurrentOrg != null && ec.Excludes("proposedTargetForCurrentOrg",false))
        {
            this.ProposedTargetForCurrentOrg = null;
        }
    }


    #endregion

    } // class OrgRuleOverlap
    
    #endregion

    public static class ListOrgRuleOverlapExtensions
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
            this List<OrgRuleOverlap> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OrgRuleOverlap> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OrgRuleOverlap> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OrgRuleOverlap());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OrgRuleOverlap> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types