// PatConfigurationsReply.cs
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
    #region PatConfigurationsReply
    public class PatConfigurationsReply: BaseType
    {
        #region members

        //      C# -> System.Int32? ConcurrentSessionLimit
        // GraphQL -> concurrentSessionLimit: Int! (scalar)
        [JsonProperty("concurrentSessionLimit")]
        public System.Int32? ConcurrentSessionLimit { get; set; }

        //      C# -> System.Int32? InactivityTimeoutDays
        // GraphQL -> inactivityTimeoutDays: Int! (scalar)
        [JsonProperty("inactivityTimeoutDays")]
        public System.Int32? InactivityTimeoutDays { get; set; }

        //      C# -> System.Int32? MaxSessionTtl
        // GraphQL -> maxSessionTtl: Int! (scalar)
        [JsonProperty("maxSessionTtl")]
        public System.Int32? MaxSessionTtl { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "PatConfigurationsReply";
    }

    public PatConfigurationsReply Set(
        System.Int32? ConcurrentSessionLimit = null,
        System.Int32? InactivityTimeoutDays = null,
        System.Int32? MaxSessionTtl = null
    ) 
    {
        if ( ConcurrentSessionLimit != null ) {
            this.ConcurrentSessionLimit = ConcurrentSessionLimit;
        }
        if ( InactivityTimeoutDays != null ) {
            this.InactivityTimeoutDays = InactivityTimeoutDays;
        }
        if ( MaxSessionTtl != null ) {
            this.MaxSessionTtl = MaxSessionTtl;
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
        //      C# -> System.Int32? ConcurrentSessionLimit
        // GraphQL -> concurrentSessionLimit: Int! (scalar)
        if (this.ConcurrentSessionLimit != null) {
            if (conf.Flat) {
                s += conf.Prefix + "concurrentSessionLimit\n" ;
            } else {
                s += ind + "concurrentSessionLimit\n" ;
            }
        }
        //      C# -> System.Int32? InactivityTimeoutDays
        // GraphQL -> inactivityTimeoutDays: Int! (scalar)
        if (this.InactivityTimeoutDays != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inactivityTimeoutDays\n" ;
            } else {
                s += ind + "inactivityTimeoutDays\n" ;
            }
        }
        //      C# -> System.Int32? MaxSessionTtl
        // GraphQL -> maxSessionTtl: Int! (scalar)
        if (this.MaxSessionTtl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "maxSessionTtl\n" ;
            } else {
                s += ind + "maxSessionTtl\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? ConcurrentSessionLimit
        // GraphQL -> concurrentSessionLimit: Int! (scalar)
        if (ec.Includes("concurrentSessionLimit",true))
        {
            if(this.ConcurrentSessionLimit == null) {

                this.ConcurrentSessionLimit = Int32.MinValue;

            } else {


            }
        }
        else if (this.ConcurrentSessionLimit != null && ec.Excludes("concurrentSessionLimit",true))
        {
            this.ConcurrentSessionLimit = null;
        }
        //      C# -> System.Int32? InactivityTimeoutDays
        // GraphQL -> inactivityTimeoutDays: Int! (scalar)
        if (ec.Includes("inactivityTimeoutDays",true))
        {
            if(this.InactivityTimeoutDays == null) {

                this.InactivityTimeoutDays = Int32.MinValue;

            } else {


            }
        }
        else if (this.InactivityTimeoutDays != null && ec.Excludes("inactivityTimeoutDays",true))
        {
            this.InactivityTimeoutDays = null;
        }
        //      C# -> System.Int32? MaxSessionTtl
        // GraphQL -> maxSessionTtl: Int! (scalar)
        if (ec.Includes("maxSessionTtl",true))
        {
            if(this.MaxSessionTtl == null) {

                this.MaxSessionTtl = Int32.MinValue;

            } else {


            }
        }
        else if (this.MaxSessionTtl != null && ec.Excludes("maxSessionTtl",true))
        {
            this.MaxSessionTtl = null;
        }
    }


    #endregion

    } // class PatConfigurationsReply
    
    #endregion

    public static class ListPatConfigurationsReplyExtensions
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
            this List<PatConfigurationsReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<PatConfigurationsReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<PatConfigurationsReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new PatConfigurationsReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<PatConfigurationsReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types