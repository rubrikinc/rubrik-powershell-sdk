// GpoLabelPaths.cs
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
    #region GpoLabelPaths
    public class GpoLabelPaths: BaseType
    {
        #region members

        //      C# -> GpoChangeLabel? Label
        // GraphQL -> label: GpoChangeLabel! (enum)
        [JsonProperty("label")]
        public GpoChangeLabel? Label { get; set; }

        //      C# -> PolicyInsight? PolicyInsights
        // GraphQL -> policyInsights: PolicyInsight! (enum)
        [JsonProperty("policyInsights")]
        public PolicyInsight? PolicyInsights { get; set; }

        //      C# -> List<DiffPath>? Paths
        // GraphQL -> paths: [DiffPath!]! (type)
        [JsonProperty("paths")]
        public List<DiffPath>? Paths { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GpoLabelPaths";
    }

    public GpoLabelPaths Set(
        GpoChangeLabel? Label = null,
        PolicyInsight? PolicyInsights = null,
        List<DiffPath>? Paths = null
    ) 
    {
        if ( Label != null ) {
            this.Label = Label;
        }
        if ( PolicyInsights != null ) {
            this.PolicyInsights = PolicyInsights;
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
        //      C# -> GpoChangeLabel? Label
        // GraphQL -> label: GpoChangeLabel! (enum)
        if (this.Label != null) {
            if (conf.Flat) {
                s += conf.Prefix + "label\n" ;
            } else {
                s += ind + "label\n" ;
            }
        }
        //      C# -> PolicyInsight? PolicyInsights
        // GraphQL -> policyInsights: PolicyInsight! (enum)
        if (this.PolicyInsights != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyInsights\n" ;
            } else {
                s += ind + "policyInsights\n" ;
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
        //      C# -> GpoChangeLabel? Label
        // GraphQL -> label: GpoChangeLabel! (enum)
        if (ec.Includes("label",true))
        {
            if(this.Label == null) {

                this.Label = new GpoChangeLabel();

            } else {


            }
        }
        else if (this.Label != null && ec.Excludes("label",true))
        {
            this.Label = null;
        }
        //      C# -> PolicyInsight? PolicyInsights
        // GraphQL -> policyInsights: PolicyInsight! (enum)
        if (ec.Includes("policyInsights",true))
        {
            if(this.PolicyInsights == null) {

                this.PolicyInsights = new PolicyInsight();

            } else {


            }
        }
        else if (this.PolicyInsights != null && ec.Excludes("policyInsights",true))
        {
            this.PolicyInsights = null;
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

    } // class GpoLabelPaths
    
    #endregion

    public static class ListGpoLabelPathsExtensions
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
            this List<GpoLabelPaths> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GpoLabelPaths> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GpoLabelPaths> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GpoLabelPaths());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GpoLabelPaths> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types