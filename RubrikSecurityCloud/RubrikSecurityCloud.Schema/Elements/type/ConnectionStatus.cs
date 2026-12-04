// ConnectionStatus.cs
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
    #region ConnectionStatus
    public class ConnectionStatus: BaseType
    {
        #region members

        //      C# -> SaasAuthenticationMethod? AuthenticationMethod
        // GraphQL -> authenticationMethod: SaasAuthenticationMethod (enum)
        [JsonProperty("authenticationMethod")]
        public SaasAuthenticationMethod? AuthenticationMethod { get; set; }

        //      C# -> SaasConnectionStatus? Status
        // GraphQL -> status: SaasConnectionStatus! (enum)
        [JsonProperty("status")]
        public SaasConnectionStatus? Status { get; set; }

        //      C# -> DateTime? ExpirationTime
        // GraphQL -> expirationTime: DateTime (scalar)
        [JsonProperty("expirationTime")]
        public DateTime? ExpirationTime { get; set; }

        //      C# -> System.Boolean? IsAppUpgradeRequired
        // GraphQL -> isAppUpgradeRequired: Boolean! (scalar)
        [JsonProperty("isAppUpgradeRequired")]
        public System.Boolean? IsAppUpgradeRequired { get; set; }

        //      C# -> DateTime? LastUpdated
        // GraphQL -> lastUpdated: DateTime (scalar)
        [JsonProperty("lastUpdated")]
        public DateTime? LastUpdated { get; set; }

        //      C# -> System.String? OrgId
        // GraphQL -> orgId: UUID! (scalar)
        [JsonProperty("orgId")]
        public System.String? OrgId { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ConnectionStatus";
    }

    public ConnectionStatus Set(
        SaasAuthenticationMethod? AuthenticationMethod = null,
        SaasConnectionStatus? Status = null,
        DateTime? ExpirationTime = null,
        System.Boolean? IsAppUpgradeRequired = null,
        DateTime? LastUpdated = null,
        System.String? OrgId = null
    ) 
    {
        if ( AuthenticationMethod != null ) {
            this.AuthenticationMethod = AuthenticationMethod;
        }
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ExpirationTime != null ) {
            this.ExpirationTime = ExpirationTime;
        }
        if ( IsAppUpgradeRequired != null ) {
            this.IsAppUpgradeRequired = IsAppUpgradeRequired;
        }
        if ( LastUpdated != null ) {
            this.LastUpdated = LastUpdated;
        }
        if ( OrgId != null ) {
            this.OrgId = OrgId;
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
        //      C# -> SaasAuthenticationMethod? AuthenticationMethod
        // GraphQL -> authenticationMethod: SaasAuthenticationMethod (enum)
        if (this.AuthenticationMethod != null) {
            if (conf.Flat) {
                s += conf.Prefix + "authenticationMethod\n" ;
            } else {
                s += ind + "authenticationMethod\n" ;
            }
        }
        //      C# -> SaasConnectionStatus? Status
        // GraphQL -> status: SaasConnectionStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> DateTime? ExpirationTime
        // GraphQL -> expirationTime: DateTime (scalar)
        if (this.ExpirationTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "expirationTime\n" ;
            } else {
                s += ind + "expirationTime\n" ;
            }
        }
        //      C# -> System.Boolean? IsAppUpgradeRequired
        // GraphQL -> isAppUpgradeRequired: Boolean! (scalar)
        if (this.IsAppUpgradeRequired != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isAppUpgradeRequired\n" ;
            } else {
                s += ind + "isAppUpgradeRequired\n" ;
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
        //      C# -> System.String? OrgId
        // GraphQL -> orgId: UUID! (scalar)
        if (this.OrgId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "orgId\n" ;
            } else {
                s += ind + "orgId\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> SaasAuthenticationMethod? AuthenticationMethod
        // GraphQL -> authenticationMethod: SaasAuthenticationMethod (enum)
        if (ec.Includes("authenticationMethod",true))
        {
            if(this.AuthenticationMethod == null) {

                this.AuthenticationMethod = new SaasAuthenticationMethod();

            } else {


            }
        }
        else if (this.AuthenticationMethod != null && ec.Excludes("authenticationMethod",true))
        {
            this.AuthenticationMethod = null;
        }
        //      C# -> SaasConnectionStatus? Status
        // GraphQL -> status: SaasConnectionStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new SaasConnectionStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> DateTime? ExpirationTime
        // GraphQL -> expirationTime: DateTime (scalar)
        if (ec.Includes("expirationTime",true))
        {
            if(this.ExpirationTime == null) {

                this.ExpirationTime = new DateTime();

            } else {


            }
        }
        else if (this.ExpirationTime != null && ec.Excludes("expirationTime",true))
        {
            this.ExpirationTime = null;
        }
        //      C# -> System.Boolean? IsAppUpgradeRequired
        // GraphQL -> isAppUpgradeRequired: Boolean! (scalar)
        if (ec.Includes("isAppUpgradeRequired",true))
        {
            if(this.IsAppUpgradeRequired == null) {

                this.IsAppUpgradeRequired = true;

            } else {


            }
        }
        else if (this.IsAppUpgradeRequired != null && ec.Excludes("isAppUpgradeRequired",true))
        {
            this.IsAppUpgradeRequired = null;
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
        //      C# -> System.String? OrgId
        // GraphQL -> orgId: UUID! (scalar)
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
    }


    #endregion

    } // class ConnectionStatus
    
    #endregion

    public static class ListConnectionStatusExtensions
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
            this List<ConnectionStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ConnectionStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ConnectionStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ConnectionStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ConnectionStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types