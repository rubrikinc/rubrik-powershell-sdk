// OktaGeneralSecuritySetting.cs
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
    #region OktaGeneralSecuritySetting
 
    public class OktaGeneralSecuritySetting: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaGeneralSecuritySettingType? SettingType
        // GraphQL -> settingType: OktaGeneralSecuritySettingType! (enum)
        [JsonProperty("settingType")]
        public OktaGeneralSecuritySettingType? SettingType { get; set; }

        //      C# -> System.String? DisplayName
        // GraphQL -> displayName: String! (scalar)
        [JsonProperty("displayName")]
        public System.String? DisplayName { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> OktaGeneralSecuritySettingDetailUnion? Detail
        // GraphQL -> detail: OktaGeneralSecuritySettingDetailUnion (union)
        [JsonProperty("detail")]
        public OktaGeneralSecuritySettingDetailUnion? Detail { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaGeneralSecuritySetting";
    }

    public OktaGeneralSecuritySetting Set(
        OktaGeneralSecuritySettingType? SettingType = null,
        System.String? DisplayName = null,
        System.String? Id = null,
        OktaGeneralSecuritySettingDetailUnion? Detail = null
    ) 
    {
        if ( SettingType != null ) {
            this.SettingType = SettingType;
        }
        if ( DisplayName != null ) {
            this.DisplayName = DisplayName;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Detail != null ) {
            this.Detail = Detail;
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
        //      C# -> OktaGeneralSecuritySettingType? SettingType
        // GraphQL -> settingType: OktaGeneralSecuritySettingType! (enum)
        if (this.SettingType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "settingType\n" ;
            } else {
                s += ind + "settingType\n" ;
            }
        }
        //      C# -> System.String? DisplayName
        // GraphQL -> displayName: String! (scalar)
        if (this.DisplayName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "displayName\n" ;
            } else {
                s += ind + "displayName\n" ;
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
        //      C# -> OktaGeneralSecuritySettingDetailUnion? Detail
        // GraphQL -> detail: OktaGeneralSecuritySettingDetailUnion (union)
        if (this.Detail != null) {
            var fspec = this.Detail.AsFieldSpec(conf.Child("detail"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "detail" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaGeneralSecuritySettingType? SettingType
        // GraphQL -> settingType: OktaGeneralSecuritySettingType! (enum)
        if (ec.Includes("settingType",true))
        {
            if(this.SettingType == null) {

                this.SettingType = new OktaGeneralSecuritySettingType();

            } else {


            }
        }
        else if (this.SettingType != null && ec.Excludes("settingType",true))
        {
            this.SettingType = null;
        }
        //      C# -> System.String? DisplayName
        // GraphQL -> displayName: String! (scalar)
        if (ec.Includes("displayName",true))
        {
            if(this.DisplayName == null) {

                this.DisplayName = "FETCH";

            } else {


            }
        }
        else if (this.DisplayName != null && ec.Excludes("displayName",true))
        {
            this.DisplayName = null;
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
        //      C# -> OktaGeneralSecuritySettingDetailUnion? Detail
        // GraphQL -> detail: OktaGeneralSecuritySettingDetailUnion (union)
        if (ec.Includes("detail",false))
        {
            if(this.Detail == null) {

                var impls = new List<OktaGeneralSecuritySettingDetailUnion>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("detail"));
                this.Detail = (OktaGeneralSecuritySettingDetailUnion)InterfaceHelper.MakeCompositeFromList(impls);

            } else {

                // NOT IMPLEMENTED: 
                // adding on to an existing composite object
                var impls = new List<OktaGeneralSecuritySettingDetailUnion>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("detail"));
                this.Detail = (OktaGeneralSecuritySettingDetailUnion)InterfaceHelper.MakeCompositeFromList(impls);

            }
        }
        else if (this.Detail != null && ec.Excludes("detail",false))
        {
            this.Detail = null;
        }
    }


    #endregion

    } // class OktaGeneralSecuritySetting
    
    #endregion

    public static class ListOktaGeneralSecuritySettingExtensions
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
            this List<OktaGeneralSecuritySetting> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaGeneralSecuritySetting> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaGeneralSecuritySetting> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaGeneralSecuritySetting());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaGeneralSecuritySetting> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types