// EntraIdAdminConsentRequestPolicy.cs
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
    #region EntraIdAdminConsentRequestPolicy
    public class EntraIdAdminConsentRequestPolicy: BaseType
    {
        #region members

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.Boolean? IsEnabled
        // GraphQL -> isEnabled: Boolean (scalar)
        [JsonProperty("isEnabled")]
        public System.Boolean? IsEnabled { get; set; }

        //      C# -> System.Boolean? NotifyReviewers
        // GraphQL -> notifyReviewers: Boolean (scalar)
        [JsonProperty("notifyReviewers")]
        public System.Boolean? NotifyReviewers { get; set; }

        //      C# -> System.Boolean? RemindersEnabled
        // GraphQL -> remindersEnabled: Boolean (scalar)
        [JsonProperty("remindersEnabled")]
        public System.Boolean? RemindersEnabled { get; set; }

        //      C# -> System.Int32? RequestDurationInDays
        // GraphQL -> requestDurationInDays: Int (scalar)
        [JsonProperty("requestDurationInDays")]
        public System.Int32? RequestDurationInDays { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "EntraIdAdminConsentRequestPolicy";
    }

    public EntraIdAdminConsentRequestPolicy Set(
        System.String? Id = null,
        System.Boolean? IsEnabled = null,
        System.Boolean? NotifyReviewers = null,
        System.Boolean? RemindersEnabled = null,
        System.Int32? RequestDurationInDays = null
    ) 
    {
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( IsEnabled != null ) {
            this.IsEnabled = IsEnabled;
        }
        if ( NotifyReviewers != null ) {
            this.NotifyReviewers = NotifyReviewers;
        }
        if ( RemindersEnabled != null ) {
            this.RemindersEnabled = RemindersEnabled;
        }
        if ( RequestDurationInDays != null ) {
            this.RequestDurationInDays = RequestDurationInDays;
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
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.Boolean? IsEnabled
        // GraphQL -> isEnabled: Boolean (scalar)
        if (this.IsEnabled != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isEnabled\n" ;
            } else {
                s += ind + "isEnabled\n" ;
            }
        }
        //      C# -> System.Boolean? NotifyReviewers
        // GraphQL -> notifyReviewers: Boolean (scalar)
        if (this.NotifyReviewers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "notifyReviewers\n" ;
            } else {
                s += ind + "notifyReviewers\n" ;
            }
        }
        //      C# -> System.Boolean? RemindersEnabled
        // GraphQL -> remindersEnabled: Boolean (scalar)
        if (this.RemindersEnabled != null) {
            if (conf.Flat) {
                s += conf.Prefix + "remindersEnabled\n" ;
            } else {
                s += ind + "remindersEnabled\n" ;
            }
        }
        //      C# -> System.Int32? RequestDurationInDays
        // GraphQL -> requestDurationInDays: Int (scalar)
        if (this.RequestDurationInDays != null) {
            if (conf.Flat) {
                s += conf.Prefix + "requestDurationInDays\n" ;
            } else {
                s += ind + "requestDurationInDays\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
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
        //      C# -> System.Boolean? IsEnabled
        // GraphQL -> isEnabled: Boolean (scalar)
        if (ec.Includes("isEnabled",true))
        {
            if(this.IsEnabled == null) {

                this.IsEnabled = true;

            } else {


            }
        }
        else if (this.IsEnabled != null && ec.Excludes("isEnabled",true))
        {
            this.IsEnabled = null;
        }
        //      C# -> System.Boolean? NotifyReviewers
        // GraphQL -> notifyReviewers: Boolean (scalar)
        if (ec.Includes("notifyReviewers",true))
        {
            if(this.NotifyReviewers == null) {

                this.NotifyReviewers = true;

            } else {


            }
        }
        else if (this.NotifyReviewers != null && ec.Excludes("notifyReviewers",true))
        {
            this.NotifyReviewers = null;
        }
        //      C# -> System.Boolean? RemindersEnabled
        // GraphQL -> remindersEnabled: Boolean (scalar)
        if (ec.Includes("remindersEnabled",true))
        {
            if(this.RemindersEnabled == null) {

                this.RemindersEnabled = true;

            } else {


            }
        }
        else if (this.RemindersEnabled != null && ec.Excludes("remindersEnabled",true))
        {
            this.RemindersEnabled = null;
        }
        //      C# -> System.Int32? RequestDurationInDays
        // GraphQL -> requestDurationInDays: Int (scalar)
        if (ec.Includes("requestDurationInDays",true))
        {
            if(this.RequestDurationInDays == null) {

                this.RequestDurationInDays = Int32.MinValue;

            } else {


            }
        }
        else if (this.RequestDurationInDays != null && ec.Excludes("requestDurationInDays",true))
        {
            this.RequestDurationInDays = null;
        }
    }


    #endregion

    } // class EntraIdAdminConsentRequestPolicy
    
    #endregion

    public static class ListEntraIdAdminConsentRequestPolicyExtensions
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
            this List<EntraIdAdminConsentRequestPolicy> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<EntraIdAdminConsentRequestPolicy> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<EntraIdAdminConsentRequestPolicy> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new EntraIdAdminConsentRequestPolicy());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<EntraIdAdminConsentRequestPolicy> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types