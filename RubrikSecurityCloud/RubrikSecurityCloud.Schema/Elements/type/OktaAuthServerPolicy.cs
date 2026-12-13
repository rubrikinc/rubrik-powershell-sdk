// OktaAuthServerPolicy.cs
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
    #region OktaAuthServerPolicy
    public class OktaAuthServerPolicy: BaseType
    {
        #region members

        //      C# -> OktaAuthServerPolicyStatus? Status
        // GraphQL -> status: OktaAuthServerPolicyStatus! (enum)
        [JsonProperty("status")]
        public OktaAuthServerPolicyStatus? Status { get; set; }

        //      C# -> System.Int32? ApplicationCount
        // GraphQL -> applicationCount: Int! (scalar)
        [JsonProperty("applicationCount")]
        public System.Int32? ApplicationCount { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsPolicyAssignedToAllApplications
        // GraphQL -> isPolicyAssignedToAllApplications: Boolean! (scalar)
        [JsonProperty("isPolicyAssignedToAllApplications")]
        public System.Boolean? IsPolicyAssignedToAllApplications { get; set; }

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
        return "OktaAuthServerPolicy";
    }

    public OktaAuthServerPolicy Set(
        OktaAuthServerPolicyStatus? Status = null,
        System.Int32? ApplicationCount = null,
        System.String? Description = null,
        System.String? Id = null,
        System.Boolean? IsPolicyAssignedToAllApplications = null,
        System.String? Name = null,
        System.Int32? PolicyRulesCount = null,
        System.Int32? Priority = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ApplicationCount != null ) {
            this.ApplicationCount = ApplicationCount;
        }
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsPolicyAssignedToAllApplications != null ) {
            this.IsPolicyAssignedToAllApplications = IsPolicyAssignedToAllApplications;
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
        //      C# -> OktaAuthServerPolicyStatus? Status
        // GraphQL -> status: OktaAuthServerPolicyStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.Int32? ApplicationCount
        // GraphQL -> applicationCount: Int! (scalar)
        if (this.ApplicationCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "applicationCount\n" ;
            } else {
                s += ind + "applicationCount\n" ;
            }
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (this.Description != null) {
            if (conf.Flat) {
                s += conf.Prefix + "description\n" ;
            } else {
                s += ind + "description\n" ;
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
        //      C# -> System.Boolean? IsPolicyAssignedToAllApplications
        // GraphQL -> isPolicyAssignedToAllApplications: Boolean! (scalar)
        if (this.IsPolicyAssignedToAllApplications != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isPolicyAssignedToAllApplications\n" ;
            } else {
                s += ind + "isPolicyAssignedToAllApplications\n" ;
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
        //      C# -> OktaAuthServerPolicyStatus? Status
        // GraphQL -> status: OktaAuthServerPolicyStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaAuthServerPolicyStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.Int32? ApplicationCount
        // GraphQL -> applicationCount: Int! (scalar)
        if (ec.Includes("applicationCount",true))
        {
            if(this.ApplicationCount == null) {

                this.ApplicationCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ApplicationCount != null && ec.Excludes("applicationCount",true))
        {
            this.ApplicationCount = null;
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (ec.Includes("description",true))
        {
            if(this.Description == null) {

                this.Description = "FETCH";

            } else {


            }
        }
        else if (this.Description != null && ec.Excludes("description",true))
        {
            this.Description = null;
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
        //      C# -> System.Boolean? IsPolicyAssignedToAllApplications
        // GraphQL -> isPolicyAssignedToAllApplications: Boolean! (scalar)
        if (ec.Includes("isPolicyAssignedToAllApplications",true))
        {
            if(this.IsPolicyAssignedToAllApplications == null) {

                this.IsPolicyAssignedToAllApplications = true;

            } else {


            }
        }
        else if (this.IsPolicyAssignedToAllApplications != null && ec.Excludes("isPolicyAssignedToAllApplications",true))
        {
            this.IsPolicyAssignedToAllApplications = null;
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

    } // class OktaAuthServerPolicy
    
    #endregion

    public static class ListOktaAuthServerPolicyExtensions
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
            this List<OktaAuthServerPolicy> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaAuthServerPolicy> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaAuthServerPolicy> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaAuthServerPolicy());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaAuthServerPolicy> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types