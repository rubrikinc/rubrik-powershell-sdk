// FeatureMissingPermissions.cs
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
    #region FeatureMissingPermissions
    public class FeatureMissingPermissions: BaseType
    {
        #region members

        //      C# -> CloudAccountFeature? Feature
        // GraphQL -> feature: CloudAccountFeature! (enum)
        [JsonProperty("feature")]
        public CloudAccountFeature? Feature { get; set; }

        //      C# -> List<PermissionsGroupMissingPermissions>? PermissionsGroupMissingPermissions
        // GraphQL -> permissionsGroupMissingPermissions: [PermissionsGroupMissingPermissions!]! (type)
        [JsonProperty("permissionsGroupMissingPermissions")]
        public List<PermissionsGroupMissingPermissions>? PermissionsGroupMissingPermissions { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "FeatureMissingPermissions";
    }

    public FeatureMissingPermissions Set(
        CloudAccountFeature? Feature = null,
        List<PermissionsGroupMissingPermissions>? PermissionsGroupMissingPermissions = null
    ) 
    {
        if ( Feature != null ) {
            this.Feature = Feature;
        }
        if ( PermissionsGroupMissingPermissions != null ) {
            this.PermissionsGroupMissingPermissions = PermissionsGroupMissingPermissions;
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
        //      C# -> CloudAccountFeature? Feature
        // GraphQL -> feature: CloudAccountFeature! (enum)
        if (this.Feature != null) {
            if (conf.Flat) {
                s += conf.Prefix + "feature\n" ;
            } else {
                s += ind + "feature\n" ;
            }
        }
        //      C# -> List<PermissionsGroupMissingPermissions>? PermissionsGroupMissingPermissions
        // GraphQL -> permissionsGroupMissingPermissions: [PermissionsGroupMissingPermissions!]! (type)
        if (this.PermissionsGroupMissingPermissions != null) {
            var fspec = this.PermissionsGroupMissingPermissions.AsFieldSpec(conf.Child("permissionsGroupMissingPermissions"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "permissionsGroupMissingPermissions" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> CloudAccountFeature? Feature
        // GraphQL -> feature: CloudAccountFeature! (enum)
        if (ec.Includes("feature",true))
        {
            if(this.Feature == null) {

                this.Feature = new CloudAccountFeature();

            } else {


            }
        }
        else if (this.Feature != null && ec.Excludes("feature",true))
        {
            this.Feature = null;
        }
        //      C# -> List<PermissionsGroupMissingPermissions>? PermissionsGroupMissingPermissions
        // GraphQL -> permissionsGroupMissingPermissions: [PermissionsGroupMissingPermissions!]! (type)
        if (ec.Includes("permissionsGroupMissingPermissions",false))
        {
            if(this.PermissionsGroupMissingPermissions == null) {

                this.PermissionsGroupMissingPermissions = new List<PermissionsGroupMissingPermissions>();
                this.PermissionsGroupMissingPermissions.ApplyExploratoryFieldSpec(ec.NewChild("permissionsGroupMissingPermissions"));

            } else {

                this.PermissionsGroupMissingPermissions.ApplyExploratoryFieldSpec(ec.NewChild("permissionsGroupMissingPermissions"));

            }
        }
        else if (this.PermissionsGroupMissingPermissions != null && ec.Excludes("permissionsGroupMissingPermissions",false))
        {
            this.PermissionsGroupMissingPermissions = null;
        }
    }


    #endregion

    } // class FeatureMissingPermissions
    
    #endregion

    public static class ListFeatureMissingPermissionsExtensions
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
            this List<FeatureMissingPermissions> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<FeatureMissingPermissions> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<FeatureMissingPermissions> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new FeatureMissingPermissions());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<FeatureMissingPermissions> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types