// SubscriptionMissingPermissions.cs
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
    #region SubscriptionMissingPermissions
    public class SubscriptionMissingPermissions: BaseType
    {
        #region members

        //      C# -> System.String? SubscriptionName
        // GraphQL -> subscriptionName: String! (scalar)
        [JsonProperty("subscriptionName")]
        public System.String? SubscriptionName { get; set; }

        //      C# -> System.String? SubscriptionNativeId
        // GraphQL -> subscriptionNativeId: String! (scalar)
        [JsonProperty("subscriptionNativeId")]
        public System.String? SubscriptionNativeId { get; set; }

        //      C# -> List<FeatureMissingPermissions>? FeatureMissingPermissions
        // GraphQL -> featureMissingPermissions: [FeatureMissingPermissions!]! (type)
        [JsonProperty("featureMissingPermissions")]
        public List<FeatureMissingPermissions>? FeatureMissingPermissions { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "SubscriptionMissingPermissions";
    }

    public SubscriptionMissingPermissions Set(
        System.String? SubscriptionName = null,
        System.String? SubscriptionNativeId = null,
        List<FeatureMissingPermissions>? FeatureMissingPermissions = null
    ) 
    {
        if ( SubscriptionName != null ) {
            this.SubscriptionName = SubscriptionName;
        }
        if ( SubscriptionNativeId != null ) {
            this.SubscriptionNativeId = SubscriptionNativeId;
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
        //      C# -> System.String? SubscriptionName
        // GraphQL -> subscriptionName: String! (scalar)
        if (this.SubscriptionName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "subscriptionName\n" ;
            } else {
                s += ind + "subscriptionName\n" ;
            }
        }
        //      C# -> System.String? SubscriptionNativeId
        // GraphQL -> subscriptionNativeId: String! (scalar)
        if (this.SubscriptionNativeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "subscriptionNativeId\n" ;
            } else {
                s += ind + "subscriptionNativeId\n" ;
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
        //      C# -> System.String? SubscriptionName
        // GraphQL -> subscriptionName: String! (scalar)
        if (ec.Includes("subscriptionName",true))
        {
            if(this.SubscriptionName == null) {

                this.SubscriptionName = "FETCH";

            } else {


            }
        }
        else if (this.SubscriptionName != null && ec.Excludes("subscriptionName",true))
        {
            this.SubscriptionName = null;
        }
        //      C# -> System.String? SubscriptionNativeId
        // GraphQL -> subscriptionNativeId: String! (scalar)
        if (ec.Includes("subscriptionNativeId",true))
        {
            if(this.SubscriptionNativeId == null) {

                this.SubscriptionNativeId = "FETCH";

            } else {


            }
        }
        else if (this.SubscriptionNativeId != null && ec.Excludes("subscriptionNativeId",true))
        {
            this.SubscriptionNativeId = null;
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

    } // class SubscriptionMissingPermissions
    
    #endregion

    public static class ListSubscriptionMissingPermissionsExtensions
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
            this List<SubscriptionMissingPermissions> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<SubscriptionMissingPermissions> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<SubscriptionMissingPermissions> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new SubscriptionMissingPermissions());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<SubscriptionMissingPermissions> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types