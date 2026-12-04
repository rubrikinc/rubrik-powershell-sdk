// GetGcpExocomputePrivateContainerRegistryReply.cs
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
    #region GetGcpExocomputePrivateContainerRegistryReply
    public class GetGcpExocomputePrivateContainerRegistryReply: BaseType
    {
        #region members

        //      C# -> ExocomputeBundleStatus? BundleStatus
        // GraphQL -> bundleStatus: ExocomputeBundleStatus! (enum)
        [JsonProperty("bundleStatus")]
        public ExocomputeBundleStatus? BundleStatus { get; set; }

        //      C# -> System.String? ExocomputeCloudAccountId
        // GraphQL -> exocomputeCloudAccountId: UUID (scalar)
        [JsonProperty("exocomputeCloudAccountId")]
        public System.String? ExocomputeCloudAccountId { get; set; }

        //      C# -> System.String? LatestBundleVersion
        // GraphQL -> latestBundleVersion: String! (scalar)
        [JsonProperty("latestBundleVersion")]
        public System.String? LatestBundleVersion { get; set; }

        //      C# -> GcpPrivateContainerRegistryDetail? PcrDetail
        // GraphQL -> pcrDetail: GcpPrivateContainerRegistryDetail (type)
        [JsonProperty("pcrDetail")]
        public GcpPrivateContainerRegistryDetail? PcrDetail { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GetGcpExocomputePrivateContainerRegistryReply";
    }

    public GetGcpExocomputePrivateContainerRegistryReply Set(
        ExocomputeBundleStatus? BundleStatus = null,
        System.String? ExocomputeCloudAccountId = null,
        System.String? LatestBundleVersion = null,
        GcpPrivateContainerRegistryDetail? PcrDetail = null
    ) 
    {
        if ( BundleStatus != null ) {
            this.BundleStatus = BundleStatus;
        }
        if ( ExocomputeCloudAccountId != null ) {
            this.ExocomputeCloudAccountId = ExocomputeCloudAccountId;
        }
        if ( LatestBundleVersion != null ) {
            this.LatestBundleVersion = LatestBundleVersion;
        }
        if ( PcrDetail != null ) {
            this.PcrDetail = PcrDetail;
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
        //      C# -> ExocomputeBundleStatus? BundleStatus
        // GraphQL -> bundleStatus: ExocomputeBundleStatus! (enum)
        if (this.BundleStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "bundleStatus\n" ;
            } else {
                s += ind + "bundleStatus\n" ;
            }
        }
        //      C# -> System.String? ExocomputeCloudAccountId
        // GraphQL -> exocomputeCloudAccountId: UUID (scalar)
        if (this.ExocomputeCloudAccountId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "exocomputeCloudAccountId\n" ;
            } else {
                s += ind + "exocomputeCloudAccountId\n" ;
            }
        }
        //      C# -> System.String? LatestBundleVersion
        // GraphQL -> latestBundleVersion: String! (scalar)
        if (this.LatestBundleVersion != null) {
            if (conf.Flat) {
                s += conf.Prefix + "latestBundleVersion\n" ;
            } else {
                s += ind + "latestBundleVersion\n" ;
            }
        }
        //      C# -> GcpPrivateContainerRegistryDetail? PcrDetail
        // GraphQL -> pcrDetail: GcpPrivateContainerRegistryDetail (type)
        if (this.PcrDetail != null) {
            var fspec = this.PcrDetail.AsFieldSpec(conf.Child("pcrDetail"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "pcrDetail" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ExocomputeBundleStatus? BundleStatus
        // GraphQL -> bundleStatus: ExocomputeBundleStatus! (enum)
        if (ec.Includes("bundleStatus",true))
        {
            if(this.BundleStatus == null) {

                this.BundleStatus = new ExocomputeBundleStatus();

            } else {


            }
        }
        else if (this.BundleStatus != null && ec.Excludes("bundleStatus",true))
        {
            this.BundleStatus = null;
        }
        //      C# -> System.String? ExocomputeCloudAccountId
        // GraphQL -> exocomputeCloudAccountId: UUID (scalar)
        if (ec.Includes("exocomputeCloudAccountId",true))
        {
            if(this.ExocomputeCloudAccountId == null) {

                this.ExocomputeCloudAccountId = "FETCH";

            } else {


            }
        }
        else if (this.ExocomputeCloudAccountId != null && ec.Excludes("exocomputeCloudAccountId",true))
        {
            this.ExocomputeCloudAccountId = null;
        }
        //      C# -> System.String? LatestBundleVersion
        // GraphQL -> latestBundleVersion: String! (scalar)
        if (ec.Includes("latestBundleVersion",true))
        {
            if(this.LatestBundleVersion == null) {

                this.LatestBundleVersion = "FETCH";

            } else {


            }
        }
        else if (this.LatestBundleVersion != null && ec.Excludes("latestBundleVersion",true))
        {
            this.LatestBundleVersion = null;
        }
        //      C# -> GcpPrivateContainerRegistryDetail? PcrDetail
        // GraphQL -> pcrDetail: GcpPrivateContainerRegistryDetail (type)
        if (ec.Includes("pcrDetail",false))
        {
            if(this.PcrDetail == null) {

                this.PcrDetail = new GcpPrivateContainerRegistryDetail();
                this.PcrDetail.ApplyExploratoryFieldSpec(ec.NewChild("pcrDetail"));

            } else {

                this.PcrDetail.ApplyExploratoryFieldSpec(ec.NewChild("pcrDetail"));

            }
        }
        else if (this.PcrDetail != null && ec.Excludes("pcrDetail",false))
        {
            this.PcrDetail = null;
        }
    }


    #endregion

    } // class GetGcpExocomputePrivateContainerRegistryReply
    
    #endregion

    public static class ListGetGcpExocomputePrivateContainerRegistryReplyExtensions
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
            this List<GetGcpExocomputePrivateContainerRegistryReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GetGcpExocomputePrivateContainerRegistryReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GetGcpExocomputePrivateContainerRegistryReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GetGcpExocomputePrivateContainerRegistryReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GetGcpExocomputePrivateContainerRegistryReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types