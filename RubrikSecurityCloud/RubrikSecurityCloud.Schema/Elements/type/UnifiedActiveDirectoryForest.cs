// UnifiedActiveDirectoryForest.cs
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
    #region UnifiedActiveDirectoryForest
    public class UnifiedActiveDirectoryForest: BaseType
    {
        #region members

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? RecentRestoreTaskchainId
        // GraphQL -> recentRestoreTaskchainId: UUID (scalar)
        [JsonProperty("recentRestoreTaskchainId")]
        public System.String? RecentRestoreTaskchainId { get; set; }

        //      C# -> List<System.String>? UndiscoveredDomains
        // GraphQL -> undiscoveredDomains: [String!]! (scalar)
        [JsonProperty("undiscoveredDomains")]
        public List<System.String>? UndiscoveredDomains { get; set; }

        //      C# -> List<ActiveDirectoryForest>? Forests
        // GraphQL -> forests: [ActiveDirectoryForest!]! (type)
        [JsonProperty("forests")]
        public List<ActiveDirectoryForest>? Forests { get; set; }

        //      C# -> List<RecoveryPlansInfo>? RecoveryPlansInfo
        // GraphQL -> recoveryPlansInfo: [RecoveryPlansInfo!]! (type)
        [JsonProperty("recoveryPlansInfo")]
        public List<RecoveryPlansInfo>? RecoveryPlansInfo { get; set; }

        //      C# -> List<UnifiedActiveDirectoryDomain>? UnifiedDomains
        // GraphQL -> unifiedDomains: [UnifiedActiveDirectoryDomain!]! (type)
        [JsonProperty("unifiedDomains")]
        public List<UnifiedActiveDirectoryDomain>? UnifiedDomains { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "UnifiedActiveDirectoryForest";
    }

    public UnifiedActiveDirectoryForest Set(
        System.String? Id = null,
        System.String? Name = null,
        System.String? RecentRestoreTaskchainId = null,
        List<System.String>? UndiscoveredDomains = null,
        List<ActiveDirectoryForest>? Forests = null,
        List<RecoveryPlansInfo>? RecoveryPlansInfo = null,
        List<UnifiedActiveDirectoryDomain>? UnifiedDomains = null
    ) 
    {
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( RecentRestoreTaskchainId != null ) {
            this.RecentRestoreTaskchainId = RecentRestoreTaskchainId;
        }
        if ( UndiscoveredDomains != null ) {
            this.UndiscoveredDomains = UndiscoveredDomains;
        }
        if ( Forests != null ) {
            this.Forests = Forests;
        }
        if ( RecoveryPlansInfo != null ) {
            this.RecoveryPlansInfo = RecoveryPlansInfo;
        }
        if ( UnifiedDomains != null ) {
            this.UnifiedDomains = UnifiedDomains;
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
        //      C# -> System.String? RecentRestoreTaskchainId
        // GraphQL -> recentRestoreTaskchainId: UUID (scalar)
        if (this.RecentRestoreTaskchainId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "recentRestoreTaskchainId\n" ;
            } else {
                s += ind + "recentRestoreTaskchainId\n" ;
            }
        }
        //      C# -> List<System.String>? UndiscoveredDomains
        // GraphQL -> undiscoveredDomains: [String!]! (scalar)
        if (this.UndiscoveredDomains != null) {
            if (conf.Flat) {
                s += conf.Prefix + "undiscoveredDomains\n" ;
            } else {
                s += ind + "undiscoveredDomains\n" ;
            }
        }
        //      C# -> List<ActiveDirectoryForest>? Forests
        // GraphQL -> forests: [ActiveDirectoryForest!]! (type)
        if (this.Forests != null) {
            var fspec = this.Forests.AsFieldSpec(conf.Child("forests"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "forests" + " " + "{\n" + fspec + ind + "}\n" ;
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
        //      C# -> List<UnifiedActiveDirectoryDomain>? UnifiedDomains
        // GraphQL -> unifiedDomains: [UnifiedActiveDirectoryDomain!]! (type)
        if (this.UnifiedDomains != null) {
            var fspec = this.UnifiedDomains.AsFieldSpec(conf.Child("unifiedDomains"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "unifiedDomains" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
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
        //      C# -> System.String? RecentRestoreTaskchainId
        // GraphQL -> recentRestoreTaskchainId: UUID (scalar)
        if (ec.Includes("recentRestoreTaskchainId",true))
        {
            if(this.RecentRestoreTaskchainId == null) {

                this.RecentRestoreTaskchainId = "FETCH";

            } else {


            }
        }
        else if (this.RecentRestoreTaskchainId != null && ec.Excludes("recentRestoreTaskchainId",true))
        {
            this.RecentRestoreTaskchainId = null;
        }
        //      C# -> List<System.String>? UndiscoveredDomains
        // GraphQL -> undiscoveredDomains: [String!]! (scalar)
        if (ec.Includes("undiscoveredDomains",true))
        {
            if(this.UndiscoveredDomains == null) {

                this.UndiscoveredDomains = new List<System.String>();

            } else {


            }
        }
        else if (this.UndiscoveredDomains != null && ec.Excludes("undiscoveredDomains",true))
        {
            this.UndiscoveredDomains = null;
        }
        //      C# -> List<ActiveDirectoryForest>? Forests
        // GraphQL -> forests: [ActiveDirectoryForest!]! (type)
        if (ec.Includes("forests",false))
        {
            if(this.Forests == null) {

                this.Forests = new List<ActiveDirectoryForest>();
                this.Forests.ApplyExploratoryFieldSpec(ec.NewChild("forests"));

            } else {

                this.Forests.ApplyExploratoryFieldSpec(ec.NewChild("forests"));

            }
        }
        else if (this.Forests != null && ec.Excludes("forests",false))
        {
            this.Forests = null;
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
        //      C# -> List<UnifiedActiveDirectoryDomain>? UnifiedDomains
        // GraphQL -> unifiedDomains: [UnifiedActiveDirectoryDomain!]! (type)
        if (ec.Includes("unifiedDomains",false))
        {
            if(this.UnifiedDomains == null) {

                this.UnifiedDomains = new List<UnifiedActiveDirectoryDomain>();
                this.UnifiedDomains.ApplyExploratoryFieldSpec(ec.NewChild("unifiedDomains"));

            } else {

                this.UnifiedDomains.ApplyExploratoryFieldSpec(ec.NewChild("unifiedDomains"));

            }
        }
        else if (this.UnifiedDomains != null && ec.Excludes("unifiedDomains",false))
        {
            this.UnifiedDomains = null;
        }
    }


    #endregion

    } // class UnifiedActiveDirectoryForest
    
    #endregion

    public static class ListUnifiedActiveDirectoryForestExtensions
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
            this List<UnifiedActiveDirectoryForest> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<UnifiedActiveDirectoryForest> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<UnifiedActiveDirectoryForest> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new UnifiedActiveDirectoryForest());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<UnifiedActiveDirectoryForest> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types