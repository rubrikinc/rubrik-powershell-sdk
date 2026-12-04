// GcpSubnetwork.cs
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
    #region GcpSubnetwork
    public class GcpSubnetwork: BaseType
    {
        #region members

        //      C# -> GcpCloudAccountRegion? Region
        // GraphQL -> region: GcpCloudAccountRegion! (enum)
        [JsonProperty("region")]
        public GcpCloudAccountRegion? Region { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> List<System.String>? SecondaryRangeNames
        // GraphQL -> secondaryRangeNames: [String!]! (scalar)
        [JsonProperty("secondaryRangeNames")]
        public List<System.String>? SecondaryRangeNames { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpSubnetwork";
    }

    public GcpSubnetwork Set(
        GcpCloudAccountRegion? Region = null,
        System.String? Name = null,
        List<System.String>? SecondaryRangeNames = null
    ) 
    {
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( SecondaryRangeNames != null ) {
            this.SecondaryRangeNames = SecondaryRangeNames;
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
        //      C# -> GcpCloudAccountRegion? Region
        // GraphQL -> region: GcpCloudAccountRegion! (enum)
        if (this.Region != null) {
            if (conf.Flat) {
                s += conf.Prefix + "region\n" ;
            } else {
                s += ind + "region\n" ;
            }
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> List<System.String>? SecondaryRangeNames
        // GraphQL -> secondaryRangeNames: [String!]! (scalar)
        if (this.SecondaryRangeNames != null) {
            if (conf.Flat) {
                s += conf.Prefix + "secondaryRangeNames\n" ;
            } else {
                s += ind + "secondaryRangeNames\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GcpCloudAccountRegion? Region
        // GraphQL -> region: GcpCloudAccountRegion! (enum)
        if (ec.Includes("region",true))
        {
            if(this.Region == null) {

                this.Region = new GcpCloudAccountRegion();

            } else {


            }
        }
        else if (this.Region != null && ec.Excludes("region",true))
        {
            this.Region = null;
        }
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
        //      C# -> List<System.String>? SecondaryRangeNames
        // GraphQL -> secondaryRangeNames: [String!]! (scalar)
        if (ec.Includes("secondaryRangeNames",true))
        {
            if(this.SecondaryRangeNames == null) {

                this.SecondaryRangeNames = new List<System.String>();

            } else {


            }
        }
        else if (this.SecondaryRangeNames != null && ec.Excludes("secondaryRangeNames",true))
        {
            this.SecondaryRangeNames = null;
        }
    }


    #endregion

    } // class GcpSubnetwork
    
    #endregion

    public static class ListGcpSubnetworkExtensions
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
            this List<GcpSubnetwork> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpSubnetwork> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpSubnetwork> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpSubnetwork());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpSubnetwork> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types