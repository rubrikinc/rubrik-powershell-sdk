// AirNlPolicyExample.cs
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
    #region AirNlPolicyExample
    public class AirNlPolicyExample: BaseType
    {
        #region members

        //      C# -> AirNlPolicyExampleClassification? Classification
        // GraphQL -> classification: AirNLPolicyExampleClassification! (enum)
        [JsonProperty("classification")]
        public AirNlPolicyExampleClassification? Classification { get; set; }

        //      C# -> System.String? Content
        // GraphQL -> content: String! (scalar)
        [JsonProperty("content")]
        public System.String? Content { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AirNLPolicyExample";
    }

    public AirNlPolicyExample Set(
        AirNlPolicyExampleClassification? Classification = null,
        System.String? Content = null
    ) 
    {
        if ( Classification != null ) {
            this.Classification = Classification;
        }
        if ( Content != null ) {
            this.Content = Content;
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
        //      C# -> AirNlPolicyExampleClassification? Classification
        // GraphQL -> classification: AirNLPolicyExampleClassification! (enum)
        if (this.Classification != null) {
            if (conf.Flat) {
                s += conf.Prefix + "classification\n" ;
            } else {
                s += ind + "classification\n" ;
            }
        }
        //      C# -> System.String? Content
        // GraphQL -> content: String! (scalar)
        if (this.Content != null) {
            if (conf.Flat) {
                s += conf.Prefix + "content\n" ;
            } else {
                s += ind + "content\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AirNlPolicyExampleClassification? Classification
        // GraphQL -> classification: AirNLPolicyExampleClassification! (enum)
        if (ec.Includes("classification",true))
        {
            if(this.Classification == null) {

                this.Classification = new AirNlPolicyExampleClassification();

            } else {


            }
        }
        else if (this.Classification != null && ec.Excludes("classification",true))
        {
            this.Classification = null;
        }
        //      C# -> System.String? Content
        // GraphQL -> content: String! (scalar)
        if (ec.Includes("content",true))
        {
            if(this.Content == null) {

                this.Content = "FETCH";

            } else {


            }
        }
        else if (this.Content != null && ec.Excludes("content",true))
        {
            this.Content = null;
        }
    }


    #endregion

    } // class AirNlPolicyExample
    
    #endregion

    public static class ListAirNlPolicyExampleExtensions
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
            this List<AirNlPolicyExample> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AirNlPolicyExample> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AirNlPolicyExample> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AirNlPolicyExample());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AirNlPolicyExample> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types