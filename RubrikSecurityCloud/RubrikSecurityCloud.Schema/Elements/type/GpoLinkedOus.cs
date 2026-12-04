// GpoLinkedOus.cs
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
    #region GpoLinkedOus
    public class GpoLinkedOus: BaseType
    {
        #region members

        //      C# -> GpoLinkType? LinkType
        // GraphQL -> linkType: GpoLinkType! (enum)
        [JsonProperty("linkType")]
        public GpoLinkType? LinkType { get; set; }

        //      C# -> System.Boolean? Enforced
        // GraphQL -> enforced: Boolean! (scalar)
        [JsonProperty("enforced")]
        public System.Boolean? Enforced { get; set; }

        //      C# -> System.Boolean? IsEnabled
        // GraphQL -> isEnabled: Boolean! (scalar)
        [JsonProperty("isEnabled")]
        public System.Boolean? IsEnabled { get; set; }

        //      C# -> System.String? Path
        // GraphQL -> path: String! (scalar)
        [JsonProperty("path")]
        public System.String? Path { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GpoLinkedOus";
    }

    public GpoLinkedOus Set(
        GpoLinkType? LinkType = null,
        System.Boolean? Enforced = null,
        System.Boolean? IsEnabled = null,
        System.String? Path = null
    ) 
    {
        if ( LinkType != null ) {
            this.LinkType = LinkType;
        }
        if ( Enforced != null ) {
            this.Enforced = Enforced;
        }
        if ( IsEnabled != null ) {
            this.IsEnabled = IsEnabled;
        }
        if ( Path != null ) {
            this.Path = Path;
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
        //      C# -> GpoLinkType? LinkType
        // GraphQL -> linkType: GpoLinkType! (enum)
        if (this.LinkType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "linkType\n" ;
            } else {
                s += ind + "linkType\n" ;
            }
        }
        //      C# -> System.Boolean? Enforced
        // GraphQL -> enforced: Boolean! (scalar)
        if (this.Enforced != null) {
            if (conf.Flat) {
                s += conf.Prefix + "enforced\n" ;
            } else {
                s += ind + "enforced\n" ;
            }
        }
        //      C# -> System.Boolean? IsEnabled
        // GraphQL -> isEnabled: Boolean! (scalar)
        if (this.IsEnabled != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isEnabled\n" ;
            } else {
                s += ind + "isEnabled\n" ;
            }
        }
        //      C# -> System.String? Path
        // GraphQL -> path: String! (scalar)
        if (this.Path != null) {
            if (conf.Flat) {
                s += conf.Prefix + "path\n" ;
            } else {
                s += ind + "path\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GpoLinkType? LinkType
        // GraphQL -> linkType: GpoLinkType! (enum)
        if (ec.Includes("linkType",true))
        {
            if(this.LinkType == null) {

                this.LinkType = new GpoLinkType();

            } else {


            }
        }
        else if (this.LinkType != null && ec.Excludes("linkType",true))
        {
            this.LinkType = null;
        }
        //      C# -> System.Boolean? Enforced
        // GraphQL -> enforced: Boolean! (scalar)
        if (ec.Includes("enforced",true))
        {
            if(this.Enforced == null) {

                this.Enforced = true;

            } else {


            }
        }
        else if (this.Enforced != null && ec.Excludes("enforced",true))
        {
            this.Enforced = null;
        }
        //      C# -> System.Boolean? IsEnabled
        // GraphQL -> isEnabled: Boolean! (scalar)
        if (ec.Includes("isEnabled",true))
        {
            if(this.IsEnabled == null) {

                this.IsEnabled = true;

            } else {


            }
        }
        else if (this.IsEnabled != null && ec.Excludes("isEnabled",true))
        {
            this.IsEnabled = null;
        }
        //      C# -> System.String? Path
        // GraphQL -> path: String! (scalar)
        if (ec.Includes("path",true))
        {
            if(this.Path == null) {

                this.Path = "FETCH";

            } else {


            }
        }
        else if (this.Path != null && ec.Excludes("path",true))
        {
            this.Path = null;
        }
    }


    #endregion

    } // class GpoLinkedOus
    
    #endregion

    public static class ListGpoLinkedOusExtensions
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
            this List<GpoLinkedOus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GpoLinkedOus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GpoLinkedOus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GpoLinkedOus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GpoLinkedOus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types