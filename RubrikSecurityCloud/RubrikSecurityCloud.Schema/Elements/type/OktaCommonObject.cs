// OktaCommonObject.cs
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
    #region OktaCommonObject
    public class OktaCommonObject: BaseType
    {
        #region members

        //      C# -> OktaObjectType? ObjectType
        // GraphQL -> objectType: OktaObjectType! (enum)
        [JsonProperty("objectType")]
        public OktaObjectType? ObjectType { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> OktaUnifiedObject? UnifiedObject
        // GraphQL -> unifiedObject: OktaUnifiedObject! (type)
        [JsonProperty("unifiedObject")]
        public OktaUnifiedObject? UnifiedObject { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaCommonObject";
    }

    public OktaCommonObject Set(
        OktaObjectType? ObjectType = null,
        System.String? Id = null,
        OktaUnifiedObject? UnifiedObject = null
    ) 
    {
        if ( ObjectType != null ) {
            this.ObjectType = ObjectType;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( UnifiedObject != null ) {
            this.UnifiedObject = UnifiedObject;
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
        //      C# -> OktaObjectType? ObjectType
        // GraphQL -> objectType: OktaObjectType! (enum)
        if (this.ObjectType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "objectType\n" ;
            } else {
                s += ind + "objectType\n" ;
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
        //      C# -> OktaUnifiedObject? UnifiedObject
        // GraphQL -> unifiedObject: OktaUnifiedObject! (type)
        if (this.UnifiedObject != null) {
            var fspec = this.UnifiedObject.AsFieldSpec(conf.Child("unifiedObject"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "unifiedObject" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaObjectType? ObjectType
        // GraphQL -> objectType: OktaObjectType! (enum)
        if (ec.Includes("objectType",true))
        {
            if(this.ObjectType == null) {

                this.ObjectType = new OktaObjectType();

            } else {


            }
        }
        else if (this.ObjectType != null && ec.Excludes("objectType",true))
        {
            this.ObjectType = null;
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
        //      C# -> OktaUnifiedObject? UnifiedObject
        // GraphQL -> unifiedObject: OktaUnifiedObject! (type)
        if (ec.Includes("unifiedObject",false))
        {
            if(this.UnifiedObject == null) {

                this.UnifiedObject = new OktaUnifiedObject();
                this.UnifiedObject.ApplyExploratoryFieldSpec(ec.NewChild("unifiedObject"));

            } else {

                this.UnifiedObject.ApplyExploratoryFieldSpec(ec.NewChild("unifiedObject"));

            }
        }
        else if (this.UnifiedObject != null && ec.Excludes("unifiedObject",false))
        {
            this.UnifiedObject = null;
        }
    }


    #endregion

    } // class OktaCommonObject
    
    #endregion

    public static class ListOktaCommonObjectExtensions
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
            this List<OktaCommonObject> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaCommonObject> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaCommonObject> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaCommonObject());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaCommonObject> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types