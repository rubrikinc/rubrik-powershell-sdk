// OktaPrincipalMetadata.cs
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
    #region OktaPrincipalMetadata
 
    public class OktaPrincipalMetadata: BaseType, IdpSpecificMetadata
    {
        #region members

        //      C# -> NativeType? ParentNativeType
        // GraphQL -> parentNativeType: NativeType! (enum)
        [JsonProperty("parentNativeType")]
        public NativeType? ParentNativeType { get; set; }

        //      C# -> System.String? ParentId
        // GraphQL -> parentId: String! (scalar)
        [JsonProperty("parentId")]
        public System.String? ParentId { get; set; }

        //      C# -> System.String? PolicyType
        // GraphQL -> policyType: String! (scalar)
        [JsonProperty("policyType")]
        public System.String? PolicyType { get; set; }

        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        [JsonProperty("priority")]
        public System.Int32? Priority { get; set; }

        //      C# -> System.Int32? RulesCount
        // GraphQL -> rulesCount: Int! (scalar)
        [JsonProperty("rulesCount")]
        public System.Int32? RulesCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaPrincipalMetadata";
    }

    public OktaPrincipalMetadata Set(
        NativeType? ParentNativeType = null,
        System.String? ParentId = null,
        System.String? PolicyType = null,
        System.Int32? Priority = null,
        System.Int32? RulesCount = null
    ) 
    {
        if ( ParentNativeType != null ) {
            this.ParentNativeType = ParentNativeType;
        }
        if ( ParentId != null ) {
            this.ParentId = ParentId;
        }
        if ( PolicyType != null ) {
            this.PolicyType = PolicyType;
        }
        if ( Priority != null ) {
            this.Priority = Priority;
        }
        if ( RulesCount != null ) {
            this.RulesCount = RulesCount;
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
        //      C# -> NativeType? ParentNativeType
        // GraphQL -> parentNativeType: NativeType! (enum)
        if (this.ParentNativeType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "parentNativeType\n" ;
            } else {
                s += ind + "parentNativeType\n" ;
            }
        }
        //      C# -> System.String? ParentId
        // GraphQL -> parentId: String! (scalar)
        if (this.ParentId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "parentId\n" ;
            } else {
                s += ind + "parentId\n" ;
            }
        }
        //      C# -> System.String? PolicyType
        // GraphQL -> policyType: String! (scalar)
        if (this.PolicyType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyType\n" ;
            } else {
                s += ind + "policyType\n" ;
            }
        }
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (this.Priority != null) {
            if (conf.Flat) {
                s += conf.Prefix + "priority\n" ;
            } else {
                s += ind + "priority\n" ;
            }
        }
        //      C# -> System.Int32? RulesCount
        // GraphQL -> rulesCount: Int! (scalar)
        if (this.RulesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rulesCount\n" ;
            } else {
                s += ind + "rulesCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> NativeType? ParentNativeType
        // GraphQL -> parentNativeType: NativeType! (enum)
        if (ec.Includes("parentNativeType",true))
        {
            if(this.ParentNativeType == null) {

                this.ParentNativeType = new NativeType();

            } else {


            }
        }
        else if (this.ParentNativeType != null && ec.Excludes("parentNativeType",true))
        {
            this.ParentNativeType = null;
        }
        //      C# -> System.String? ParentId
        // GraphQL -> parentId: String! (scalar)
        if (ec.Includes("parentId",true))
        {
            if(this.ParentId == null) {

                this.ParentId = "FETCH";

            } else {


            }
        }
        else if (this.ParentId != null && ec.Excludes("parentId",true))
        {
            this.ParentId = null;
        }
        //      C# -> System.String? PolicyType
        // GraphQL -> policyType: String! (scalar)
        if (ec.Includes("policyType",true))
        {
            if(this.PolicyType == null) {

                this.PolicyType = "FETCH";

            } else {


            }
        }
        else if (this.PolicyType != null && ec.Excludes("policyType",true))
        {
            this.PolicyType = null;
        }
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (ec.Includes("priority",true))
        {
            if(this.Priority == null) {

                this.Priority = Int32.MinValue;

            } else {


            }
        }
        else if (this.Priority != null && ec.Excludes("priority",true))
        {
            this.Priority = null;
        }
        //      C# -> System.Int32? RulesCount
        // GraphQL -> rulesCount: Int! (scalar)
        if (ec.Includes("rulesCount",true))
        {
            if(this.RulesCount == null) {

                this.RulesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.RulesCount != null && ec.Excludes("rulesCount",true))
        {
            this.RulesCount = null;
        }
    }


    #endregion

    } // class OktaPrincipalMetadata
    
    #endregion

    public static class ListOktaPrincipalMetadataExtensions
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
            this List<OktaPrincipalMetadata> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaPrincipalMetadata> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaPrincipalMetadata> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaPrincipalMetadata());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaPrincipalMetadata> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types