// OktaAuthServerClaim.cs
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
    #region OktaAuthServerClaim
    public class OktaAuthServerClaim: BaseType
    {
        #region members

        //      C# -> OktaAuthServerClaimStatus? Status
        // GraphQL -> status: OktaAuthServerClaimStatus! (enum)
        [JsonProperty("status")]
        public OktaAuthServerClaimStatus? Status { get; set; }

        //      C# -> OktaAuthServerClaimType? Type
        // GraphQL -> type: OktaAuthServerClaimType! (enum)
        [JsonProperty("type")]
        public OktaAuthServerClaimType? Type { get; set; }

        //      C# -> OktaAuthServerClaimValueType? ValueType
        // GraphQL -> valueType: OktaAuthServerClaimValueType! (enum)
        [JsonProperty("valueType")]
        public OktaAuthServerClaimValueType? ValueType { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.Int32? ScopeCount
        // GraphQL -> scopeCount: Int! (scalar)
        [JsonProperty("scopeCount")]
        public System.Int32? ScopeCount { get; set; }

        //      C# -> System.String? Value
        // GraphQL -> value: String! (scalar)
        [JsonProperty("value")]
        public System.String? Value { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaAuthServerClaim";
    }

    public OktaAuthServerClaim Set(
        OktaAuthServerClaimStatus? Status = null,
        OktaAuthServerClaimType? Type = null,
        OktaAuthServerClaimValueType? ValueType = null,
        System.String? Id = null,
        System.String? Name = null,
        System.Int32? ScopeCount = null,
        System.String? Value = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Type != null ) {
            this.Type = Type;
        }
        if ( ValueType != null ) {
            this.ValueType = ValueType;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( ScopeCount != null ) {
            this.ScopeCount = ScopeCount;
        }
        if ( Value != null ) {
            this.Value = Value;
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
        //      C# -> OktaAuthServerClaimStatus? Status
        // GraphQL -> status: OktaAuthServerClaimStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> OktaAuthServerClaimType? Type
        // GraphQL -> type: OktaAuthServerClaimType! (enum)
        if (this.Type != null) {
            if (conf.Flat) {
                s += conf.Prefix + "type\n" ;
            } else {
                s += ind + "type\n" ;
            }
        }
        //      C# -> OktaAuthServerClaimValueType? ValueType
        // GraphQL -> valueType: OktaAuthServerClaimValueType! (enum)
        if (this.ValueType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "valueType\n" ;
            } else {
                s += ind + "valueType\n" ;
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
        //      C# -> System.Int32? ScopeCount
        // GraphQL -> scopeCount: Int! (scalar)
        if (this.ScopeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "scopeCount\n" ;
            } else {
                s += ind + "scopeCount\n" ;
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
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaAuthServerClaimStatus? Status
        // GraphQL -> status: OktaAuthServerClaimStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaAuthServerClaimStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> OktaAuthServerClaimType? Type
        // GraphQL -> type: OktaAuthServerClaimType! (enum)
        if (ec.Includes("type",true))
        {
            if(this.Type == null) {

                this.Type = new OktaAuthServerClaimType();

            } else {


            }
        }
        else if (this.Type != null && ec.Excludes("type",true))
        {
            this.Type = null;
        }
        //      C# -> OktaAuthServerClaimValueType? ValueType
        // GraphQL -> valueType: OktaAuthServerClaimValueType! (enum)
        if (ec.Includes("valueType",true))
        {
            if(this.ValueType == null) {

                this.ValueType = new OktaAuthServerClaimValueType();

            } else {


            }
        }
        else if (this.ValueType != null && ec.Excludes("valueType",true))
        {
            this.ValueType = null;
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
        //      C# -> System.Int32? ScopeCount
        // GraphQL -> scopeCount: Int! (scalar)
        if (ec.Includes("scopeCount",true))
        {
            if(this.ScopeCount == null) {

                this.ScopeCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.ScopeCount != null && ec.Excludes("scopeCount",true))
        {
            this.ScopeCount = null;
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
    }


    #endregion

    } // class OktaAuthServerClaim
    
    #endregion

    public static class ListOktaAuthServerClaimExtensions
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
            this List<OktaAuthServerClaim> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaAuthServerClaim> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaAuthServerClaim> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaAuthServerClaim());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaAuthServerClaim> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types