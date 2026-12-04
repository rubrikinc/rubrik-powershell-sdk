// CertificateAuthoritySettingsReply.cs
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
    #region CertificateAuthoritySettingsReply
    public class CertificateAuthoritySettingsReply: BaseType
    {
        #region members

        //      C# -> System.Int32? RbaCertificateLifetimeInDays
        // GraphQL -> rbaCertificateLifetimeInDays: Int! (scalar)
        [JsonProperty("rbaCertificateLifetimeInDays")]
        public System.Int32? RbaCertificateLifetimeInDays { get; set; }

        //      C# -> System.Int32? RenewBeforeExpirationInDays
        // GraphQL -> renewBeforeExpirationInDays: Int! (scalar)
        [JsonProperty("renewBeforeExpirationInDays")]
        public System.Int32? RenewBeforeExpirationInDays { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "CertificateAuthoritySettingsReply";
    }

    public CertificateAuthoritySettingsReply Set(
        System.Int32? RbaCertificateLifetimeInDays = null,
        System.Int32? RenewBeforeExpirationInDays = null
    ) 
    {
        if ( RbaCertificateLifetimeInDays != null ) {
            this.RbaCertificateLifetimeInDays = RbaCertificateLifetimeInDays;
        }
        if ( RenewBeforeExpirationInDays != null ) {
            this.RenewBeforeExpirationInDays = RenewBeforeExpirationInDays;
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
        //      C# -> System.Int32? RbaCertificateLifetimeInDays
        // GraphQL -> rbaCertificateLifetimeInDays: Int! (scalar)
        if (this.RbaCertificateLifetimeInDays != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rbaCertificateLifetimeInDays\n" ;
            } else {
                s += ind + "rbaCertificateLifetimeInDays\n" ;
            }
        }
        //      C# -> System.Int32? RenewBeforeExpirationInDays
        // GraphQL -> renewBeforeExpirationInDays: Int! (scalar)
        if (this.RenewBeforeExpirationInDays != null) {
            if (conf.Flat) {
                s += conf.Prefix + "renewBeforeExpirationInDays\n" ;
            } else {
                s += ind + "renewBeforeExpirationInDays\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? RbaCertificateLifetimeInDays
        // GraphQL -> rbaCertificateLifetimeInDays: Int! (scalar)
        if (ec.Includes("rbaCertificateLifetimeInDays",true))
        {
            if(this.RbaCertificateLifetimeInDays == null) {

                this.RbaCertificateLifetimeInDays = Int32.MinValue;

            } else {


            }
        }
        else if (this.RbaCertificateLifetimeInDays != null && ec.Excludes("rbaCertificateLifetimeInDays",true))
        {
            this.RbaCertificateLifetimeInDays = null;
        }
        //      C# -> System.Int32? RenewBeforeExpirationInDays
        // GraphQL -> renewBeforeExpirationInDays: Int! (scalar)
        if (ec.Includes("renewBeforeExpirationInDays",true))
        {
            if(this.RenewBeforeExpirationInDays == null) {

                this.RenewBeforeExpirationInDays = Int32.MinValue;

            } else {


            }
        }
        else if (this.RenewBeforeExpirationInDays != null && ec.Excludes("renewBeforeExpirationInDays",true))
        {
            this.RenewBeforeExpirationInDays = null;
        }
    }


    #endregion

    } // class CertificateAuthoritySettingsReply
    
    #endregion

    public static class ListCertificateAuthoritySettingsReplyExtensions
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
            this List<CertificateAuthoritySettingsReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<CertificateAuthoritySettingsReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<CertificateAuthoritySettingsReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new CertificateAuthoritySettingsReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<CertificateAuthoritySettingsReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types