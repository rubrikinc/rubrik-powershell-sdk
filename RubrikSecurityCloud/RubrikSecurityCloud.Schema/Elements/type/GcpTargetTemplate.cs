// GcpTargetTemplate.cs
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
    #region GcpTargetTemplate
 
    public class GcpTargetTemplate: BaseType, TargetTemplate
    {
        #region members

        //      C# -> GcpBucketNetworkAccess? BucketNetworkAccess
        // GraphQL -> bucketNetworkAccess: GcpBucketNetworkAccess! (enum)
        [JsonProperty("bucketNetworkAccess")]
        public GcpBucketNetworkAccess? BucketNetworkAccess { get; set; }

        //      C# -> CloudNativeLocTemplateType? CloudNativeLocTemplateType
        // GraphQL -> cloudNativeLocTemplateType: CloudNativeLocTemplateType! (enum)
        [JsonProperty("cloudNativeLocTemplateType")]
        public CloudNativeLocTemplateType? CloudNativeLocTemplateType { get; set; }

        //      C# -> TargetEncryptionTypeEnum? EncryptionType
        // GraphQL -> encryptionType: TargetEncryptionTypeEnum! (enum)
        [JsonProperty("encryptionType")]
        public TargetEncryptionTypeEnum? EncryptionType { get; set; }

        //      C# -> GcpBucketLocationType? LocationType
        // GraphQL -> locationType: GcpBucketLocationType (enum)
        [JsonProperty("locationType")]
        public GcpBucketLocationType? LocationType { get; set; }

        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion! (enum)
        [JsonProperty("region")]
        public GcpRegion? Region { get; set; }

        //      C# -> SourceWorkloadCloud? SourceWorkloadCloud
        // GraphQL -> sourceWorkloadCloud: SourceWorkloadCloud (enum)
        [JsonProperty("sourceWorkloadCloud")]
        public SourceWorkloadCloud? SourceWorkloadCloud { get; set; }

        //      C# -> GcpStorageClass? StorageClass
        // GraphQL -> storageClass: GcpStorageClass! (enum)
        [JsonProperty("storageClass")]
        public GcpStorageClass? StorageClass { get; set; }

        //      C# -> TargetType? TargetType
        // GraphQL -> targetType: TargetType! (enum)
        [JsonProperty("targetType")]
        public TargetType? TargetType { get; set; }

        //      C# -> CloudAccount? CloudAccount
        // GraphQL -> cloudAccount: CloudAccount! (interface)
        [JsonProperty("cloudAccount")]
        public CloudAccount? CloudAccount { get; set; }

        //      C# -> System.String? BucketPrefix
        // GraphQL -> bucketPrefix: String! (scalar)
        [JsonProperty("bucketPrefix")]
        public System.String? BucketPrefix { get; set; }

        //      C# -> System.String? LocationId
        // GraphQL -> locationId: String (scalar)
        [JsonProperty("locationId")]
        public System.String? LocationId { get; set; }

        //      C# -> System.String? TemplateLocationId
        // GraphQL -> templateLocationId: UUID! (scalar)
        [JsonProperty("templateLocationId")]
        public System.String? TemplateLocationId { get; set; }

        //      C# -> List<GcpCmk>? CmkInfo
        // GraphQL -> cmkInfo: [GcpCmk!]! (type)
        [JsonProperty("cmkInfo")]
        public List<GcpCmk>? CmkInfo { get; set; }

        //      C# -> GcpCustomPlacement? CustomPlacement
        // GraphQL -> customPlacement: GcpCustomPlacement (type)
        [JsonProperty("customPlacement")]
        public GcpCustomPlacement? CustomPlacement { get; set; }

        //      C# -> List<TagObject>? Labels
        // GraphQL -> labels: [TagObject!]! (type)
        [JsonProperty("labels")]
        public List<TagObject>? Labels { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GcpTargetTemplate";
    }

    public GcpTargetTemplate Set(
        GcpBucketNetworkAccess? BucketNetworkAccess = null,
        CloudNativeLocTemplateType? CloudNativeLocTemplateType = null,
        TargetEncryptionTypeEnum? EncryptionType = null,
        GcpBucketLocationType? LocationType = null,
        GcpRegion? Region = null,
        SourceWorkloadCloud? SourceWorkloadCloud = null,
        GcpStorageClass? StorageClass = null,
        TargetType? TargetType = null,
        CloudAccount? CloudAccount = null,
        System.String? BucketPrefix = null,
        System.String? LocationId = null,
        System.String? TemplateLocationId = null,
        List<GcpCmk>? CmkInfo = null,
        GcpCustomPlacement? CustomPlacement = null,
        List<TagObject>? Labels = null
    ) 
    {
        if ( BucketNetworkAccess != null ) {
            this.BucketNetworkAccess = BucketNetworkAccess;
        }
        if ( CloudNativeLocTemplateType != null ) {
            this.CloudNativeLocTemplateType = CloudNativeLocTemplateType;
        }
        if ( EncryptionType != null ) {
            this.EncryptionType = EncryptionType;
        }
        if ( LocationType != null ) {
            this.LocationType = LocationType;
        }
        if ( Region != null ) {
            this.Region = Region;
        }
        if ( SourceWorkloadCloud != null ) {
            this.SourceWorkloadCloud = SourceWorkloadCloud;
        }
        if ( StorageClass != null ) {
            this.StorageClass = StorageClass;
        }
        if ( TargetType != null ) {
            this.TargetType = TargetType;
        }
        if ( CloudAccount != null ) {
            this.CloudAccount = CloudAccount;
        }
        if ( BucketPrefix != null ) {
            this.BucketPrefix = BucketPrefix;
        }
        if ( LocationId != null ) {
            this.LocationId = LocationId;
        }
        if ( TemplateLocationId != null ) {
            this.TemplateLocationId = TemplateLocationId;
        }
        if ( CmkInfo != null ) {
            this.CmkInfo = CmkInfo;
        }
        if ( CustomPlacement != null ) {
            this.CustomPlacement = CustomPlacement;
        }
        if ( Labels != null ) {
            this.Labels = Labels;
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
        //      C# -> GcpBucketNetworkAccess? BucketNetworkAccess
        // GraphQL -> bucketNetworkAccess: GcpBucketNetworkAccess! (enum)
        if (this.BucketNetworkAccess != null) {
            if (conf.Flat) {
                s += conf.Prefix + "bucketNetworkAccess\n" ;
            } else {
                s += ind + "bucketNetworkAccess\n" ;
            }
        }
        //      C# -> CloudNativeLocTemplateType? CloudNativeLocTemplateType
        // GraphQL -> cloudNativeLocTemplateType: CloudNativeLocTemplateType! (enum)
        if (this.CloudNativeLocTemplateType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "cloudNativeLocTemplateType\n" ;
            } else {
                s += ind + "cloudNativeLocTemplateType\n" ;
            }
        }
        //      C# -> TargetEncryptionTypeEnum? EncryptionType
        // GraphQL -> encryptionType: TargetEncryptionTypeEnum! (enum)
        if (this.EncryptionType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "encryptionType\n" ;
            } else {
                s += ind + "encryptionType\n" ;
            }
        }
        //      C# -> GcpBucketLocationType? LocationType
        // GraphQL -> locationType: GcpBucketLocationType (enum)
        if (this.LocationType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "locationType\n" ;
            } else {
                s += ind + "locationType\n" ;
            }
        }
        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion! (enum)
        if (this.Region != null) {
            if (conf.Flat) {
                s += conf.Prefix + "region\n" ;
            } else {
                s += ind + "region\n" ;
            }
        }
        //      C# -> SourceWorkloadCloud? SourceWorkloadCloud
        // GraphQL -> sourceWorkloadCloud: SourceWorkloadCloud (enum)
        if (this.SourceWorkloadCloud != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sourceWorkloadCloud\n" ;
            } else {
                s += ind + "sourceWorkloadCloud\n" ;
            }
        }
        //      C# -> GcpStorageClass? StorageClass
        // GraphQL -> storageClass: GcpStorageClass! (enum)
        if (this.StorageClass != null) {
            if (conf.Flat) {
                s += conf.Prefix + "storageClass\n" ;
            } else {
                s += ind + "storageClass\n" ;
            }
        }
        //      C# -> TargetType? TargetType
        // GraphQL -> targetType: TargetType! (enum)
        if (this.TargetType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "targetType\n" ;
            } else {
                s += ind + "targetType\n" ;
            }
        }
        //      C# -> CloudAccount? CloudAccount
        // GraphQL -> cloudAccount: CloudAccount! (interface)
        if (this.CloudAccount != null) {
                var fspec = InterfaceHelper.CompositeAsFieldSpec((BaseType)this.CloudAccount, conf.Child("cloudAccount"));
            string trimmedFspec = fspec.Replace(" ", "").Replace("\n", "");
            if(trimmedFspec.Length > 0 && !trimmedFspec.Contains("{}")) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "cloudAccount" + " " + "{\n" + fspec + ind + "}\n";
                }
            }
        }
        //      C# -> System.String? BucketPrefix
        // GraphQL -> bucketPrefix: String! (scalar)
        if (this.BucketPrefix != null) {
            if (conf.Flat) {
                s += conf.Prefix + "bucketPrefix\n" ;
            } else {
                s += ind + "bucketPrefix\n" ;
            }
        }
        //      C# -> System.String? LocationId
        // GraphQL -> locationId: String (scalar)
        if (this.LocationId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "locationId\n" ;
            } else {
                s += ind + "locationId\n" ;
            }
        }
        //      C# -> System.String? TemplateLocationId
        // GraphQL -> templateLocationId: UUID! (scalar)
        if (this.TemplateLocationId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "templateLocationId\n" ;
            } else {
                s += ind + "templateLocationId\n" ;
            }
        }
        //      C# -> List<GcpCmk>? CmkInfo
        // GraphQL -> cmkInfo: [GcpCmk!]! (type)
        if (this.CmkInfo != null) {
            var fspec = this.CmkInfo.AsFieldSpec(conf.Child("cmkInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "cmkInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> GcpCustomPlacement? CustomPlacement
        // GraphQL -> customPlacement: GcpCustomPlacement (type)
        if (this.CustomPlacement != null) {
            var fspec = this.CustomPlacement.AsFieldSpec(conf.Child("customPlacement"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "customPlacement" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<TagObject>? Labels
        // GraphQL -> labels: [TagObject!]! (type)
        if (this.Labels != null) {
            var fspec = this.Labels.AsFieldSpec(conf.Child("labels"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "labels" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> GcpBucketNetworkAccess? BucketNetworkAccess
        // GraphQL -> bucketNetworkAccess: GcpBucketNetworkAccess! (enum)
        if (ec.Includes("bucketNetworkAccess",true))
        {
            if(this.BucketNetworkAccess == null) {

                this.BucketNetworkAccess = new GcpBucketNetworkAccess();

            } else {


            }
        }
        else if (this.BucketNetworkAccess != null && ec.Excludes("bucketNetworkAccess",true))
        {
            this.BucketNetworkAccess = null;
        }
        //      C# -> CloudNativeLocTemplateType? CloudNativeLocTemplateType
        // GraphQL -> cloudNativeLocTemplateType: CloudNativeLocTemplateType! (enum)
        if (ec.Includes("cloudNativeLocTemplateType",true))
        {
            if(this.CloudNativeLocTemplateType == null) {

                this.CloudNativeLocTemplateType = new CloudNativeLocTemplateType();

            } else {


            }
        }
        else if (this.CloudNativeLocTemplateType != null && ec.Excludes("cloudNativeLocTemplateType",true))
        {
            this.CloudNativeLocTemplateType = null;
        }
        //      C# -> TargetEncryptionTypeEnum? EncryptionType
        // GraphQL -> encryptionType: TargetEncryptionTypeEnum! (enum)
        if (ec.Includes("encryptionType",true))
        {
            if(this.EncryptionType == null) {

                this.EncryptionType = new TargetEncryptionTypeEnum();

            } else {


            }
        }
        else if (this.EncryptionType != null && ec.Excludes("encryptionType",true))
        {
            this.EncryptionType = null;
        }
        //      C# -> GcpBucketLocationType? LocationType
        // GraphQL -> locationType: GcpBucketLocationType (enum)
        if (ec.Includes("locationType",true))
        {
            if(this.LocationType == null) {

                this.LocationType = new GcpBucketLocationType();

            } else {


            }
        }
        else if (this.LocationType != null && ec.Excludes("locationType",true))
        {
            this.LocationType = null;
        }
        //      C# -> GcpRegion? Region
        // GraphQL -> region: GcpRegion! (enum)
        if (ec.Includes("region",true))
        {
            if(this.Region == null) {

                this.Region = new GcpRegion();

            } else {


            }
        }
        else if (this.Region != null && ec.Excludes("region",true))
        {
            this.Region = null;
        }
        //      C# -> SourceWorkloadCloud? SourceWorkloadCloud
        // GraphQL -> sourceWorkloadCloud: SourceWorkloadCloud (enum)
        if (ec.Includes("sourceWorkloadCloud",true))
        {
            if(this.SourceWorkloadCloud == null) {

                this.SourceWorkloadCloud = new SourceWorkloadCloud();

            } else {


            }
        }
        else if (this.SourceWorkloadCloud != null && ec.Excludes("sourceWorkloadCloud",true))
        {
            this.SourceWorkloadCloud = null;
        }
        //      C# -> GcpStorageClass? StorageClass
        // GraphQL -> storageClass: GcpStorageClass! (enum)
        if (ec.Includes("storageClass",true))
        {
            if(this.StorageClass == null) {

                this.StorageClass = new GcpStorageClass();

            } else {


            }
        }
        else if (this.StorageClass != null && ec.Excludes("storageClass",true))
        {
            this.StorageClass = null;
        }
        //      C# -> TargetType? TargetType
        // GraphQL -> targetType: TargetType! (enum)
        if (ec.Includes("targetType",true))
        {
            if(this.TargetType == null) {

                this.TargetType = new TargetType();

            } else {


            }
        }
        else if (this.TargetType != null && ec.Excludes("targetType",true))
        {
            this.TargetType = null;
        }
        //      C# -> CloudAccount? CloudAccount
        // GraphQL -> cloudAccount: CloudAccount! (interface)
        if (ec.Includes("cloudAccount",false))
        {
            if(this.CloudAccount == null) {

                var impls = new List<CloudAccount>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("cloudAccount"));
                this.CloudAccount = (CloudAccount)InterfaceHelper.MakeCompositeFromList(impls);

            } else {

                // NOT IMPLEMENTED: 
                // adding on to an existing composite object
                var impls = new List<CloudAccount>();
                impls.ApplyExploratoryFieldSpec(ec.NewChild("cloudAccount"));
                this.CloudAccount = (CloudAccount)InterfaceHelper.MakeCompositeFromList(impls);

            }
        }
        else if (this.CloudAccount != null && ec.Excludes("cloudAccount",false))
        {
            this.CloudAccount = null;
        }
        //      C# -> System.String? BucketPrefix
        // GraphQL -> bucketPrefix: String! (scalar)
        if (ec.Includes("bucketPrefix",true))
        {
            if(this.BucketPrefix == null) {

                this.BucketPrefix = "FETCH";

            } else {


            }
        }
        else if (this.BucketPrefix != null && ec.Excludes("bucketPrefix",true))
        {
            this.BucketPrefix = null;
        }
        //      C# -> System.String? LocationId
        // GraphQL -> locationId: String (scalar)
        if (ec.Includes("locationId",true))
        {
            if(this.LocationId == null) {

                this.LocationId = "FETCH";

            } else {


            }
        }
        else if (this.LocationId != null && ec.Excludes("locationId",true))
        {
            this.LocationId = null;
        }
        //      C# -> System.String? TemplateLocationId
        // GraphQL -> templateLocationId: UUID! (scalar)
        if (ec.Includes("templateLocationId",true))
        {
            if(this.TemplateLocationId == null) {

                this.TemplateLocationId = "FETCH";

            } else {


            }
        }
        else if (this.TemplateLocationId != null && ec.Excludes("templateLocationId",true))
        {
            this.TemplateLocationId = null;
        }
        //      C# -> List<GcpCmk>? CmkInfo
        // GraphQL -> cmkInfo: [GcpCmk!]! (type)
        if (ec.Includes("cmkInfo",false))
        {
            if(this.CmkInfo == null) {

                this.CmkInfo = new List<GcpCmk>();
                this.CmkInfo.ApplyExploratoryFieldSpec(ec.NewChild("cmkInfo"));

            } else {

                this.CmkInfo.ApplyExploratoryFieldSpec(ec.NewChild("cmkInfo"));

            }
        }
        else if (this.CmkInfo != null && ec.Excludes("cmkInfo",false))
        {
            this.CmkInfo = null;
        }
        //      C# -> GcpCustomPlacement? CustomPlacement
        // GraphQL -> customPlacement: GcpCustomPlacement (type)
        if (ec.Includes("customPlacement",false))
        {
            if(this.CustomPlacement == null) {

                this.CustomPlacement = new GcpCustomPlacement();
                this.CustomPlacement.ApplyExploratoryFieldSpec(ec.NewChild("customPlacement"));

            } else {

                this.CustomPlacement.ApplyExploratoryFieldSpec(ec.NewChild("customPlacement"));

            }
        }
        else if (this.CustomPlacement != null && ec.Excludes("customPlacement",false))
        {
            this.CustomPlacement = null;
        }
        //      C# -> List<TagObject>? Labels
        // GraphQL -> labels: [TagObject!]! (type)
        if (ec.Includes("labels",false))
        {
            if(this.Labels == null) {

                this.Labels = new List<TagObject>();
                this.Labels.ApplyExploratoryFieldSpec(ec.NewChild("labels"));

            } else {

                this.Labels.ApplyExploratoryFieldSpec(ec.NewChild("labels"));

            }
        }
        else if (this.Labels != null && ec.Excludes("labels",false))
        {
            this.Labels = null;
        }
    }


    #endregion

    } // class GcpTargetTemplate
    
    #endregion

    public static class ListGcpTargetTemplateExtensions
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
            this List<GcpTargetTemplate> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GcpTargetTemplate> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GcpTargetTemplate> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GcpTargetTemplate());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GcpTargetTemplate> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types