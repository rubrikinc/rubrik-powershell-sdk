// OktaPolicy.cs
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
    #region OktaPolicy
 
    public class OktaPolicy: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> OktaPolicyType? PolicyType
        // GraphQL -> policyType: OktaPolicyType! (enum)
        [JsonProperty("policyType")]
        public OktaPolicyType? PolicyType { get; set; }

        //      C# -> OktaPolicyStatus? Status
        // GraphQL -> status: OktaPolicyStatus! (enum)
        [JsonProperty("status")]
        public OktaPolicyStatus? Status { get; set; }

        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int (scalar)
        [JsonProperty("applicationsCount")]
        public System.Int32? ApplicationsCount { get; set; }

        //      C# -> System.Int32? AuthenticatorsCount
        // GraphQL -> authenticatorsCount: Int (scalar)
        [JsonProperty("authenticatorsCount")]
        public System.Int32? AuthenticatorsCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Int32? IncludedGroupsCount
        // GraphQL -> includedGroupsCount: Int (scalar)
        [JsonProperty("includedGroupsCount")]
        public System.Int32? IncludedGroupsCount { get; set; }

        //      C# -> DateTime? LastUpdatedDate
        // GraphQL -> lastUpdatedDate: DateTime (scalar)
        [JsonProperty("lastUpdatedDate")]
        public DateTime? LastUpdatedDate { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? PolicyRulesCount
        // GraphQL -> policyRulesCount: Int! (scalar)
        [JsonProperty("policyRulesCount")]
        public System.Int32? PolicyRulesCount { get; set; }

        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        [JsonProperty("priority")]
        public System.Int32? Priority { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaPolicy";
    }

    public OktaPolicy Set(
        OktaPolicyType? PolicyType = null,
        OktaPolicyStatus? Status = null,
        System.Int32? ApplicationsCount = null,
        System.Int32? AuthenticatorsCount = null,
        System.String? Id = null,
        System.Int32? IncludedGroupsCount = null,
        DateTime? LastUpdatedDate = null,
        System.String? Name = null,
        System.Int32? PolicyRulesCount = null,
        System.Int32? Priority = null
    ) 
    {
        if ( PolicyType != null ) {
            this.PolicyType = PolicyType;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ApplicationsCount != null ) {
            this.ApplicationsCount = ApplicationsCount;
        }
        if ( AuthenticatorsCount != null ) {
            this.AuthenticatorsCount = AuthenticatorsCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IncludedGroupsCount != null ) {
            this.IncludedGroupsCount = IncludedGroupsCount;
        }
        if ( LastUpdatedDate != null ) {
            this.LastUpdatedDate = LastUpdatedDate;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( PolicyRulesCount != null ) {
            this.PolicyRulesCount = PolicyRulesCount;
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
        //      C# -> OktaPolicyType? PolicyType
        // GraphQL -> policyType: OktaPolicyType! (enum)
        if (this.PolicyType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyType\n" ;
            } else {
                s += ind + "policyType\n" ;
            }
        }
        //      C# -> OktaPolicyStatus? Status
        // GraphQL -> status: OktaPolicyStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int (scalar)
        if (this.ApplicationsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "applicationsCount\n" ;
            } else {
                s += ind + "applicationsCount\n" ;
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
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Int32? IncludedGroupsCount
        // GraphQL -> includedGroupsCount: Int (scalar)
        if (this.IncludedGroupsCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "includedGroupsCount\n" ;
            } else {
                s += ind + "includedGroupsCount\n" ;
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
        //      C# -> System.Int32? PolicyRulesCount
        // GraphQL -> policyRulesCount: Int! (scalar)
        if (this.PolicyRulesCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyRulesCount\n" ;
            } else {
                s += ind + "policyRulesCount\n" ;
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
        //      C# -> OktaPolicyType? PolicyType
        // GraphQL -> policyType: OktaPolicyType! (enum)
        if (ec.Includes("policyType",true))
        {
            if(this.PolicyType == null) {

                this.PolicyType = new OktaPolicyType();

            } else {


            }
        }
        else if (this.PolicyType != null && ec.Excludes("policyType",true))
        {
            this.PolicyType = null;
        }
        //      C# -> OktaPolicyStatus? Status
        // GraphQL -> status: OktaPolicyStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaPolicyStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.Int32? ApplicationsCount
        // GraphQL -> applicationsCount: Int (scalar)
        if (ec.Includes("applicationsCount",true))
        {
            if(this.ApplicationsCount == null) {

                this.ApplicationsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ApplicationsCount != null && ec.Excludes("applicationsCount",true))
        {
            this.ApplicationsCount = null;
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
        //      C# -> System.Int32? IncludedGroupsCount
        // GraphQL -> includedGroupsCount: Int (scalar)
        if (ec.Includes("includedGroupsCount",true))
        {
            if(this.IncludedGroupsCount == null) {

                this.IncludedGroupsCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.IncludedGroupsCount != null && ec.Excludes("includedGroupsCount",true))
        {
            this.IncludedGroupsCount = null;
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
        //      C# -> System.Int32? PolicyRulesCount
        // GraphQL -> policyRulesCount: Int! (scalar)
        if (ec.Includes("policyRulesCount",true))
        {
            if(this.PolicyRulesCount == null) {

                this.PolicyRulesCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.PolicyRulesCount != null && ec.Excludes("policyRulesCount",true))
        {
            this.PolicyRulesCount = null;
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

    } // class OktaPolicy
    
    #endregion

    public static class ListOktaPolicyExtensions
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
            this List<OktaPolicy> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaPolicy> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaPolicy> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaPolicy());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaPolicy> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types