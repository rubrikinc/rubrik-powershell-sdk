// AllDevopsSaasExocomputeSupportedRegionsReply.cs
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
    #region AllDevopsSaasExocomputeSupportedRegionsReply
    public class AllDevopsSaasExocomputeSupportedRegionsReply: BaseType
    {
        #region members

        //      C# -> List<AzureNativeRegion>? AzureRegions
        // GraphQL -> azureRegions: [AzureNativeRegion!]! (enum)
        [JsonProperty("azureRegions")]
        public List<AzureNativeRegion>? AzureRegions { get; set; }

        //      C# -> List<DevopsSaasExocomputeRegion>? Regions
        // GraphQL -> regions: [DevopsSaasExocomputeRegion!]! (type)
        [JsonProperty("regions")]
        public List<DevopsSaasExocomputeRegion>? Regions { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AllDevopsSaasExocomputeSupportedRegionsReply";
    }

    public AllDevopsSaasExocomputeSupportedRegionsReply Set(
        List<AzureNativeRegion>? AzureRegions = null,
        List<DevopsSaasExocomputeRegion>? Regions = null
    ) 
    {
        if ( AzureRegions != null ) {
            this.AzureRegions = AzureRegions;
        }
        if ( Regions != null ) {
            this.Regions = Regions;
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
        //      C# -> List<AzureNativeRegion>? AzureRegions
        // GraphQL -> azureRegions: [AzureNativeRegion!]! (enum)
        if (this.AzureRegions != null) {
            if (conf.Flat) {
                s += conf.Prefix + "azureRegions\n" ;
            } else {
                s += ind + "azureRegions\n" ;
            }
        }
        //      C# -> List<DevopsSaasExocomputeRegion>? Regions
        // GraphQL -> regions: [DevopsSaasExocomputeRegion!]! (type)
        if (this.Regions != null) {
            var fspec = this.Regions.AsFieldSpec(conf.Child("regions"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "regions" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<AzureNativeRegion>? AzureRegions
        // GraphQL -> azureRegions: [AzureNativeRegion!]! (enum)
        if (ec.Includes("azureRegions",true))
        {
            if(this.AzureRegions == null) {

                this.AzureRegions = new List<AzureNativeRegion>();

            } else {


            }
        }
        else if (this.AzureRegions != null && ec.Excludes("azureRegions",true))
        {
            this.AzureRegions = null;
        }
        //      C# -> List<DevopsSaasExocomputeRegion>? Regions
        // GraphQL -> regions: [DevopsSaasExocomputeRegion!]! (type)
        if (ec.Includes("regions",false))
        {
            if(this.Regions == null) {

                this.Regions = new List<DevopsSaasExocomputeRegion>();
                this.Regions.ApplyExploratoryFieldSpec(ec.NewChild("regions"));

            } else {

                this.Regions.ApplyExploratoryFieldSpec(ec.NewChild("regions"));

            }
        }
        else if (this.Regions != null && ec.Excludes("regions",false))
        {
            this.Regions = null;
        }
    }


    #endregion

    } // class AllDevopsSaasExocomputeSupportedRegionsReply
    
    #endregion

    public static class ListAllDevopsSaasExocomputeSupportedRegionsReplyExtensions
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
            this List<AllDevopsSaasExocomputeSupportedRegionsReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AllDevopsSaasExocomputeSupportedRegionsReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AllDevopsSaasExocomputeSupportedRegionsReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AllDevopsSaasExocomputeSupportedRegionsReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AllDevopsSaasExocomputeSupportedRegionsReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types