// OktaNetworkZone.cs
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
    #region OktaNetworkZone
 
    public class OktaNetworkZone: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaNetworkZoneListMode? IpServiceCategoriesMode
        // GraphQL -> ipServiceCategoriesMode: OktaNetworkZoneListMode (enum)
        [JsonProperty("ipServiceCategoriesMode")]
        public OktaNetworkZoneListMode? IpServiceCategoriesMode { get; set; }

        //      C# -> OktaNetworkZoneListMode? LocationsMode
        // GraphQL -> locationsMode: OktaNetworkZoneListMode (enum)
        [JsonProperty("locationsMode")]
        public OktaNetworkZoneListMode? LocationsMode { get; set; }

        //      C# -> OktaNetworkZoneProxyType? ProxyType
        // GraphQL -> proxyType: OktaNetworkZoneProxyType (enum)
        [JsonProperty("proxyType")]
        public OktaNetworkZoneProxyType? ProxyType { get; set; }

        //      C# -> OktaNetworkZoneStatus? Status
        // GraphQL -> status: OktaNetworkZoneStatus! (enum)
        [JsonProperty("status")]
        public OktaNetworkZoneStatus? Status { get; set; }

        //      C# -> OktaNetworkZoneUsage? Usage
        // GraphQL -> usage: OktaNetworkZoneUsage! (enum)
        [JsonProperty("usage")]
        public OktaNetworkZoneUsage? Usage { get; set; }

        //      C# -> OktaNetworkZoneType? ZoneType
        // GraphQL -> zoneType: OktaNetworkZoneType! (enum)
        [JsonProperty("zoneType")]
        public OktaNetworkZoneType? ZoneType { get; set; }

        //      C# -> DateTime? Created
        // GraphQL -> created: DateTime (scalar)
        [JsonProperty("created")]
        public DateTime? Created { get; set; }

        //      C# -> System.Int32? GatewayIpAddressesTotalCount
        // GraphQL -> gatewayIpAddressesTotalCount: Int! (scalar)
        [JsonProperty("gatewayIpAddressesTotalCount")]
        public System.Int32? GatewayIpAddressesTotalCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Int32? IpServiceCategoriesTotalCount
        // GraphQL -> ipServiceCategoriesTotalCount: Int! (scalar)
        [JsonProperty("ipServiceCategoriesTotalCount")]
        public System.Int32? IpServiceCategoriesTotalCount { get; set; }

        //      C# -> System.Int32? IspAsnsTotalCount
        // GraphQL -> ispAsnsTotalCount: Int! (scalar)
        [JsonProperty("ispAsnsTotalCount")]
        public System.Int32? IspAsnsTotalCount { get; set; }

        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        [JsonProperty("lastUpdated")]
        public DateTime? LastUpdated { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? PolicyCount
        // GraphQL -> policyCount: Int (scalar)
        [JsonProperty("policyCount")]
        public System.Int32? PolicyCount { get; set; }

        //      C# -> System.Int32? RegionsTotalCount
        // GraphQL -> regionsTotalCount: Int! (scalar)
        [JsonProperty("regionsTotalCount")]
        public System.Int32? RegionsTotalCount { get; set; }

        //      C# -> System.Boolean? System
        // GraphQL -> system: Boolean! (scalar)
        [JsonProperty("system")]
        public System.Boolean? System { get; set; }

        //      C# -> System.Int32? TrustedProxyIpAddressesTotalCount
        // GraphQL -> trustedProxyIpAddressesTotalCount: Int! (scalar)
        [JsonProperty("trustedProxyIpAddressesTotalCount")]
        public System.Int32? TrustedProxyIpAddressesTotalCount { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaNetworkZone";
    }

    public OktaNetworkZone Set(
        OktaNetworkZoneListMode? IpServiceCategoriesMode = null,
        OktaNetworkZoneListMode? LocationsMode = null,
        OktaNetworkZoneProxyType? ProxyType = null,
        OktaNetworkZoneStatus? Status = null,
        OktaNetworkZoneUsage? Usage = null,
        OktaNetworkZoneType? ZoneType = null,
        DateTime? Created = null,
        System.Int32? GatewayIpAddressesTotalCount = null,
        System.String? Id = null,
        System.Int32? IpServiceCategoriesTotalCount = null,
        System.Int32? IspAsnsTotalCount = null,
        DateTime? LastUpdated = null,
        System.String? Name = null,
        System.Int32? PolicyCount = null,
        System.Int32? RegionsTotalCount = null,
        System.Boolean? System = null,
        System.Int32? TrustedProxyIpAddressesTotalCount = null
    ) 
    {
        if ( IpServiceCategoriesMode != null ) {
            this.IpServiceCategoriesMode = IpServiceCategoriesMode;
        }
        if ( LocationsMode != null ) {
            this.LocationsMode = LocationsMode;
        }
        if ( ProxyType != null ) {
            this.ProxyType = ProxyType;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Usage != null ) {
            this.Usage = Usage;
        }
        if ( ZoneType != null ) {
            this.ZoneType = ZoneType;
        }
        if ( Created != null ) {
            this.Created = Created;
        }
        if ( GatewayIpAddressesTotalCount != null ) {
            this.GatewayIpAddressesTotalCount = GatewayIpAddressesTotalCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IpServiceCategoriesTotalCount != null ) {
            this.IpServiceCategoriesTotalCount = IpServiceCategoriesTotalCount;
        }
        if ( IspAsnsTotalCount != null ) {
            this.IspAsnsTotalCount = IspAsnsTotalCount;
        }
        if ( LastUpdated != null ) {
            this.LastUpdated = LastUpdated;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( PolicyCount != null ) {
            this.PolicyCount = PolicyCount;
        }
        if ( RegionsTotalCount != null ) {
            this.RegionsTotalCount = RegionsTotalCount;
        }
        if ( System != null ) {
            this.System = System;
        }
        if ( TrustedProxyIpAddressesTotalCount != null ) {
            this.TrustedProxyIpAddressesTotalCount = TrustedProxyIpAddressesTotalCount;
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
        //      C# -> OktaNetworkZoneListMode? IpServiceCategoriesMode
        // GraphQL -> ipServiceCategoriesMode: OktaNetworkZoneListMode (enum)
        if (this.IpServiceCategoriesMode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ipServiceCategoriesMode\n" ;
            } else {
                s += ind + "ipServiceCategoriesMode\n" ;
            }
        }
        //      C# -> OktaNetworkZoneListMode? LocationsMode
        // GraphQL -> locationsMode: OktaNetworkZoneListMode (enum)
        if (this.LocationsMode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "locationsMode\n" ;
            } else {
                s += ind + "locationsMode\n" ;
            }
        }
        //      C# -> OktaNetworkZoneProxyType? ProxyType
        // GraphQL -> proxyType: OktaNetworkZoneProxyType (enum)
        if (this.ProxyType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "proxyType\n" ;
            } else {
                s += ind + "proxyType\n" ;
            }
        }
        //      C# -> OktaNetworkZoneStatus? Status
        // GraphQL -> status: OktaNetworkZoneStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaNetworkZoneUsage? Usage
        // GraphQL -> usage: OktaNetworkZoneUsage! (enum)
        if (this.Usage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "usage\n" ;
            } else {
                s += ind + "usage\n" ;
            }
        }
        //      C# -> OktaNetworkZoneType? ZoneType
        // GraphQL -> zoneType: OktaNetworkZoneType! (enum)
        if (this.ZoneType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "zoneType\n" ;
            } else {
                s += ind + "zoneType\n" ;
            }
        }
        //      C# -> DateTime? Created
        // GraphQL -> created: DateTime (scalar)
        if (this.Created != null) {
            if (conf.Flat) {
                s += conf.Prefix + "created\n" ;
            } else {
                s += ind + "created\n" ;
            }
        }
        //      C# -> System.Int32? GatewayIpAddressesTotalCount
        // GraphQL -> gatewayIpAddressesTotalCount: Int! (scalar)
        if (this.GatewayIpAddressesTotalCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "gatewayIpAddressesTotalCount\n" ;
            } else {
                s += ind + "gatewayIpAddressesTotalCount\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Int32? IpServiceCategoriesTotalCount
        // GraphQL -> ipServiceCategoriesTotalCount: Int! (scalar)
        if (this.IpServiceCategoriesTotalCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ipServiceCategoriesTotalCount\n" ;
            } else {
                s += ind + "ipServiceCategoriesTotalCount\n" ;
            }
        }
        //      C# -> System.Int32? IspAsnsTotalCount
        // GraphQL -> ispAsnsTotalCount: Int! (scalar)
        if (this.IspAsnsTotalCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ispAsnsTotalCount\n" ;
            } else {
                s += ind + "ispAsnsTotalCount\n" ;
            }
        }
        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        if (this.LastUpdated != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastUpdated\n" ;
            } else {
                s += ind + "lastUpdated\n" ;
            }
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> System.Int32? PolicyCount
        // GraphQL -> policyCount: Int (scalar)
        if (this.PolicyCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyCount\n" ;
            } else {
                s += ind + "policyCount\n" ;
            }
        }
        //      C# -> System.Int32? RegionsTotalCount
        // GraphQL -> regionsTotalCount: Int! (scalar)
        if (this.RegionsTotalCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "regionsTotalCount\n" ;
            } else {
                s += ind + "regionsTotalCount\n" ;
            }
        }
        //      C# -> System.Boolean? System
        // GraphQL -> system: Boolean! (scalar)
        if (this.System != null) {
            if (conf.Flat) {
                s += conf.Prefix + "system\n" ;
            } else {
                s += ind + "system\n" ;
            }
        }
        //      C# -> System.Int32? TrustedProxyIpAddressesTotalCount
        // GraphQL -> trustedProxyIpAddressesTotalCount: Int! (scalar)
        if (this.TrustedProxyIpAddressesTotalCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "trustedProxyIpAddressesTotalCount\n" ;
            } else {
                s += ind + "trustedProxyIpAddressesTotalCount\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaNetworkZoneListMode? IpServiceCategoriesMode
        // GraphQL -> ipServiceCategoriesMode: OktaNetworkZoneListMode (enum)
        if (ec.Includes("ipServiceCategoriesMode",true))
        {
            if(this.IpServiceCategoriesMode == null) {

                this.IpServiceCategoriesMode = new OktaNetworkZoneListMode();

            } else {


            }
        }
        else if (this.IpServiceCategoriesMode != null && ec.Excludes("ipServiceCategoriesMode",true))
        {
            this.IpServiceCategoriesMode = null;
        }
        //      C# -> OktaNetworkZoneListMode? LocationsMode
        // GraphQL -> locationsMode: OktaNetworkZoneListMode (enum)
        if (ec.Includes("locationsMode",true))
        {
            if(this.LocationsMode == null) {

                this.LocationsMode = new OktaNetworkZoneListMode();

            } else {


            }
        }
        else if (this.LocationsMode != null && ec.Excludes("locationsMode",true))
        {
            this.LocationsMode = null;
        }
        //      C# -> OktaNetworkZoneProxyType? ProxyType
        // GraphQL -> proxyType: OktaNetworkZoneProxyType (enum)
        if (ec.Includes("proxyType",true))
        {
            if(this.ProxyType == null) {

                this.ProxyType = new OktaNetworkZoneProxyType();

            } else {


            }
        }
        else if (this.ProxyType != null && ec.Excludes("proxyType",true))
        {
            this.ProxyType = null;
        }
        //      C# -> OktaNetworkZoneStatus? Status
        // GraphQL -> status: OktaNetworkZoneStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaNetworkZoneStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaNetworkZoneUsage? Usage
        // GraphQL -> usage: OktaNetworkZoneUsage! (enum)
        if (ec.Includes("usage",true))
        {
            if(this.Usage == null) {

                this.Usage = new OktaNetworkZoneUsage();

            } else {


            }
        }
        else if (this.Usage != null && ec.Excludes("usage",true))
        {
            this.Usage = null;
        }
        //      C# -> OktaNetworkZoneType? ZoneType
        // GraphQL -> zoneType: OktaNetworkZoneType! (enum)
        if (ec.Includes("zoneType",true))
        {
            if(this.ZoneType == null) {

                this.ZoneType = new OktaNetworkZoneType();

            } else {


            }
        }
        else if (this.ZoneType != null && ec.Excludes("zoneType",true))
        {
            this.ZoneType = null;
        }
        //      C# -> DateTime? Created
        // GraphQL -> created: DateTime (scalar)
        if (ec.Includes("created",true))
        {
            if(this.Created == null) {

                this.Created = new DateTime();

            } else {


            }
        }
        else if (this.Created != null && ec.Excludes("created",true))
        {
            this.Created = null;
        }
        //      C# -> System.Int32? GatewayIpAddressesTotalCount
        // GraphQL -> gatewayIpAddressesTotalCount: Int! (scalar)
        if (ec.Includes("gatewayIpAddressesTotalCount",true))
        {
            if(this.GatewayIpAddressesTotalCount == null) {

                this.GatewayIpAddressesTotalCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.GatewayIpAddressesTotalCount != null && ec.Excludes("gatewayIpAddressesTotalCount",true))
        {
            this.GatewayIpAddressesTotalCount = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
        }
        //      C# -> System.Int32? IpServiceCategoriesTotalCount
        // GraphQL -> ipServiceCategoriesTotalCount: Int! (scalar)
        if (ec.Includes("ipServiceCategoriesTotalCount",true))
        {
            if(this.IpServiceCategoriesTotalCount == null) {

                this.IpServiceCategoriesTotalCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IpServiceCategoriesTotalCount != null && ec.Excludes("ipServiceCategoriesTotalCount",true))
        {
            this.IpServiceCategoriesTotalCount = null;
        }
        //      C# -> System.Int32? IspAsnsTotalCount
        // GraphQL -> ispAsnsTotalCount: Int! (scalar)
        if (ec.Includes("ispAsnsTotalCount",true))
        {
            if(this.IspAsnsTotalCount == null) {

                this.IspAsnsTotalCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IspAsnsTotalCount != null && ec.Excludes("ispAsnsTotalCount",true))
        {
            this.IspAsnsTotalCount = null;
        }
        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        if (ec.Includes("lastUpdated",true))
        {
            if(this.LastUpdated == null) {

                this.LastUpdated = new DateTime();

            } else {


            }
        }
        else if (this.LastUpdated != null && ec.Excludes("lastUpdated",true))
        {
            this.LastUpdated = null;
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> System.Int32? PolicyCount
        // GraphQL -> policyCount: Int (scalar)
        if (ec.Includes("policyCount",true))
        {
            if(this.PolicyCount == null) {

                this.PolicyCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.PolicyCount != null && ec.Excludes("policyCount",true))
        {
            this.PolicyCount = null;
        }
        //      C# -> System.Int32? RegionsTotalCount
        // GraphQL -> regionsTotalCount: Int! (scalar)
        if (ec.Includes("regionsTotalCount",true))
        {
            if(this.RegionsTotalCount == null) {

                this.RegionsTotalCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.RegionsTotalCount != null && ec.Excludes("regionsTotalCount",true))
        {
            this.RegionsTotalCount = null;
        }
        //      C# -> System.Boolean? System
        // GraphQL -> system: Boolean! (scalar)
        if (ec.Includes("system",true))
        {
            if(this.System == null) {

                this.System = true;

            } else {


            }
        }
        else if (this.System != null && ec.Excludes("system",true))
        {
            this.System = null;
        }
        //      C# -> System.Int32? TrustedProxyIpAddressesTotalCount
        // GraphQL -> trustedProxyIpAddressesTotalCount: Int! (scalar)
        if (ec.Includes("trustedProxyIpAddressesTotalCount",true))
        {
            if(this.TrustedProxyIpAddressesTotalCount == null) {

                this.TrustedProxyIpAddressesTotalCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.TrustedProxyIpAddressesTotalCount != null && ec.Excludes("trustedProxyIpAddressesTotalCount",true))
        {
            this.TrustedProxyIpAddressesTotalCount = null;
        }
    }


    #endregion

    } // class OktaNetworkZone
    
    #endregion

    public static class ListOktaNetworkZoneExtensions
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
            this List<OktaNetworkZone> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaNetworkZone> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaNetworkZone> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaNetworkZone());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaNetworkZone> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types