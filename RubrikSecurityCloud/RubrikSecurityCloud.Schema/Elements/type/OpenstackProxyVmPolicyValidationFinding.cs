// OpenstackProxyVmPolicyValidationFinding.cs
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
    #region OpenstackProxyVmPolicyValidationFinding
    public class OpenstackProxyVmPolicyValidationFinding: BaseType
    {
        #region members

        //      C# -> OpenstackProxyVmPolicyValidationFindingAttribute? Attribute
        // GraphQL -> attribute: OpenstackProxyVmPolicyValidationFindingAttribute! (enum)
        [JsonProperty("attribute")]
        public OpenstackProxyVmPolicyValidationFindingAttribute? Attribute { get; set; }

        //      C# -> OpenstackProxyVmPolicyValidationFindingStatus? Status
        // GraphQL -> status: OpenstackProxyVmPolicyValidationFindingStatus! (enum)
        [JsonProperty("status")]
        public OpenstackProxyVmPolicyValidationFindingStatus? Status { get; set; }

        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String (scalar)
        [JsonProperty("deploymentProjectId")]
        public System.String? DeploymentProjectId { get; set; }

        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        [JsonProperty("message")]
        public System.String? Message { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OpenstackProxyVmPolicyValidationFinding";
    }

    public OpenstackProxyVmPolicyValidationFinding Set(
        OpenstackProxyVmPolicyValidationFindingAttribute? Attribute = null,
        OpenstackProxyVmPolicyValidationFindingStatus? Status = null,
        System.String? DeploymentProjectId = null,
        System.String? Message = null
    ) 
    {
        if ( Attribute != null ) {
            this.Attribute = Attribute;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( DeploymentProjectId != null ) {
            this.DeploymentProjectId = DeploymentProjectId;
        }
        if ( Message != null ) {
            this.Message = Message;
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
        //      C# -> OpenstackProxyVmPolicyValidationFindingAttribute? Attribute
        // GraphQL -> attribute: OpenstackProxyVmPolicyValidationFindingAttribute! (enum)
        if (this.Attribute != null) {
            if (conf.Flat) {
                s += conf.Prefix + "attribute\n" ;
            } else {
                s += ind + "attribute\n" ;
            }
        }
        //      C# -> OpenstackProxyVmPolicyValidationFindingStatus? Status
        // GraphQL -> status: OpenstackProxyVmPolicyValidationFindingStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String (scalar)
        if (this.DeploymentProjectId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deploymentProjectId\n" ;
            } else {
                s += ind + "deploymentProjectId\n" ;
            }
        }
        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        if (this.Message != null) {
            if (conf.Flat) {
                s += conf.Prefix + "message\n" ;
            } else {
                s += ind + "message\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OpenstackProxyVmPolicyValidationFindingAttribute? Attribute
        // GraphQL -> attribute: OpenstackProxyVmPolicyValidationFindingAttribute! (enum)
        if (ec.Includes("attribute",true))
        {
            if(this.Attribute == null) {

                this.Attribute = new OpenstackProxyVmPolicyValidationFindingAttribute();

            } else {


            }
        }
        else if (this.Attribute != null && ec.Excludes("attribute",true))
        {
            this.Attribute = null;
        }
        //      C# -> OpenstackProxyVmPolicyValidationFindingStatus? Status
        // GraphQL -> status: OpenstackProxyVmPolicyValidationFindingStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OpenstackProxyVmPolicyValidationFindingStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String (scalar)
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
        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        if (ec.Includes("message",true))
        {
            if(this.Message == null) {

                this.Message = "FETCH";

            } else {


            }
        }
        else if (this.Message != null && ec.Excludes("message",true))
        {
            this.Message = null;
        }
    }


    #endregion

    } // class OpenstackProxyVmPolicyValidationFinding
    
    #endregion

    public static class ListOpenstackProxyVmPolicyValidationFindingExtensions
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
            this List<OpenstackProxyVmPolicyValidationFinding> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OpenstackProxyVmPolicyValidationFinding> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OpenstackProxyVmPolicyValidationFinding> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OpenstackProxyVmPolicyValidationFinding());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OpenstackProxyVmPolicyValidationFinding> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types