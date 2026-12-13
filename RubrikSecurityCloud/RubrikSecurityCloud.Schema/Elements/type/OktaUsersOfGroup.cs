// OktaUsersOfGroup.cs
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
    #region OktaUsersOfGroup
 
    public class OktaUsersOfGroup: BaseType, OktaUnifiedObjectUnion
    {
        #region members

        //      C# -> System.String? GroupId
        // GraphQL -> groupId: String! (scalar)
        [JsonProperty("groupId")]
        public System.String? GroupId { get; set; }

        //      C# -> System.Boolean? HasLockedOutUser
        // GraphQL -> hasLockedOutUser: Boolean! (scalar)
        [JsonProperty("hasLockedOutUser")]
        public System.Boolean? HasLockedOutUser { get; set; }

        //      C# -> System.Boolean? HasStagedUser
        // GraphQL -> hasStagedUser: Boolean! (scalar)
        [JsonProperty("hasStagedUser")]
        public System.Boolean? HasStagedUser { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaUsersOfGroup";
    }

    public OktaUsersOfGroup Set(
        System.String? GroupId = null,
        System.Boolean? HasLockedOutUser = null,
        System.Boolean? HasStagedUser = null,
        System.String? Id = null,
        System.String? Name = null
    ) 
    {
        if ( GroupId != null ) {
            this.GroupId = GroupId;
        }
        if ( HasLockedOutUser != null ) {
            this.HasLockedOutUser = HasLockedOutUser;
        }
        if ( HasStagedUser != null ) {
            this.HasStagedUser = HasStagedUser;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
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
        //      C# -> System.String? GroupId
        // GraphQL -> groupId: String! (scalar)
        if (this.GroupId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "groupId\n" ;
            } else {
                s += ind + "groupId\n" ;
            }
        }
        //      C# -> System.Boolean? HasLockedOutUser
        // GraphQL -> hasLockedOutUser: Boolean! (scalar)
        if (this.HasLockedOutUser != null) {
            if (conf.Flat) {
                s += conf.Prefix + "hasLockedOutUser\n" ;
            } else {
                s += ind + "hasLockedOutUser\n" ;
            }
        }
        //      C# -> System.Boolean? HasStagedUser
        // GraphQL -> hasStagedUser: Boolean! (scalar)
        if (this.HasStagedUser != null) {
            if (conf.Flat) {
                s += conf.Prefix + "hasStagedUser\n" ;
            } else {
                s += ind + "hasStagedUser\n" ;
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
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? GroupId
        // GraphQL -> groupId: String! (scalar)
        if (ec.Includes("groupId",true))
        {
            if(this.GroupId == null) {

                this.GroupId = "FETCH";

            } else {


            }
        }
        else if (this.GroupId != null && ec.Excludes("groupId",true))
        {
            this.GroupId = null;
        }
        //      C# -> System.Boolean? HasLockedOutUser
        // GraphQL -> hasLockedOutUser: Boolean! (scalar)
        if (ec.Includes("hasLockedOutUser",true))
        {
            if(this.HasLockedOutUser == null) {

                this.HasLockedOutUser = true;

            } else {


            }
        }
        else if (this.HasLockedOutUser != null && ec.Excludes("hasLockedOutUser",true))
        {
            this.HasLockedOutUser = null;
        }
        //      C# -> System.Boolean? HasStagedUser
        // GraphQL -> hasStagedUser: Boolean! (scalar)
        if (ec.Includes("hasStagedUser",true))
        {
            if(this.HasStagedUser == null) {

                this.HasStagedUser = true;

            } else {


            }
        }
        else if (this.HasStagedUser != null && ec.Excludes("hasStagedUser",true))
        {
            this.HasStagedUser = null;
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
    }


    #endregion

    } // class OktaUsersOfGroup
    
    #endregion

    public static class ListOktaUsersOfGroupExtensions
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
            this List<OktaUsersOfGroup> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaUsersOfGroup> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaUsersOfGroup> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaUsersOfGroup());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaUsersOfGroup> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types