// GcpCustomPlacement.cs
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
    #region GcpCustomPlacement
    public class GcpCustomPlacement: BaseType
    {
        #region members

        //      C# -> GcpRegion? Location1
        // GraphQL -> location1: GcpRegion! (enum)
        [JsonProperty("location1")]
        public GcpRegion? Location1 { get; set; }

        //      C# -> GcpRegion? Location2
        // GraphQL -> location2: GcpRegion! (enum)
        [JsonProperty("location2")]
        public GcpRegion? Location2 { get; set; }

        //      C# -> System.String? Location1Id
        // GraphQL -> location1Id: String (scalar)
        [JsonProperty("location1Id")]
        public System.String? Location1Id { get; set; }

        //      C# -> System.String? Location2Id
        // GraphQL -> location2Id: String (scalar)
        [JsonProperty("location2Id")]
        public System.String? Location2Id { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpCustomPlacement";
    }

    public GcpCustomPlacement Set(
        GcpRegion? Location1 = null,
        GcpRegion? Location2 = null,
        System.String? Location1Id = null,
        System.String? Location2Id = null
    ) 
    {
        if ( Location1 != null ) {
            this.Location1 = Location1;
        }
        if ( Location2 != null ) {
            this.Location2 = Location2;
        }
        if ( Location1Id != null ) {
            this.Location1Id = Location1Id;
        }
        if ( Location2Id != null ) {
            this.Location2Id = Location2Id;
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
        //      C# -> GcpRegion? Location1
        // GraphQL -> location1: GcpRegion! (enum)
        if (this.Location1 != null) {
            if (conf.Flat) {
                s += conf.Prefix + "location1\n" ;
            } else {
                s += ind + "location1\n" ;
            }
        }
        //      C# -> GcpRegion? Location2
        // GraphQL -> location2: GcpRegion! (enum)
        if (this.Location2 != null) {
            if (conf.Flat) {
                s += conf.Prefix + "location2\n" ;
            } else {
                s += ind + "location2\n" ;
            }
        }
        //      C# -> System.String? Location1Id
        // GraphQL -> location1Id: String (scalar)
        if (this.Location1Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "location1Id\n" ;
            } else {
                s += ind + "location1Id\n" ;
            }
        }
        //      C# -> System.String? Location2Id
        // GraphQL -> location2Id: String (scalar)
        if (this.Location2Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "location2Id\n" ;
            } else {
                s += ind + "location2Id\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GcpRegion? Location1
        // GraphQL -> location1: GcpRegion! (enum)
        if (ec.Includes("location1",true))
        {
            if(this.Location1 == null) {

                this.Location1 = new GcpRegion();

            } else {


            }
        }
        else if (this.Location1 != null && ec.Excludes("location1",true))
        {
            this.Location1 = null;
        }
        //      C# -> GcpRegion? Location2
        // GraphQL -> location2: GcpRegion! (enum)
        if (ec.Includes("location2",true))
        {
            if(this.Location2 == null) {

                this.Location2 = new GcpRegion();

            } else {


            }
        }
        else if (this.Location2 != null && ec.Excludes("location2",true))
        {
            this.Location2 = null;
        }
        //      C# -> System.String? Location1Id
        // GraphQL -> location1Id: String (scalar)
        if (ec.Includes("location1Id",true))
        {
            if(this.Location1Id == null) {

                this.Location1Id = "FETCH";

            } else {


            }
        }
        else if (this.Location1Id != null && ec.Excludes("location1Id",true))
        {
            this.Location1Id = null;
        }
        //      C# -> System.String? Location2Id
        // GraphQL -> location2Id: String (scalar)
        if (ec.Includes("location2Id",true))
        {
            if(this.Location2Id == null) {

                this.Location2Id = "FETCH";

            } else {


            }
        }
        else if (this.Location2Id != null && ec.Excludes("location2Id",true))
        {
            this.Location2Id = null;
        }
    }


    #endregion

    } // class GcpCustomPlacement
    
    #endregion

    public static class ListGcpCustomPlacementExtensions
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
            this List<GcpCustomPlacement> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpCustomPlacement> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpCustomPlacement> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpCustomPlacement());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpCustomPlacement> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types