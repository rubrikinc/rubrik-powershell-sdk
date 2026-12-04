// EffectiveGpoReport.cs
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
    #region EffectiveGpoReport
    public class EffectiveGpoReport: BaseType
    {
        #region members

        //      C# -> System.String? RsopXml
        // GraphQL -> rsopXml: String! (scalar)
        [JsonProperty("rsopXml")]
        public System.String? RsopXml { get; set; }

        //      C# -> System.String? UniformJson
        // GraphQL -> uniformJson: String! (scalar)
        [JsonProperty("uniformJson")]
        public System.String? UniformJson { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "EffectiveGpoReport";
    }

    public EffectiveGpoReport Set(
        System.String? RsopXml = null,
        System.String? UniformJson = null
    ) 
    {
        if ( RsopXml != null ) {
            this.RsopXml = RsopXml;
        }
        if ( UniformJson != null ) {
            this.UniformJson = UniformJson;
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
        //      C# -> System.String? RsopXml
        // GraphQL -> rsopXml: String! (scalar)
        if (this.RsopXml != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rsopXml\n" ;
            } else {
                s += ind + "rsopXml\n" ;
            }
        }
        //      C# -> System.String? UniformJson
        // GraphQL -> uniformJson: String! (scalar)
        if (this.UniformJson != null) {
            if (conf.Flat) {
                s += conf.Prefix + "uniformJson\n" ;
            } else {
                s += ind + "uniformJson\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? RsopXml
        // GraphQL -> rsopXml: String! (scalar)
        if (ec.Includes("rsopXml",true))
        {
            if(this.RsopXml == null) {

                this.RsopXml = "FETCH";

            } else {


            }
        }
        else if (this.RsopXml != null && ec.Excludes("rsopXml",true))
        {
            this.RsopXml = null;
        }
        //      C# -> System.String? UniformJson
        // GraphQL -> uniformJson: String! (scalar)
        if (ec.Includes("uniformJson",true))
        {
            if(this.UniformJson == null) {

                this.UniformJson = "FETCH";

            } else {


            }
        }
        else if (this.UniformJson != null && ec.Excludes("uniformJson",true))
        {
            this.UniformJson = null;
        }
    }


    #endregion

    } // class EffectiveGpoReport
    
    #endregion

    public static class ListEffectiveGpoReportExtensions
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
            this List<EffectiveGpoReport> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<EffectiveGpoReport> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<EffectiveGpoReport> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new EffectiveGpoReport());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<EffectiveGpoReport> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types