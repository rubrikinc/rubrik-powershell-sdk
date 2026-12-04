// OktaConfigurationRule.cs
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
    #region OktaConfigurationRule
    public class OktaConfigurationRule: BaseType
    {
        #region members

        //      C# -> NativeType? NativeType
        // GraphQL -> nativeType: NativeType! (enum)
        [JsonProperty("nativeType")]
        public NativeType? NativeType { get; set; }

        //      C# -> IdentityStatus? Status
        // GraphQL -> status: IdentityStatus! (enum)
        [JsonProperty("status")]
        public IdentityStatus? Status { get; set; }

        //      C# -> System.String? AppliesTo
        // GraphQL -> appliesTo: String! (scalar)
        [JsonProperty("appliesTo")]
        public System.String? AppliesTo { get; set; }

        //      C# -> System.Boolean? IsSystem
        // GraphQL -> isSystem: Boolean! (scalar)
        [JsonProperty("isSystem")]
        public System.Boolean? IsSystem { get; set; }

        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        [JsonProperty("lastUpdated")]
        public DateTime? LastUpdated { get; set; }

        //      C# -> System.Boolean? MfaRequired
        // GraphQL -> mfaRequired: Boolean (scalar)
        [JsonProperty("mfaRequired")]
        public System.Boolean? MfaRequired { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> System.String? Network
        // GraphQL -> network: String! (scalar)
        [JsonProperty("network")]
        public System.String? Network { get; set; }

        //      C# -> System.String? Outcome
        // GraphQL -> outcome: String! (scalar)
        [JsonProperty("outcome")]
        public System.String? Outcome { get; set; }

        //      C# -> System.String? PrincipalId
        // GraphQL -> principalId: String! (scalar)
        [JsonProperty("principalId")]
        public System.String? PrincipalId { get; set; }

        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        [JsonProperty("priority")]
        public System.Int32? Priority { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaConfigurationRule";
    }

    public OktaConfigurationRule Set(
        NativeType? NativeType = null,
        IdentityStatus? Status = null,
        System.String? AppliesTo = null,
        System.Boolean? IsSystem = null,
        DateTime? LastUpdated = null,
        System.Boolean? MfaRequired = null,
        System.String? Name = null,
        System.String? Network = null,
        System.String? Outcome = null,
        System.String? PrincipalId = null,
        System.Int32? Priority = null
    ) 
    {
        if ( NativeType != null ) {
            this.NativeType = NativeType;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( AppliesTo != null ) {
            this.AppliesTo = AppliesTo;
        }
        if ( IsSystem != null ) {
            this.IsSystem = IsSystem;
        }
        if ( LastUpdated != null ) {
            this.LastUpdated = LastUpdated;
        }
        if ( MfaRequired != null ) {
            this.MfaRequired = MfaRequired;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( Network != null ) {
            this.Network = Network;
        }
        if ( Outcome != null ) {
            this.Outcome = Outcome;
        }
        if ( PrincipalId != null ) {
            this.PrincipalId = PrincipalId;
        }
        if ( Priority != null ) {
            this.Priority = Priority;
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
        //      C# -> NativeType? NativeType
        // GraphQL -> nativeType: NativeType! (enum)
        if (this.NativeType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "nativeType\n" ;
            } else {
                s += ind + "nativeType\n" ;
            }
        }
        //      C# -> IdentityStatus? Status
        // GraphQL -> status: IdentityStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? AppliesTo
        // GraphQL -> appliesTo: String! (scalar)
        if (this.AppliesTo != null) {
            if (conf.Flat) {
                s += conf.Prefix + "appliesTo\n" ;
            } else {
                s += ind + "appliesTo\n" ;
            }
        }
        //      C# -> System.Boolean? IsSystem
        // GraphQL -> isSystem: Boolean! (scalar)
        if (this.IsSystem != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isSystem\n" ;
            } else {
                s += ind + "isSystem\n" ;
            }
        }
        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        if (this.LastUpdated != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastUpdated\n" ;
            } else {
                s += ind + "lastUpdated\n" ;
            }
        }
        //      C# -> System.Boolean? MfaRequired
        // GraphQL -> mfaRequired: Boolean (scalar)
        if (this.MfaRequired != null) {
            if (conf.Flat) {
                s += conf.Prefix + "mfaRequired\n" ;
            } else {
                s += ind + "mfaRequired\n" ;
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
        //      C# -> System.String? Network
        // GraphQL -> network: String! (scalar)
        if (this.Network != null) {
            if (conf.Flat) {
                s += conf.Prefix + "network\n" ;
            } else {
                s += ind + "network\n" ;
            }
        }
        //      C# -> System.String? Outcome
        // GraphQL -> outcome: String! (scalar)
        if (this.Outcome != null) {
            if (conf.Flat) {
                s += conf.Prefix + "outcome\n" ;
            } else {
                s += ind + "outcome\n" ;
            }
        }
        //      C# -> System.String? PrincipalId
        // GraphQL -> principalId: String! (scalar)
        if (this.PrincipalId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "principalId\n" ;
            } else {
                s += ind + "principalId\n" ;
            }
        }
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (this.Priority != null) {
            if (conf.Flat) {
                s += conf.Prefix + "priority\n" ;
            } else {
                s += ind + "priority\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> NativeType? NativeType
        // GraphQL -> nativeType: NativeType! (enum)
        if (ec.Includes("nativeType",true))
        {
            if(this.NativeType == null) {

                this.NativeType = new NativeType();

            } else {


            }
        }
        else if (this.NativeType != null && ec.Excludes("nativeType",true))
        {
            this.NativeType = null;
        }
        //      C# -> IdentityStatus? Status
        // GraphQL -> status: IdentityStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new IdentityStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? AppliesTo
        // GraphQL -> appliesTo: String! (scalar)
        if (ec.Includes("appliesTo",true))
        {
            if(this.AppliesTo == null) {

                this.AppliesTo = "FETCH";

            } else {


            }
        }
        else if (this.AppliesTo != null && ec.Excludes("appliesTo",true))
        {
            this.AppliesTo = null;
        }
        //      C# -> System.Boolean? IsSystem
        // GraphQL -> isSystem: Boolean! (scalar)
        if (ec.Includes("isSystem",true))
        {
            if(this.IsSystem == null) {

                this.IsSystem = true;

            } else {


            }
        }
        else if (this.IsSystem != null && ec.Excludes("isSystem",true))
        {
            this.IsSystem = null;
        }
        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        if (ec.Includes("lastUpdated",true))
        {
            if(this.LastUpdated == null) {

                this.LastUpdated = new DateTime();

            } else {


            }
        }
        else if (this.LastUpdated != null && ec.Excludes("lastUpdated",true))
        {
            this.LastUpdated = null;
        }
        //      C# -> System.Boolean? MfaRequired
        // GraphQL -> mfaRequired: Boolean (scalar)
        if (ec.Includes("mfaRequired",true))
        {
            if(this.MfaRequired == null) {

                this.MfaRequired = true;

            } else {


            }
        }
        else if (this.MfaRequired != null && ec.Excludes("mfaRequired",true))
        {
            this.MfaRequired = null;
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
        //      C# -> System.String? Network
        // GraphQL -> network: String! (scalar)
        if (ec.Includes("network",true))
        {
            if(this.Network == null) {

                this.Network = "FETCH";

            } else {


            }
        }
        else if (this.Network != null && ec.Excludes("network",true))
        {
            this.Network = null;
        }
        //      C# -> System.String? Outcome
        // GraphQL -> outcome: String! (scalar)
        if (ec.Includes("outcome",true))
        {
            if(this.Outcome == null) {

                this.Outcome = "FETCH";

            } else {


            }
        }
        else if (this.Outcome != null && ec.Excludes("outcome",true))
        {
            this.Outcome = null;
        }
        //      C# -> System.String? PrincipalId
        // GraphQL -> principalId: String! (scalar)
        if (ec.Includes("principalId",true))
        {
            if(this.PrincipalId == null) {

                this.PrincipalId = "FETCH";

            } else {


            }
        }
        else if (this.PrincipalId != null && ec.Excludes("principalId",true))
        {
            this.PrincipalId = null;
        }
        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        if (ec.Includes("priority",true))
        {
            if(this.Priority == null) {

                this.Priority = Int32.MinValue;

            } else {


            }
        }
        else if (this.Priority != null && ec.Excludes("priority",true))
        {
            this.Priority = null;
        }
    }


    #endregion

    } // class OktaConfigurationRule
    
    #endregion

    public static class ListOktaConfigurationRuleExtensions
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
            this List<OktaConfigurationRule> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaConfigurationRule> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaConfigurationRule> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaConfigurationRule());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaConfigurationRule> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types