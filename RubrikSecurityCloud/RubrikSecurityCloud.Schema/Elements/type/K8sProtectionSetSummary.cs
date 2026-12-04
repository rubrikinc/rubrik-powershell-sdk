// K8sProtectionSetSummary.cs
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
    #region K8sProtectionSetSummary
    public class K8sProtectionSetSummary: BaseType
    {
        #region members

        //      C# -> System.String? Definition
        // GraphQL -> definition: String! (scalar)
        [JsonProperty("definition")]
        public System.String? Definition { get; set; }

        //      C# -> List<System.String>? HookConfigs
        // GraphQL -> hookConfigs: [String!]! (scalar)
        [JsonProperty("hookConfigs")]
        public List<System.String>? HookConfigs { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsArchived
        // GraphQL -> isArchived: Boolean (scalar)
        [JsonProperty("isArchived")]
        public System.Boolean? IsArchived { get; set; }

        //      C# -> System.String? KubernetesClusterUuid
        // GraphQL -> kubernetesClusterUuid: String! (scalar)
        [JsonProperty("kubernetesClusterUuid")]
        public System.String? KubernetesClusterUuid { get; set; }

        //      C# -> System.String? KubernetesNamespace
        // GraphQL -> kubernetesNamespace: String (scalar)
        [JsonProperty("kubernetesNamespace")]
        public System.String? KubernetesNamespace { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> List<System.String>? NamespaceExcludePatterns
        // GraphQL -> namespaceExcludePatterns: [String!]! (scalar)
        [JsonProperty("namespaceExcludePatterns")]
        public List<System.String>? NamespaceExcludePatterns { get; set; }

        //      C# -> List<System.String>? NamespaceIncludePatterns
        // GraphQL -> namespaceIncludePatterns: [String!]! (scalar)
        [JsonProperty("namespaceIncludePatterns")]
        public List<System.String>? NamespaceIncludePatterns { get; set; }

        //      C# -> System.String? RsType
        // GraphQL -> rsType: String! (scalar)
        [JsonProperty("rsType")]
        public System.String? RsType { get; set; }

        //      C# -> List<CustomResourceDependency>? CustomResourceDependencies
        // GraphQL -> customResourceDependencies: [CustomResourceDependency!]! (type)
        [JsonProperty("customResourceDependencies")]
        public List<CustomResourceDependency>? CustomResourceDependencies { get; set; }

        //      C# -> CdmLabelSelector? LabelSelector
        // GraphQL -> labelSelector: CdmLabelSelector (type)
        [JsonProperty("labelSelector")]
        public CdmLabelSelector? LabelSelector { get; set; }

        //      C# -> SlaProtection? SlaProtection
        // GraphQL -> slaProtection: SlaProtection (type)
        [JsonProperty("slaProtection")]
        public SlaProtection? SlaProtection { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "K8sProtectionSetSummary";
    }

    public K8sProtectionSetSummary Set(
        System.String? Definition = null,
        List<System.String>? HookConfigs = null,
        System.String? Id = null,
        System.Boolean? IsArchived = null,
        System.String? KubernetesClusterUuid = null,
        System.String? KubernetesNamespace = null,
        System.String? Name = null,
        List<System.String>? NamespaceExcludePatterns = null,
        List<System.String>? NamespaceIncludePatterns = null,
        System.String? RsType = null,
        List<CustomResourceDependency>? CustomResourceDependencies = null,
        CdmLabelSelector? LabelSelector = null,
        SlaProtection? SlaProtection = null
    ) 
    {
        if ( Definition != null ) {
            this.Definition = Definition;
        }
        if ( HookConfigs != null ) {
            this.HookConfigs = HookConfigs;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsArchived != null ) {
            this.IsArchived = IsArchived;
        }
        if ( KubernetesClusterUuid != null ) {
            this.KubernetesClusterUuid = KubernetesClusterUuid;
        }
        if ( KubernetesNamespace != null ) {
            this.KubernetesNamespace = KubernetesNamespace;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( NamespaceExcludePatterns != null ) {
            this.NamespaceExcludePatterns = NamespaceExcludePatterns;
        }
        if ( NamespaceIncludePatterns != null ) {
            this.NamespaceIncludePatterns = NamespaceIncludePatterns;
        }
        if ( RsType != null ) {
            this.RsType = RsType;
        }
        if ( CustomResourceDependencies != null ) {
            this.CustomResourceDependencies = CustomResourceDependencies;
        }
        if ( LabelSelector != null ) {
            this.LabelSelector = LabelSelector;
        }
        if ( SlaProtection != null ) {
            this.SlaProtection = SlaProtection;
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
        //      C# -> System.String? Definition
        // GraphQL -> definition: String! (scalar)
        if (this.Definition != null) {
            if (conf.Flat) {
                s += conf.Prefix + "definition\n" ;
            } else {
                s += ind + "definition\n" ;
            }
        }
        //      C# -> List<System.String>? HookConfigs
        // GraphQL -> hookConfigs: [String!]! (scalar)
        if (this.HookConfigs != null) {
            if (conf.Flat) {
                s += conf.Prefix + "hookConfigs\n" ;
            } else {
                s += ind + "hookConfigs\n" ;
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
        //      C# -> System.Boolean? IsArchived
        // GraphQL -> isArchived: Boolean (scalar)
        if (this.IsArchived != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isArchived\n" ;
            } else {
                s += ind + "isArchived\n" ;
            }
        }
        //      C# -> System.String? KubernetesClusterUuid
        // GraphQL -> kubernetesClusterUuid: String! (scalar)
        if (this.KubernetesClusterUuid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kubernetesClusterUuid\n" ;
            } else {
                s += ind + "kubernetesClusterUuid\n" ;
            }
        }
        //      C# -> System.String? KubernetesNamespace
        // GraphQL -> kubernetesNamespace: String (scalar)
        if (this.KubernetesNamespace != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kubernetesNamespace\n" ;
            } else {
                s += ind + "kubernetesNamespace\n" ;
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
        //      C# -> List<System.String>? NamespaceExcludePatterns
        // GraphQL -> namespaceExcludePatterns: [String!]! (scalar)
        if (this.NamespaceExcludePatterns != null) {
            if (conf.Flat) {
                s += conf.Prefix + "namespaceExcludePatterns\n" ;
            } else {
                s += ind + "namespaceExcludePatterns\n" ;
            }
        }
        //      C# -> List<System.String>? NamespaceIncludePatterns
        // GraphQL -> namespaceIncludePatterns: [String!]! (scalar)
        if (this.NamespaceIncludePatterns != null) {
            if (conf.Flat) {
                s += conf.Prefix + "namespaceIncludePatterns\n" ;
            } else {
                s += ind + "namespaceIncludePatterns\n" ;
            }
        }
        //      C# -> System.String? RsType
        // GraphQL -> rsType: String! (scalar)
        if (this.RsType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rsType\n" ;
            } else {
                s += ind + "rsType\n" ;
            }
        }
        //      C# -> List<CustomResourceDependency>? CustomResourceDependencies
        // GraphQL -> customResourceDependencies: [CustomResourceDependency!]! (type)
        if (this.CustomResourceDependencies != null) {
            var fspec = this.CustomResourceDependencies.AsFieldSpec(conf.Child("customResourceDependencies"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "customResourceDependencies" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> CdmLabelSelector? LabelSelector
        // GraphQL -> labelSelector: CdmLabelSelector (type)
        if (this.LabelSelector != null) {
            var fspec = this.LabelSelector.AsFieldSpec(conf.Child("labelSelector"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "labelSelector" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> SlaProtection? SlaProtection
        // GraphQL -> slaProtection: SlaProtection (type)
        if (this.SlaProtection != null) {
            var fspec = this.SlaProtection.AsFieldSpec(conf.Child("slaProtection"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "slaProtection" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Definition
        // GraphQL -> definition: String! (scalar)
        if (ec.Includes("definition",true))
        {
            if(this.Definition == null) {

                this.Definition = "FETCH";

            } else {


            }
        }
        else if (this.Definition != null && ec.Excludes("definition",true))
        {
            this.Definition = null;
        }
        //      C# -> List<System.String>? HookConfigs
        // GraphQL -> hookConfigs: [String!]! (scalar)
        if (ec.Includes("hookConfigs",true))
        {
            if(this.HookConfigs == null) {

                this.HookConfigs = new List<System.String>();

            } else {


            }
        }
        else if (this.HookConfigs != null && ec.Excludes("hookConfigs",true))
        {
            this.HookConfigs = null;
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
        //      C# -> System.Boolean? IsArchived
        // GraphQL -> isArchived: Boolean (scalar)
        if (ec.Includes("isArchived",true))
        {
            if(this.IsArchived == null) {

                this.IsArchived = true;

            } else {


            }
        }
        else if (this.IsArchived != null && ec.Excludes("isArchived",true))
        {
            this.IsArchived = null;
        }
        //      C# -> System.String? KubernetesClusterUuid
        // GraphQL -> kubernetesClusterUuid: String! (scalar)
        if (ec.Includes("kubernetesClusterUuid",true))
        {
            if(this.KubernetesClusterUuid == null) {

                this.KubernetesClusterUuid = "FETCH";

            } else {


            }
        }
        else if (this.KubernetesClusterUuid != null && ec.Excludes("kubernetesClusterUuid",true))
        {
            this.KubernetesClusterUuid = null;
        }
        //      C# -> System.String? KubernetesNamespace
        // GraphQL -> kubernetesNamespace: String (scalar)
        if (ec.Includes("kubernetesNamespace",true))
        {
            if(this.KubernetesNamespace == null) {

                this.KubernetesNamespace = "FETCH";

            } else {


            }
        }
        else if (this.KubernetesNamespace != null && ec.Excludes("kubernetesNamespace",true))
        {
            this.KubernetesNamespace = null;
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
        //      C# -> List<System.String>? NamespaceExcludePatterns
        // GraphQL -> namespaceExcludePatterns: [String!]! (scalar)
        if (ec.Includes("namespaceExcludePatterns",true))
        {
            if(this.NamespaceExcludePatterns == null) {

                this.NamespaceExcludePatterns = new List<System.String>();

            } else {


            }
        }
        else if (this.NamespaceExcludePatterns != null && ec.Excludes("namespaceExcludePatterns",true))
        {
            this.NamespaceExcludePatterns = null;
        }
        //      C# -> List<System.String>? NamespaceIncludePatterns
        // GraphQL -> namespaceIncludePatterns: [String!]! (scalar)
        if (ec.Includes("namespaceIncludePatterns",true))
        {
            if(this.NamespaceIncludePatterns == null) {

                this.NamespaceIncludePatterns = new List<System.String>();

            } else {


            }
        }
        else if (this.NamespaceIncludePatterns != null && ec.Excludes("namespaceIncludePatterns",true))
        {
            this.NamespaceIncludePatterns = null;
        }
        //      C# -> System.String? RsType
        // GraphQL -> rsType: String! (scalar)
        if (ec.Includes("rsType",true))
        {
            if(this.RsType == null) {

                this.RsType = "FETCH";

            } else {


            }
        }
        else if (this.RsType != null && ec.Excludes("rsType",true))
        {
            this.RsType = null;
        }
        //      C# -> List<CustomResourceDependency>? CustomResourceDependencies
        // GraphQL -> customResourceDependencies: [CustomResourceDependency!]! (type)
        if (ec.Includes("customResourceDependencies",false))
        {
            if(this.CustomResourceDependencies == null) {

                this.CustomResourceDependencies = new List<CustomResourceDependency>();
                this.CustomResourceDependencies.ApplyExploratoryFieldSpec(ec.NewChild("customResourceDependencies"));

            } else {

                this.CustomResourceDependencies.ApplyExploratoryFieldSpec(ec.NewChild("customResourceDependencies"));

            }
        }
        else if (this.CustomResourceDependencies != null && ec.Excludes("customResourceDependencies",false))
        {
            this.CustomResourceDependencies = null;
        }
        //      C# -> CdmLabelSelector? LabelSelector
        // GraphQL -> labelSelector: CdmLabelSelector (type)
        if (ec.Includes("labelSelector",false))
        {
            if(this.LabelSelector == null) {

                this.LabelSelector = new CdmLabelSelector();
                this.LabelSelector.ApplyExploratoryFieldSpec(ec.NewChild("labelSelector"));

            } else {

                this.LabelSelector.ApplyExploratoryFieldSpec(ec.NewChild("labelSelector"));

            }
        }
        else if (this.LabelSelector != null && ec.Excludes("labelSelector",false))
        {
            this.LabelSelector = null;
        }
        //      C# -> SlaProtection? SlaProtection
        // GraphQL -> slaProtection: SlaProtection (type)
        if (ec.Includes("slaProtection",false))
        {
            if(this.SlaProtection == null) {

                this.SlaProtection = new SlaProtection();
                this.SlaProtection.ApplyExploratoryFieldSpec(ec.NewChild("slaProtection"));

            } else {

                this.SlaProtection.ApplyExploratoryFieldSpec(ec.NewChild("slaProtection"));

            }
        }
        else if (this.SlaProtection != null && ec.Excludes("slaProtection",false))
        {
            this.SlaProtection = null;
        }
    }


    #endregion

    } // class K8sProtectionSetSummary
    
    #endregion

    public static class ListK8sProtectionSetSummaryExtensions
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
            this List<K8sProtectionSetSummary> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<K8sProtectionSetSummary> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<K8sProtectionSetSummary> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new K8sProtectionSetSummary());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<K8sProtectionSetSummary> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types