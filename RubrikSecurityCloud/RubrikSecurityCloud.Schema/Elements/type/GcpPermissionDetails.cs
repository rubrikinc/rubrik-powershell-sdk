// GcpPermissionDetails.cs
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
    #region GcpPermissionDetails
    public class GcpPermissionDetails: BaseType
    {
        #region members

        //      C# -> System.String? Permission
        // GraphQL -> permission: String! (scalar)
        [JsonProperty("permission")]
        public System.String? Permission { get; set; }

        //      C# -> List<System.String>? UseCases
        // GraphQL -> useCases: [String!]! (scalar)
        [JsonProperty("useCases")]
        public List<System.String>? UseCases { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpPermissionDetails";
    }

    public GcpPermissionDetails Set(
        System.String? Permission = null,
        List<System.String>? UseCases = null
    ) 
    {
        if ( Permission != null ) {
            this.Permission = Permission;
        }
        if ( UseCases != null ) {
            this.UseCases = UseCases;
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
        //      C# -> System.String? Permission
        // GraphQL -> permission: String! (scalar)
        if (this.Permission != null) {
            if (conf.Flat) {
                s += conf.Prefix + "permission\n" ;
            } else {
                s += ind + "permission\n" ;
            }
        }
        //      C# -> List<System.String>? UseCases
        // GraphQL -> useCases: [String!]! (scalar)
        if (this.UseCases != null) {
            if (conf.Flat) {
                s += conf.Prefix + "useCases\n" ;
            } else {
                s += ind + "useCases\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Permission
        // GraphQL -> permission: String! (scalar)
        if (ec.Includes("permission",true))
        {
            if(this.Permission == null) {

                this.Permission = "FETCH";

            } else {


            }
        }
        else if (this.Permission != null && ec.Excludes("permission",true))
        {
            this.Permission = null;
        }
        //      C# -> List<System.String>? UseCases
        // GraphQL -> useCases: [String!]! (scalar)
        if (ec.Includes("useCases",true))
        {
            if(this.UseCases == null) {

                this.UseCases = new List<System.String>();

            } else {


            }
        }
        else if (this.UseCases != null && ec.Excludes("useCases",true))
        {
            this.UseCases = null;
        }
    }


    #endregion

    } // class GcpPermissionDetails
    
    #endregion

    public static class ListGcpPermissionDetailsExtensions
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
            this List<GcpPermissionDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpPermissionDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpPermissionDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpPermissionDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpPermissionDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types