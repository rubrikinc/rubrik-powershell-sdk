// OktaProvisioningSetting.cs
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
    #region OktaProvisioningSetting
    public class OktaProvisioningSetting: BaseType
    {
        #region members

        //      C# -> OktaInboundProvisioningAttributes? InboundProvisioning
        // GraphQL -> inboundProvisioning: OktaInboundProvisioningAttributes (type)
        [JsonProperty("inboundProvisioning")]
        public OktaInboundProvisioningAttributes? InboundProvisioning { get; set; }

        //      C# -> OktaUserProvisioningAttributes? UserProvisioning
        // GraphQL -> userProvisioning: OktaUserProvisioningAttributes (type)
        [JsonProperty("userProvisioning")]
        public OktaUserProvisioningAttributes? UserProvisioning { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaProvisioningSetting";
    }

    public OktaProvisioningSetting Set(
        OktaInboundProvisioningAttributes? InboundProvisioning = null,
        OktaUserProvisioningAttributes? UserProvisioning = null
    ) 
    {
        if ( InboundProvisioning != null ) {
            this.InboundProvisioning = InboundProvisioning;
        }
        if ( UserProvisioning != null ) {
            this.UserProvisioning = UserProvisioning;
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
        //      C# -> OktaInboundProvisioningAttributes? InboundProvisioning
        // GraphQL -> inboundProvisioning: OktaInboundProvisioningAttributes (type)
        if (this.InboundProvisioning != null) {
            var fspec = this.InboundProvisioning.AsFieldSpec(conf.Child("inboundProvisioning"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "inboundProvisioning" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> OktaUserProvisioningAttributes? UserProvisioning
        // GraphQL -> userProvisioning: OktaUserProvisioningAttributes (type)
        if (this.UserProvisioning != null) {
            var fspec = this.UserProvisioning.AsFieldSpec(conf.Child("userProvisioning"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "userProvisioning" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaInboundProvisioningAttributes? InboundProvisioning
        // GraphQL -> inboundProvisioning: OktaInboundProvisioningAttributes (type)
        if (ec.Includes("inboundProvisioning",false))
        {
            if(this.InboundProvisioning == null) {

                this.InboundProvisioning = new OktaInboundProvisioningAttributes();
                this.InboundProvisioning.ApplyExploratoryFieldSpec(ec.NewChild("inboundProvisioning"));

            } else {

                this.InboundProvisioning.ApplyExploratoryFieldSpec(ec.NewChild("inboundProvisioning"));

            }
        }
        else if (this.InboundProvisioning != null && ec.Excludes("inboundProvisioning",false))
        {
            this.InboundProvisioning = null;
        }
        //      C# -> OktaUserProvisioningAttributes? UserProvisioning
        // GraphQL -> userProvisioning: OktaUserProvisioningAttributes (type)
        if (ec.Includes("userProvisioning",false))
        {
            if(this.UserProvisioning == null) {

                this.UserProvisioning = new OktaUserProvisioningAttributes();
                this.UserProvisioning.ApplyExploratoryFieldSpec(ec.NewChild("userProvisioning"));

            } else {

                this.UserProvisioning.ApplyExploratoryFieldSpec(ec.NewChild("userProvisioning"));

            }
        }
        else if (this.UserProvisioning != null && ec.Excludes("userProvisioning",false))
        {
            this.UserProvisioning = null;
        }
    }


    #endregion

    } // class OktaProvisioningSetting
    
    #endregion

    public static class ListOktaProvisioningSettingExtensions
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
            this List<OktaProvisioningSetting> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaProvisioningSetting> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaProvisioningSetting> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaProvisioningSetting());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaProvisioningSetting> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types