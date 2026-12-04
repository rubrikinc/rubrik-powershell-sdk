// GcpMissingPermissions.cs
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
    #region GcpMissingPermissions
 
    public class GcpMissingPermissions: BaseType, CloudSpecificMissingPermissionUnion
    {
        #region members

        //      C# -> List<GcpProjectMissingPermissions>? GcpProjectMissingPermissions
        // GraphQL -> gcpProjectMissingPermissions: [GcpProjectMissingPermissions!]! (type)
        [JsonProperty("gcpProjectMissingPermissions")]
        public List<GcpProjectMissingPermissions>? GcpProjectMissingPermissions { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpMissingPermissions";
    }

    public GcpMissingPermissions Set(
        List<GcpProjectMissingPermissions>? GcpProjectMissingPermissions = null
    ) 
    {
        if ( GcpProjectMissingPermissions != null ) {
            this.GcpProjectMissingPermissions = GcpProjectMissingPermissions;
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
        //      C# -> List<GcpProjectMissingPermissions>? GcpProjectMissingPermissions
        // GraphQL -> gcpProjectMissingPermissions: [GcpProjectMissingPermissions!]! (type)
        if (this.GcpProjectMissingPermissions != null) {
            var fspec = this.GcpProjectMissingPermissions.AsFieldSpec(conf.Child("gcpProjectMissingPermissions"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "gcpProjectMissingPermissions" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<GcpProjectMissingPermissions>? GcpProjectMissingPermissions
        // GraphQL -> gcpProjectMissingPermissions: [GcpProjectMissingPermissions!]! (type)
        if (ec.Includes("gcpProjectMissingPermissions",false))
        {
            if(this.GcpProjectMissingPermissions == null) {

                this.GcpProjectMissingPermissions = new List<GcpProjectMissingPermissions>();
                this.GcpProjectMissingPermissions.ApplyExploratoryFieldSpec(ec.NewChild("gcpProjectMissingPermissions"));

            } else {

                this.GcpProjectMissingPermissions.ApplyExploratoryFieldSpec(ec.NewChild("gcpProjectMissingPermissions"));

            }
        }
        else if (this.GcpProjectMissingPermissions != null && ec.Excludes("gcpProjectMissingPermissions",false))
        {
            this.GcpProjectMissingPermissions = null;
        }
    }


    #endregion

    } // class GcpMissingPermissions
    
    #endregion

    public static class ListGcpMissingPermissionsExtensions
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
            this List<GcpMissingPermissions> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpMissingPermissions> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpMissingPermissions> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpMissingPermissions());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpMissingPermissions> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types