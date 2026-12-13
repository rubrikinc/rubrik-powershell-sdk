// OktaBehaviorDetection.cs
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
    #region OktaBehaviorDetection
 
    public class OktaBehaviorDetection: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaBehaviorDetectionStatus? Status
        // GraphQL -> status: OktaBehaviorDetectionStatus (enum)
        [JsonProperty("status")]
        public OktaBehaviorDetectionStatus? Status { get; set; }

        //      C# -> OktaBehaviorDetectionType? Type
        // GraphQL -> type: OktaBehaviorDetectionType (enum)
        [JsonProperty("type")]
        public OktaBehaviorDetectionType? Type { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsMissingFromSnapshot
        // GraphQL -> isMissingFromSnapshot: Boolean! (scalar)
        [JsonProperty("isMissingFromSnapshot")]
        public System.Boolean? IsMissingFromSnapshot { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int (scalar)
        [JsonProperty("policiesCount")]
        public System.Int32? PoliciesCount { get; set; }

        //      C# -> OktaBehaviorDetectionSettingsUnion? Settings
        // GraphQL -> settings: OktaBehaviorDetectionSettingsUnion (union)
        [JsonProperty("settings")]
        public OktaBehaviorDetectionSettingsUnion? Settings { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaBehaviorDetection";
    }

    public OktaBehaviorDetection Set(
        OktaBehaviorDetectionStatus? Status = null,
        OktaBehaviorDetectionType? Type = null,
        System.String? Id = null,
        System.Boolean? IsMissingFromSnapshot = null,
        System.String? Name = null,
        System.Int32? PoliciesCount = null,
        OktaBehaviorDetectionSettingsUnion? Settings = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Type != null ) {
            this.Type = Type;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsMissingFromSnapshot != null ) {
            this.IsMissingFromSnapshot = IsMissingFromSnapshot;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( PoliciesCount != null ) {
            this.PoliciesCount = PoliciesCount;
        }
        if ( Settings != null ) {
            this.Settings = Settings;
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
        //      C# -> OktaBehaviorDetectionStatus? Status
        // GraphQL -> status: OktaBehaviorDetectionStatus (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaBehaviorDetectionType? Type
        // GraphQL -> type: OktaBehaviorDetectionType (enum)
        if (this.Type != null) {
            if (conf.Flat) {
                s += conf.Prefix + "type\n" ;
            } else {
                s += ind + "type\n" ;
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
        //      C# -> System.Boolean? IsMissingFromSnapshot
        // GraphQL -> isMissingFromSnapshot: Boolean! (scalar)
        if (this.IsMissingFromSnapshot != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isMissingFromSnapshot\n" ;
            } else {
                s += ind + "isMissingFromSnapshot\n" ;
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
        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int (scalar)
        if (this.PoliciesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policiesCount\n" ;
            } else {
                s += ind + "policiesCount\n" ;
            }
        }
        //      C# -> OktaBehaviorDetectionSettingsUnion? Settings
        // GraphQL -> settings: OktaBehaviorDetectionSettingsUnion (union)
        if (this.Settings != null) {
            var fspec = this.Settings.AsFieldSpec(conf.Child("settings"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "settings" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaBehaviorDetectionStatus? Status
        // GraphQL -> status: OktaBehaviorDetectionStatus (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaBehaviorDetectionStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaBehaviorDetectionType? Type
        // GraphQL -> type: OktaBehaviorDetectionType (enum)
        if (ec.Includes("type",true))
        {
            if(this.Type == null) {

                this.Type = new OktaBehaviorDetectionType();

            } else {


            }
        }
        else if (this.Type != null && ec.Excludes("type",true))
        {
            this.Type = null;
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
        //      C# -> System.Boolean? IsMissingFromSnapshot
        // GraphQL -> isMissingFromSnapshot: Boolean! (scalar)
        if (ec.Includes("isMissingFromSnapshot",true))
        {
            if(this.IsMissingFromSnapshot == null) {

                this.IsMissingFromSnapshot = true;

            } else {


            }
        }
        else if (this.IsMissingFromSnapshot != null && ec.Excludes("isMissingFromSnapshot",true))
        {
            this.IsMissingFromSnapshot = null;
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
        //      C# -> System.Int32? PoliciesCount
        // GraphQL -> policiesCount: Int (scalar)
        if (ec.Includes("policiesCount",true))
        {
            if(this.PoliciesCount == null) {

                this.PoliciesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.PoliciesCount != null && ec.Excludes("policiesCount",true))
        {
            this.PoliciesCount = null;
        }
        //      C# -> OktaBehaviorDetectionSettingsUnion? Settings
        // GraphQL -> settings: OktaBehaviorDetectionSettingsUnion (union)
        if (ec.Includes("settings",false))
        {
            if(this.Settings == null) {

                var impls = new List<OktaBehaviorDetectionSettingsUnion>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("settings"));
                this.Settings = (OktaBehaviorDetectionSettingsUnion)InterfaceHelper.MakeCompositeFromList(impls);

            } else {

                // NOT IMPLEMENTED: 
                // adding on to an existing composite object
                var impls = new List<OktaBehaviorDetectionSettingsUnion>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("settings"));
                this.Settings = (OktaBehaviorDetectionSettingsUnion)InterfaceHelper.MakeCompositeFromList(impls);

            }
        }
        else if (this.Settings != null && ec.Excludes("settings",false))
        {
            this.Settings = null;
        }
    }


    #endregion

    } // class OktaBehaviorDetection
    
    #endregion

    public static class ListOktaBehaviorDetectionExtensions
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
            this List<OktaBehaviorDetection> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaBehaviorDetection> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaBehaviorDetection> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaBehaviorDetection());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaBehaviorDetection> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types