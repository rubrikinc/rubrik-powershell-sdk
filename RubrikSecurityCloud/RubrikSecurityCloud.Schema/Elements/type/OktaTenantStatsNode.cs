// OktaTenantStatsNode.cs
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
    #region OktaTenantStatsNode
    public class OktaTenantStatsNode: BaseType
    {
        #region members

        //      C# -> System.Boolean? IsAnySnapshotTaken
        // GraphQL -> isAnySnapshotTaken: Boolean! (scalar)
        [JsonProperty("isAnySnapshotTaken")]
        public System.Boolean? IsAnySnapshotTaken { get; set; }

        //      C# -> System.Int64? LatestGroupCount
        // GraphQL -> latestGroupCount: Long! (scalar)
        [JsonProperty("latestGroupCount")]
        public System.Int64? LatestGroupCount { get; set; }

        //      C# -> System.Int64? LatestUserCount
        // GraphQL -> latestUserCount: Long! (scalar)
        [JsonProperty("latestUserCount")]
        public System.Int64? LatestUserCount { get; set; }

        //      C# -> System.Int32? NoOfTenants
        // GraphQL -> noOfTenants: Int! (scalar)
        [JsonProperty("noOfTenants")]
        public System.Int32? NoOfTenants { get; set; }

        //      C# -> List<System.String>? ProtectedObjects
        // GraphQL -> protectedObjects: [String!]! (scalar)
        [JsonProperty("protectedObjects")]
        public List<System.String>? ProtectedObjects { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaTenantStatsNode";
    }

    public OktaTenantStatsNode Set(
        System.Boolean? IsAnySnapshotTaken = null,
        System.Int64? LatestGroupCount = null,
        System.Int64? LatestUserCount = null,
        System.Int32? NoOfTenants = null,
        List<System.String>? ProtectedObjects = null
    ) 
    {
        if ( IsAnySnapshotTaken != null ) {
            this.IsAnySnapshotTaken = IsAnySnapshotTaken;
        }
        if ( LatestGroupCount != null ) {
            this.LatestGroupCount = LatestGroupCount;
        }
        if ( LatestUserCount != null ) {
            this.LatestUserCount = LatestUserCount;
        }
        if ( NoOfTenants != null ) {
            this.NoOfTenants = NoOfTenants;
        }
        if ( ProtectedObjects != null ) {
            this.ProtectedObjects = ProtectedObjects;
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
        //      C# -> System.Boolean? IsAnySnapshotTaken
        // GraphQL -> isAnySnapshotTaken: Boolean! (scalar)
        if (this.IsAnySnapshotTaken != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isAnySnapshotTaken\n" ;
            } else {
                s += ind + "isAnySnapshotTaken\n" ;
            }
        }
        //      C# -> System.Int64? LatestGroupCount
        // GraphQL -> latestGroupCount: Long! (scalar)
        if (this.LatestGroupCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "latestGroupCount\n" ;
            } else {
                s += ind + "latestGroupCount\n" ;
            }
        }
        //      C# -> System.Int64? LatestUserCount
        // GraphQL -> latestUserCount: Long! (scalar)
        if (this.LatestUserCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "latestUserCount\n" ;
            } else {
                s += ind + "latestUserCount\n" ;
            }
        }
        //      C# -> System.Int32? NoOfTenants
        // GraphQL -> noOfTenants: Int! (scalar)
        if (this.NoOfTenants != null) {
            if (conf.Flat) {
                s += conf.Prefix + "noOfTenants\n" ;
            } else {
                s += ind + "noOfTenants\n" ;
            }
        }
        //      C# -> List<System.String>? ProtectedObjects
        // GraphQL -> protectedObjects: [String!]! (scalar)
        if (this.ProtectedObjects != null) {
            if (conf.Flat) {
                s += conf.Prefix + "protectedObjects\n" ;
            } else {
                s += ind + "protectedObjects\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Boolean? IsAnySnapshotTaken
        // GraphQL -> isAnySnapshotTaken: Boolean! (scalar)
        if (ec.Includes("isAnySnapshotTaken",true))
        {
            if(this.IsAnySnapshotTaken == null) {

                this.IsAnySnapshotTaken = true;

            } else {


            }
        }
        else if (this.IsAnySnapshotTaken != null && ec.Excludes("isAnySnapshotTaken",true))
        {
            this.IsAnySnapshotTaken = null;
        }
        //      C# -> System.Int64? LatestGroupCount
        // GraphQL -> latestGroupCount: Long! (scalar)
        if (ec.Includes("latestGroupCount",true))
        {
            if(this.LatestGroupCount == null) {

                this.LatestGroupCount = new System.Int64();

            } else {


            }
        }
        else if (this.LatestGroupCount != null && ec.Excludes("latestGroupCount",true))
        {
            this.LatestGroupCount = null;
        }
        //      C# -> System.Int64? LatestUserCount
        // GraphQL -> latestUserCount: Long! (scalar)
        if (ec.Includes("latestUserCount",true))
        {
            if(this.LatestUserCount == null) {

                this.LatestUserCount = new System.Int64();

            } else {


            }
        }
        else if (this.LatestUserCount != null && ec.Excludes("latestUserCount",true))
        {
            this.LatestUserCount = null;
        }
        //      C# -> System.Int32? NoOfTenants
        // GraphQL -> noOfTenants: Int! (scalar)
        if (ec.Includes("noOfTenants",true))
        {
            if(this.NoOfTenants == null) {

                this.NoOfTenants = Int32.MinValue;

            } else {


            }
        }
        else if (this.NoOfTenants != null && ec.Excludes("noOfTenants",true))
        {
            this.NoOfTenants = null;
        }
        //      C# -> List<System.String>? ProtectedObjects
        // GraphQL -> protectedObjects: [String!]! (scalar)
        if (ec.Includes("protectedObjects",true))
        {
            if(this.ProtectedObjects == null) {

                this.ProtectedObjects = new List<System.String>();

            } else {


            }
        }
        else if (this.ProtectedObjects != null && ec.Excludes("protectedObjects",true))
        {
            this.ProtectedObjects = null;
        }
    }


    #endregion

    } // class OktaTenantStatsNode
    
    #endregion

    public static class ListOktaTenantStatsNodeExtensions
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
            this List<OktaTenantStatsNode> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaTenantStatsNode> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaTenantStatsNode> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaTenantStatsNode());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaTenantStatsNode> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types