// OktaPolicyRule.cs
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
    #region OktaPolicyRule
    public class OktaPolicyRule: BaseType
    {
        #region members

        //      C# -> OktaPolicyRuleStatus? Status
        // GraphQL -> status: OktaPolicyRuleStatus! (enum)
        [JsonProperty("status")]
        public OktaPolicyRuleStatus? Status { get; set; }

        //      C# -> System.Int32? AuthenticatorsCount
        // GraphQL -> authenticatorsCount: Int (scalar)
        [JsonProperty("authenticatorsCount")]
        public System.Int32? AuthenticatorsCount { get; set; }

        //      C# -> System.Int32? BehaviorDetectionsCount
        // GraphQL -> behaviorDetectionsCount: Int (scalar)
        [JsonProperty("behaviorDetectionsCount")]
        public System.Int32? BehaviorDetectionsCount { get; set; }

        //      C# -> System.Int32? DeviceAssurancePoliciesCount
        // GraphQL -> deviceAssurancePoliciesCount: Int (scalar)
        [JsonProperty("deviceAssurancePoliciesCount")]
        public System.Int32? DeviceAssurancePoliciesCount { get; set; }

        //      C# -> System.Int32? ExcludedAppCount
        // GraphQL -> excludedAppCount: Int (scalar)
        [JsonProperty("excludedAppCount")]
        public System.Int32? ExcludedAppCount { get; set; }

        //      C# -> System.Int32? ExcludedGroupCount
        // GraphQL -> excludedGroupCount: Int (scalar)
        [JsonProperty("excludedGroupCount")]
        public System.Int32? ExcludedGroupCount { get; set; }

        //      C# -> System.Int32? ExcludedNetworkZoneCount
        // GraphQL -> excludedNetworkZoneCount: Int (scalar)
        [JsonProperty("excludedNetworkZoneCount")]
        public System.Int32? ExcludedNetworkZoneCount { get; set; }

        //      C# -> System.Int32? ExcludedUsersCount
        // GraphQL -> excludedUsersCount: Int (scalar)
        [JsonProperty("excludedUsersCount")]
        public System.Int32? ExcludedUsersCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Int32? IdentityProviderCount
        // GraphQL -> identityProviderCount: Int (scalar)
        [JsonProperty("identityProviderCount")]
        public System.Int32? IdentityProviderCount { get; set; }

        //      C# -> System.Int32? IncludedAppCount
        // GraphQL -> includedAppCount: Int (scalar)
        [JsonProperty("includedAppCount")]
        public System.Int32? IncludedAppCount { get; set; }

        //      C# -> System.Int32? IncludedGroupCount
        // GraphQL -> includedGroupCount: Int (scalar)
        [JsonProperty("includedGroupCount")]
        public System.Int32? IncludedGroupCount { get; set; }

        //      C# -> System.Int32? IncludedNetworkZoneCount
        // GraphQL -> includedNetworkZoneCount: Int (scalar)
        [JsonProperty("includedNetworkZoneCount")]
        public System.Int32? IncludedNetworkZoneCount { get; set; }

        //      C# -> System.Int32? IncludedUserCount
        // GraphQL -> includedUserCount: Int (scalar)
        [JsonProperty("includedUserCount")]
        public System.Int32? IncludedUserCount { get; set; }

        //      C# -> DateTime? LastUpdatedDate
        // GraphQL -> lastUpdatedDate: DateTime (scalar)
        [JsonProperty("lastUpdatedDate")]
        public DateTime? LastUpdatedDate { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        [JsonProperty("priority")]
        public System.Int32? Priority { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaPolicyRule";
    }

    public OktaPolicyRule Set(
        OktaPolicyRuleStatus? Status = null,
        System.Int32? AuthenticatorsCount = null,
        System.Int32? BehaviorDetectionsCount = null,
        System.Int32? DeviceAssurancePoliciesCount = null,
        System.Int32? ExcludedAppCount = null,
        System.Int32? ExcludedGroupCount = null,
        System.Int32? ExcludedNetworkZoneCount = null,
        System.Int32? ExcludedUsersCount = null,
        System.String? Id = null,
        System.Int32? IdentityProviderCount = null,
        System.Int32? IncludedAppCount = null,
        System.Int32? IncludedGroupCount = null,
        System.Int32? IncludedNetworkZoneCount = null,
        System.Int32? IncludedUserCount = null,
        DateTime? LastUpdatedDate = null,
        System.String? Name = null,
        System.Int32? Priority = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( AuthenticatorsCount != null ) {
            this.AuthenticatorsCount = AuthenticatorsCount;
        }
        if ( BehaviorDetectionsCount != null ) {
            this.BehaviorDetectionsCount = BehaviorDetectionsCount;
        }
        if ( DeviceAssurancePoliciesCount != null ) {
            this.DeviceAssurancePoliciesCount = DeviceAssurancePoliciesCount;
        }
        if ( ExcludedAppCount != null ) {
            this.ExcludedAppCount = ExcludedAppCount;
        }
        if ( ExcludedGroupCount != null ) {
            this.ExcludedGroupCount = ExcludedGroupCount;
        }
        if ( ExcludedNetworkZoneCount != null ) {
            this.ExcludedNetworkZoneCount = ExcludedNetworkZoneCount;
        }
        if ( ExcludedUsersCount != null ) {
            this.ExcludedUsersCount = ExcludedUsersCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IdentityProviderCount != null ) {
            this.IdentityProviderCount = IdentityProviderCount;
        }
        if ( IncludedAppCount != null ) {
            this.IncludedAppCount = IncludedAppCount;
        }
        if ( IncludedGroupCount != null ) {
            this.IncludedGroupCount = IncludedGroupCount;
        }
        if ( IncludedNetworkZoneCount != null ) {
            this.IncludedNetworkZoneCount = IncludedNetworkZoneCount;
        }
        if ( IncludedUserCount != null ) {
            this.IncludedUserCount = IncludedUserCount;
        }
        if ( LastUpdatedDate != null ) {
            this.LastUpdatedDate = LastUpdatedDate;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( Priority != null ) {
            this.Priority = Priority;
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
        //      C# -> OktaPolicyRuleStatus? Status
        // GraphQL -> status: OktaPolicyRuleStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.Int32? AuthenticatorsCount
        // GraphQL -> authenticatorsCount: Int (scalar)
        if (this.AuthenticatorsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "authenticatorsCount\n" ;
            } else {
                s += ind + "authenticatorsCount\n" ;
            }
        }
        //      C# -> System.Int32? BehaviorDetectionsCount
        // GraphQL -> behaviorDetectionsCount: Int (scalar)
        if (this.BehaviorDetectionsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "behaviorDetectionsCount\n" ;
            } else {
                s += ind + "behaviorDetectionsCount\n" ;
            }
        }
        //      C# -> System.Int32? DeviceAssurancePoliciesCount
        // GraphQL -> deviceAssurancePoliciesCount: Int (scalar)
        if (this.DeviceAssurancePoliciesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deviceAssurancePoliciesCount\n" ;
            } else {
                s += ind + "deviceAssurancePoliciesCount\n" ;
            }
        }
        //      C# -> System.Int32? ExcludedAppCount
        // GraphQL -> excludedAppCount: Int (scalar)
        if (this.ExcludedAppCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "excludedAppCount\n" ;
            } else {
                s += ind + "excludedAppCount\n" ;
            }
        }
        //      C# -> System.Int32? ExcludedGroupCount
        // GraphQL -> excludedGroupCount: Int (scalar)
        if (this.ExcludedGroupCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "excludedGroupCount\n" ;
            } else {
                s += ind + "excludedGroupCount\n" ;
            }
        }
        //      C# -> System.Int32? ExcludedNetworkZoneCount
        // GraphQL -> excludedNetworkZoneCount: Int (scalar)
        if (this.ExcludedNetworkZoneCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "excludedNetworkZoneCount\n" ;
            } else {
                s += ind + "excludedNetworkZoneCount\n" ;
            }
        }
        //      C# -> System.Int32? ExcludedUsersCount
        // GraphQL -> excludedUsersCount: Int (scalar)
        if (this.ExcludedUsersCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "excludedUsersCount\n" ;
            } else {
                s += ind + "excludedUsersCount\n" ;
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
        //      C# -> System.Int32? IdentityProviderCount
        // GraphQL -> identityProviderCount: Int (scalar)
        if (this.IdentityProviderCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "identityProviderCount\n" ;
            } else {
                s += ind + "identityProviderCount\n" ;
            }
        }
        //      C# -> System.Int32? IncludedAppCount
        // GraphQL -> includedAppCount: Int (scalar)
        if (this.IncludedAppCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "includedAppCount\n" ;
            } else {
                s += ind + "includedAppCount\n" ;
            }
        }
        //      C# -> System.Int32? IncludedGroupCount
        // GraphQL -> includedGroupCount: Int (scalar)
        if (this.IncludedGroupCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "includedGroupCount\n" ;
            } else {
                s += ind + "includedGroupCount\n" ;
            }
        }
        //      C# -> System.Int32? IncludedNetworkZoneCount
        // GraphQL -> includedNetworkZoneCount: Int (scalar)
        if (this.IncludedNetworkZoneCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "includedNetworkZoneCount\n" ;
            } else {
                s += ind + "includedNetworkZoneCount\n" ;
            }
        }
        //      C# -> System.Int32? IncludedUserCount
        // GraphQL -> includedUserCount: Int (scalar)
        if (this.IncludedUserCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "includedUserCount\n" ;
            } else {
                s += ind + "includedUserCount\n" ;
            }
        }
        //      C# -> DateTime? LastUpdatedDate
        // GraphQL -> lastUpdatedDate: DateTime (scalar)
        if (this.LastUpdatedDate != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastUpdatedDate\n" ;
            } else {
                s += ind + "lastUpdatedDate\n" ;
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
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (this.Priority != null) {
            if (conf.Flat) {
                s += conf.Prefix + "priority\n" ;
            } else {
                s += ind + "priority\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaPolicyRuleStatus? Status
        // GraphQL -> status: OktaPolicyRuleStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaPolicyRuleStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.Int32? AuthenticatorsCount
        // GraphQL -> authenticatorsCount: Int (scalar)
        if (ec.Includes("authenticatorsCount",true))
        {
            if(this.AuthenticatorsCount == null) {

                this.AuthenticatorsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.AuthenticatorsCount != null && ec.Excludes("authenticatorsCount",true))
        {
            this.AuthenticatorsCount = null;
        }
        //      C# -> System.Int32? BehaviorDetectionsCount
        // GraphQL -> behaviorDetectionsCount: Int (scalar)
        if (ec.Includes("behaviorDetectionsCount",true))
        {
            if(this.BehaviorDetectionsCount == null) {

                this.BehaviorDetectionsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.BehaviorDetectionsCount != null && ec.Excludes("behaviorDetectionsCount",true))
        {
            this.BehaviorDetectionsCount = null;
        }
        //      C# -> System.Int32? DeviceAssurancePoliciesCount
        // GraphQL -> deviceAssurancePoliciesCount: Int (scalar)
        if (ec.Includes("deviceAssurancePoliciesCount",true))
        {
            if(this.DeviceAssurancePoliciesCount == null) {

                this.DeviceAssurancePoliciesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.DeviceAssurancePoliciesCount != null && ec.Excludes("deviceAssurancePoliciesCount",true))
        {
            this.DeviceAssurancePoliciesCount = null;
        }
        //      C# -> System.Int32? ExcludedAppCount
        // GraphQL -> excludedAppCount: Int (scalar)
        if (ec.Includes("excludedAppCount",true))
        {
            if(this.ExcludedAppCount == null) {

                this.ExcludedAppCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ExcludedAppCount != null && ec.Excludes("excludedAppCount",true))
        {
            this.ExcludedAppCount = null;
        }
        //      C# -> System.Int32? ExcludedGroupCount
        // GraphQL -> excludedGroupCount: Int (scalar)
        if (ec.Includes("excludedGroupCount",true))
        {
            if(this.ExcludedGroupCount == null) {

                this.ExcludedGroupCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ExcludedGroupCount != null && ec.Excludes("excludedGroupCount",true))
        {
            this.ExcludedGroupCount = null;
        }
        //      C# -> System.Int32? ExcludedNetworkZoneCount
        // GraphQL -> excludedNetworkZoneCount: Int (scalar)
        if (ec.Includes("excludedNetworkZoneCount",true))
        {
            if(this.ExcludedNetworkZoneCount == null) {

                this.ExcludedNetworkZoneCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ExcludedNetworkZoneCount != null && ec.Excludes("excludedNetworkZoneCount",true))
        {
            this.ExcludedNetworkZoneCount = null;
        }
        //      C# -> System.Int32? ExcludedUsersCount
        // GraphQL -> excludedUsersCount: Int (scalar)
        if (ec.Includes("excludedUsersCount",true))
        {
            if(this.ExcludedUsersCount == null) {

                this.ExcludedUsersCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ExcludedUsersCount != null && ec.Excludes("excludedUsersCount",true))
        {
            this.ExcludedUsersCount = null;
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
        //      C# -> System.Int32? IdentityProviderCount
        // GraphQL -> identityProviderCount: Int (scalar)
        if (ec.Includes("identityProviderCount",true))
        {
            if(this.IdentityProviderCount == null) {

                this.IdentityProviderCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IdentityProviderCount != null && ec.Excludes("identityProviderCount",true))
        {
            this.IdentityProviderCount = null;
        }
        //      C# -> System.Int32? IncludedAppCount
        // GraphQL -> includedAppCount: Int (scalar)
        if (ec.Includes("includedAppCount",true))
        {
            if(this.IncludedAppCount == null) {

                this.IncludedAppCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IncludedAppCount != null && ec.Excludes("includedAppCount",true))
        {
            this.IncludedAppCount = null;
        }
        //      C# -> System.Int32? IncludedGroupCount
        // GraphQL -> includedGroupCount: Int (scalar)
        if (ec.Includes("includedGroupCount",true))
        {
            if(this.IncludedGroupCount == null) {

                this.IncludedGroupCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IncludedGroupCount != null && ec.Excludes("includedGroupCount",true))
        {
            this.IncludedGroupCount = null;
        }
        //      C# -> System.Int32? IncludedNetworkZoneCount
        // GraphQL -> includedNetworkZoneCount: Int (scalar)
        if (ec.Includes("includedNetworkZoneCount",true))
        {
            if(this.IncludedNetworkZoneCount == null) {

                this.IncludedNetworkZoneCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IncludedNetworkZoneCount != null && ec.Excludes("includedNetworkZoneCount",true))
        {
            this.IncludedNetworkZoneCount = null;
        }
        //      C# -> System.Int32? IncludedUserCount
        // GraphQL -> includedUserCount: Int (scalar)
        if (ec.Includes("includedUserCount",true))
        {
            if(this.IncludedUserCount == null) {

                this.IncludedUserCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IncludedUserCount != null && ec.Excludes("includedUserCount",true))
        {
            this.IncludedUserCount = null;
        }
        //      C# -> DateTime? LastUpdatedDate
        // GraphQL -> lastUpdatedDate: DateTime (scalar)
        if (ec.Includes("lastUpdatedDate",true))
        {
            if(this.LastUpdatedDate == null) {

                this.LastUpdatedDate = new DateTime();

            } else {


            }
        }
        else if (this.LastUpdatedDate != null && ec.Excludes("lastUpdatedDate",true))
        {
            this.LastUpdatedDate = null;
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
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (ec.Includes("priority",true))
        {
            if(this.Priority == null) {

                this.Priority = Int32.MinValue;

            } else {


            }
        }
        else if (this.Priority != null && ec.Excludes("priority",true))
        {
            this.Priority = null;
        }
    }


    #endregion

    } // class OktaPolicyRule
    
    #endregion

    public static class ListOktaPolicyRuleExtensions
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
            this List<OktaPolicyRule> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaPolicyRule> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaPolicyRule> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaPolicyRule());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaPolicyRule> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types