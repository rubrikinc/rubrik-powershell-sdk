// AwsNativeVpcInfo.cs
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
    #region AwsNativeVpcInfo
    public class AwsNativeVpcInfo: BaseType
    {
        #region members

        //      C# -> List<System.String>? CidrBlocks
        // GraphQL -> cidrBlocks: [String!]! (scalar)
        [JsonProperty("cidrBlocks")]
        public List<System.String>? CidrBlocks { get; set; }

        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        [JsonProperty("region")]
        public System.String? Region { get; set; }

        //      C# -> System.String? VpcId
        // GraphQL -> vpcId: String! (scalar)
        [JsonProperty("vpcId")]
        public System.String? VpcId { get; set; }

        //      C# -> System.String? VpcName
        // GraphQL -> vpcName: String! (scalar)
        [JsonProperty("vpcName")]
        public System.String? VpcName { get; set; }

        //      C# -> List<AwsNativeSubnetInfo>? Subnets
        // GraphQL -> subnets: [AwsNativeSubnetInfo!]! (type)
        [JsonProperty("subnets")]
        public List<AwsNativeSubnetInfo>? Subnets { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsNativeVpcInfo";
    }

    public AwsNativeVpcInfo Set(
        List<System.String>? CidrBlocks = null,
        System.String? Region = null,
        System.String? VpcId = null,
        System.String? VpcName = null,
        List<AwsNativeSubnetInfo>? Subnets = null
    ) 
    {
        if ( CidrBlocks != null ) {
            this.CidrBlocks = CidrBlocks;
        }
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( VpcId != null ) {
            this.VpcId = VpcId;
        }
        if ( VpcName != null ) {
            this.VpcName = VpcName;
        }
        if ( Subnets != null ) {
            this.Subnets = Subnets;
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
        //      C# -> List<System.String>? CidrBlocks
        // GraphQL -> cidrBlocks: [String!]! (scalar)
        if (this.CidrBlocks != null) {
            if (conf.Flat) {
                s += conf.Prefix + "cidrBlocks\n" ;
            } else {
                s += ind + "cidrBlocks\n" ;
            }
        }
        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        if (this.Region != null) {
            if (conf.Flat) {
                s += conf.Prefix + "region\n" ;
            } else {
                s += ind + "region\n" ;
            }
        }
        //      C# -> System.String? VpcId
        // GraphQL -> vpcId: String! (scalar)
        if (this.VpcId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "vpcId\n" ;
            } else {
                s += ind + "vpcId\n" ;
            }
        }
        //      C# -> System.String? VpcName
        // GraphQL -> vpcName: String! (scalar)
        if (this.VpcName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "vpcName\n" ;
            } else {
                s += ind + "vpcName\n" ;
            }
        }
        //      C# -> List<AwsNativeSubnetInfo>? Subnets
        // GraphQL -> subnets: [AwsNativeSubnetInfo!]! (type)
        if (this.Subnets != null) {
            var fspec = this.Subnets.AsFieldSpec(conf.Child("subnets"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "subnets" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<System.String>? CidrBlocks
        // GraphQL -> cidrBlocks: [String!]! (scalar)
        if (ec.Includes("cidrBlocks",true))
        {
            if(this.CidrBlocks == null) {

                this.CidrBlocks = new List<System.String>();

            } else {


            }
        }
        else if (this.CidrBlocks != null && ec.Excludes("cidrBlocks",true))
        {
            this.CidrBlocks = null;
        }
        //      C# -> System.String? Region
        // GraphQL -> region: String! (scalar)
        if (ec.Includes("region",true))
        {
            if(this.Region == null) {

                this.Region = "FETCH";

            } else {


            }
        }
        else if (this.Region != null && ec.Excludes("region",true))
        {
            this.Region = null;
        }
        //      C# -> System.String? VpcId
        // GraphQL -> vpcId: String! (scalar)
        if (ec.Includes("vpcId",true))
        {
            if(this.VpcId == null) {

                this.VpcId = "FETCH";

            } else {


            }
        }
        else if (this.VpcId != null && ec.Excludes("vpcId",true))
        {
            this.VpcId = null;
        }
        //      C# -> System.String? VpcName
        // GraphQL -> vpcName: String! (scalar)
        if (ec.Includes("vpcName",true))
        {
            if(this.VpcName == null) {

                this.VpcName = "FETCH";

            } else {


            }
        }
        else if (this.VpcName != null && ec.Excludes("vpcName",true))
        {
            this.VpcName = null;
        }
        //      C# -> List<AwsNativeSubnetInfo>? Subnets
        // GraphQL -> subnets: [AwsNativeSubnetInfo!]! (type)
        if (ec.Includes("subnets",false))
        {
            if(this.Subnets == null) {

                this.Subnets = new List<AwsNativeSubnetInfo>();
                this.Subnets.ApplyExploratoryFieldSpec(ec.NewChild("subnets"));

            } else {

                this.Subnets.ApplyExploratoryFieldSpec(ec.NewChild("subnets"));

            }
        }
        else if (this.Subnets != null && ec.Excludes("subnets",false))
        {
            this.Subnets = null;
        }
    }


    #endregion

    } // class AwsNativeVpcInfo
    
    #endregion

    public static class ListAwsNativeVpcInfoExtensions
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
            this List<AwsNativeVpcInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsNativeVpcInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsNativeVpcInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsNativeVpcInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsNativeVpcInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types