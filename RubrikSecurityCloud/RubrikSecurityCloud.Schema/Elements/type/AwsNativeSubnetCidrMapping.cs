// AwsNativeSubnetCidrMapping.cs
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
    #region AwsNativeSubnetCidrMapping
    public class AwsNativeSubnetCidrMapping: BaseType
    {
        #region members

        //      C# -> System.String? SourceCidr
        // GraphQL -> sourceCidr: String! (scalar)
        [JsonProperty("sourceCidr")]
        public System.String? SourceCidr { get; set; }

        //      C# -> System.String? SourceSubnetId
        // GraphQL -> sourceSubnetId: String! (scalar)
        [JsonProperty("sourceSubnetId")]
        public System.String? SourceSubnetId { get; set; }

        //      C# -> System.String? TargetCidr
        // GraphQL -> targetCidr: String! (scalar)
        [JsonProperty("targetCidr")]
        public System.String? TargetCidr { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsNativeSubnetCidrMapping";
    }

    public AwsNativeSubnetCidrMapping Set(
        System.String? SourceCidr = null,
        System.String? SourceSubnetId = null,
        System.String? TargetCidr = null
    ) 
    {
        if ( SourceCidr != null ) {
            this.SourceCidr = SourceCidr;
        }
        if ( SourceSubnetId != null ) {
            this.SourceSubnetId = SourceSubnetId;
        }
        if ( TargetCidr != null ) {
            this.TargetCidr = TargetCidr;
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
        //      C# -> System.String? SourceCidr
        // GraphQL -> sourceCidr: String! (scalar)
        if (this.SourceCidr != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sourceCidr\n" ;
            } else {
                s += ind + "sourceCidr\n" ;
            }
        }
        //      C# -> System.String? SourceSubnetId
        // GraphQL -> sourceSubnetId: String! (scalar)
        if (this.SourceSubnetId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sourceSubnetId\n" ;
            } else {
                s += ind + "sourceSubnetId\n" ;
            }
        }
        //      C# -> System.String? TargetCidr
        // GraphQL -> targetCidr: String! (scalar)
        if (this.TargetCidr != null) {
            if (conf.Flat) {
                s += conf.Prefix + "targetCidr\n" ;
            } else {
                s += ind + "targetCidr\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? SourceCidr
        // GraphQL -> sourceCidr: String! (scalar)
        if (ec.Includes("sourceCidr",true))
        {
            if(this.SourceCidr == null) {

                this.SourceCidr = "FETCH";

            } else {


            }
        }
        else if (this.SourceCidr != null && ec.Excludes("sourceCidr",true))
        {
            this.SourceCidr = null;
        }
        //      C# -> System.String? SourceSubnetId
        // GraphQL -> sourceSubnetId: String! (scalar)
        if (ec.Includes("sourceSubnetId",true))
        {
            if(this.SourceSubnetId == null) {

                this.SourceSubnetId = "FETCH";

            } else {


            }
        }
        else if (this.SourceSubnetId != null && ec.Excludes("sourceSubnetId",true))
        {
            this.SourceSubnetId = null;
        }
        //      C# -> System.String? TargetCidr
        // GraphQL -> targetCidr: String! (scalar)
        if (ec.Includes("targetCidr",true))
        {
            if(this.TargetCidr == null) {

                this.TargetCidr = "FETCH";

            } else {


            }
        }
        else if (this.TargetCidr != null && ec.Excludes("targetCidr",true))
        {
            this.TargetCidr = null;
        }
    }


    #endregion

    } // class AwsNativeSubnetCidrMapping
    
    #endregion

    public static class ListAwsNativeSubnetCidrMappingExtensions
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
            this List<AwsNativeSubnetCidrMapping> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsNativeSubnetCidrMapping> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsNativeSubnetCidrMapping> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsNativeSubnetCidrMapping());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsNativeSubnetCidrMapping> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types