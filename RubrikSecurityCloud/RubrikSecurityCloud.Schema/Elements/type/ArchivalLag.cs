// ArchivalLag.cs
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
    #region ArchivalLag
    public class ArchivalLag: BaseType
    {
        #region members

        //      C# -> System.Int64? Lag
        // GraphQL -> lag: Long! (scalar)
        [JsonProperty("lag")]
        public System.Int64? Lag { get; set; }

        //      C# -> DateTime? LogTimestamp
        // GraphQL -> logTimestamp: DateTime! (scalar)
        [JsonProperty("logTimestamp")]
        public DateTime? LogTimestamp { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ArchivalLag";
    }

    public ArchivalLag Set(
        System.Int64? Lag = null,
        DateTime? LogTimestamp = null
    ) 
    {
        if ( Lag != null ) {
            this.Lag = Lag;
        }
        if ( LogTimestamp != null ) {
            this.LogTimestamp = LogTimestamp;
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
        //      C# -> System.Int64? Lag
        // GraphQL -> lag: Long! (scalar)
        if (this.Lag != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lag\n" ;
            } else {
                s += ind + "lag\n" ;
            }
        }
        //      C# -> DateTime? LogTimestamp
        // GraphQL -> logTimestamp: DateTime! (scalar)
        if (this.LogTimestamp != null) {
            if (conf.Flat) {
                s += conf.Prefix + "logTimestamp\n" ;
            } else {
                s += ind + "logTimestamp\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int64? Lag
        // GraphQL -> lag: Long! (scalar)
        if (ec.Includes("lag",true))
        {
            if(this.Lag == null) {

                this.Lag = new System.Int64();

            } else {


            }
        }
        else if (this.Lag != null && ec.Excludes("lag",true))
        {
            this.Lag = null;
        }
        //      C# -> DateTime? LogTimestamp
        // GraphQL -> logTimestamp: DateTime! (scalar)
        if (ec.Includes("logTimestamp",true))
        {
            if(this.LogTimestamp == null) {

                this.LogTimestamp = new DateTime();

            } else {


            }
        }
        else if (this.LogTimestamp != null && ec.Excludes("logTimestamp",true))
        {
            this.LogTimestamp = null;
        }
    }


    #endregion

    } // class ArchivalLag
    
    #endregion

    public static class ListArchivalLagExtensions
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
            this List<ArchivalLag> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ArchivalLag> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ArchivalLag> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ArchivalLag());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ArchivalLag> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types