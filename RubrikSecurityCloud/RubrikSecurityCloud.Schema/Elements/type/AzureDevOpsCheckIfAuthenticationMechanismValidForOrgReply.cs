// AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply.cs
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
    #region AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply
    public class AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply: BaseType
    {
        #region members

        //      C# -> System.Boolean? IsNonoauthSupported
        // GraphQL -> isNonoauthSupported: Boolean! (scalar)
        [JsonProperty("isNonoauthSupported")]
        public System.Boolean? IsNonoauthSupported { get; set; }

        //      C# -> System.Boolean? IsOauthSupported
        // GraphQL -> isOauthSupported: Boolean! (scalar)
        [JsonProperty("isOauthSupported")]
        public System.Boolean? IsOauthSupported { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply";
    }

    public AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply Set(
        System.Boolean? IsNonoauthSupported = null,
        System.Boolean? IsOauthSupported = null
    ) 
    {
        if ( IsNonoauthSupported != null ) {
            this.IsNonoauthSupported = IsNonoauthSupported;
        }
        if ( IsOauthSupported != null ) {
            this.IsOauthSupported = IsOauthSupported;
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
        //      C# -> System.Boolean? IsNonoauthSupported
        // GraphQL -> isNonoauthSupported: Boolean! (scalar)
        if (this.IsNonoauthSupported != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isNonoauthSupported\n" ;
            } else {
                s += ind + "isNonoauthSupported\n" ;
            }
        }
        //      C# -> System.Boolean? IsOauthSupported
        // GraphQL -> isOauthSupported: Boolean! (scalar)
        if (this.IsOauthSupported != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isOauthSupported\n" ;
            } else {
                s += ind + "isOauthSupported\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Boolean? IsNonoauthSupported
        // GraphQL -> isNonoauthSupported: Boolean! (scalar)
        if (ec.Includes("isNonoauthSupported",true))
        {
            if(this.IsNonoauthSupported == null) {

                this.IsNonoauthSupported = true;

            } else {


            }
        }
        else if (this.IsNonoauthSupported != null && ec.Excludes("isNonoauthSupported",true))
        {
            this.IsNonoauthSupported = null;
        }
        //      C# -> System.Boolean? IsOauthSupported
        // GraphQL -> isOauthSupported: Boolean! (scalar)
        if (ec.Includes("isOauthSupported",true))
        {
            if(this.IsOauthSupported == null) {

                this.IsOauthSupported = true;

            } else {


            }
        }
        else if (this.IsOauthSupported != null && ec.Excludes("isOauthSupported",true))
        {
            this.IsOauthSupported = null;
        }
    }


    #endregion

    } // class AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply
    
    #endregion

    public static class ListAzureDevOpsCheckIfAuthenticationMechanismValidForOrgReplyExtensions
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
            this List<AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AzureDevOpsCheckIfAuthenticationMechanismValidForOrgReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types