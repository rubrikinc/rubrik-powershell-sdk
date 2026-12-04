// OktaBehaviorDetectionLocationSettings.cs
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
    #region OktaBehaviorDetectionLocationSettings
 
    public class OktaBehaviorDetectionLocationSettings: BaseType, OktaBehaviorDetectionSettingsUnion
    {
        #region members

        //      C# -> OktaBehaviorDetectionLocationGranularity? Granularity
        // GraphQL -> granularity: OktaBehaviorDetectionLocationGranularity! (enum)
        [JsonProperty("granularity")]
        public OktaBehaviorDetectionLocationGranularity? Granularity { get; set; }

        //      C# -> System.Int32? NumberOfAuthentications
        // GraphQL -> numberOfAuthentications: Int! (scalar)
        [JsonProperty("numberOfAuthentications")]
        public System.Int32? NumberOfAuthentications { get; set; }

        //      C# -> System.Single? RadiusKilometers
        // GraphQL -> radiusKilometers: Float (scalar)
        [JsonProperty("radiusKilometers")]
        public System.Single? RadiusKilometers { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaBehaviorDetectionLocationSettings";
    }

    public OktaBehaviorDetectionLocationSettings Set(
        OktaBehaviorDetectionLocationGranularity? Granularity = null,
        System.Int32? NumberOfAuthentications = null,
        System.Single? RadiusKilometers = null
    ) 
    {
        if ( Granularity != null ) {
            this.Granularity = Granularity;
        }
        if ( NumberOfAuthentications != null ) {
            this.NumberOfAuthentications = NumberOfAuthentications;
        }
        if ( RadiusKilometers != null ) {
            this.RadiusKilometers = RadiusKilometers;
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
        //      C# -> OktaBehaviorDetectionLocationGranularity? Granularity
        // GraphQL -> granularity: OktaBehaviorDetectionLocationGranularity! (enum)
        if (this.Granularity != null) {
            if (conf.Flat) {
                s += conf.Prefix + "granularity\n" ;
            } else {
                s += ind + "granularity\n" ;
            }
        }
        //      C# -> System.Int32? NumberOfAuthentications
        // GraphQL -> numberOfAuthentications: Int! (scalar)
        if (this.NumberOfAuthentications != null) {
            if (conf.Flat) {
                s += conf.Prefix + "numberOfAuthentications\n" ;
            } else {
                s += ind + "numberOfAuthentications\n" ;
            }
        }
        //      C# -> System.Single? RadiusKilometers
        // GraphQL -> radiusKilometers: Float (scalar)
        if (this.RadiusKilometers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "radiusKilometers\n" ;
            } else {
                s += ind + "radiusKilometers\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaBehaviorDetectionLocationGranularity? Granularity
        // GraphQL -> granularity: OktaBehaviorDetectionLocationGranularity! (enum)
        if (ec.Includes("granularity",true))
        {
            if(this.Granularity == null) {

                this.Granularity = new OktaBehaviorDetectionLocationGranularity();

            } else {


            }
        }
        else if (this.Granularity != null && ec.Excludes("granularity",true))
        {
            this.Granularity = null;
        }
        //      C# -> System.Int32? NumberOfAuthentications
        // GraphQL -> numberOfAuthentications: Int! (scalar)
        if (ec.Includes("numberOfAuthentications",true))
        {
            if(this.NumberOfAuthentications == null) {

                this.NumberOfAuthentications = Int32.MinValue;

            } else {


            }
        }
        else if (this.NumberOfAuthentications != null && ec.Excludes("numberOfAuthentications",true))
        {
            this.NumberOfAuthentications = null;
        }
        //      C# -> System.Single? RadiusKilometers
        // GraphQL -> radiusKilometers: Float (scalar)
        if (ec.Includes("radiusKilometers",true))
        {
            if(this.RadiusKilometers == null) {

                this.RadiusKilometers = new System.Single();

            } else {


            }
        }
        else if (this.RadiusKilometers != null && ec.Excludes("radiusKilometers",true))
        {
            this.RadiusKilometers = null;
        }
    }


    #endregion

    } // class OktaBehaviorDetectionLocationSettings
    
    #endregion

    public static class ListOktaBehaviorDetectionLocationSettingsExtensions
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
            this List<OktaBehaviorDetectionLocationSettings> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaBehaviorDetectionLocationSettings> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaBehaviorDetectionLocationSettings> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaBehaviorDetectionLocationSettings());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaBehaviorDetectionLocationSettings> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types