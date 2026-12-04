// OpenstackDeploymentProjectStandbyTotal.cs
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
    #region OpenstackDeploymentProjectStandbyTotal
    public class OpenstackDeploymentProjectStandbyTotal: BaseType
    {
        #region members

        //      C# -> List<System.String>? ContributingPolicyIds
        // GraphQL -> contributingPolicyIds: [String!]! (scalar)
        [JsonProperty("contributingPolicyIds")]
        public List<System.String>? ContributingPolicyIds { get; set; }

        //      C# -> List<System.String>? ContributingProjectIds
        // GraphQL -> contributingProjectIds: [String!]! (scalar)
        [JsonProperty("contributingProjectIds")]
        public List<System.String>? ContributingProjectIds { get; set; }

        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String! (scalar)
        [JsonProperty("deploymentProjectId")]
        public System.String? DeploymentProjectId { get; set; }

        //      C# -> System.Int32? StandbyTotal
        // GraphQL -> standbyTotal: Int! (scalar)
        [JsonProperty("standbyTotal")]
        public System.Int32? StandbyTotal { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OpenstackDeploymentProjectStandbyTotal";
    }

    public OpenstackDeploymentProjectStandbyTotal Set(
        List<System.String>? ContributingPolicyIds = null,
        List<System.String>? ContributingProjectIds = null,
        System.String? DeploymentProjectId = null,
        System.Int32? StandbyTotal = null
    ) 
    {
        if ( ContributingPolicyIds != null ) {
            this.ContributingPolicyIds = ContributingPolicyIds;
        }
        if ( ContributingProjectIds != null ) {
            this.ContributingProjectIds = ContributingProjectIds;
        }
        if ( DeploymentProjectId != null ) {
            this.DeploymentProjectId = DeploymentProjectId;
        }
        if ( StandbyTotal != null ) {
            this.StandbyTotal = StandbyTotal;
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
        //      C# -> List<System.String>? ContributingPolicyIds
        // GraphQL -> contributingPolicyIds: [String!]! (scalar)
        if (this.ContributingPolicyIds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "contributingPolicyIds\n" ;
            } else {
                s += ind + "contributingPolicyIds\n" ;
            }
        }
        //      C# -> List<System.String>? ContributingProjectIds
        // GraphQL -> contributingProjectIds: [String!]! (scalar)
        if (this.ContributingProjectIds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "contributingProjectIds\n" ;
            } else {
                s += ind + "contributingProjectIds\n" ;
            }
        }
        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String! (scalar)
        if (this.DeploymentProjectId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deploymentProjectId\n" ;
            } else {
                s += ind + "deploymentProjectId\n" ;
            }
        }
        //      C# -> System.Int32? StandbyTotal
        // GraphQL -> standbyTotal: Int! (scalar)
        if (this.StandbyTotal != null) {
            if (conf.Flat) {
                s += conf.Prefix + "standbyTotal\n" ;
            } else {
                s += ind + "standbyTotal\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<System.String>? ContributingPolicyIds
        // GraphQL -> contributingPolicyIds: [String!]! (scalar)
        if (ec.Includes("contributingPolicyIds",true))
        {
            if(this.ContributingPolicyIds == null) {

                this.ContributingPolicyIds = new List<System.String>();

            } else {


            }
        }
        else if (this.ContributingPolicyIds != null && ec.Excludes("contributingPolicyIds",true))
        {
            this.ContributingPolicyIds = null;
        }
        //      C# -> List<System.String>? ContributingProjectIds
        // GraphQL -> contributingProjectIds: [String!]! (scalar)
        if (ec.Includes("contributingProjectIds",true))
        {
            if(this.ContributingProjectIds == null) {

                this.ContributingProjectIds = new List<System.String>();

            } else {


            }
        }
        else if (this.ContributingProjectIds != null && ec.Excludes("contributingProjectIds",true))
        {
            this.ContributingProjectIds = null;
        }
        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String! (scalar)
        if (ec.Includes("deploymentProjectId",true))
        {
            if(this.DeploymentProjectId == null) {

                this.DeploymentProjectId = "FETCH";

            } else {


            }
        }
        else if (this.DeploymentProjectId != null && ec.Excludes("deploymentProjectId",true))
        {
            this.DeploymentProjectId = null;
        }
        //      C# -> System.Int32? StandbyTotal
        // GraphQL -> standbyTotal: Int! (scalar)
        if (ec.Includes("standbyTotal",true))
        {
            if(this.StandbyTotal == null) {

                this.StandbyTotal = Int32.MinValue;

            } else {


            }
        }
        else if (this.StandbyTotal != null && ec.Excludes("standbyTotal",true))
        {
            this.StandbyTotal = null;
        }
    }


    #endregion

    } // class OpenstackDeploymentProjectStandbyTotal
    
    #endregion

    public static class ListOpenstackDeploymentProjectStandbyTotalExtensions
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
            this List<OpenstackDeploymentProjectStandbyTotal> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OpenstackDeploymentProjectStandbyTotal> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OpenstackDeploymentProjectStandbyTotal> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OpenstackDeploymentProjectStandbyTotal());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OpenstackDeploymentProjectStandbyTotal> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types