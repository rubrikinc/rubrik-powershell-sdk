// ActivityClassificationSource.cs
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
    #region ActivityClassificationSource
    public class ActivityClassificationSource: BaseType
    {
        #region members

        //      C# -> ActivityClassificationSourceType? Source
        // GraphQL -> source: ActivityClassificationSourceType (enum)
        [JsonProperty("source")]
        public ActivityClassificationSourceType? Source { get; set; }

        //      C# -> System.String? EvidenceId
        // GraphQL -> evidenceId: String (scalar)
        [JsonProperty("evidenceId")]
        public System.String? EvidenceId { get; set; }

        //      C# -> System.String? EvidenceUrl
        // GraphQL -> evidenceUrl: String (scalar)
        [JsonProperty("evidenceUrl")]
        public System.String? EvidenceUrl { get; set; }

        //      C# -> System.String? FileName
        // GraphQL -> fileName: String (scalar)
        [JsonProperty("fileName")]
        public System.String? FileName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActivityClassificationSource";
    }

    public ActivityClassificationSource Set(
        ActivityClassificationSourceType? Source = null,
        System.String? EvidenceId = null,
        System.String? EvidenceUrl = null,
        System.String? FileName = null
    ) 
    {
        if ( Source != null ) {
            this.Source = Source;
        }
        if ( EvidenceId != null ) {
            this.EvidenceId = EvidenceId;
        }
        if ( EvidenceUrl != null ) {
            this.EvidenceUrl = EvidenceUrl;
        }
        if ( FileName != null ) {
            this.FileName = FileName;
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
        //      C# -> ActivityClassificationSourceType? Source
        // GraphQL -> source: ActivityClassificationSourceType (enum)
        if (this.Source != null) {
            if (conf.Flat) {
                s += conf.Prefix + "source\n" ;
            } else {
                s += ind + "source\n" ;
            }
        }
        //      C# -> System.String? EvidenceId
        // GraphQL -> evidenceId: String (scalar)
        if (this.EvidenceId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "evidenceId\n" ;
            } else {
                s += ind + "evidenceId\n" ;
            }
        }
        //      C# -> System.String? EvidenceUrl
        // GraphQL -> evidenceUrl: String (scalar)
        if (this.EvidenceUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "evidenceUrl\n" ;
            } else {
                s += ind + "evidenceUrl\n" ;
            }
        }
        //      C# -> System.String? FileName
        // GraphQL -> fileName: String (scalar)
        if (this.FileName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "fileName\n" ;
            } else {
                s += ind + "fileName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ActivityClassificationSourceType? Source
        // GraphQL -> source: ActivityClassificationSourceType (enum)
        if (ec.Includes("source",true))
        {
            if(this.Source == null) {

                this.Source = new ActivityClassificationSourceType();

            } else {


            }
        }
        else if (this.Source != null && ec.Excludes("source",true))
        {
            this.Source = null;
        }
        //      C# -> System.String? EvidenceId
        // GraphQL -> evidenceId: String (scalar)
        if (ec.Includes("evidenceId",true))
        {
            if(this.EvidenceId == null) {

                this.EvidenceId = "FETCH";

            } else {


            }
        }
        else if (this.EvidenceId != null && ec.Excludes("evidenceId",true))
        {
            this.EvidenceId = null;
        }
        //      C# -> System.String? EvidenceUrl
        // GraphQL -> evidenceUrl: String (scalar)
        if (ec.Includes("evidenceUrl",true))
        {
            if(this.EvidenceUrl == null) {

                this.EvidenceUrl = "FETCH";

            } else {


            }
        }
        else if (this.EvidenceUrl != null && ec.Excludes("evidenceUrl",true))
        {
            this.EvidenceUrl = null;
        }
        //      C# -> System.String? FileName
        // GraphQL -> fileName: String (scalar)
        if (ec.Includes("fileName",true))
        {
            if(this.FileName == null) {

                this.FileName = "FETCH";

            } else {


            }
        }
        else if (this.FileName != null && ec.Excludes("fileName",true))
        {
            this.FileName = null;
        }
    }


    #endregion

    } // class ActivityClassificationSource
    
    #endregion

    public static class ListActivityClassificationSourceExtensions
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
            this List<ActivityClassificationSource> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActivityClassificationSource> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActivityClassificationSource> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActivityClassificationSource());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActivityClassificationSource> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types