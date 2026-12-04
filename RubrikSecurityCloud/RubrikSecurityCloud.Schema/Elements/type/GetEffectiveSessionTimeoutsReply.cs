// GetEffectiveSessionTimeoutsReply.cs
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
    #region GetEffectiveSessionTimeoutsReply
    public class GetEffectiveSessionTimeoutsReply: BaseType
    {
        #region members

        //      C# -> System.Int32? EffectiveInactivityTimeoutInSeconds
        // GraphQL -> effectiveInactivityTimeoutInSeconds: Int! (scalar)
        [JsonProperty("effectiveInactivityTimeoutInSeconds")]
        public System.Int32? EffectiveInactivityTimeoutInSeconds { get; set; }

        //      C# -> System.Int32? EffectiveSessionTimeoutInSeconds
        // GraphQL -> effectiveSessionTimeoutInSeconds: Int! (scalar)
        [JsonProperty("effectiveSessionTimeoutInSeconds")]
        public System.Int32? EffectiveSessionTimeoutInSeconds { get; set; }

        //      C# -> System.Boolean? IsInactivityTimeoutEnabled
        // GraphQL -> isInactivityTimeoutEnabled: Boolean! (scalar)
        [JsonProperty("isInactivityTimeoutEnabled")]
        public System.Boolean? IsInactivityTimeoutEnabled { get; set; }

        //      C# -> List<PerOrgSessionTimeoutConfig>? PerOrgConfigs
        // GraphQL -> perOrgConfigs: [PerOrgSessionTimeoutConfig!]! (type)
        [JsonProperty("perOrgConfigs")]
        public List<PerOrgSessionTimeoutConfig>? PerOrgConfigs { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GetEffectiveSessionTimeoutsReply";
    }

    public GetEffectiveSessionTimeoutsReply Set(
        System.Int32? EffectiveInactivityTimeoutInSeconds = null,
        System.Int32? EffectiveSessionTimeoutInSeconds = null,
        System.Boolean? IsInactivityTimeoutEnabled = null,
        List<PerOrgSessionTimeoutConfig>? PerOrgConfigs = null
    ) 
    {
        if ( EffectiveInactivityTimeoutInSeconds != null ) {
            this.EffectiveInactivityTimeoutInSeconds = EffectiveInactivityTimeoutInSeconds;
        }
        if ( EffectiveSessionTimeoutInSeconds != null ) {
            this.EffectiveSessionTimeoutInSeconds = EffectiveSessionTimeoutInSeconds;
        }
        if ( IsInactivityTimeoutEnabled != null ) {
            this.IsInactivityTimeoutEnabled = IsInactivityTimeoutEnabled;
        }
        if ( PerOrgConfigs != null ) {
            this.PerOrgConfigs = PerOrgConfigs;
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
        //      C# -> System.Int32? EffectiveInactivityTimeoutInSeconds
        // GraphQL -> effectiveInactivityTimeoutInSeconds: Int! (scalar)
        if (this.EffectiveInactivityTimeoutInSeconds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "effectiveInactivityTimeoutInSeconds\n" ;
            } else {
                s += ind + "effectiveInactivityTimeoutInSeconds\n" ;
            }
        }
        //      C# -> System.Int32? EffectiveSessionTimeoutInSeconds
        // GraphQL -> effectiveSessionTimeoutInSeconds: Int! (scalar)
        if (this.EffectiveSessionTimeoutInSeconds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "effectiveSessionTimeoutInSeconds\n" ;
            } else {
                s += ind + "effectiveSessionTimeoutInSeconds\n" ;
            }
        }
        //      C# -> System.Boolean? IsInactivityTimeoutEnabled
        // GraphQL -> isInactivityTimeoutEnabled: Boolean! (scalar)
        if (this.IsInactivityTimeoutEnabled != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isInactivityTimeoutEnabled\n" ;
            } else {
                s += ind + "isInactivityTimeoutEnabled\n" ;
            }
        }
        //      C# -> List<PerOrgSessionTimeoutConfig>? PerOrgConfigs
        // GraphQL -> perOrgConfigs: [PerOrgSessionTimeoutConfig!]! (type)
        if (this.PerOrgConfigs != null) {
            var fspec = this.PerOrgConfigs.AsFieldSpec(conf.Child("perOrgConfigs"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "perOrgConfigs" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? EffectiveInactivityTimeoutInSeconds
        // GraphQL -> effectiveInactivityTimeoutInSeconds: Int! (scalar)
        if (ec.Includes("effectiveInactivityTimeoutInSeconds",true))
        {
            if(this.EffectiveInactivityTimeoutInSeconds == null) {

                this.EffectiveInactivityTimeoutInSeconds = Int32.MinValue;

            } else {


            }
        }
        else if (this.EffectiveInactivityTimeoutInSeconds != null && ec.Excludes("effectiveInactivityTimeoutInSeconds",true))
        {
            this.EffectiveInactivityTimeoutInSeconds = null;
        }
        //      C# -> System.Int32? EffectiveSessionTimeoutInSeconds
        // GraphQL -> effectiveSessionTimeoutInSeconds: Int! (scalar)
        if (ec.Includes("effectiveSessionTimeoutInSeconds",true))
        {
            if(this.EffectiveSessionTimeoutInSeconds == null) {

                this.EffectiveSessionTimeoutInSeconds = Int32.MinValue;

            } else {


            }
        }
        else if (this.EffectiveSessionTimeoutInSeconds != null && ec.Excludes("effectiveSessionTimeoutInSeconds",true))
        {
            this.EffectiveSessionTimeoutInSeconds = null;
        }
        //      C# -> System.Boolean? IsInactivityTimeoutEnabled
        // GraphQL -> isInactivityTimeoutEnabled: Boolean! (scalar)
        if (ec.Includes("isInactivityTimeoutEnabled",true))
        {
            if(this.IsInactivityTimeoutEnabled == null) {

                this.IsInactivityTimeoutEnabled = true;

            } else {


            }
        }
        else if (this.IsInactivityTimeoutEnabled != null && ec.Excludes("isInactivityTimeoutEnabled",true))
        {
            this.IsInactivityTimeoutEnabled = null;
        }
        //      C# -> List<PerOrgSessionTimeoutConfig>? PerOrgConfigs
        // GraphQL -> perOrgConfigs: [PerOrgSessionTimeoutConfig!]! (type)
        if (ec.Includes("perOrgConfigs",false))
        {
            if(this.PerOrgConfigs == null) {

                this.PerOrgConfigs = new List<PerOrgSessionTimeoutConfig>();
                this.PerOrgConfigs.ApplyExploratoryFieldSpec(ec.NewChild("perOrgConfigs"));

            } else {

                this.PerOrgConfigs.ApplyExploratoryFieldSpec(ec.NewChild("perOrgConfigs"));

            }
        }
        else if (this.PerOrgConfigs != null && ec.Excludes("perOrgConfigs",false))
        {
            this.PerOrgConfigs = null;
        }
    }


    #endregion

    } // class GetEffectiveSessionTimeoutsReply
    
    #endregion

    public static class ListGetEffectiveSessionTimeoutsReplyExtensions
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
            this List<GetEffectiveSessionTimeoutsReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GetEffectiveSessionTimeoutsReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GetEffectiveSessionTimeoutsReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GetEffectiveSessionTimeoutsReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GetEffectiveSessionTimeoutsReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types