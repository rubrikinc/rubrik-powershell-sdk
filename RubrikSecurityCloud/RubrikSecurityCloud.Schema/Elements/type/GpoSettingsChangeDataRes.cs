// GpoSettingsChangeDataRes.cs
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
    #region GpoSettingsChangeDataRes
    public class GpoSettingsChangeDataRes: BaseType
    {
        #region members

        //      C# -> GpoDataAvailability? GpoDataAvailability
        // GraphQL -> gpoDataAvailability: GpoDataAvailability! (enum)
        [JsonProperty("gpoDataAvailability")]
        public GpoDataAvailability? GpoDataAvailability { get; set; }

        //      C# -> System.String? CurrUniformJson
        // GraphQL -> currUniformJson: String! (scalar)
        [JsonProperty("currUniformJson")]
        public System.String? CurrUniformJson { get; set; }

        //      C# -> System.String? DiffJson
        // GraphQL -> diffJson: String! (scalar)
        [JsonProperty("diffJson")]
        public System.String? DiffJson { get; set; }

        //      C# -> System.String? PrevUniformJson
        // GraphQL -> prevUniformJson: String! (scalar)
        [JsonProperty("prevUniformJson")]
        public System.String? PrevUniformJson { get; set; }

        //      C# -> ActiveDirectoryGpoSettingsData? CurrGpoSettings
        // GraphQL -> currGpoSettings: ActiveDirectoryGpoSettingsData (type)
        [JsonProperty("currGpoSettings")]
        public ActiveDirectoryGpoSettingsData? CurrGpoSettings { get; set; }

        //      C# -> List<GpoLabelPaths>? LabelPaths
        // GraphQL -> labelPaths: [GpoLabelPaths!]! (type)
        [JsonProperty("labelPaths")]
        public List<GpoLabelPaths>? LabelPaths { get; set; }

        //      C# -> List<PolicyInsightDetails>? PolicyInsightDetails
        // GraphQL -> policyInsightDetails: [PolicyInsightDetails!]! (type)
        [JsonProperty("policyInsightDetails")]
        public List<PolicyInsightDetails>? PolicyInsightDetails { get; set; }

        //      C# -> ActiveDirectoryGpoSettingsData? PrevGpoSettings
        // GraphQL -> prevGpoSettings: ActiveDirectoryGpoSettingsData (type)
        [JsonProperty("prevGpoSettings")]
        public ActiveDirectoryGpoSettingsData? PrevGpoSettings { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GpoSettingsChangeDataRes";
    }

    public GpoSettingsChangeDataRes Set(
        GpoDataAvailability? GpoDataAvailability = null,
        System.String? CurrUniformJson = null,
        System.String? DiffJson = null,
        System.String? PrevUniformJson = null,
        ActiveDirectoryGpoSettingsData? CurrGpoSettings = null,
        List<GpoLabelPaths>? LabelPaths = null,
        List<PolicyInsightDetails>? PolicyInsightDetails = null,
        ActiveDirectoryGpoSettingsData? PrevGpoSettings = null
    ) 
    {
        if ( GpoDataAvailability != null ) {
            this.GpoDataAvailability = GpoDataAvailability;
        }
        if ( CurrUniformJson != null ) {
            this.CurrUniformJson = CurrUniformJson;
        }
        if ( DiffJson != null ) {
            this.DiffJson = DiffJson;
        }
        if ( PrevUniformJson != null ) {
            this.PrevUniformJson = PrevUniformJson;
        }
        if ( CurrGpoSettings != null ) {
            this.CurrGpoSettings = CurrGpoSettings;
        }
        if ( LabelPaths != null ) {
            this.LabelPaths = LabelPaths;
        }
        if ( PolicyInsightDetails != null ) {
            this.PolicyInsightDetails = PolicyInsightDetails;
        }
        if ( PrevGpoSettings != null ) {
            this.PrevGpoSettings = PrevGpoSettings;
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
        //      C# -> GpoDataAvailability? GpoDataAvailability
        // GraphQL -> gpoDataAvailability: GpoDataAvailability! (enum)
        if (this.GpoDataAvailability != null) {
            if (conf.Flat) {
                s += conf.Prefix + "gpoDataAvailability\n" ;
            } else {
                s += ind + "gpoDataAvailability\n" ;
            }
        }
        //      C# -> System.String? CurrUniformJson
        // GraphQL -> currUniformJson: String! (scalar)
        if (this.CurrUniformJson != null) {
            if (conf.Flat) {
                s += conf.Prefix + "currUniformJson\n" ;
            } else {
                s += ind + "currUniformJson\n" ;
            }
        }
        //      C# -> System.String? DiffJson
        // GraphQL -> diffJson: String! (scalar)
        if (this.DiffJson != null) {
            if (conf.Flat) {
                s += conf.Prefix + "diffJson\n" ;
            } else {
                s += ind + "diffJson\n" ;
            }
        }
        //      C# -> System.String? PrevUniformJson
        // GraphQL -> prevUniformJson: String! (scalar)
        if (this.PrevUniformJson != null) {
            if (conf.Flat) {
                s += conf.Prefix + "prevUniformJson\n" ;
            } else {
                s += ind + "prevUniformJson\n" ;
            }
        }
        //      C# -> ActiveDirectoryGpoSettingsData? CurrGpoSettings
        // GraphQL -> currGpoSettings: ActiveDirectoryGpoSettingsData (type)
        if (this.CurrGpoSettings != null) {
            var fspec = this.CurrGpoSettings.AsFieldSpec(conf.Child("currGpoSettings"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "currGpoSettings" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<GpoLabelPaths>? LabelPaths
        // GraphQL -> labelPaths: [GpoLabelPaths!]! (type)
        if (this.LabelPaths != null) {
            var fspec = this.LabelPaths.AsFieldSpec(conf.Child("labelPaths"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "labelPaths" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<PolicyInsightDetails>? PolicyInsightDetails
        // GraphQL -> policyInsightDetails: [PolicyInsightDetails!]! (type)
        if (this.PolicyInsightDetails != null) {
            var fspec = this.PolicyInsightDetails.AsFieldSpec(conf.Child("policyInsightDetails"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "policyInsightDetails" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectoryGpoSettingsData? PrevGpoSettings
        // GraphQL -> prevGpoSettings: ActiveDirectoryGpoSettingsData (type)
        if (this.PrevGpoSettings != null) {
            var fspec = this.PrevGpoSettings.AsFieldSpec(conf.Child("prevGpoSettings"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "prevGpoSettings" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GpoDataAvailability? GpoDataAvailability
        // GraphQL -> gpoDataAvailability: GpoDataAvailability! (enum)
        if (ec.Includes("gpoDataAvailability",true))
        {
            if(this.GpoDataAvailability == null) {

                this.GpoDataAvailability = new GpoDataAvailability();

            } else {


            }
        }
        else if (this.GpoDataAvailability != null && ec.Excludes("gpoDataAvailability",true))
        {
            this.GpoDataAvailability = null;
        }
        //      C# -> System.String? CurrUniformJson
        // GraphQL -> currUniformJson: String! (scalar)
        if (ec.Includes("currUniformJson",true))
        {
            if(this.CurrUniformJson == null) {

                this.CurrUniformJson = "FETCH";

            } else {


            }
        }
        else if (this.CurrUniformJson != null && ec.Excludes("currUniformJson",true))
        {
            this.CurrUniformJson = null;
        }
        //      C# -> System.String? DiffJson
        // GraphQL -> diffJson: String! (scalar)
        if (ec.Includes("diffJson",true))
        {
            if(this.DiffJson == null) {

                this.DiffJson = "FETCH";

            } else {


            }
        }
        else if (this.DiffJson != null && ec.Excludes("diffJson",true))
        {
            this.DiffJson = null;
        }
        //      C# -> System.String? PrevUniformJson
        // GraphQL -> prevUniformJson: String! (scalar)
        if (ec.Includes("prevUniformJson",true))
        {
            if(this.PrevUniformJson == null) {

                this.PrevUniformJson = "FETCH";

            } else {


            }
        }
        else if (this.PrevUniformJson != null && ec.Excludes("prevUniformJson",true))
        {
            this.PrevUniformJson = null;
        }
        //      C# -> ActiveDirectoryGpoSettingsData? CurrGpoSettings
        // GraphQL -> currGpoSettings: ActiveDirectoryGpoSettingsData (type)
        if (ec.Includes("currGpoSettings",false))
        {
            if(this.CurrGpoSettings == null) {

                this.CurrGpoSettings = new ActiveDirectoryGpoSettingsData();
                this.CurrGpoSettings.ApplyExploratoryFieldSpec(ec.NewChild("currGpoSettings"));

            } else {

                this.CurrGpoSettings.ApplyExploratoryFieldSpec(ec.NewChild("currGpoSettings"));

            }
        }
        else if (this.CurrGpoSettings != null && ec.Excludes("currGpoSettings",false))
        {
            this.CurrGpoSettings = null;
        }
        //      C# -> List<GpoLabelPaths>? LabelPaths
        // GraphQL -> labelPaths: [GpoLabelPaths!]! (type)
        if (ec.Includes("labelPaths",false))
        {
            if(this.LabelPaths == null) {

                this.LabelPaths = new List<GpoLabelPaths>();
                this.LabelPaths.ApplyExploratoryFieldSpec(ec.NewChild("labelPaths"));

            } else {

                this.LabelPaths.ApplyExploratoryFieldSpec(ec.NewChild("labelPaths"));

            }
        }
        else if (this.LabelPaths != null && ec.Excludes("labelPaths",false))
        {
            this.LabelPaths = null;
        }
        //      C# -> List<PolicyInsightDetails>? PolicyInsightDetails
        // GraphQL -> policyInsightDetails: [PolicyInsightDetails!]! (type)
        if (ec.Includes("policyInsightDetails",false))
        {
            if(this.PolicyInsightDetails == null) {

                this.PolicyInsightDetails = new List<PolicyInsightDetails>();
                this.PolicyInsightDetails.ApplyExploratoryFieldSpec(ec.NewChild("policyInsightDetails"));

            } else {

                this.PolicyInsightDetails.ApplyExploratoryFieldSpec(ec.NewChild("policyInsightDetails"));

            }
        }
        else if (this.PolicyInsightDetails != null && ec.Excludes("policyInsightDetails",false))
        {
            this.PolicyInsightDetails = null;
        }
        //      C# -> ActiveDirectoryGpoSettingsData? PrevGpoSettings
        // GraphQL -> prevGpoSettings: ActiveDirectoryGpoSettingsData (type)
        if (ec.Includes("prevGpoSettings",false))
        {
            if(this.PrevGpoSettings == null) {

                this.PrevGpoSettings = new ActiveDirectoryGpoSettingsData();
                this.PrevGpoSettings.ApplyExploratoryFieldSpec(ec.NewChild("prevGpoSettings"));

            } else {

                this.PrevGpoSettings.ApplyExploratoryFieldSpec(ec.NewChild("prevGpoSettings"));

            }
        }
        else if (this.PrevGpoSettings != null && ec.Excludes("prevGpoSettings",false))
        {
            this.PrevGpoSettings = null;
        }
    }


    #endregion

    } // class GpoSettingsChangeDataRes
    
    #endregion

    public static class ListGpoSettingsChangeDataResExtensions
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
            this List<GpoSettingsChangeDataRes> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GpoSettingsChangeDataRes> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GpoSettingsChangeDataRes> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GpoSettingsChangeDataRes());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GpoSettingsChangeDataRes> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types