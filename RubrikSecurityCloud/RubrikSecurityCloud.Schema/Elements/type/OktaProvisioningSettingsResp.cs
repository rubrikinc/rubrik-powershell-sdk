// OktaProvisioningSettingsResp.cs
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
    #region OktaProvisioningSettingsResp
    public class OktaProvisioningSettingsResp: BaseType
    {
        #region members

        //      C# -> OktaProvisioningSetting? ProvisioningSetting
        // GraphQL -> provisioningSetting: OktaProvisioningSetting (type)
        [JsonProperty("provisioningSetting")]
        public OktaProvisioningSetting? ProvisioningSetting { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaProvisioningSettingsResp";
    }

    public OktaProvisioningSettingsResp Set(
        OktaProvisioningSetting? ProvisioningSetting = null
    ) 
    {
        if ( ProvisioningSetting != null ) {
            this.ProvisioningSetting = ProvisioningSetting;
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
        //      C# -> OktaProvisioningSetting? ProvisioningSetting
        // GraphQL -> provisioningSetting: OktaProvisioningSetting (type)
        if (this.ProvisioningSetting != null) {
            var fspec = this.ProvisioningSetting.AsFieldSpec(conf.Child("provisioningSetting"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "provisioningSetting" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaProvisioningSetting? ProvisioningSetting
        // GraphQL -> provisioningSetting: OktaProvisioningSetting (type)
        if (ec.Includes("provisioningSetting",false))
        {
            if(this.ProvisioningSetting == null) {

                this.ProvisioningSetting = new OktaProvisioningSetting();
                this.ProvisioningSetting.ApplyExploratoryFieldSpec(ec.NewChild("provisioningSetting"));

            } else {

                this.ProvisioningSetting.ApplyExploratoryFieldSpec(ec.NewChild("provisioningSetting"));

            }
        }
        else if (this.ProvisioningSetting != null && ec.Excludes("provisioningSetting",false))
        {
            this.ProvisioningSetting = null;
        }
    }


    #endregion

    } // class OktaProvisioningSettingsResp
    
    #endregion

    public static class ListOktaProvisioningSettingsRespExtensions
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
            this List<OktaProvisioningSettingsResp> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaProvisioningSettingsResp> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaProvisioningSettingsResp> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaProvisioningSettingsResp());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaProvisioningSettingsResp> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types