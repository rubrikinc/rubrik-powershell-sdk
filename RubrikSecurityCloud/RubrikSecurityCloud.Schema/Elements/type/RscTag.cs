// RscTag.cs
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
    #region RscTag
    public class RscTag: BaseType
    {
        #region members

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsArchived
        // GraphQL -> isArchived: Boolean! (scalar)
        [JsonProperty("isArchived")]
        public System.Boolean? IsArchived { get; set; }

        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        [JsonProperty("key")]
        public System.String? Key { get; set; }

        //      C# -> System.String? LastModified
        // GraphQL -> lastModified: String! (scalar)
        [JsonProperty("lastModified")]
        public System.String? LastModified { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? SlaDomainId
        // GraphQL -> slaDomainId: String (scalar)
        [JsonProperty("slaDomainId")]
        public System.String? SlaDomainId { get; set; }

        //      C# -> System.Int32? TaggedObjectCount
        // GraphQL -> taggedObjectCount: Int! (scalar)
        [JsonProperty("taggedObjectCount")]
        public System.Int32? TaggedObjectCount { get; set; }

        //      C# -> System.String? Value
        // GraphQL -> value: String! (scalar)
        [JsonProperty("value")]
        public System.String? Value { get; set; }

        //      C# -> List<LinkedNativeTag>? LinkedNativeTags
        // GraphQL -> linkedNativeTags: [LinkedNativeTag!]! (type)
        [JsonProperty("linkedNativeTags")]
        public List<LinkedNativeTag>? LinkedNativeTags { get; set; }

        //      C# -> List<TaggedObject>? TaggedObjects
        // GraphQL -> taggedObjects: [TaggedObject!]! (type)
        [JsonProperty("taggedObjects")]
        public List<TaggedObject>? TaggedObjects { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "RscTag";
    }

    public RscTag Set(
        System.String? Description = null,
        System.String? Id = null,
        System.Boolean? IsArchived = null,
        System.String? Key = null,
        System.String? LastModified = null,
        System.String? Name = null,
        System.String? SlaDomainId = null,
        System.Int32? TaggedObjectCount = null,
        System.String? Value = null,
        List<LinkedNativeTag>? LinkedNativeTags = null,
        List<TaggedObject>? TaggedObjects = null
    ) 
    {
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsArchived != null ) {
            this.IsArchived = IsArchived;
        }
        if ( Key != null ) {
            this.Key = Key;
        }
        if ( LastModified != null ) {
            this.LastModified = LastModified;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( SlaDomainId != null ) {
            this.SlaDomainId = SlaDomainId;
        }
        if ( TaggedObjectCount != null ) {
            this.TaggedObjectCount = TaggedObjectCount;
        }
        if ( Value != null ) {
            this.Value = Value;
        }
        if ( LinkedNativeTags != null ) {
            this.LinkedNativeTags = LinkedNativeTags;
        }
        if ( TaggedObjects != null ) {
            this.TaggedObjects = TaggedObjects;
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
        // GraphQL -> id: UUID! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Boolean? IsArchived
        // GraphQL -> isArchived: Boolean! (scalar)
        if (this.IsArchived != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isArchived\n" ;
            } else {
                s += ind + "isArchived\n" ;
            }
        }
        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        if (this.Key != null) {
            if (conf.Flat) {
                s += conf.Prefix + "key\n" ;
            } else {
                s += ind + "key\n" ;
            }
        }
        //      C# -> System.String? LastModified
        // GraphQL -> lastModified: String! (scalar)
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
        //      C# -> System.String? SlaDomainId
        // GraphQL -> slaDomainId: String (scalar)
        if (this.SlaDomainId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "slaDomainId\n" ;
            } else {
                s += ind + "slaDomainId\n" ;
            }
        }
        //      C# -> System.Int32? TaggedObjectCount
        // GraphQL -> taggedObjectCount: Int! (scalar)
        if (this.TaggedObjectCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "taggedObjectCount\n" ;
            } else {
                s += ind + "taggedObjectCount\n" ;
            }
        }
        //      C# -> System.String? Value
        // GraphQL -> value: String! (scalar)
        if (this.Value != null) {
            if (conf.Flat) {
                s += conf.Prefix + "value\n" ;
            } else {
                s += ind + "value\n" ;
            }
        }
        //      C# -> List<LinkedNativeTag>? LinkedNativeTags
        // GraphQL -> linkedNativeTags: [LinkedNativeTag!]! (type)
        if (this.LinkedNativeTags != null) {
            var fspec = this.LinkedNativeTags.AsFieldSpec(conf.Child("linkedNativeTags"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "linkedNativeTags" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> List<TaggedObject>? TaggedObjects
        // GraphQL -> taggedObjects: [TaggedObject!]! (type)
        if (this.TaggedObjects != null) {
            var fspec = this.TaggedObjects.AsFieldSpec(conf.Child("taggedObjects"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "taggedObjects" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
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
        // GraphQL -> id: UUID! (scalar)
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
        // GraphQL -> isArchived: Boolean! (scalar)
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
        //      C# -> System.String? Key
        // GraphQL -> key: String! (scalar)
        if (ec.Includes("key",true))
        {
            if(this.Key == null) {

                this.Key = "FETCH";

            } else {


            }
        }
        else if (this.Key != null && ec.Excludes("key",true))
        {
            this.Key = null;
        }
        //      C# -> System.String? LastModified
        // GraphQL -> lastModified: String! (scalar)
        if (ec.Includes("lastModified",true))
        {
            if(this.LastModified == null) {

                this.LastModified = "FETCH";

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
        //      C# -> System.String? SlaDomainId
        // GraphQL -> slaDomainId: String (scalar)
        if (ec.Includes("slaDomainId",true))
        {
            if(this.SlaDomainId == null) {

                this.SlaDomainId = "FETCH";

            } else {


            }
        }
        else if (this.SlaDomainId != null && ec.Excludes("slaDomainId",true))
        {
            this.SlaDomainId = null;
        }
        //      C# -> System.Int32? TaggedObjectCount
        // GraphQL -> taggedObjectCount: Int! (scalar)
        if (ec.Includes("taggedObjectCount",true))
        {
            if(this.TaggedObjectCount == null) {

                this.TaggedObjectCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.TaggedObjectCount != null && ec.Excludes("taggedObjectCount",true))
        {
            this.TaggedObjectCount = null;
        }
        //      C# -> System.String? Value
        // GraphQL -> value: String! (scalar)
        if (ec.Includes("value",true))
        {
            if(this.Value == null) {

                this.Value = "FETCH";

            } else {


            }
        }
        else if (this.Value != null && ec.Excludes("value",true))
        {
            this.Value = null;
        }
        //      C# -> List<LinkedNativeTag>? LinkedNativeTags
        // GraphQL -> linkedNativeTags: [LinkedNativeTag!]! (type)
        if (ec.Includes("linkedNativeTags",false))
        {
            if(this.LinkedNativeTags == null) {

                this.LinkedNativeTags = new List<LinkedNativeTag>();
                this.LinkedNativeTags.ApplyExploratoryFieldSpec(ec.NewChild("linkedNativeTags"));

            } else {

                this.LinkedNativeTags.ApplyExploratoryFieldSpec(ec.NewChild("linkedNativeTags"));

            }
        }
        else if (this.LinkedNativeTags != null && ec.Excludes("linkedNativeTags",false))
        {
            this.LinkedNativeTags = null;
        }
        //      C# -> List<TaggedObject>? TaggedObjects
        // GraphQL -> taggedObjects: [TaggedObject!]! (type)
        if (ec.Includes("taggedObjects",false))
        {
            if(this.TaggedObjects == null) {

                this.TaggedObjects = new List<TaggedObject>();
                this.TaggedObjects.ApplyExploratoryFieldSpec(ec.NewChild("taggedObjects"));

            } else {

                this.TaggedObjects.ApplyExploratoryFieldSpec(ec.NewChild("taggedObjects"));

            }
        }
        else if (this.TaggedObjects != null && ec.Excludes("taggedObjects",false))
        {
            this.TaggedObjects = null;
        }
    }


    #endregion

    } // class RscTag
    
    #endregion

    public static class ListRscTagExtensions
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
            this List<RscTag> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<RscTag> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<RscTag> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new RscTag());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<RscTag> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types