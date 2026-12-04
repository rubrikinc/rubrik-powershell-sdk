// DbParameterValueDiff.cs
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
    #region DbParameterValueDiff
    public class DbParameterValueDiff: BaseType
    {
        #region members

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? SourceValue
        // GraphQL -> sourceValue: String! (scalar)
        [JsonProperty("sourceValue")]
        public System.String? SourceValue { get; set; }

        //      C# -> System.String? TargetValue
        // GraphQL -> targetValue: String! (scalar)
        [JsonProperty("targetValue")]
        public System.String? TargetValue { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "DbParameterValueDiff";
    }

    public DbParameterValueDiff Set(
        System.String? Name = null,
        System.String? SourceValue = null,
        System.String? TargetValue = null
    ) 
    {
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( SourceValue != null ) {
            this.SourceValue = SourceValue;
        }
        if ( TargetValue != null ) {
            this.TargetValue = TargetValue;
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
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> System.String? SourceValue
        // GraphQL -> sourceValue: String! (scalar)
        if (this.SourceValue != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sourceValue\n" ;
            } else {
                s += ind + "sourceValue\n" ;
            }
        }
        //      C# -> System.String? TargetValue
        // GraphQL -> targetValue: String! (scalar)
        if (this.TargetValue != null) {
            if (conf.Flat) {
                s += conf.Prefix + "targetValue\n" ;
            } else {
                s += ind + "targetValue\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> System.String? SourceValue
        // GraphQL -> sourceValue: String! (scalar)
        if (ec.Includes("sourceValue",true))
        {
            if(this.SourceValue == null) {

                this.SourceValue = "FETCH";

            } else {


            }
        }
        else if (this.SourceValue != null && ec.Excludes("sourceValue",true))
        {
            this.SourceValue = null;
        }
        //      C# -> System.String? TargetValue
        // GraphQL -> targetValue: String! (scalar)
        if (ec.Includes("targetValue",true))
        {
            if(this.TargetValue == null) {

                this.TargetValue = "FETCH";

            } else {


            }
        }
        else if (this.TargetValue != null && ec.Excludes("targetValue",true))
        {
            this.TargetValue = null;
        }
    }


    #endregion

    } // class DbParameterValueDiff
    
    #endregion

    public static class ListDbParameterValueDiffExtensions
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
            this List<DbParameterValueDiff> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<DbParameterValueDiff> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<DbParameterValueDiff> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new DbParameterValueDiff());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<DbParameterValueDiff> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types