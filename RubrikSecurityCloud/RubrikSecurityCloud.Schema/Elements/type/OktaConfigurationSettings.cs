// OktaConfigurationSettings.cs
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
    #region OktaConfigurationSettings
    public class OktaConfigurationSettings: BaseType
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

        //      C# -> System.String? Description
        // GraphQL -> description: String! (scalar)
        [JsonProperty("description")]
        public System.String? Description { get; set; }

        //      C# -> System.Boolean? IsSystem
        // GraphQL -> isSystem: Boolean! (scalar)
        [JsonProperty("isSystem")]
        public System.Boolean? IsSystem { get; set; }

        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        [JsonProperty("lastUpdated")]
        public DateTime? LastUpdated { get; set; }

        //      C# -> System.String? PolicyType
        // GraphQL -> policyType: String! (scalar)
        [JsonProperty("policyType")]
        public System.String? PolicyType { get; set; }

        //      C# -> System.Int32? Priority
        // GraphQL -> priority: Int! (scalar)
        [JsonProperty("priority")]
        public System.Int32? Priority { get; set; }

        //      C# -> System.String? RawJson
        // GraphQL -> rawJson: String! (scalar)
        [JsonProperty("rawJson")]
        public System.String? RawJson { get; set; }

        //      C# -> System.String? UniformJson
        // GraphQL -> uniformJson: String! (scalar)
        [JsonProperty("uniformJson")]
        public System.String? UniformJson { get; set; }

        //      C# -> OktaConfigurationRef? Parent
        // GraphQL -> parent: OktaConfigurationRef (type)
        [JsonProperty("parent")]
        public OktaConfigurationRef? Parent { get; set; }

        //      C# -> OktaConfigurationRef? Root
        // GraphQL -> root: OktaConfigurationRef (type)
        [JsonProperty("root")]
        public OktaConfigurationRef? Root { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaConfigurationSettings";
    }

    public OktaConfigurationSettings Set(
        NativeType? NativeType = null,
        IdentityStatus? Status = null,
        System.String? Description = null,
        System.Boolean? IsSystem = null,
        DateTime? LastUpdated = null,
        System.String? PolicyType = null,
        System.Int32? Priority = null,
        System.String? RawJson = null,
        System.String? UniformJson = null,
        OktaConfigurationRef? Parent = null,
        OktaConfigurationRef? Root = null
    ) 
    {
        if ( NativeType != null ) {
            this.NativeType = NativeType;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Description != null ) {
            this.Description = Description;
        }
        if ( IsSystem != null ) {
            this.IsSystem = IsSystem;
        }
        if ( LastUpdated != null ) {
            this.LastUpdated = LastUpdated;
        }
        if ( PolicyType != null ) {
            this.PolicyType = PolicyType;
        }
        if ( Priority != null ) {
            this.Priority = Priority;
        }
        if ( RawJson != null ) {
            this.RawJson = RawJson;
        }
        if ( UniformJson != null ) {
            this.UniformJson = UniformJson;
        }
        if ( Parent != null ) {
            this.Parent = Parent;
        }
        if ( Root != null ) {
            this.Root = Root;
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
        //      C# -> System.String? Description
        // GraphQL -> description: String! (scalar)
        if (this.Description != null) {
            if (conf.Flat) {
                s += conf.Prefix + "description\n" ;
            } else {
                s += ind + "description\n" ;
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
        //      C# -> System.String? PolicyType
        // GraphQL -> policyType: String! (scalar)
        if (this.PolicyType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "policyType\n" ;
            } else {
                s += ind + "policyType\n" ;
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
        //      C# -> System.String? RawJson
        // GraphQL -> rawJson: String! (scalar)
        if (this.RawJson != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rawJson\n" ;
            } else {
                s += ind + "rawJson\n" ;
            }
        }
        //      C# -> System.String? UniformJson
        // GraphQL -> uniformJson: String! (scalar)
        if (this.UniformJson != null) {
            if (conf.Flat) {
                s += conf.Prefix + "uniformJson\n" ;
            } else {
                s += ind + "uniformJson\n" ;
            }
        }
        //      C# -> OktaConfigurationRef? Parent
        // GraphQL -> parent: OktaConfigurationRef (type)
        if (this.Parent != null) {
            var fspec = this.Parent.AsFieldSpec(conf.Child("parent"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "parent" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> OktaConfigurationRef? Root
        // GraphQL -> root: OktaConfigurationRef (type)
        if (this.Root != null) {
            var fspec = this.Root.AsFieldSpec(conf.Child("root"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "root" + " " + "{\n" + fspec + ind + "}\n" ;
                }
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
        //      C# -> System.String? Description
        // GraphQL -> description: String! (scalar)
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
        //      C# -> System.String? PolicyType
        // GraphQL -> policyType: String! (scalar)
        if (ec.Includes("policyType",true))
        {
            if(this.PolicyType == null) {

                this.PolicyType = "FETCH";

            } else {


            }
        }
        else if (this.PolicyType != null && ec.Excludes("policyType",true))
        {
            this.PolicyType = null;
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
        //      C# -> System.String? RawJson
        // GraphQL -> rawJson: String! (scalar)
        if (ec.Includes("rawJson",true))
        {
            if(this.RawJson == null) {

                this.RawJson = "FETCH";

            } else {


            }
        }
        else if (this.RawJson != null && ec.Excludes("rawJson",true))
        {
            this.RawJson = null;
        }
        //      C# -> System.String? UniformJson
        // GraphQL -> uniformJson: String! (scalar)
        if (ec.Includes("uniformJson",true))
        {
            if(this.UniformJson == null) {

                this.UniformJson = "FETCH";

            } else {


            }
        }
        else if (this.UniformJson != null && ec.Excludes("uniformJson",true))
        {
            this.UniformJson = null;
        }
        //      C# -> OktaConfigurationRef? Parent
        // GraphQL -> parent: OktaConfigurationRef (type)
        if (ec.Includes("parent",false))
        {
            if(this.Parent == null) {

                this.Parent = new OktaConfigurationRef();
                this.Parent.ApplyExploratoryFieldSpec(ec.NewChild("parent"));

            } else {

                this.Parent.ApplyExploratoryFieldSpec(ec.NewChild("parent"));

            }
        }
        else if (this.Parent != null && ec.Excludes("parent",false))
        {
            this.Parent = null;
        }
        //      C# -> OktaConfigurationRef? Root
        // GraphQL -> root: OktaConfigurationRef (type)
        if (ec.Includes("root",false))
        {
            if(this.Root == null) {

                this.Root = new OktaConfigurationRef();
                this.Root.ApplyExploratoryFieldSpec(ec.NewChild("root"));

            } else {

                this.Root.ApplyExploratoryFieldSpec(ec.NewChild("root"));

            }
        }
        else if (this.Root != null && ec.Excludes("root",false))
        {
            this.Root = null;
        }
    }


    #endregion

    } // class OktaConfigurationSettings
    
    #endregion

    public static class ListOktaConfigurationSettingsExtensions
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
            this List<OktaConfigurationSettings> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaConfigurationSettings> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaConfigurationSettings> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaConfigurationSettings());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaConfigurationSettings> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types