// ActiveDirectoryForestRestoreInfo.cs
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
    #region ActiveDirectoryForestRestoreInfo
    public class ActiveDirectoryForestRestoreInfo: BaseType
    {
        #region members

        //      C# -> ForestRecoveryStepStatus? DnsRegistrationStatus
        // GraphQL -> dnsRegistrationStatus: ForestRecoveryStepStatus (enum)
        [JsonProperty("dnsRegistrationStatus")]
        public ForestRecoveryStepStatus? DnsRegistrationStatus { get; set; }

        //      C# -> System.String? PromotedDcFqdn
        // GraphQL -> promotedDcFqdn: String (scalar)
        [JsonProperty("promotedDcFqdn")]
        public System.String? PromotedDcFqdn { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ActiveDirectoryForestRestoreInfo";
    }

    public ActiveDirectoryForestRestoreInfo Set(
        ForestRecoveryStepStatus? DnsRegistrationStatus = null,
        System.String? PromotedDcFqdn = null
    ) 
    {
        if ( DnsRegistrationStatus != null ) {
            this.DnsRegistrationStatus = DnsRegistrationStatus;
        }
        if ( PromotedDcFqdn != null ) {
            this.PromotedDcFqdn = PromotedDcFqdn;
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
        //      C# -> ForestRecoveryStepStatus? DnsRegistrationStatus
        // GraphQL -> dnsRegistrationStatus: ForestRecoveryStepStatus (enum)
        if (this.DnsRegistrationStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "dnsRegistrationStatus\n" ;
            } else {
                s += ind + "dnsRegistrationStatus\n" ;
            }
        }
        //      C# -> System.String? PromotedDcFqdn
        // GraphQL -> promotedDcFqdn: String (scalar)
        if (this.PromotedDcFqdn != null) {
            if (conf.Flat) {
                s += conf.Prefix + "promotedDcFqdn\n" ;
            } else {
                s += ind + "promotedDcFqdn\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ForestRecoveryStepStatus? DnsRegistrationStatus
        // GraphQL -> dnsRegistrationStatus: ForestRecoveryStepStatus (enum)
        if (ec.Includes("dnsRegistrationStatus",true))
        {
            if(this.DnsRegistrationStatus == null) {

                this.DnsRegistrationStatus = new ForestRecoveryStepStatus();

            } else {


            }
        }
        else if (this.DnsRegistrationStatus != null && ec.Excludes("dnsRegistrationStatus",true))
        {
            this.DnsRegistrationStatus = null;
        }
        //      C# -> System.String? PromotedDcFqdn
        // GraphQL -> promotedDcFqdn: String (scalar)
        if (ec.Includes("promotedDcFqdn",true))
        {
            if(this.PromotedDcFqdn == null) {

                this.PromotedDcFqdn = "FETCH";

            } else {


            }
        }
        else if (this.PromotedDcFqdn != null && ec.Excludes("promotedDcFqdn",true))
        {
            this.PromotedDcFqdn = null;
        }
    }


    #endregion

    } // class ActiveDirectoryForestRestoreInfo
    
    #endregion

    public static class ListActiveDirectoryForestRestoreInfoExtensions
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
            this List<ActiveDirectoryForestRestoreInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ActiveDirectoryForestRestoreInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ActiveDirectoryForestRestoreInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ActiveDirectoryForestRestoreInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ActiveDirectoryForestRestoreInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types