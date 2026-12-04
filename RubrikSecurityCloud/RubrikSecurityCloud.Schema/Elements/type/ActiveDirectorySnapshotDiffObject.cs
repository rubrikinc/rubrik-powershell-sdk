// ActiveDirectorySnapshotDiffObject.cs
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
    #region ActiveDirectorySnapshotDiffObject
    public class ActiveDirectorySnapshotDiffObject: BaseType
    {
        #region members

        //      C# -> ActiveDirectoryDriftChangeType? ChangeType
        // GraphQL -> changeType: ActiveDirectoryDriftChangeType! (enum)
        [JsonProperty("changeType")]
        public ActiveDirectoryDriftChangeType? ChangeType { get; set; }

        //      C# -> System.Int64? ChangedAttributeCount
        // GraphQL -> changedAttributeCount: Long! (scalar)
        [JsonProperty("changedAttributeCount")]
        public System.Int64? ChangedAttributeCount { get; set; }

        //      C# -> System.Int64? Dnt
        // GraphQL -> dnt: Long! (scalar)
        [JsonProperty("dnt")]
        public System.Int64? Dnt { get; set; }

        //      C# -> DateTime? LastModified
        // GraphQL -> lastModified: DateTime (scalar)
        [JsonProperty("lastModified")]
        public DateTime? LastModified { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? ObjectType
        // GraphQL -> objectType: String! (scalar)
        [JsonProperty("objectType")]
        public System.String? ObjectType { get; set; }

        //      C# -> System.String? OuPath
        // GraphQL -> ouPath: String! (scalar)
        [JsonProperty("ouPath")]
        public System.String? OuPath { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectorySnapshotDiffObject";
    }

    public ActiveDirectorySnapshotDiffObject Set(
        ActiveDirectoryDriftChangeType? ChangeType = null,
        System.Int64? ChangedAttributeCount = null,
        System.Int64? Dnt = null,
        DateTime? LastModified = null,
        System.String? Name = null,
        System.String? ObjectType = null,
        System.String? OuPath = null
    ) 
    {
        if ( ChangeType != null ) {
            this.ChangeType = ChangeType;
        }
        if ( ChangedAttributeCount != null ) {
            this.ChangedAttributeCount = ChangedAttributeCount;
        }
        if ( Dnt != null ) {
            this.Dnt = Dnt;
        }
        if ( LastModified != null ) {
            this.LastModified = LastModified;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( ObjectType != null ) {
            this.ObjectType = ObjectType;
        }
        if ( OuPath != null ) {
            this.OuPath = OuPath;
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
        //      C# -> ActiveDirectoryDriftChangeType? ChangeType
        // GraphQL -> changeType: ActiveDirectoryDriftChangeType! (enum)
        if (this.ChangeType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "changeType\n" ;
            } else {
                s += ind + "changeType\n" ;
            }
        }
        //      C# -> System.Int64? ChangedAttributeCount
        // GraphQL -> changedAttributeCount: Long! (scalar)
        if (this.ChangedAttributeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "changedAttributeCount\n" ;
            } else {
                s += ind + "changedAttributeCount\n" ;
            }
        }
        //      C# -> System.Int64? Dnt
        // GraphQL -> dnt: Long! (scalar)
        if (this.Dnt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dnt\n" ;
            } else {
                s += ind + "dnt\n" ;
            }
        }
        //      C# -> DateTime? LastModified
        // GraphQL -> lastModified: DateTime (scalar)
        if (this.LastModified != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastModified\n" ;
            } else {
                s += ind + "lastModified\n" ;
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
        //      C# -> System.String? ObjectType
        // GraphQL -> objectType: String! (scalar)
        if (this.ObjectType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "objectType\n" ;
            } else {
                s += ind + "objectType\n" ;
            }
        }
        //      C# -> System.String? OuPath
        // GraphQL -> ouPath: String! (scalar)
        if (this.OuPath != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ouPath\n" ;
            } else {
                s += ind + "ouPath\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ActiveDirectoryDriftChangeType? ChangeType
        // GraphQL -> changeType: ActiveDirectoryDriftChangeType! (enum)
        if (ec.Includes("changeType",true))
        {
            if(this.ChangeType == null) {

                this.ChangeType = new ActiveDirectoryDriftChangeType();

            } else {


            }
        }
        else if (this.ChangeType != null && ec.Excludes("changeType",true))
        {
            this.ChangeType = null;
        }
        //      C# -> System.Int64? ChangedAttributeCount
        // GraphQL -> changedAttributeCount: Long! (scalar)
        if (ec.Includes("changedAttributeCount",true))
        {
            if(this.ChangedAttributeCount == null) {

                this.ChangedAttributeCount = new System.Int64();

            } else {


            }
        }
        else if (this.ChangedAttributeCount != null && ec.Excludes("changedAttributeCount",true))
        {
            this.ChangedAttributeCount = null;
        }
        //      C# -> System.Int64? Dnt
        // GraphQL -> dnt: Long! (scalar)
        if (ec.Includes("dnt",true))
        {
            if(this.Dnt == null) {

                this.Dnt = new System.Int64();

            } else {


            }
        }
        else if (this.Dnt != null && ec.Excludes("dnt",true))
        {
            this.Dnt = null;
        }
        //      C# -> DateTime? LastModified
        // GraphQL -> lastModified: DateTime (scalar)
        if (ec.Includes("lastModified",true))
        {
            if(this.LastModified == null) {

                this.LastModified = new DateTime();

            } else {


            }
        }
        else if (this.LastModified != null && ec.Excludes("lastModified",true))
        {
            this.LastModified = null;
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
        //      C# -> System.String? ObjectType
        // GraphQL -> objectType: String! (scalar)
        if (ec.Includes("objectType",true))
        {
            if(this.ObjectType == null) {

                this.ObjectType = "FETCH";

            } else {


            }
        }
        else if (this.ObjectType != null && ec.Excludes("objectType",true))
        {
            this.ObjectType = null;
        }
        //      C# -> System.String? OuPath
        // GraphQL -> ouPath: String! (scalar)
        if (ec.Includes("ouPath",true))
        {
            if(this.OuPath == null) {

                this.OuPath = "FETCH";

            } else {


            }
        }
        else if (this.OuPath != null && ec.Excludes("ouPath",true))
        {
            this.OuPath = null;
        }
    }


    #endregion

    } // class ActiveDirectorySnapshotDiffObject
    
    #endregion

    public static class ListActiveDirectorySnapshotDiffObjectExtensions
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
            this List<ActiveDirectorySnapshotDiffObject> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectorySnapshotDiffObject> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectorySnapshotDiffObject> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectorySnapshotDiffObject());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectorySnapshotDiffObject> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types