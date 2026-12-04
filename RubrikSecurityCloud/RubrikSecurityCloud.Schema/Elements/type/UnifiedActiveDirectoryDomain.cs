// UnifiedActiveDirectoryDomain.cs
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
    #region UnifiedActiveDirectoryDomain
    public class UnifiedActiveDirectoryDomain: BaseType
    {
        #region members

        //      C# -> IrPrerequisiteCheckStatus? PrerequisiteStatus
        // GraphQL -> prerequisiteStatus: IrPrerequisiteCheckStatus! (enum)
        [JsonProperty("prerequisiteStatus")]
        public IrPrerequisiteCheckStatus? PrerequisiteStatus { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> DateTime? PrerequisiteLastEvaluatedAt
        // GraphQL -> prerequisiteLastEvaluatedAt: DateTime (scalar)
        [JsonProperty("prerequisiteLastEvaluatedAt")]
        public DateTime? PrerequisiteLastEvaluatedAt { get; set; }

        //      C# -> List<ActiveDirectoryDomain>? Domains
        // GraphQL -> domains: [ActiveDirectoryDomain!]! (type)
        [JsonProperty("domains")]
        public List<ActiveDirectoryDomain>? Domains { get; set; }

        //      C# -> List<RecoveryPlansInfo>? RecoveryPlansInfo
        // GraphQL -> recoveryPlansInfo: [RecoveryPlansInfo!]! (type)
        [JsonProperty("recoveryPlansInfo")]
        public List<RecoveryPlansInfo>? RecoveryPlansInfo { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "UnifiedActiveDirectoryDomain";
    }

    public UnifiedActiveDirectoryDomain Set(
        IrPrerequisiteCheckStatus? PrerequisiteStatus = null,
        System.String? Id = null,
        System.String? Name = null,
        DateTime? PrerequisiteLastEvaluatedAt = null,
        List<ActiveDirectoryDomain>? Domains = null,
        List<RecoveryPlansInfo>? RecoveryPlansInfo = null
    ) 
    {
        if ( PrerequisiteStatus != null ) {
            this.PrerequisiteStatus = PrerequisiteStatus;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( PrerequisiteLastEvaluatedAt != null ) {
            this.PrerequisiteLastEvaluatedAt = PrerequisiteLastEvaluatedAt;
        }
        if ( Domains != null ) {
            this.Domains = Domains;
        }
        if ( RecoveryPlansInfo != null ) {
            this.RecoveryPlansInfo = RecoveryPlansInfo;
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
        //      C# -> IrPrerequisiteCheckStatus? PrerequisiteStatus
        // GraphQL -> prerequisiteStatus: IrPrerequisiteCheckStatus! (enum)
        if (this.PrerequisiteStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "prerequisiteStatus\n" ;
            } else {
                s += ind + "prerequisiteStatus\n" ;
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
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> DateTime? PrerequisiteLastEvaluatedAt
        // GraphQL -> prerequisiteLastEvaluatedAt: DateTime (scalar)
        if (this.PrerequisiteLastEvaluatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "prerequisiteLastEvaluatedAt\n" ;
            } else {
                s += ind + "prerequisiteLastEvaluatedAt\n" ;
            }
        }
        //      C# -> List<ActiveDirectoryDomain>? Domains
        // GraphQL -> domains: [ActiveDirectoryDomain!]! (type)
        if (this.Domains != null) {
            var fspec = this.Domains.AsFieldSpec(conf.Child("domains"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "domains" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<RecoveryPlansInfo>? RecoveryPlansInfo
        // GraphQL -> recoveryPlansInfo: [RecoveryPlansInfo!]! (type)
        if (this.RecoveryPlansInfo != null) {
            var fspec = this.RecoveryPlansInfo.AsFieldSpec(conf.Child("recoveryPlansInfo"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "recoveryPlansInfo" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> IrPrerequisiteCheckStatus? PrerequisiteStatus
        // GraphQL -> prerequisiteStatus: IrPrerequisiteCheckStatus! (enum)
        if (ec.Includes("prerequisiteStatus",true))
        {
            if(this.PrerequisiteStatus == null) {

                this.PrerequisiteStatus = new IrPrerequisiteCheckStatus();

            } else {


            }
        }
        else if (this.PrerequisiteStatus != null && ec.Excludes("prerequisiteStatus",true))
        {
            this.PrerequisiteStatus = null;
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
        //      C# -> DateTime? PrerequisiteLastEvaluatedAt
        // GraphQL -> prerequisiteLastEvaluatedAt: DateTime (scalar)
        if (ec.Includes("prerequisiteLastEvaluatedAt",true))
        {
            if(this.PrerequisiteLastEvaluatedAt == null) {

                this.PrerequisiteLastEvaluatedAt = new DateTime();

            } else {


            }
        }
        else if (this.PrerequisiteLastEvaluatedAt != null && ec.Excludes("prerequisiteLastEvaluatedAt",true))
        {
            this.PrerequisiteLastEvaluatedAt = null;
        }
        //      C# -> List<ActiveDirectoryDomain>? Domains
        // GraphQL -> domains: [ActiveDirectoryDomain!]! (type)
        if (ec.Includes("domains",false))
        {
            if(this.Domains == null) {

                this.Domains = new List<ActiveDirectoryDomain>();
                this.Domains.ApplyExploratoryFieldSpec(ec.NewChild("domains"));

            } else {

                this.Domains.ApplyExploratoryFieldSpec(ec.NewChild("domains"));

            }
        }
        else if (this.Domains != null && ec.Excludes("domains",false))
        {
            this.Domains = null;
        }
        //      C# -> List<RecoveryPlansInfo>? RecoveryPlansInfo
        // GraphQL -> recoveryPlansInfo: [RecoveryPlansInfo!]! (type)
        if (ec.Includes("recoveryPlansInfo",false))
        {
            if(this.RecoveryPlansInfo == null) {

                this.RecoveryPlansInfo = new List<RecoveryPlansInfo>();
                this.RecoveryPlansInfo.ApplyExploratoryFieldSpec(ec.NewChild("recoveryPlansInfo"));

            } else {

                this.RecoveryPlansInfo.ApplyExploratoryFieldSpec(ec.NewChild("recoveryPlansInfo"));

            }
        }
        else if (this.RecoveryPlansInfo != null && ec.Excludes("recoveryPlansInfo",false))
        {
            this.RecoveryPlansInfo = null;
        }
    }


    #endregion

    } // class UnifiedActiveDirectoryDomain
    
    #endregion

    public static class ListUnifiedActiveDirectoryDomainExtensions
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
            this List<UnifiedActiveDirectoryDomain> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<UnifiedActiveDirectoryDomain> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<UnifiedActiveDirectoryDomain> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new UnifiedActiveDirectoryDomain());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<UnifiedActiveDirectoryDomain> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types