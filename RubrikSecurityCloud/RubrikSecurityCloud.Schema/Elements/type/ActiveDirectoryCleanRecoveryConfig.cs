// ActiveDirectoryCleanRecoveryConfig.cs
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
    #region ActiveDirectoryCleanRecoveryConfig
    public class ActiveDirectoryCleanRecoveryConfig: BaseType
    {
        #region members

        //      C# -> ActiveDirectoryDomainController? PreferredDomainController
        // GraphQL -> preferredDomainController: ActiveDirectoryDomainController (type)
        [JsonProperty("preferredDomainController")]
        public ActiveDirectoryDomainController? PreferredDomainController { get; set; }

        //      C# -> ActiveDirectoryDomainController? PreferredReplicatedDomainControllerObject
        // GraphQL -> preferredReplicatedDomainControllerObject: ActiveDirectoryDomainController (type)
        [JsonProperty("preferredReplicatedDomainControllerObject")]
        public ActiveDirectoryDomainController? PreferredReplicatedDomainControllerObject { get; set; }

        //      C# -> CdmSnapshot? PreferredSnapshot
        // GraphQL -> preferredSnapshot: CdmSnapshot (type)
        [JsonProperty("preferredSnapshot")]
        public CdmSnapshot? PreferredSnapshot { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectoryCleanRecoveryConfig";
    }

    public ActiveDirectoryCleanRecoveryConfig Set(
        ActiveDirectoryDomainController? PreferredDomainController = null,
        ActiveDirectoryDomainController? PreferredReplicatedDomainControllerObject = null,
        CdmSnapshot? PreferredSnapshot = null
    ) 
    {
        if ( PreferredDomainController != null ) {
            this.PreferredDomainController = PreferredDomainController;
        }
        if ( PreferredReplicatedDomainControllerObject != null ) {
            this.PreferredReplicatedDomainControllerObject = PreferredReplicatedDomainControllerObject;
        }
        if ( PreferredSnapshot != null ) {
            this.PreferredSnapshot = PreferredSnapshot;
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
        //      C# -> ActiveDirectoryDomainController? PreferredDomainController
        // GraphQL -> preferredDomainController: ActiveDirectoryDomainController (type)
        if (this.PreferredDomainController != null) {
            var fspec = this.PreferredDomainController.AsFieldSpec(conf.Child("preferredDomainController"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "preferredDomainController" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ActiveDirectoryDomainController? PreferredReplicatedDomainControllerObject
        // GraphQL -> preferredReplicatedDomainControllerObject: ActiveDirectoryDomainController (type)
        if (this.PreferredReplicatedDomainControllerObject != null) {
            var fspec = this.PreferredReplicatedDomainControllerObject.AsFieldSpec(conf.Child("preferredReplicatedDomainControllerObject"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "preferredReplicatedDomainControllerObject" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> CdmSnapshot? PreferredSnapshot
        // GraphQL -> preferredSnapshot: CdmSnapshot (type)
        if (this.PreferredSnapshot != null) {
            var fspec = this.PreferredSnapshot.AsFieldSpec(conf.Child("preferredSnapshot"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "preferredSnapshot" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ActiveDirectoryDomainController? PreferredDomainController
        // GraphQL -> preferredDomainController: ActiveDirectoryDomainController (type)
        if (ec.Includes("preferredDomainController",false))
        {
            if(this.PreferredDomainController == null) {

                this.PreferredDomainController = new ActiveDirectoryDomainController();
                this.PreferredDomainController.ApplyExploratoryFieldSpec(ec.NewChild("preferredDomainController"));

            } else {

                this.PreferredDomainController.ApplyExploratoryFieldSpec(ec.NewChild("preferredDomainController"));

            }
        }
        else if (this.PreferredDomainController != null && ec.Excludes("preferredDomainController",false))
        {
            this.PreferredDomainController = null;
        }
        //      C# -> ActiveDirectoryDomainController? PreferredReplicatedDomainControllerObject
        // GraphQL -> preferredReplicatedDomainControllerObject: ActiveDirectoryDomainController (type)
        if (ec.Includes("preferredReplicatedDomainControllerObject",false))
        {
            if(this.PreferredReplicatedDomainControllerObject == null) {

                this.PreferredReplicatedDomainControllerObject = new ActiveDirectoryDomainController();
                this.PreferredReplicatedDomainControllerObject.ApplyExploratoryFieldSpec(ec.NewChild("preferredReplicatedDomainControllerObject"));

            } else {

                this.PreferredReplicatedDomainControllerObject.ApplyExploratoryFieldSpec(ec.NewChild("preferredReplicatedDomainControllerObject"));

            }
        }
        else if (this.PreferredReplicatedDomainControllerObject != null && ec.Excludes("preferredReplicatedDomainControllerObject",false))
        {
            this.PreferredReplicatedDomainControllerObject = null;
        }
        //      C# -> CdmSnapshot? PreferredSnapshot
        // GraphQL -> preferredSnapshot: CdmSnapshot (type)
        if (ec.Includes("preferredSnapshot",false))
        {
            if(this.PreferredSnapshot == null) {

                this.PreferredSnapshot = new CdmSnapshot();
                this.PreferredSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("preferredSnapshot"));

            } else {

                this.PreferredSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("preferredSnapshot"));

            }
        }
        else if (this.PreferredSnapshot != null && ec.Excludes("preferredSnapshot",false))
        {
            this.PreferredSnapshot = null;
        }
    }


    #endregion

    } // class ActiveDirectoryCleanRecoveryConfig
    
    #endregion

    public static class ListActiveDirectoryCleanRecoveryConfigExtensions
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
            this List<ActiveDirectoryCleanRecoveryConfig> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectoryCleanRecoveryConfig> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectoryCleanRecoveryConfig> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectoryCleanRecoveryConfig());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectoryCleanRecoveryConfig> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types