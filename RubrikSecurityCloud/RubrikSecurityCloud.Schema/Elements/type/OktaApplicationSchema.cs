// OktaApplicationSchema.cs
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
    #region OktaApplicationSchema
 
    public class OktaApplicationSchema: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaObjectType? ParentType
        // GraphQL -> parentType: OktaObjectType! (enum)
        [JsonProperty("parentType")]
        public OktaObjectType? ParentType { get; set; }

        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        [JsonProperty("profileMappingStatus")]
        public OktaProfileMappingStatus? ProfileMappingStatus { get; set; }

        //      C# -> System.Int32? AttributeCount
        // GraphQL -> attributeCount: Int! (scalar)
        [JsonProperty("attributeCount")]
        public System.Int32? AttributeCount { get; set; }

        //      C# -> System.Int32? CustomAttributeCount
        // GraphQL -> customAttributeCount: Int! (scalar)
        [JsonProperty("customAttributeCount")]
        public System.Int32? CustomAttributeCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? ParentId
        // GraphQL -> parentId: String! (scalar)
        [JsonProperty("parentId")]
        public System.String? ParentId { get; set; }

        //      C# -> System.String? ParentName
        // GraphQL -> parentName: String! (scalar)
        [JsonProperty("parentName")]
        public System.String? ParentName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaApplicationSchema";
    }

    public OktaApplicationSchema Set(
        OktaObjectType? ParentType = null,
        OktaProfileMappingStatus? ProfileMappingStatus = null,
        System.Int32? AttributeCount = null,
        System.Int32? CustomAttributeCount = null,
        System.String? Id = null,
        System.String? Name = null,
        System.String? ParentId = null,
        System.String? ParentName = null
    ) 
    {
        if ( ParentType != null ) {
            this.ParentType = ParentType;
        }
        if ( ProfileMappingStatus != null ) {
            this.ProfileMappingStatus = ProfileMappingStatus;
        }
        if ( AttributeCount != null ) {
            this.AttributeCount = AttributeCount;
        }
        if ( CustomAttributeCount != null ) {
            this.CustomAttributeCount = CustomAttributeCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( ParentId != null ) {
            this.ParentId = ParentId;
        }
        if ( ParentName != null ) {
            this.ParentName = ParentName;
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
        //      C# -> OktaObjectType? ParentType
        // GraphQL -> parentType: OktaObjectType! (enum)
        if (this.ParentType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "parentType\n" ;
            } else {
                s += ind + "parentType\n" ;
            }
        }
        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        if (this.ProfileMappingStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "profileMappingStatus\n" ;
            } else {
                s += ind + "profileMappingStatus\n" ;
            }
        }
        //      C# -> System.Int32? AttributeCount
        // GraphQL -> attributeCount: Int! (scalar)
        if (this.AttributeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "attributeCount\n" ;
            } else {
                s += ind + "attributeCount\n" ;
            }
        }
        //      C# -> System.Int32? CustomAttributeCount
        // GraphQL -> customAttributeCount: Int! (scalar)
        if (this.CustomAttributeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "customAttributeCount\n" ;
            } else {
                s += ind + "customAttributeCount\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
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
        //      C# -> System.String? ParentId
        // GraphQL -> parentId: String! (scalar)
        if (this.ParentId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "parentId\n" ;
            } else {
                s += ind + "parentId\n" ;
            }
        }
        //      C# -> System.String? ParentName
        // GraphQL -> parentName: String! (scalar)
        if (this.ParentName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "parentName\n" ;
            } else {
                s += ind + "parentName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaObjectType? ParentType
        // GraphQL -> parentType: OktaObjectType! (enum)
        if (ec.Includes("parentType",true))
        {
            if(this.ParentType == null) {

                this.ParentType = new OktaObjectType();

            } else {


            }
        }
        else if (this.ParentType != null && ec.Excludes("parentType",true))
        {
            this.ParentType = null;
        }
        //      C# -> OktaProfileMappingStatus? ProfileMappingStatus
        // GraphQL -> profileMappingStatus: OktaProfileMappingStatus! (enum)
        if (ec.Includes("profileMappingStatus",true))
        {
            if(this.ProfileMappingStatus == null) {

                this.ProfileMappingStatus = new OktaProfileMappingStatus();

            } else {


            }
        }
        else if (this.ProfileMappingStatus != null && ec.Excludes("profileMappingStatus",true))
        {
            this.ProfileMappingStatus = null;
        }
        //      C# -> System.Int32? AttributeCount
        // GraphQL -> attributeCount: Int! (scalar)
        if (ec.Includes("attributeCount",true))
        {
            if(this.AttributeCount == null) {

                this.AttributeCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AttributeCount != null && ec.Excludes("attributeCount",true))
        {
            this.AttributeCount = null;
        }
        //      C# -> System.Int32? CustomAttributeCount
        // GraphQL -> customAttributeCount: Int! (scalar)
        if (ec.Includes("customAttributeCount",true))
        {
            if(this.CustomAttributeCount == null) {

                this.CustomAttributeCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.CustomAttributeCount != null && ec.Excludes("customAttributeCount",true))
        {
            this.CustomAttributeCount = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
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
        //      C# -> System.String? ParentName
        // GraphQL -> parentName: String! (scalar)
        if (ec.Includes("parentName",true))
        {
            if(this.ParentName == null) {

                this.ParentName = "FETCH";

            } else {


            }
        }
        else if (this.ParentName != null && ec.Excludes("parentName",true))
        {
            this.ParentName = null;
        }
    }


    #endregion

    } // class OktaApplicationSchema
    
    #endregion

    public static class ListOktaApplicationSchemaExtensions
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
            this List<OktaApplicationSchema> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaApplicationSchema> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaApplicationSchema> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaApplicationSchema());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaApplicationSchema> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types