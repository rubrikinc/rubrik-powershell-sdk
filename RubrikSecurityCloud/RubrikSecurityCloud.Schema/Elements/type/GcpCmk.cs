// GcpCmk.cs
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
    #region GcpCmk
    public class GcpCmk: BaseType
    {
        #region members

        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion! (enum)
        [JsonProperty("region")]
        public GcpRegion? Region { get; set; }

        //      C# -> System.String? KeyLocationId
        // GraphQL -> keyLocationId: String (scalar)
        [JsonProperty("keyLocationId")]
        public System.String? KeyLocationId { get; set; }

        //      C# -> System.String? KeyName
        // GraphQL -> keyName: String! (scalar)
        [JsonProperty("keyName")]
        public System.String? KeyName { get; set; }

        //      C# -> System.String? KeyRingName
        // GraphQL -> keyRingName: String! (scalar)
        [JsonProperty("keyRingName")]
        public System.String? KeyRingName { get; set; }

        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        [JsonProperty("projectNativeId")]
        public System.String? ProjectNativeId { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpCmk";
    }

    public GcpCmk Set(
        GcpRegion? Region = null,
        System.String? KeyLocationId = null,
        System.String? KeyName = null,
        System.String? KeyRingName = null,
        System.String? ProjectNativeId = null
    ) 
    {
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( KeyLocationId != null ) {
            this.KeyLocationId = KeyLocationId;
        }
        if ( KeyName != null ) {
            this.KeyName = KeyName;
        }
        if ( KeyRingName != null ) {
            this.KeyRingName = KeyRingName;
        }
        if ( ProjectNativeId != null ) {
            this.ProjectNativeId = ProjectNativeId;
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
        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion! (enum)
        if (this.Region != null) {
            if (conf.Flat) {
                s += conf.Prefix + "region\n" ;
            } else {
                s += ind + "region\n" ;
            }
        }
        //      C# -> System.String? KeyLocationId
        // GraphQL -> keyLocationId: String (scalar)
        if (this.KeyLocationId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyLocationId\n" ;
            } else {
                s += ind + "keyLocationId\n" ;
            }
        }
        //      C# -> System.String? KeyName
        // GraphQL -> keyName: String! (scalar)
        if (this.KeyName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyName\n" ;
            } else {
                s += ind + "keyName\n" ;
            }
        }
        //      C# -> System.String? KeyRingName
        // GraphQL -> keyRingName: String! (scalar)
        if (this.KeyRingName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "keyRingName\n" ;
            } else {
                s += ind + "keyRingName\n" ;
            }
        }
        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        if (this.ProjectNativeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "projectNativeId\n" ;
            } else {
                s += ind + "projectNativeId\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion! (enum)
        if (ec.Includes("region",true))
        {
            if(this.Region == null) {

                this.Region = new GcpRegion();

            } else {


            }
        }
        else if (this.Region != null && ec.Excludes("region",true))
        {
            this.Region = null;
        }
        //      C# -> System.String? KeyLocationId
        // GraphQL -> keyLocationId: String (scalar)
        if (ec.Includes("keyLocationId",true))
        {
            if(this.KeyLocationId == null) {

                this.KeyLocationId = "FETCH";

            } else {


            }
        }
        else if (this.KeyLocationId != null && ec.Excludes("keyLocationId",true))
        {
            this.KeyLocationId = null;
        }
        //      C# -> System.String? KeyName
        // GraphQL -> keyName: String! (scalar)
        if (ec.Includes("keyName",true))
        {
            if(this.KeyName == null) {

                this.KeyName = "FETCH";

            } else {


            }
        }
        else if (this.KeyName != null && ec.Excludes("keyName",true))
        {
            this.KeyName = null;
        }
        //      C# -> System.String? KeyRingName
        // GraphQL -> keyRingName: String! (scalar)
        if (ec.Includes("keyRingName",true))
        {
            if(this.KeyRingName == null) {

                this.KeyRingName = "FETCH";

            } else {


            }
        }
        else if (this.KeyRingName != null && ec.Excludes("keyRingName",true))
        {
            this.KeyRingName = null;
        }
        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        if (ec.Includes("projectNativeId",true))
        {
            if(this.ProjectNativeId == null) {

                this.ProjectNativeId = "FETCH";

            } else {


            }
        }
        else if (this.ProjectNativeId != null && ec.Excludes("projectNativeId",true))
        {
            this.ProjectNativeId = null;
        }
    }


    #endregion

    } // class GcpCmk
    
    #endregion

    public static class ListGcpCmkExtensions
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
            this List<GcpCmk> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpCmk> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpCmk> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpCmk());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpCmk> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types