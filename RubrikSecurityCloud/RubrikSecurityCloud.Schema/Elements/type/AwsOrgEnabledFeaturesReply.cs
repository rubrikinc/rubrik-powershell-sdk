// AwsOrgEnabledFeaturesReply.cs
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
    #region AwsOrgEnabledFeaturesReply
    public class AwsOrgEnabledFeaturesReply: BaseType
    {
        #region members

        //      C# -> List<CloudAccountFeature>? Features
        // GraphQL -> features: [CloudAccountFeature!]! (enum)
        [JsonProperty("features")]
        public List<CloudAccountFeature>? Features { get; set; }

        //      C# -> AwsRoleCustomizationResponseType? AwsRoleCustomization
        // GraphQL -> awsRoleCustomization: AwsRoleCustomizationResponseType (type)
        [JsonProperty("awsRoleCustomization")]
        public AwsRoleCustomizationResponseType? AwsRoleCustomization { get; set; }

        //      C# -> List<FeatureWithPermissionsGroupsOutputType>? FeaturesWithPermissionsGroups
        // GraphQL -> featuresWithPermissionsGroups: [FeatureWithPermissionsGroupsOutputType!]! (type)
        [JsonProperty("featuresWithPermissionsGroups")]
        public List<FeatureWithPermissionsGroupsOutputType>? FeaturesWithPermissionsGroups { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsOrgEnabledFeaturesReply";
    }

    public AwsOrgEnabledFeaturesReply Set(
        List<CloudAccountFeature>? Features = null,
        AwsRoleCustomizationResponseType? AwsRoleCustomization = null,
        List<FeatureWithPermissionsGroupsOutputType>? FeaturesWithPermissionsGroups = null
    ) 
    {
        if ( Features != null ) {
            this.Features = Features;
        }
        if ( AwsRoleCustomization != null ) {
            this.AwsRoleCustomization = AwsRoleCustomization;
        }
        if ( FeaturesWithPermissionsGroups != null ) {
            this.FeaturesWithPermissionsGroups = FeaturesWithPermissionsGroups;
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
        //      C# -> List<CloudAccountFeature>? Features
        // GraphQL -> features: [CloudAccountFeature!]! (enum)
        if (this.Features != null) {
            if (conf.Flat) {
                s += conf.Prefix + "features\n" ;
            } else {
                s += ind + "features\n" ;
            }
        }
        //      C# -> AwsRoleCustomizationResponseType? AwsRoleCustomization
        // GraphQL -> awsRoleCustomization: AwsRoleCustomizationResponseType (type)
        if (this.AwsRoleCustomization != null) {
            var fspec = this.AwsRoleCustomization.AsFieldSpec(conf.Child("awsRoleCustomization"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "awsRoleCustomization" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<FeatureWithPermissionsGroupsOutputType>? FeaturesWithPermissionsGroups
        // GraphQL -> featuresWithPermissionsGroups: [FeatureWithPermissionsGroupsOutputType!]! (type)
        if (this.FeaturesWithPermissionsGroups != null) {
            var fspec = this.FeaturesWithPermissionsGroups.AsFieldSpec(conf.Child("featuresWithPermissionsGroups"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "featuresWithPermissionsGroups" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<CloudAccountFeature>? Features
        // GraphQL -> features: [CloudAccountFeature!]! (enum)
        if (ec.Includes("features",true))
        {
            if(this.Features == null) {

                this.Features = new List<CloudAccountFeature>();

            } else {


            }
        }
        else if (this.Features != null && ec.Excludes("features",true))
        {
            this.Features = null;
        }
        //      C# -> AwsRoleCustomizationResponseType? AwsRoleCustomization
        // GraphQL -> awsRoleCustomization: AwsRoleCustomizationResponseType (type)
        if (ec.Includes("awsRoleCustomization",false))
        {
            if(this.AwsRoleCustomization == null) {

                this.AwsRoleCustomization = new AwsRoleCustomizationResponseType();
                this.AwsRoleCustomization.ApplyExploratoryFieldSpec(ec.NewChild("awsRoleCustomization"));

            } else {

                this.AwsRoleCustomization.ApplyExploratoryFieldSpec(ec.NewChild("awsRoleCustomization"));

            }
        }
        else if (this.AwsRoleCustomization != null && ec.Excludes("awsRoleCustomization",false))
        {
            this.AwsRoleCustomization = null;
        }
        //      C# -> List<FeatureWithPermissionsGroupsOutputType>? FeaturesWithPermissionsGroups
        // GraphQL -> featuresWithPermissionsGroups: [FeatureWithPermissionsGroupsOutputType!]! (type)
        if (ec.Includes("featuresWithPermissionsGroups",false))
        {
            if(this.FeaturesWithPermissionsGroups == null) {

                this.FeaturesWithPermissionsGroups = new List<FeatureWithPermissionsGroupsOutputType>();
                this.FeaturesWithPermissionsGroups.ApplyExploratoryFieldSpec(ec.NewChild("featuresWithPermissionsGroups"));

            } else {

                this.FeaturesWithPermissionsGroups.ApplyExploratoryFieldSpec(ec.NewChild("featuresWithPermissionsGroups"));

            }
        }
        else if (this.FeaturesWithPermissionsGroups != null && ec.Excludes("featuresWithPermissionsGroups",false))
        {
            this.FeaturesWithPermissionsGroups = null;
        }
    }


    #endregion

    } // class AwsOrgEnabledFeaturesReply
    
    #endregion

    public static class ListAwsOrgEnabledFeaturesReplyExtensions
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
            this List<AwsOrgEnabledFeaturesReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsOrgEnabledFeaturesReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsOrgEnabledFeaturesReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsOrgEnabledFeaturesReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsOrgEnabledFeaturesReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types