// PerOrgSessionTimeoutConfig.cs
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
    #region PerOrgSessionTimeoutConfig
    public class PerOrgSessionTimeoutConfig: BaseType
    {
        #region members

        //      C# -> System.Int32? InactivityTimeoutInSeconds
        // GraphQL -> inactivityTimeoutInSeconds: Int! (scalar)
        [JsonProperty("inactivityTimeoutInSeconds")]
        public System.Int32? InactivityTimeoutInSeconds { get; set; }

        //      C# -> System.Boolean? IsInactivityTimeoutEnabled
        // GraphQL -> isInactivityTimeoutEnabled: Boolean! (scalar)
        [JsonProperty("isInactivityTimeoutEnabled")]
        public System.Boolean? IsInactivityTimeoutEnabled { get; set; }

        //      C# -> System.String? OrgId
        // GraphQL -> orgId: String! (scalar)
        [JsonProperty("orgId")]
        public System.String? OrgId { get; set; }

        //      C# -> System.String? OrgName
        // GraphQL -> orgName: String! (scalar)
        [JsonProperty("orgName")]
        public System.String? OrgName { get; set; }

        //      C# -> System.Int32? SessionTimeoutInSeconds
        // GraphQL -> sessionTimeoutInSeconds: Int! (scalar)
        [JsonProperty("sessionTimeoutInSeconds")]
        public System.Int32? SessionTimeoutInSeconds { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "PerOrgSessionTimeoutConfig";
    }

    public PerOrgSessionTimeoutConfig Set(
        System.Int32? InactivityTimeoutInSeconds = null,
        System.Boolean? IsInactivityTimeoutEnabled = null,
        System.String? OrgId = null,
        System.String? OrgName = null,
        System.Int32? SessionTimeoutInSeconds = null
    ) 
    {
        if ( InactivityTimeoutInSeconds != null ) {
            this.InactivityTimeoutInSeconds = InactivityTimeoutInSeconds;
        }
        if ( IsInactivityTimeoutEnabled != null ) {
            this.IsInactivityTimeoutEnabled = IsInactivityTimeoutEnabled;
        }
        if ( OrgId != null ) {
            this.OrgId = OrgId;
        }
        if ( OrgName != null ) {
            this.OrgName = OrgName;
        }
        if ( SessionTimeoutInSeconds != null ) {
            this.SessionTimeoutInSeconds = SessionTimeoutInSeconds;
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
        //      C# -> System.Int32? InactivityTimeoutInSeconds
        // GraphQL -> inactivityTimeoutInSeconds: Int! (scalar)
        if (this.InactivityTimeoutInSeconds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "inactivityTimeoutInSeconds\n" ;
            } else {
                s += ind + "inactivityTimeoutInSeconds\n" ;
            }
        }
        //      C# -> System.Boolean? IsInactivityTimeoutEnabled
        // GraphQL -> isInactivityTimeoutEnabled: Boolean! (scalar)
        if (this.IsInactivityTimeoutEnabled != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isInactivityTimeoutEnabled\n" ;
            } else {
                s += ind + "isInactivityTimeoutEnabled\n" ;
            }
        }
        //      C# -> System.String? OrgId
        // GraphQL -> orgId: String! (scalar)
        if (this.OrgId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "orgId\n" ;
            } else {
                s += ind + "orgId\n" ;
            }
        }
        //      C# -> System.String? OrgName
        // GraphQL -> orgName: String! (scalar)
        if (this.OrgName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "orgName\n" ;
            } else {
                s += ind + "orgName\n" ;
            }
        }
        //      C# -> System.Int32? SessionTimeoutInSeconds
        // GraphQL -> sessionTimeoutInSeconds: Int! (scalar)
        if (this.SessionTimeoutInSeconds != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sessionTimeoutInSeconds\n" ;
            } else {
                s += ind + "sessionTimeoutInSeconds\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? InactivityTimeoutInSeconds
        // GraphQL -> inactivityTimeoutInSeconds: Int! (scalar)
        if (ec.Includes("inactivityTimeoutInSeconds",true))
        {
            if(this.InactivityTimeoutInSeconds == null) {

                this.InactivityTimeoutInSeconds = Int32.MinValue;

            } else {


            }
        }
        else if (this.InactivityTimeoutInSeconds != null && ec.Excludes("inactivityTimeoutInSeconds",true))
        {
            this.InactivityTimeoutInSeconds = null;
        }
        //      C# -> System.Boolean? IsInactivityTimeoutEnabled
        // GraphQL -> isInactivityTimeoutEnabled: Boolean! (scalar)
        if (ec.Includes("isInactivityTimeoutEnabled",true))
        {
            if(this.IsInactivityTimeoutEnabled == null) {

                this.IsInactivityTimeoutEnabled = true;

            } else {


            }
        }
        else if (this.IsInactivityTimeoutEnabled != null && ec.Excludes("isInactivityTimeoutEnabled",true))
        {
            this.IsInactivityTimeoutEnabled = null;
        }
        //      C# -> System.String? OrgId
        // GraphQL -> orgId: String! (scalar)
        if (ec.Includes("orgId",true))
        {
            if(this.OrgId == null) {

                this.OrgId = "FETCH";

            } else {


            }
        }
        else if (this.OrgId != null && ec.Excludes("orgId",true))
        {
            this.OrgId = null;
        }
        //      C# -> System.String? OrgName
        // GraphQL -> orgName: String! (scalar)
        if (ec.Includes("orgName",true))
        {
            if(this.OrgName == null) {

                this.OrgName = "FETCH";

            } else {


            }
        }
        else if (this.OrgName != null && ec.Excludes("orgName",true))
        {
            this.OrgName = null;
        }
        //      C# -> System.Int32? SessionTimeoutInSeconds
        // GraphQL -> sessionTimeoutInSeconds: Int! (scalar)
        if (ec.Includes("sessionTimeoutInSeconds",true))
        {
            if(this.SessionTimeoutInSeconds == null) {

                this.SessionTimeoutInSeconds = Int32.MinValue;

            } else {


            }
        }
        else if (this.SessionTimeoutInSeconds != null && ec.Excludes("sessionTimeoutInSeconds",true))
        {
            this.SessionTimeoutInSeconds = null;
        }
    }


    #endregion

    } // class PerOrgSessionTimeoutConfig
    
    #endregion

    public static class ListPerOrgSessionTimeoutConfigExtensions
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
            this List<PerOrgSessionTimeoutConfig> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<PerOrgSessionTimeoutConfig> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<PerOrgSessionTimeoutConfig> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new PerOrgSessionTimeoutConfig());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<PerOrgSessionTimeoutConfig> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types