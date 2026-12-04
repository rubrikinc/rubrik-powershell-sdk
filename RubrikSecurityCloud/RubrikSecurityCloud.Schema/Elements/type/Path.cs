// Path.cs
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
    #region Path
    public class Path: BaseType
    {
        #region members

        //      C# -> System.String? DisplayPath
        // GraphQL -> displayPath: String! (scalar)
        [JsonProperty("displayPath")]
        public System.String? DisplayPath { get; set; }

        //      C# -> System.String? IdPath
        // GraphQL -> idPath: String! (scalar)
        [JsonProperty("idPath")]
        public System.String? IdPath { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "Path";
    }

    public Path Set(
        System.String? DisplayPath = null,
        System.String? IdPath = null
    ) 
    {
        if ( DisplayPath != null ) {
            this.DisplayPath = DisplayPath;
        }
        if ( IdPath != null ) {
            this.IdPath = IdPath;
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
        //      C# -> System.String? DisplayPath
        // GraphQL -> displayPath: String! (scalar)
        if (this.DisplayPath != null) {
            if (conf.Flat) {
                s += conf.Prefix + "displayPath\n" ;
            } else {
                s += ind + "displayPath\n" ;
            }
        }
        //      C# -> System.String? IdPath
        // GraphQL -> idPath: String! (scalar)
        if (this.IdPath != null) {
            if (conf.Flat) {
                s += conf.Prefix + "idPath\n" ;
            } else {
                s += ind + "idPath\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? DisplayPath
        // GraphQL -> displayPath: String! (scalar)
        if (ec.Includes("displayPath",true))
        {
            if(this.DisplayPath == null) {

                this.DisplayPath = "FETCH";

            } else {


            }
        }
        else if (this.DisplayPath != null && ec.Excludes("displayPath",true))
        {
            this.DisplayPath = null;
        }
        //      C# -> System.String? IdPath
        // GraphQL -> idPath: String! (scalar)
        if (ec.Includes("idPath",true))
        {
            if(this.IdPath == null) {

                this.IdPath = "FETCH";

            } else {


            }
        }
        else if (this.IdPath != null && ec.Excludes("idPath",true))
        {
            this.IdPath = null;
        }
    }


    #endregion

    } // class Path
    
    #endregion

    public static class ListPathExtensions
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
            this List<Path> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<Path> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<Path> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new Path());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<Path> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types