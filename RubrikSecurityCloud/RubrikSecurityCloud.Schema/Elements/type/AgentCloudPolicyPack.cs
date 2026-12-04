// AgentCloudPolicyPack.cs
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
    #region AgentCloudPolicyPack
    public class AgentCloudPolicyPack: BaseType
    {
        #region members

        //      C# -> System.Int32? ActiveCount
        // GraphQL -> activeCount: Int! (scalar)
        [JsonProperty("activeCount")]
        public System.Int32? ActiveCount { get; set; }

        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.String? DisplayName
        // GraphQL -> displayName: String! (scalar)
        [JsonProperty("displayName")]
        public System.String? DisplayName { get; set; }

        //      C# -> System.Boolean? HasEnforcingPolicy
        // GraphQL -> hasEnforcingPolicy: Boolean! (scalar)
        [JsonProperty("hasEnforcingPolicy")]
        public System.Boolean? HasEnforcingPolicy { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: UUID! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsAddedToAccount
        // GraphQL -> isAddedToAccount: Boolean! (scalar)
        [JsonProperty("isAddedToAccount")]
        public System.Boolean? IsAddedToAccount { get; set; }

        //      C# -> System.Boolean? IsEarlyAccess
        // GraphQL -> isEarlyAccess: Boolean! (scalar)
        [JsonProperty("isEarlyAccess")]
        public System.Boolean? IsEarlyAccess { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? TotalCount
        // GraphQL -> totalCount: Int! (scalar)
        [JsonProperty("totalCount")]
        public System.Int32? TotalCount { get; set; }

        //      C# -> AgentCloudPolicyPackCategory? Category
        // GraphQL -> category: AgentCloudPolicyPackCategory (type)
        [JsonProperty("category")]
        public AgentCloudPolicyPackCategory? Category { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AgentCloudPolicyPack";
    }

    public AgentCloudPolicyPack Set(
        System.Int32? ActiveCount = null,
        System.String? Description = null,
        System.String? DisplayName = null,
        System.Boolean? HasEnforcingPolicy = null,
        System.String? Id = null,
        System.Boolean? IsAddedToAccount = null,
        System.Boolean? IsEarlyAccess = null,
        System.String? Name = null,
        System.Int32? TotalCount = null,
        AgentCloudPolicyPackCategory? Category = null
    ) 
    {
        if ( ActiveCount != null ) {
            this.ActiveCount = ActiveCount;
        }
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( DisplayName != null ) {
            this.DisplayName = DisplayName;
        }
        if ( HasEnforcingPolicy != null ) {
            this.HasEnforcingPolicy = HasEnforcingPolicy;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsAddedToAccount != null ) {
            this.IsAddedToAccount = IsAddedToAccount;
        }
        if ( IsEarlyAccess != null ) {
            this.IsEarlyAccess = IsEarlyAccess;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( TotalCount != null ) {
            this.TotalCount = TotalCount;
        }
        if ( Category != null ) {
            this.Category = Category;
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
        //      C# -> System.Int32? ActiveCount
        // GraphQL -> activeCount: Int! (scalar)
        if (this.ActiveCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "activeCount\n" ;
            } else {
                s += ind + "activeCount\n" ;
            }
        }
        //      C# -> System.String? Description
        // GraphQL -> description: String (scalar)
        if (this.Description != null) {
            if (conf.Flat) {
                s += conf.Prefix + "description\n" ;
            } else {
                s += ind + "description\n" ;
            }
        }
        //      C# -> System.String? DisplayName
        // GraphQL -> displayName: String! (scalar)
        if (this.DisplayName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "displayName\n" ;
            } else {
                s += ind + "displayName\n" ;
            }
        }
        //      C# -> System.Boolean? HasEnforcingPolicy
        // GraphQL -> hasEnforcingPolicy: Boolean! (scalar)
        if (this.HasEnforcingPolicy != null) {
            if (conf.Flat) {
                s += conf.Prefix + "hasEnforcingPolicy\n" ;
            } else {
                s += ind + "hasEnforcingPolicy\n" ;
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
        //      C# -> System.Boolean? IsAddedToAccount
        // GraphQL -> isAddedToAccount: Boolean! (scalar)
        if (this.IsAddedToAccount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isAddedToAccount\n" ;
            } else {
                s += ind + "isAddedToAccount\n" ;
            }
        }
        //      C# -> System.Boolean? IsEarlyAccess
        // GraphQL -> isEarlyAccess: Boolean! (scalar)
        if (this.IsEarlyAccess != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isEarlyAccess\n" ;
            } else {
                s += ind + "isEarlyAccess\n" ;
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
        //      C# -> System.Int32? TotalCount
        // GraphQL -> totalCount: Int! (scalar)
        if (this.TotalCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "totalCount\n" ;
            } else {
                s += ind + "totalCount\n" ;
            }
        }
        //      C# -> AgentCloudPolicyPackCategory? Category
        // GraphQL -> category: AgentCloudPolicyPackCategory (type)
        if (this.Category != null) {
            var fspec = this.Category.AsFieldSpec(conf.Child("category"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "category" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? ActiveCount
        // GraphQL -> activeCount: Int! (scalar)
        if (ec.Includes("activeCount",true))
        {
            if(this.ActiveCount == null) {

                this.ActiveCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ActiveCount != null && ec.Excludes("activeCount",true))
        {
            this.ActiveCount = null;
        }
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
        //      C# -> System.String? DisplayName
        // GraphQL -> displayName: String! (scalar)
        if (ec.Includes("displayName",true))
        {
            if(this.DisplayName == null) {

                this.DisplayName = "FETCH";

            } else {


            }
        }
        else if (this.DisplayName != null && ec.Excludes("displayName",true))
        {
            this.DisplayName = null;
        }
        //      C# -> System.Boolean? HasEnforcingPolicy
        // GraphQL -> hasEnforcingPolicy: Boolean! (scalar)
        if (ec.Includes("hasEnforcingPolicy",true))
        {
            if(this.HasEnforcingPolicy == null) {

                this.HasEnforcingPolicy = true;

            } else {


            }
        }
        else if (this.HasEnforcingPolicy != null && ec.Excludes("hasEnforcingPolicy",true))
        {
            this.HasEnforcingPolicy = null;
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
        //      C# -> System.Boolean? IsAddedToAccount
        // GraphQL -> isAddedToAccount: Boolean! (scalar)
        if (ec.Includes("isAddedToAccount",true))
        {
            if(this.IsAddedToAccount == null) {

                this.IsAddedToAccount = true;

            } else {


            }
        }
        else if (this.IsAddedToAccount != null && ec.Excludes("isAddedToAccount",true))
        {
            this.IsAddedToAccount = null;
        }
        //      C# -> System.Boolean? IsEarlyAccess
        // GraphQL -> isEarlyAccess: Boolean! (scalar)
        if (ec.Includes("isEarlyAccess",true))
        {
            if(this.IsEarlyAccess == null) {

                this.IsEarlyAccess = true;

            } else {


            }
        }
        else if (this.IsEarlyAccess != null && ec.Excludes("isEarlyAccess",true))
        {
            this.IsEarlyAccess = null;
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
        //      C# -> System.Int32? TotalCount
        // GraphQL -> totalCount: Int! (scalar)
        if (ec.Includes("totalCount",true))
        {
            if(this.TotalCount == null) {

                this.TotalCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.TotalCount != null && ec.Excludes("totalCount",true))
        {
            this.TotalCount = null;
        }
        //      C# -> AgentCloudPolicyPackCategory? Category
        // GraphQL -> category: AgentCloudPolicyPackCategory (type)
        if (ec.Includes("category",false))
        {
            if(this.Category == null) {

                this.Category = new AgentCloudPolicyPackCategory();
                this.Category.ApplyExploratoryFieldSpec(ec.NewChild("category"));

            } else {

                this.Category.ApplyExploratoryFieldSpec(ec.NewChild("category"));

            }
        }
        else if (this.Category != null && ec.Excludes("category",false))
        {
            this.Category = null;
        }
    }


    #endregion

    } // class AgentCloudPolicyPack
    
    #endregion

    public static class ListAgentCloudPolicyPackExtensions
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
            this List<AgentCloudPolicyPack> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AgentCloudPolicyPack> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AgentCloudPolicyPack> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AgentCloudPolicyPack());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AgentCloudPolicyPack> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types