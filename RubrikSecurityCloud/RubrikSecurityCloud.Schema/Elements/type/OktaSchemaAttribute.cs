// OktaSchemaAttribute.cs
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
    #region OktaSchemaAttribute
    public class OktaSchemaAttribute: BaseType
    {
        #region members

        //      C# -> OktaSchemaAttributeType? AttributeType
        // GraphQL -> attributeType: OktaSchemaAttributeType! (enum)
        [JsonProperty("attributeType")]
        public OktaSchemaAttributeType? AttributeType { get; set; }

        //      C# -> OktaSchemaAttributeProfileSourceConfiguration? ProfileSourceConfiguration
        // GraphQL -> profileSourceConfiguration: OktaSchemaAttributeProfileSourceConfiguration (enum)
        [JsonProperty("profileSourceConfiguration")]
        public OktaSchemaAttributeProfileSourceConfiguration? ProfileSourceConfiguration { get; set; }

        //      C# -> System.String? DataType
        // GraphQL -> dataType: String! (scalar)
        [JsonProperty("dataType")]
        public System.String? DataType { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Label
        // GraphQL -> label: String! (scalar)
        [JsonProperty("label")]
        public System.String? Label { get; set; }

        //      C# -> System.String? VariableName
        // GraphQL -> variableName: String! (scalar)
        [JsonProperty("variableName")]
        public System.String? VariableName { get; set; }

        //      C# -> List<OktaSchemaAttributeProfileSource>? ProfileSources
        // GraphQL -> profileSources: [OktaSchemaAttributeProfileSource!]! (type)
        [JsonProperty("profileSources")]
        public List<OktaSchemaAttributeProfileSource>? ProfileSources { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaSchemaAttribute";
    }

    public OktaSchemaAttribute Set(
        OktaSchemaAttributeType? AttributeType = null,
        OktaSchemaAttributeProfileSourceConfiguration? ProfileSourceConfiguration = null,
        System.String? DataType = null,
        System.String? Id = null,
        System.String? Label = null,
        System.String? VariableName = null,
        List<OktaSchemaAttributeProfileSource>? ProfileSources = null
    ) 
    {
        if ( AttributeType != null ) {
            this.AttributeType = AttributeType;
        }
        if ( ProfileSourceConfiguration != null ) {
            this.ProfileSourceConfiguration = ProfileSourceConfiguration;
        }
        if ( DataType != null ) {
            this.DataType = DataType;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Label != null ) {
            this.Label = Label;
        }
        if ( VariableName != null ) {
            this.VariableName = VariableName;
        }
        if ( ProfileSources != null ) {
            this.ProfileSources = ProfileSources;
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
        //      C# -> OktaSchemaAttributeType? AttributeType
        // GraphQL -> attributeType: OktaSchemaAttributeType! (enum)
        if (this.AttributeType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "attributeType\n" ;
            } else {
                s += ind + "attributeType\n" ;
            }
        }
        //      C# -> OktaSchemaAttributeProfileSourceConfiguration? ProfileSourceConfiguration
        // GraphQL -> profileSourceConfiguration: OktaSchemaAttributeProfileSourceConfiguration (enum)
        if (this.ProfileSourceConfiguration != null) {
            if (conf.Flat) {
                s += conf.Prefix + "profileSourceConfiguration\n" ;
            } else {
                s += ind + "profileSourceConfiguration\n" ;
            }
        }
        //      C# -> System.String? DataType
        // GraphQL -> dataType: String! (scalar)
        if (this.DataType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dataType\n" ;
            } else {
                s += ind + "dataType\n" ;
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
        //      C# -> System.String? Label
        // GraphQL -> label: String! (scalar)
        if (this.Label != null) {
            if (conf.Flat) {
                s += conf.Prefix + "label\n" ;
            } else {
                s += ind + "label\n" ;
            }
        }
        //      C# -> System.String? VariableName
        // GraphQL -> variableName: String! (scalar)
        if (this.VariableName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "variableName\n" ;
            } else {
                s += ind + "variableName\n" ;
            }
        }
        //      C# -> List<OktaSchemaAttributeProfileSource>? ProfileSources
        // GraphQL -> profileSources: [OktaSchemaAttributeProfileSource!]! (type)
        if (this.ProfileSources != null) {
            var fspec = this.ProfileSources.AsFieldSpec(conf.Child("profileSources"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "profileSources" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaSchemaAttributeType? AttributeType
        // GraphQL -> attributeType: OktaSchemaAttributeType! (enum)
        if (ec.Includes("attributeType",true))
        {
            if(this.AttributeType == null) {

                this.AttributeType = new OktaSchemaAttributeType();

            } else {


            }
        }
        else if (this.AttributeType != null && ec.Excludes("attributeType",true))
        {
            this.AttributeType = null;
        }
        //      C# -> OktaSchemaAttributeProfileSourceConfiguration? ProfileSourceConfiguration
        // GraphQL -> profileSourceConfiguration: OktaSchemaAttributeProfileSourceConfiguration (enum)
        if (ec.Includes("profileSourceConfiguration",true))
        {
            if(this.ProfileSourceConfiguration == null) {

                this.ProfileSourceConfiguration = new OktaSchemaAttributeProfileSourceConfiguration();

            } else {


            }
        }
        else if (this.ProfileSourceConfiguration != null && ec.Excludes("profileSourceConfiguration",true))
        {
            this.ProfileSourceConfiguration = null;
        }
        //      C# -> System.String? DataType
        // GraphQL -> dataType: String! (scalar)
        if (ec.Includes("dataType",true))
        {
            if(this.DataType == null) {

                this.DataType = "FETCH";

            } else {


            }
        }
        else if (this.DataType != null && ec.Excludes("dataType",true))
        {
            this.DataType = null;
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
        //      C# -> System.String? Label
        // GraphQL -> label: String! (scalar)
        if (ec.Includes("label",true))
        {
            if(this.Label == null) {

                this.Label = "FETCH";

            } else {


            }
        }
        else if (this.Label != null && ec.Excludes("label",true))
        {
            this.Label = null;
        }
        //      C# -> System.String? VariableName
        // GraphQL -> variableName: String! (scalar)
        if (ec.Includes("variableName",true))
        {
            if(this.VariableName == null) {

                this.VariableName = "FETCH";

            } else {


            }
        }
        else if (this.VariableName != null && ec.Excludes("variableName",true))
        {
            this.VariableName = null;
        }
        //      C# -> List<OktaSchemaAttributeProfileSource>? ProfileSources
        // GraphQL -> profileSources: [OktaSchemaAttributeProfileSource!]! (type)
        if (ec.Includes("profileSources",false))
        {
            if(this.ProfileSources == null) {

                this.ProfileSources = new List<OktaSchemaAttributeProfileSource>();
                this.ProfileSources.ApplyExploratoryFieldSpec(ec.NewChild("profileSources"));

            } else {

                this.ProfileSources.ApplyExploratoryFieldSpec(ec.NewChild("profileSources"));

            }
        }
        else if (this.ProfileSources != null && ec.Excludes("profileSources",false))
        {
            this.ProfileSources = null;
        }
    }


    #endregion

    } // class OktaSchemaAttribute
    
    #endregion

    public static class ListOktaSchemaAttributeExtensions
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
            this List<OktaSchemaAttribute> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaSchemaAttribute> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaSchemaAttribute> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaSchemaAttribute());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaSchemaAttribute> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types