// GpoAlertDetailsReply.cs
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
    #region GpoAlertDetailsReply
    public class GpoAlertDetailsReply: BaseType
    {
        #region members

        //      C# -> GpoStatus? GpoStatus
        // GraphQL -> gpoStatus: GpoStatus! (enum)
        [JsonProperty("gpoStatus")]
        public GpoStatus? GpoStatus { get; set; }

        //      C# -> DateTime? EventTime
        // GraphQL -> eventTime: DateTime (scalar)
        [JsonProperty("eventTime")]
        public DateTime? EventTime { get; set; }

        //      C# -> System.String? GpoId
        // GraphQL -> gpoId: String! (scalar)
        [JsonProperty("gpoId")]
        public System.String? GpoId { get; set; }

        //      C# -> System.Int32? LinkedOusCount
        // GraphQL -> linkedOusCount: Int! (scalar)
        [JsonProperty("linkedOusCount")]
        public System.Int32? LinkedOusCount { get; set; }

        //      C# -> System.String? Source
        // GraphQL -> source: String! (scalar)
        [JsonProperty("source")]
        public System.String? Source { get; set; }

        //      C# -> List<GpoLinkedOus>? LinkedOus
        // GraphQL -> linkedOus: [GpoLinkedOus!]! (type)
        [JsonProperty("linkedOus")]
        public List<GpoLinkedOus>? LinkedOus { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GpoAlertDetailsReply";
    }

    public GpoAlertDetailsReply Set(
        GpoStatus? GpoStatus = null,
        DateTime? EventTime = null,
        System.String? GpoId = null,
        System.Int32? LinkedOusCount = null,
        System.String? Source = null,
        List<GpoLinkedOus>? LinkedOus = null
    ) 
    {
        if ( GpoStatus != null ) {
            this.GpoStatus = GpoStatus;
        }
        if ( EventTime != null ) {
            this.EventTime = EventTime;
        }
        if ( GpoId != null ) {
            this.GpoId = GpoId;
        }
        if ( LinkedOusCount != null ) {
            this.LinkedOusCount = LinkedOusCount;
        }
        if ( Source != null ) {
            this.Source = Source;
        }
        if ( LinkedOus != null ) {
            this.LinkedOus = LinkedOus;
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
        //      C# -> GpoStatus? GpoStatus
        // GraphQL -> gpoStatus: GpoStatus! (enum)
        if (this.GpoStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "gpoStatus\n" ;
            } else {
                s += ind + "gpoStatus\n" ;
            }
        }
        //      C# -> DateTime? EventTime
        // GraphQL -> eventTime: DateTime (scalar)
        if (this.EventTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "eventTime\n" ;
            } else {
                s += ind + "eventTime\n" ;
            }
        }
        //      C# -> System.String? GpoId
        // GraphQL -> gpoId: String! (scalar)
        if (this.GpoId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "gpoId\n" ;
            } else {
                s += ind + "gpoId\n" ;
            }
        }
        //      C# -> System.Int32? LinkedOusCount
        // GraphQL -> linkedOusCount: Int! (scalar)
        if (this.LinkedOusCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "linkedOusCount\n" ;
            } else {
                s += ind + "linkedOusCount\n" ;
            }
        }
        //      C# -> System.String? Source
        // GraphQL -> source: String! (scalar)
        if (this.Source != null) {
            if (conf.Flat) {
                s += conf.Prefix + "source\n" ;
            } else {
                s += ind + "source\n" ;
            }
        }
        //      C# -> List<GpoLinkedOus>? LinkedOus
        // GraphQL -> linkedOus: [GpoLinkedOus!]! (type)
        if (this.LinkedOus != null) {
            var fspec = this.LinkedOus.AsFieldSpec(conf.Child("linkedOus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "linkedOus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GpoStatus? GpoStatus
        // GraphQL -> gpoStatus: GpoStatus! (enum)
        if (ec.Includes("gpoStatus",true))
        {
            if(this.GpoStatus == null) {

                this.GpoStatus = new GpoStatus();

            } else {


            }
        }
        else if (this.GpoStatus != null && ec.Excludes("gpoStatus",true))
        {
            this.GpoStatus = null;
        }
        //      C# -> DateTime? EventTime
        // GraphQL -> eventTime: DateTime (scalar)
        if (ec.Includes("eventTime",true))
        {
            if(this.EventTime == null) {

                this.EventTime = new DateTime();

            } else {


            }
        }
        else if (this.EventTime != null && ec.Excludes("eventTime",true))
        {
            this.EventTime = null;
        }
        //      C# -> System.String? GpoId
        // GraphQL -> gpoId: String! (scalar)
        if (ec.Includes("gpoId",true))
        {
            if(this.GpoId == null) {

                this.GpoId = "FETCH";

            } else {


            }
        }
        else if (this.GpoId != null && ec.Excludes("gpoId",true))
        {
            this.GpoId = null;
        }
        //      C# -> System.Int32? LinkedOusCount
        // GraphQL -> linkedOusCount: Int! (scalar)
        if (ec.Includes("linkedOusCount",true))
        {
            if(this.LinkedOusCount == null) {

                this.LinkedOusCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.LinkedOusCount != null && ec.Excludes("linkedOusCount",true))
        {
            this.LinkedOusCount = null;
        }
        //      C# -> System.String? Source
        // GraphQL -> source: String! (scalar)
        if (ec.Includes("source",true))
        {
            if(this.Source == null) {

                this.Source = "FETCH";

            } else {


            }
        }
        else if (this.Source != null && ec.Excludes("source",true))
        {
            this.Source = null;
        }
        //      C# -> List<GpoLinkedOus>? LinkedOus
        // GraphQL -> linkedOus: [GpoLinkedOus!]! (type)
        if (ec.Includes("linkedOus",false))
        {
            if(this.LinkedOus == null) {

                this.LinkedOus = new List<GpoLinkedOus>();
                this.LinkedOus.ApplyExploratoryFieldSpec(ec.NewChild("linkedOus"));

            } else {

                this.LinkedOus.ApplyExploratoryFieldSpec(ec.NewChild("linkedOus"));

            }
        }
        else if (this.LinkedOus != null && ec.Excludes("linkedOus",false))
        {
            this.LinkedOus = null;
        }
    }


    #endregion

    } // class GpoAlertDetailsReply
    
    #endregion

    public static class ListGpoAlertDetailsReplyExtensions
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
            this List<GpoAlertDetailsReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GpoAlertDetailsReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GpoAlertDetailsReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GpoAlertDetailsReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GpoAlertDetailsReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types