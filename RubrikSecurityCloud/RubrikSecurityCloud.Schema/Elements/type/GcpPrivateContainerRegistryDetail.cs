// GcpPrivateContainerRegistryDetail.cs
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
    #region GcpPrivateContainerRegistryDetail
    public class GcpPrivateContainerRegistryDetail: BaseType
    {
        #region members

        //      C# -> System.String? LatestApprovedBundleVersion
        // GraphQL -> latestApprovedBundleVersion: String! (scalar)
        [JsonProperty("latestApprovedBundleVersion")]
        public System.String? LatestApprovedBundleVersion { get; set; }

        //      C# -> System.String? RegistryUrl
        // GraphQL -> registryUrl: String! (scalar)
        [JsonProperty("registryUrl")]
        public System.String? RegistryUrl { get; set; }

        //      C# -> System.String? ServiceAccountEmail
        // GraphQL -> serviceAccountEmail: String! (scalar)
        [JsonProperty("serviceAccountEmail")]
        public System.String? ServiceAccountEmail { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpPrivateContainerRegistryDetail";
    }

    public GcpPrivateContainerRegistryDetail Set(
        System.String? LatestApprovedBundleVersion = null,
        System.String? RegistryUrl = null,
        System.String? ServiceAccountEmail = null
    ) 
    {
        if ( LatestApprovedBundleVersion != null ) {
            this.LatestApprovedBundleVersion = LatestApprovedBundleVersion;
        }
        if ( RegistryUrl != null ) {
            this.RegistryUrl = RegistryUrl;
        }
        if ( ServiceAccountEmail != null ) {
            this.ServiceAccountEmail = ServiceAccountEmail;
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
        //      C# -> System.String? LatestApprovedBundleVersion
        // GraphQL -> latestApprovedBundleVersion: String! (scalar)
        if (this.LatestApprovedBundleVersion != null) {
            if (conf.Flat) {
                s += conf.Prefix + "latestApprovedBundleVersion\n" ;
            } else {
                s += ind + "latestApprovedBundleVersion\n" ;
            }
        }
        //      C# -> System.String? RegistryUrl
        // GraphQL -> registryUrl: String! (scalar)
        if (this.RegistryUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "registryUrl\n" ;
            } else {
                s += ind + "registryUrl\n" ;
            }
        }
        //      C# -> System.String? ServiceAccountEmail
        // GraphQL -> serviceAccountEmail: String! (scalar)
        if (this.ServiceAccountEmail != null) {
            if (conf.Flat) {
                s += conf.Prefix + "serviceAccountEmail\n" ;
            } else {
                s += ind + "serviceAccountEmail\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? LatestApprovedBundleVersion
        // GraphQL -> latestApprovedBundleVersion: String! (scalar)
        if (ec.Includes("latestApprovedBundleVersion",true))
        {
            if(this.LatestApprovedBundleVersion == null) {

                this.LatestApprovedBundleVersion = "FETCH";

            } else {


            }
        }
        else if (this.LatestApprovedBundleVersion != null && ec.Excludes("latestApprovedBundleVersion",true))
        {
            this.LatestApprovedBundleVersion = null;
        }
        //      C# -> System.String? RegistryUrl
        // GraphQL -> registryUrl: String! (scalar)
        if (ec.Includes("registryUrl",true))
        {
            if(this.RegistryUrl == null) {

                this.RegistryUrl = "FETCH";

            } else {


            }
        }
        else if (this.RegistryUrl != null && ec.Excludes("registryUrl",true))
        {
            this.RegistryUrl = null;
        }
        //      C# -> System.String? ServiceAccountEmail
        // GraphQL -> serviceAccountEmail: String! (scalar)
        if (ec.Includes("serviceAccountEmail",true))
        {
            if(this.ServiceAccountEmail == null) {

                this.ServiceAccountEmail = "FETCH";

            } else {


            }
        }
        else if (this.ServiceAccountEmail != null && ec.Excludes("serviceAccountEmail",true))
        {
            this.ServiceAccountEmail = null;
        }
    }


    #endregion

    } // class GcpPrivateContainerRegistryDetail
    
    #endregion

    public static class ListGcpPrivateContainerRegistryDetailExtensions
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
            this List<GcpPrivateContainerRegistryDetail> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpPrivateContainerRegistryDetail> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpPrivateContainerRegistryDetail> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpPrivateContainerRegistryDetail());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpPrivateContainerRegistryDetail> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types