// OpenstackProxyVmPolicy.cs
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
    #region OpenstackProxyVmPolicy
    public class OpenstackProxyVmPolicy: BaseType
    {
        #region members

        //      C# -> OpenstackProxyVmPolicyBootMethod? BootMethod
        // GraphQL -> bootMethod: OpenstackProxyVmPolicyBootMethod (enum)
        [JsonProperty("bootMethod")]
        public OpenstackProxyVmPolicyBootMethod? BootMethod { get; set; }

        //      C# -> OpenstackProxyVmPolicyDeploymentProjectMode? DeploymentProjectMode
        // GraphQL -> deploymentProjectMode: OpenstackProxyVmPolicyDeploymentProjectMode (enum)
        [JsonProperty("deploymentProjectMode")]
        public OpenstackProxyVmPolicyDeploymentProjectMode? DeploymentProjectMode { get; set; }

        //      C# -> OpenstackProxyVmPolicyPostOperationAction? PostOperationAction
        // GraphQL -> postOperationAction: OpenstackProxyVmPolicyPostOperationAction (enum)
        [JsonProperty("postOperationAction")]
        public OpenstackProxyVmPolicyPostOperationAction? PostOperationAction { get; set; }

        //      C# -> System.String? DeploymentProjectId
        // GraphQL -> deploymentProjectId: String (scalar)
        [JsonProperty("deploymentProjectId")]
        public System.String? DeploymentProjectId { get; set; }

        //      C# -> System.String? FlavorId
        // GraphQL -> flavorId: String (scalar)
        [JsonProperty("flavorId")]
        public System.String? FlavorId { get; set; }

        //      C# -> System.Int32? GovernedVmCount
        // GraphQL -> governedVmCount: Int (scalar)
        [JsonProperty("governedVmCount")]
        public System.Int32? GovernedVmCount { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsSharedAcrossJobTypes
        // GraphQL -> isSharedAcrossJobTypes: Boolean (scalar)
        [JsonProperty("isSharedAcrossJobTypes")]
        public System.Boolean? IsSharedAcrossJobTypes { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? OpenstackEnvironmentId
        // GraphQL -> openstackEnvironmentId: String! (scalar)
        [JsonProperty("openstackEnvironmentId")]
        public System.String? OpenstackEnvironmentId { get; set; }

        //      C# -> System.Int32? StandbyCount
        // GraphQL -> standbyCount: Int (scalar)
        [JsonProperty("standbyCount")]
        public System.Int32? StandbyCount { get; set; }

        //      C# -> System.String? VolumeTypeId
        // GraphQL -> volumeTypeId: String (scalar)
        [JsonProperty("volumeTypeId")]
        public System.String? VolumeTypeId { get; set; }

        //      C# -> OpenstackProxyVmPolicyValidationReport? Validation
        // GraphQL -> validation: OpenstackProxyVmPolicyValidationReport (type)
        [JsonProperty("validation")]
        public OpenstackProxyVmPolicyValidationReport? Validation { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OpenstackProxyVmPolicy";
    }

    public OpenstackProxyVmPolicy Set(
        OpenstackProxyVmPolicyBootMethod? BootMethod = null,
        OpenstackProxyVmPolicyDeploymentProjectMode? DeploymentProjectMode = null,
        OpenstackProxyVmPolicyPostOperationAction? PostOperationAction = null,
        System.String? DeploymentProjectId = null,
        System.String? FlavorId = null,
        System.Int32? GovernedVmCount = null,
        System.String? Id = null,
        System.Boolean? IsSharedAcrossJobTypes = null,
        System.String? Name = null,
        System.String? OpenstackEnvironmentId = null,
        System.Int32? StandbyCount = null,
        System.String? VolumeTypeId = null,
        OpenstackProxyVmPolicyValidationReport? Validation = null
    ) 
    {
        if ( BootMethod != null ) {
            this.BootMethod = BootMethod;
        }
        if ( DeploymentProjectMode != null ) {
            this.DeploymentProjectMode = DeploymentProjectMode;
        }
        if ( PostOperationAction != null ) {
            this.PostOperationAction = PostOperationAction;
        }
        if ( DeploymentProjectId != null ) {
            this.DeploymentProjectId = DeploymentProjectId;
        }
        if ( FlavorId != null ) {
            this.FlavorId = FlavorId;
        }
        if ( GovernedVmCount != null ) {
            this.GovernedVmCount = GovernedVmCount;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsSharedAcrossJobTypes != null ) {
            this.IsSharedAcrossJobTypes = IsSharedAcrossJobTypes;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( OpenstackEnvironmentId != null ) {
            this.OpenstackEnvironmentId = OpenstackEnvironmentId;
        }
        if ( StandbyCount != null ) {
            this.StandbyCount = StandbyCount;
        }
        if ( VolumeTypeId != null ) {
            this.VolumeTypeId = VolumeTypeId;
        }
        if ( Validation != null ) {
            this.Validation = Validation;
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
        //      C# -> OpenstackProxyVmPolicyBootMethod? BootMethod
        // GraphQL -> bootMethod: OpenstackProxyVmPolicyBootMethod (enum)
        if (this.BootMethod != null) {
            if (conf.Flat) {
                s += conf.Prefix + "bootMethod\n" ;
            } else {
                s += ind + "bootMethod\n" ;
            }
        }
        //      C# -> OpenstackProxyVmPolicyDeploymentProjectMode? DeploymentProjectMode
        // GraphQL -> deploymentProjectMode: OpenstackProxyVmPolicyDeploymentProjectMode (enum)
        if (this.DeploymentProjectMode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deploymentProjectMode\n" ;
            } else {
                s += ind + "deploymentProjectMode\n" ;
            }
        }
        //      C# -> OpenstackProxyVmPolicyPostOperationAction? PostOperationAction
        // GraphQL -> postOperationAction: OpenstackProxyVmPolicyPostOperationAction (enum)
        if (this.PostOperationAction != null) {
            if (conf.Flat) {
                s += conf.Prefix + "postOperationAction\n" ;
            } else {
                s += ind + "postOperationAction\n" ;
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
        //      C# -> System.String? FlavorId
        // GraphQL -> flavorId: String (scalar)
        if (this.FlavorId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "flavorId\n" ;
            } else {
                s += ind + "flavorId\n" ;
            }
        }
        //      C# -> System.Int32? GovernedVmCount
        // GraphQL -> governedVmCount: Int (scalar)
        if (this.GovernedVmCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "governedVmCount\n" ;
            } else {
                s += ind + "governedVmCount\n" ;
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
        //      C# -> System.Boolean? IsSharedAcrossJobTypes
        // GraphQL -> isSharedAcrossJobTypes: Boolean (scalar)
        if (this.IsSharedAcrossJobTypes != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isSharedAcrossJobTypes\n" ;
            } else {
                s += ind + "isSharedAcrossJobTypes\n" ;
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
        //      C# -> System.String? OpenstackEnvironmentId
        // GraphQL -> openstackEnvironmentId: String! (scalar)
        if (this.OpenstackEnvironmentId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "openstackEnvironmentId\n" ;
            } else {
                s += ind + "openstackEnvironmentId\n" ;
            }
        }
        //      C# -> System.Int32? StandbyCount
        // GraphQL -> standbyCount: Int (scalar)
        if (this.StandbyCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "standbyCount\n" ;
            } else {
                s += ind + "standbyCount\n" ;
            }
        }
        //      C# -> System.String? VolumeTypeId
        // GraphQL -> volumeTypeId: String (scalar)
        if (this.VolumeTypeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "volumeTypeId\n" ;
            } else {
                s += ind + "volumeTypeId\n" ;
            }
        }
        //      C# -> OpenstackProxyVmPolicyValidationReport? Validation
        // GraphQL -> validation: OpenstackProxyVmPolicyValidationReport (type)
        if (this.Validation != null) {
            var fspec = this.Validation.AsFieldSpec(conf.Child("validation"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "validation" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OpenstackProxyVmPolicyBootMethod? BootMethod
        // GraphQL -> bootMethod: OpenstackProxyVmPolicyBootMethod (enum)
        if (ec.Includes("bootMethod",true))
        {
            if(this.BootMethod == null) {

                this.BootMethod = new OpenstackProxyVmPolicyBootMethod();

            } else {


            }
        }
        else if (this.BootMethod != null && ec.Excludes("bootMethod",true))
        {
            this.BootMethod = null;
        }
        //      C# -> OpenstackProxyVmPolicyDeploymentProjectMode? DeploymentProjectMode
        // GraphQL -> deploymentProjectMode: OpenstackProxyVmPolicyDeploymentProjectMode (enum)
        if (ec.Includes("deploymentProjectMode",true))
        {
            if(this.DeploymentProjectMode == null) {

                this.DeploymentProjectMode = new OpenstackProxyVmPolicyDeploymentProjectMode();

            } else {


            }
        }
        else if (this.DeploymentProjectMode != null && ec.Excludes("deploymentProjectMode",true))
        {
            this.DeploymentProjectMode = null;
        }
        //      C# -> OpenstackProxyVmPolicyPostOperationAction? PostOperationAction
        // GraphQL -> postOperationAction: OpenstackProxyVmPolicyPostOperationAction (enum)
        if (ec.Includes("postOperationAction",true))
        {
            if(this.PostOperationAction == null) {

                this.PostOperationAction = new OpenstackProxyVmPolicyPostOperationAction();

            } else {


            }
        }
        else if (this.PostOperationAction != null && ec.Excludes("postOperationAction",true))
        {
            this.PostOperationAction = null;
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
        //      C# -> System.String? FlavorId
        // GraphQL -> flavorId: String (scalar)
        if (ec.Includes("flavorId",true))
        {
            if(this.FlavorId == null) {

                this.FlavorId = "FETCH";

            } else {


            }
        }
        else if (this.FlavorId != null && ec.Excludes("flavorId",true))
        {
            this.FlavorId = null;
        }
        //      C# -> System.Int32? GovernedVmCount
        // GraphQL -> governedVmCount: Int (scalar)
        if (ec.Includes("governedVmCount",true))
        {
            if(this.GovernedVmCount == null) {

                this.GovernedVmCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.GovernedVmCount != null && ec.Excludes("governedVmCount",true))
        {
            this.GovernedVmCount = null;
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
        //      C# -> System.Boolean? IsSharedAcrossJobTypes
        // GraphQL -> isSharedAcrossJobTypes: Boolean (scalar)
        if (ec.Includes("isSharedAcrossJobTypes",true))
        {
            if(this.IsSharedAcrossJobTypes == null) {

                this.IsSharedAcrossJobTypes = true;

            } else {


            }
        }
        else if (this.IsSharedAcrossJobTypes != null && ec.Excludes("isSharedAcrossJobTypes",true))
        {
            this.IsSharedAcrossJobTypes = null;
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
        //      C# -> System.String? OpenstackEnvironmentId
        // GraphQL -> openstackEnvironmentId: String! (scalar)
        if (ec.Includes("openstackEnvironmentId",true))
        {
            if(this.OpenstackEnvironmentId == null) {

                this.OpenstackEnvironmentId = "FETCH";

            } else {


            }
        }
        else if (this.OpenstackEnvironmentId != null && ec.Excludes("openstackEnvironmentId",true))
        {
            this.OpenstackEnvironmentId = null;
        }
        //      C# -> System.Int32? StandbyCount
        // GraphQL -> standbyCount: Int (scalar)
        if (ec.Includes("standbyCount",true))
        {
            if(this.StandbyCount == null) {

                this.StandbyCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.StandbyCount != null && ec.Excludes("standbyCount",true))
        {
            this.StandbyCount = null;
        }
        //      C# -> System.String? VolumeTypeId
        // GraphQL -> volumeTypeId: String (scalar)
        if (ec.Includes("volumeTypeId",true))
        {
            if(this.VolumeTypeId == null) {

                this.VolumeTypeId = "FETCH";

            } else {


            }
        }
        else if (this.VolumeTypeId != null && ec.Excludes("volumeTypeId",true))
        {
            this.VolumeTypeId = null;
        }
        //      C# -> OpenstackProxyVmPolicyValidationReport? Validation
        // GraphQL -> validation: OpenstackProxyVmPolicyValidationReport (type)
        if (ec.Includes("validation",false))
        {
            if(this.Validation == null) {

                this.Validation = new OpenstackProxyVmPolicyValidationReport();
                this.Validation.ApplyExploratoryFieldSpec(ec.NewChild("validation"));

            } else {

                this.Validation.ApplyExploratoryFieldSpec(ec.NewChild("validation"));

            }
        }
        else if (this.Validation != null && ec.Excludes("validation",false))
        {
            this.Validation = null;
        }
    }


    #endregion

    } // class OpenstackProxyVmPolicy
    
    #endregion

    public static class ListOpenstackProxyVmPolicyExtensions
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
            this List<OpenstackProxyVmPolicy> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OpenstackProxyVmPolicy> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OpenstackProxyVmPolicy> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OpenstackProxyVmPolicy());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OpenstackProxyVmPolicy> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types