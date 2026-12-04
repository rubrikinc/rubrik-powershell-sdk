// AwsNativeSubnetMapping.cs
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
    #region AwsNativeSubnetMapping
    public class AwsNativeSubnetMapping: BaseType
    {
        #region members

        //      C# -> System.String? SourceSubnet
        // GraphQL -> sourceSubnet: String! (scalar)
        [JsonProperty("sourceSubnet")]
        public System.String? SourceSubnet { get; set; }

        //      C# -> System.String? SubnetName
        // GraphQL -> subnetName: String! (scalar)
        [JsonProperty("subnetName")]
        public System.String? SubnetName { get; set; }

        //      C# -> System.String? TargetSubnet
        // GraphQL -> targetSubnet: String! (scalar)
        [JsonProperty("targetSubnet")]
        public System.String? TargetSubnet { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsNativeSubnetMapping";
    }

    public AwsNativeSubnetMapping Set(
        System.String? SourceSubnet = null,
        System.String? SubnetName = null,
        System.String? TargetSubnet = null
    ) 
    {
        if ( SourceSubnet != null ) {
            this.SourceSubnet = SourceSubnet;
        }
        if ( SubnetName != null ) {
            this.SubnetName = SubnetName;
        }
        if ( TargetSubnet != null ) {
            this.TargetSubnet = TargetSubnet;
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
        //      C# -> System.String? SourceSubnet
        // GraphQL -> sourceSubnet: String! (scalar)
        if (this.SourceSubnet != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sourceSubnet\n" ;
            } else {
                s += ind + "sourceSubnet\n" ;
            }
        }
        //      C# -> System.String? SubnetName
        // GraphQL -> subnetName: String! (scalar)
        if (this.SubnetName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "subnetName\n" ;
            } else {
                s += ind + "subnetName\n" ;
            }
        }
        //      C# -> System.String? TargetSubnet
        // GraphQL -> targetSubnet: String! (scalar)
        if (this.TargetSubnet != null) {
            if (conf.Flat) {
                s += conf.Prefix + "targetSubnet\n" ;
            } else {
                s += ind + "targetSubnet\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? SourceSubnet
        // GraphQL -> sourceSubnet: String! (scalar)
        if (ec.Includes("sourceSubnet",true))
        {
            if(this.SourceSubnet == null) {

                this.SourceSubnet = "FETCH";

            } else {


            }
        }
        else if (this.SourceSubnet != null && ec.Excludes("sourceSubnet",true))
        {
            this.SourceSubnet = null;
        }
        //      C# -> System.String? SubnetName
        // GraphQL -> subnetName: String! (scalar)
        if (ec.Includes("subnetName",true))
        {
            if(this.SubnetName == null) {

                this.SubnetName = "FETCH";

            } else {


            }
        }
        else if (this.SubnetName != null && ec.Excludes("subnetName",true))
        {
            this.SubnetName = null;
        }
        //      C# -> System.String? TargetSubnet
        // GraphQL -> targetSubnet: String! (scalar)
        if (ec.Includes("targetSubnet",true))
        {
            if(this.TargetSubnet == null) {

                this.TargetSubnet = "FETCH";

            } else {


            }
        }
        else if (this.TargetSubnet != null && ec.Excludes("targetSubnet",true))
        {
            this.TargetSubnet = null;
        }
    }


    #endregion

    } // class AwsNativeSubnetMapping
    
    #endregion

    public static class ListAwsNativeSubnetMappingExtensions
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
            this List<AwsNativeSubnetMapping> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsNativeSubnetMapping> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsNativeSubnetMapping> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsNativeSubnetMapping());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsNativeSubnetMapping> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types