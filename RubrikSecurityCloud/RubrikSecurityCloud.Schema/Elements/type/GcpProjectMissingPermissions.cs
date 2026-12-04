// GcpProjectMissingPermissions.cs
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
    #region GcpProjectMissingPermissions
    public class GcpProjectMissingPermissions: BaseType
    {
        #region members

        //      C# -> System.String? ProjectName
        // GraphQL -> projectName: String! (scalar)
        [JsonProperty("projectName")]
        public System.String? ProjectName { get; set; }

        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        [JsonProperty("projectNativeId")]
        public System.String? ProjectNativeId { get; set; }

        //      C# -> List<FeatureMissingPermissions>? FeatureMissingPermissions
        // GraphQL -> featureMissingPermissions: [FeatureMissingPermissions!]! (type)
        [JsonProperty("featureMissingPermissions")]
        public List<FeatureMissingPermissions>? FeatureMissingPermissions { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpProjectMissingPermissions";
    }

    public GcpProjectMissingPermissions Set(
        System.String? ProjectName = null,
        System.String? ProjectNativeId = null,
        List<FeatureMissingPermissions>? FeatureMissingPermissions = null
    ) 
    {
        if ( ProjectName != null ) {
            this.ProjectName = ProjectName;
        }
        if ( ProjectNativeId != null ) {
            this.ProjectNativeId = ProjectNativeId;
        }
        if ( FeatureMissingPermissions != null ) {
            this.FeatureMissingPermissions = FeatureMissingPermissions;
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
        //      C# -> System.String? ProjectName
        // GraphQL -> projectName: String! (scalar)
        if (this.ProjectName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "projectName\n" ;
            } else {
                s += ind + "projectName\n" ;
            }
        }
        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        if (this.ProjectNativeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "projectNativeId\n" ;
            } else {
                s += ind + "projectNativeId\n" ;
            }
        }
        //      C# -> List<FeatureMissingPermissions>? FeatureMissingPermissions
        // GraphQL -> featureMissingPermissions: [FeatureMissingPermissions!]! (type)
        if (this.FeatureMissingPermissions != null) {
            var fspec = this.FeatureMissingPermissions.AsFieldSpec(conf.Child("featureMissingPermissions"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "featureMissingPermissions" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? ProjectName
        // GraphQL -> projectName: String! (scalar)
        if (ec.Includes("projectName",true))
        {
            if(this.ProjectName == null) {

                this.ProjectName = "FETCH";

            } else {


            }
        }
        else if (this.ProjectName != null && ec.Excludes("projectName",true))
        {
            this.ProjectName = null;
        }
        //      C# -> System.String? ProjectNativeId
        // GraphQL -> projectNativeId: String! (scalar)
        if (ec.Includes("projectNativeId",true))
        {
            if(this.ProjectNativeId == null) {

                this.ProjectNativeId = "FETCH";

            } else {


            }
        }
        else if (this.ProjectNativeId != null && ec.Excludes("projectNativeId",true))
        {
            this.ProjectNativeId = null;
        }
        //      C# -> List<FeatureMissingPermissions>? FeatureMissingPermissions
        // GraphQL -> featureMissingPermissions: [FeatureMissingPermissions!]! (type)
        if (ec.Includes("featureMissingPermissions",false))
        {
            if(this.FeatureMissingPermissions == null) {

                this.FeatureMissingPermissions = new List<FeatureMissingPermissions>();
                this.FeatureMissingPermissions.ApplyExploratoryFieldSpec(ec.NewChild("featureMissingPermissions"));

            } else {

                this.FeatureMissingPermissions.ApplyExploratoryFieldSpec(ec.NewChild("featureMissingPermissions"));

            }
        }
        else if (this.FeatureMissingPermissions != null && ec.Excludes("featureMissingPermissions",false))
        {
            this.FeatureMissingPermissions = null;
        }
    }


    #endregion

    } // class GcpProjectMissingPermissions
    
    #endregion

    public static class ListGcpProjectMissingPermissionsExtensions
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
            this List<GcpProjectMissingPermissions> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpProjectMissingPermissions> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpProjectMissingPermissions> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpProjectMissingPermissions());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpProjectMissingPermissions> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types