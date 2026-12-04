// GetSpExplicitReply.cs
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
    #region GetSpExplicitReply
    public class GetSpExplicitReply: BaseType
    {
        #region members

        //      C# -> System.String? ApplicationCallbackUrl
        // GraphQL -> applicationCallbackUrl: String! (scalar)
        [JsonProperty("applicationCallbackUrl")]
        public System.String? ApplicationCallbackUrl { get; set; }

        //      C# -> System.String? EncryptionCertificate
        // GraphQL -> encryptionCertificate: String! (scalar)
        [JsonProperty("encryptionCertificate")]
        public System.String? EncryptionCertificate { get; set; }

        //      C# -> DateTime? EncryptionCertificateExpirationDate
        // GraphQL -> encryptionCertificateExpirationDate: DateTime! (scalar)
        [JsonProperty("encryptionCertificateExpirationDate")]
        public DateTime? EncryptionCertificateExpirationDate { get; set; }

        //      C# -> System.String? EncryptionCertificateFid
        // GraphQL -> encryptionCertificateFid: String! (scalar)
        [JsonProperty("encryptionCertificateFid")]
        public System.String? EncryptionCertificateFid { get; set; }

        //      C# -> System.String? SigningCertificate
        // GraphQL -> signingCertificate: String! (scalar)
        [JsonProperty("signingCertificate")]
        public System.String? SigningCertificate { get; set; }

        //      C# -> DateTime? SigningCertificateExpirationDate
        // GraphQL -> signingCertificateExpirationDate: DateTime! (scalar)
        [JsonProperty("signingCertificateExpirationDate")]
        public DateTime? SigningCertificateExpirationDate { get; set; }

        //      C# -> System.String? SigningCertificateFid
        // GraphQL -> signingCertificateFid: String! (scalar)
        [JsonProperty("signingCertificateFid")]
        public System.String? SigningCertificateFid { get; set; }

        //      C# -> System.String? SpEntityId
        // GraphQL -> spEntityId: String! (scalar)
        [JsonProperty("spEntityId")]
        public System.String? SpEntityId { get; set; }

        //      C# -> System.Boolean? UsingDefaultEncryptionCert
        // GraphQL -> usingDefaultEncryptionCert: Boolean! (scalar)
        [JsonProperty("usingDefaultEncryptionCert")]
        public System.Boolean? UsingDefaultEncryptionCert { get; set; }

        //      C# -> System.Boolean? UsingDefaultSigningCert
        // GraphQL -> usingDefaultSigningCert: Boolean! (scalar)
        [JsonProperty("usingDefaultSigningCert")]
        public System.Boolean? UsingDefaultSigningCert { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GetSPExplicitReply";
    }

    public GetSpExplicitReply Set(
        System.String? ApplicationCallbackUrl = null,
        System.String? EncryptionCertificate = null,
        DateTime? EncryptionCertificateExpirationDate = null,
        System.String? EncryptionCertificateFid = null,
        System.String? SigningCertificate = null,
        DateTime? SigningCertificateExpirationDate = null,
        System.String? SigningCertificateFid = null,
        System.String? SpEntityId = null,
        System.Boolean? UsingDefaultEncryptionCert = null,
        System.Boolean? UsingDefaultSigningCert = null
    ) 
    {
        if ( ApplicationCallbackUrl != null ) {
            this.ApplicationCallbackUrl = ApplicationCallbackUrl;
        }
        if ( EncryptionCertificate != null ) {
            this.EncryptionCertificate = EncryptionCertificate;
        }
        if ( EncryptionCertificateExpirationDate != null ) {
            this.EncryptionCertificateExpirationDate = EncryptionCertificateExpirationDate;
        }
        if ( EncryptionCertificateFid != null ) {
            this.EncryptionCertificateFid = EncryptionCertificateFid;
        }
        if ( SigningCertificate != null ) {
            this.SigningCertificate = SigningCertificate;
        }
        if ( SigningCertificateExpirationDate != null ) {
            this.SigningCertificateExpirationDate = SigningCertificateExpirationDate;
        }
        if ( SigningCertificateFid != null ) {
            this.SigningCertificateFid = SigningCertificateFid;
        }
        if ( SpEntityId != null ) {
            this.SpEntityId = SpEntityId;
        }
        if ( UsingDefaultEncryptionCert != null ) {
            this.UsingDefaultEncryptionCert = UsingDefaultEncryptionCert;
        }
        if ( UsingDefaultSigningCert != null ) {
            this.UsingDefaultSigningCert = UsingDefaultSigningCert;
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
        //      C# -> System.String? ApplicationCallbackUrl
        // GraphQL -> applicationCallbackUrl: String! (scalar)
        if (this.ApplicationCallbackUrl != null) {
            if (conf.Flat) {
                s += conf.Prefix + "applicationCallbackUrl\n" ;
            } else {
                s += ind + "applicationCallbackUrl\n" ;
            }
        }
        //      C# -> System.String? EncryptionCertificate
        // GraphQL -> encryptionCertificate: String! (scalar)
        if (this.EncryptionCertificate != null) {
            if (conf.Flat) {
                s += conf.Prefix + "encryptionCertificate\n" ;
            } else {
                s += ind + "encryptionCertificate\n" ;
            }
        }
        //      C# -> DateTime? EncryptionCertificateExpirationDate
        // GraphQL -> encryptionCertificateExpirationDate: DateTime! (scalar)
        if (this.EncryptionCertificateExpirationDate != null) {
            if (conf.Flat) {
                s += conf.Prefix + "encryptionCertificateExpirationDate\n" ;
            } else {
                s += ind + "encryptionCertificateExpirationDate\n" ;
            }
        }
        //      C# -> System.String? EncryptionCertificateFid
        // GraphQL -> encryptionCertificateFid: String! (scalar)
        if (this.EncryptionCertificateFid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "encryptionCertificateFid\n" ;
            } else {
                s += ind + "encryptionCertificateFid\n" ;
            }
        }
        //      C# -> System.String? SigningCertificate
        // GraphQL -> signingCertificate: String! (scalar)
        if (this.SigningCertificate != null) {
            if (conf.Flat) {
                s += conf.Prefix + "signingCertificate\n" ;
            } else {
                s += ind + "signingCertificate\n" ;
            }
        }
        //      C# -> DateTime? SigningCertificateExpirationDate
        // GraphQL -> signingCertificateExpirationDate: DateTime! (scalar)
        if (this.SigningCertificateExpirationDate != null) {
            if (conf.Flat) {
                s += conf.Prefix + "signingCertificateExpirationDate\n" ;
            } else {
                s += ind + "signingCertificateExpirationDate\n" ;
            }
        }
        //      C# -> System.String? SigningCertificateFid
        // GraphQL -> signingCertificateFid: String! (scalar)
        if (this.SigningCertificateFid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "signingCertificateFid\n" ;
            } else {
                s += ind + "signingCertificateFid\n" ;
            }
        }
        //      C# -> System.String? SpEntityId
        // GraphQL -> spEntityId: String! (scalar)
        if (this.SpEntityId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "spEntityId\n" ;
            } else {
                s += ind + "spEntityId\n" ;
            }
        }
        //      C# -> System.Boolean? UsingDefaultEncryptionCert
        // GraphQL -> usingDefaultEncryptionCert: Boolean! (scalar)
        if (this.UsingDefaultEncryptionCert != null) {
            if (conf.Flat) {
                s += conf.Prefix + "usingDefaultEncryptionCert\n" ;
            } else {
                s += ind + "usingDefaultEncryptionCert\n" ;
            }
        }
        //      C# -> System.Boolean? UsingDefaultSigningCert
        // GraphQL -> usingDefaultSigningCert: Boolean! (scalar)
        if (this.UsingDefaultSigningCert != null) {
            if (conf.Flat) {
                s += conf.Prefix + "usingDefaultSigningCert\n" ;
            } else {
                s += ind + "usingDefaultSigningCert\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? ApplicationCallbackUrl
        // GraphQL -> applicationCallbackUrl: String! (scalar)
        if (ec.Includes("applicationCallbackUrl",true))
        {
            if(this.ApplicationCallbackUrl == null) {

                this.ApplicationCallbackUrl = "FETCH";

            } else {


            }
        }
        else if (this.ApplicationCallbackUrl != null && ec.Excludes("applicationCallbackUrl",true))
        {
            this.ApplicationCallbackUrl = null;
        }
        //      C# -> System.String? EncryptionCertificate
        // GraphQL -> encryptionCertificate: String! (scalar)
        if (ec.Includes("encryptionCertificate",true))
        {
            if(this.EncryptionCertificate == null) {

                this.EncryptionCertificate = "FETCH";

            } else {


            }
        }
        else if (this.EncryptionCertificate != null && ec.Excludes("encryptionCertificate",true))
        {
            this.EncryptionCertificate = null;
        }
        //      C# -> DateTime? EncryptionCertificateExpirationDate
        // GraphQL -> encryptionCertificateExpirationDate: DateTime! (scalar)
        if (ec.Includes("encryptionCertificateExpirationDate",true))
        {
            if(this.EncryptionCertificateExpirationDate == null) {

                this.EncryptionCertificateExpirationDate = new DateTime();

            } else {


            }
        }
        else if (this.EncryptionCertificateExpirationDate != null && ec.Excludes("encryptionCertificateExpirationDate",true))
        {
            this.EncryptionCertificateExpirationDate = null;
        }
        //      C# -> System.String? EncryptionCertificateFid
        // GraphQL -> encryptionCertificateFid: String! (scalar)
        if (ec.Includes("encryptionCertificateFid",true))
        {
            if(this.EncryptionCertificateFid == null) {

                this.EncryptionCertificateFid = "FETCH";

            } else {


            }
        }
        else if (this.EncryptionCertificateFid != null && ec.Excludes("encryptionCertificateFid",true))
        {
            this.EncryptionCertificateFid = null;
        }
        //      C# -> System.String? SigningCertificate
        // GraphQL -> signingCertificate: String! (scalar)
        if (ec.Includes("signingCertificate",true))
        {
            if(this.SigningCertificate == null) {

                this.SigningCertificate = "FETCH";

            } else {


            }
        }
        else if (this.SigningCertificate != null && ec.Excludes("signingCertificate",true))
        {
            this.SigningCertificate = null;
        }
        //      C# -> DateTime? SigningCertificateExpirationDate
        // GraphQL -> signingCertificateExpirationDate: DateTime! (scalar)
        if (ec.Includes("signingCertificateExpirationDate",true))
        {
            if(this.SigningCertificateExpirationDate == null) {

                this.SigningCertificateExpirationDate = new DateTime();

            } else {


            }
        }
        else if (this.SigningCertificateExpirationDate != null && ec.Excludes("signingCertificateExpirationDate",true))
        {
            this.SigningCertificateExpirationDate = null;
        }
        //      C# -> System.String? SigningCertificateFid
        // GraphQL -> signingCertificateFid: String! (scalar)
        if (ec.Includes("signingCertificateFid",true))
        {
            if(this.SigningCertificateFid == null) {

                this.SigningCertificateFid = "FETCH";

            } else {


            }
        }
        else if (this.SigningCertificateFid != null && ec.Excludes("signingCertificateFid",true))
        {
            this.SigningCertificateFid = null;
        }
        //      C# -> System.String? SpEntityId
        // GraphQL -> spEntityId: String! (scalar)
        if (ec.Includes("spEntityId",true))
        {
            if(this.SpEntityId == null) {

                this.SpEntityId = "FETCH";

            } else {


            }
        }
        else if (this.SpEntityId != null && ec.Excludes("spEntityId",true))
        {
            this.SpEntityId = null;
        }
        //      C# -> System.Boolean? UsingDefaultEncryptionCert
        // GraphQL -> usingDefaultEncryptionCert: Boolean! (scalar)
        if (ec.Includes("usingDefaultEncryptionCert",true))
        {
            if(this.UsingDefaultEncryptionCert == null) {

                this.UsingDefaultEncryptionCert = true;

            } else {


            }
        }
        else if (this.UsingDefaultEncryptionCert != null && ec.Excludes("usingDefaultEncryptionCert",true))
        {
            this.UsingDefaultEncryptionCert = null;
        }
        //      C# -> System.Boolean? UsingDefaultSigningCert
        // GraphQL -> usingDefaultSigningCert: Boolean! (scalar)
        if (ec.Includes("usingDefaultSigningCert",true))
        {
            if(this.UsingDefaultSigningCert == null) {

                this.UsingDefaultSigningCert = true;

            } else {


            }
        }
        else if (this.UsingDefaultSigningCert != null && ec.Excludes("usingDefaultSigningCert",true))
        {
            this.UsingDefaultSigningCert = null;
        }
    }


    #endregion

    } // class GetSpExplicitReply
    
    #endregion

    public static class ListGetSpExplicitReplyExtensions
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
            this List<GetSpExplicitReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GetSpExplicitReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GetSpExplicitReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GetSpExplicitReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GetSpExplicitReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types