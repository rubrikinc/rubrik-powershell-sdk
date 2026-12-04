// ForceDeleteCloudAccountEligibilityReply.cs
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
    #region ForceDeleteCloudAccountEligibilityReply
    public class ForceDeleteCloudAccountEligibilityReply: BaseType
    {
        #region members

        //      C# -> System.Boolean? Eligible
        // GraphQL -> eligible: Boolean! (scalar)
        [JsonProperty("eligible")]
        public System.Boolean? Eligible { get; set; }

        //      C# -> List<ForceDeleteEligibilityReasonList>? Reasons
        // GraphQL -> reasons: [ForceDeleteEligibilityReasonList!]! (type)
        [JsonProperty("reasons")]
        public List<ForceDeleteEligibilityReasonList>? Reasons { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ForceDeleteCloudAccountEligibilityReply";
    }

    public ForceDeleteCloudAccountEligibilityReply Set(
        System.Boolean? Eligible = null,
        List<ForceDeleteEligibilityReasonList>? Reasons = null
    ) 
    {
        if ( Eligible != null ) {
            this.Eligible = Eligible;
        }
        if ( Reasons != null ) {
            this.Reasons = Reasons;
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
        //      C# -> System.Boolean? Eligible
        // GraphQL -> eligible: Boolean! (scalar)
        if (this.Eligible != null) {
            if (conf.Flat) {
                s += conf.Prefix + "eligible\n" ;
            } else {
                s += ind + "eligible\n" ;
            }
        }
        //      C# -> List<ForceDeleteEligibilityReasonList>? Reasons
        // GraphQL -> reasons: [ForceDeleteEligibilityReasonList!]! (type)
        if (this.Reasons != null) {
            var fspec = this.Reasons.AsFieldSpec(conf.Child("reasons"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "reasons" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Boolean? Eligible
        // GraphQL -> eligible: Boolean! (scalar)
        if (ec.Includes("eligible",true))
        {
            if(this.Eligible == null) {

                this.Eligible = true;

            } else {


            }
        }
        else if (this.Eligible != null && ec.Excludes("eligible",true))
        {
            this.Eligible = null;
        }
        //      C# -> List<ForceDeleteEligibilityReasonList>? Reasons
        // GraphQL -> reasons: [ForceDeleteEligibilityReasonList!]! (type)
        if (ec.Includes("reasons",false))
        {
            if(this.Reasons == null) {

                this.Reasons = new List<ForceDeleteEligibilityReasonList>();
                this.Reasons.ApplyExploratoryFieldSpec(ec.NewChild("reasons"));

            } else {

                this.Reasons.ApplyExploratoryFieldSpec(ec.NewChild("reasons"));

            }
        }
        else if (this.Reasons != null && ec.Excludes("reasons",false))
        {
            this.Reasons = null;
        }
    }


    #endregion

    } // class ForceDeleteCloudAccountEligibilityReply
    
    #endregion

    public static class ListForceDeleteCloudAccountEligibilityReplyExtensions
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
            this List<ForceDeleteCloudAccountEligibilityReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ForceDeleteCloudAccountEligibilityReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ForceDeleteCloudAccountEligibilityReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ForceDeleteCloudAccountEligibilityReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ForceDeleteCloudAccountEligibilityReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types