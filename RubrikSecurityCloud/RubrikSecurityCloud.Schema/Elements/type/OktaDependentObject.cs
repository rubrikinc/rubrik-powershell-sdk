// OktaDependentObject.cs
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
    #region OktaDependentObject
    public class OktaDependentObject: BaseType
    {
        #region members

        //      C# -> OktaCommonObject? CommonObject
        // GraphQL -> commonObject: OktaCommonObject! (type)
        [JsonProperty("commonObject")]
        public OktaCommonObject? CommonObject { get; set; }

        //      C# -> List<OktaCommonObject>? InitiallySelectedObjects
        // GraphQL -> initiallySelectedObjects: [OktaCommonObject!]! (type)
        [JsonProperty("initiallySelectedObjects")]
        public List<OktaCommonObject>? InitiallySelectedObjects { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaDependentObject";
    }

    public OktaDependentObject Set(
        OktaCommonObject? CommonObject = null,
        List<OktaCommonObject>? InitiallySelectedObjects = null
    ) 
    {
        if ( CommonObject != null ) {
            this.CommonObject = CommonObject;
        }
        if ( InitiallySelectedObjects != null ) {
            this.InitiallySelectedObjects = InitiallySelectedObjects;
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
        //      C# -> OktaCommonObject? CommonObject
        // GraphQL -> commonObject: OktaCommonObject! (type)
        if (this.CommonObject != null) {
            var fspec = this.CommonObject.AsFieldSpec(conf.Child("commonObject"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "commonObject" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<OktaCommonObject>? InitiallySelectedObjects
        // GraphQL -> initiallySelectedObjects: [OktaCommonObject!]! (type)
        if (this.InitiallySelectedObjects != null) {
            var fspec = this.InitiallySelectedObjects.AsFieldSpec(conf.Child("initiallySelectedObjects"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "initiallySelectedObjects" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaCommonObject? CommonObject
        // GraphQL -> commonObject: OktaCommonObject! (type)
        if (ec.Includes("commonObject",false))
        {
            if(this.CommonObject == null) {

                this.CommonObject = new OktaCommonObject();
                this.CommonObject.ApplyExploratoryFieldSpec(ec.NewChild("commonObject"));

            } else {

                this.CommonObject.ApplyExploratoryFieldSpec(ec.NewChild("commonObject"));

            }
        }
        else if (this.CommonObject != null && ec.Excludes("commonObject",false))
        {
            this.CommonObject = null;
        }
        //      C# -> List<OktaCommonObject>? InitiallySelectedObjects
        // GraphQL -> initiallySelectedObjects: [OktaCommonObject!]! (type)
        if (ec.Includes("initiallySelectedObjects",false))
        {
            if(this.InitiallySelectedObjects == null) {

                this.InitiallySelectedObjects = new List<OktaCommonObject>();
                this.InitiallySelectedObjects.ApplyExploratoryFieldSpec(ec.NewChild("initiallySelectedObjects"));

            } else {

                this.InitiallySelectedObjects.ApplyExploratoryFieldSpec(ec.NewChild("initiallySelectedObjects"));

            }
        }
        else if (this.InitiallySelectedObjects != null && ec.Excludes("initiallySelectedObjects",false))
        {
            this.InitiallySelectedObjects = null;
        }
    }


    #endregion

    } // class OktaDependentObject
    
    #endregion

    public static class ListOktaDependentObjectExtensions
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
            this List<OktaDependentObject> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaDependentObject> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaDependentObject> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaDependentObject());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaDependentObject> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types