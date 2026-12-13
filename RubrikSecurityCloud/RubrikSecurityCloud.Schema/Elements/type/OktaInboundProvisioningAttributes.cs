// OktaInboundProvisioningAttributes.cs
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
    #region OktaInboundProvisioningAttributes
    public class OktaInboundProvisioningAttributes: BaseType
    {
        #region members

        //      C# -> OktaProvisioningExactMatchCriteria? ExactMatchCriteria
        // GraphQL -> exactMatchCriteria: OktaProvisioningExactMatchCriteria! (enum)
        [JsonProperty("exactMatchCriteria")]
        public OktaProvisioningExactMatchCriteria? ExactMatchCriteria { get; set; }

        //      C# -> OktaProvisioningToggleStatus? ImportScheduleStatus
        // GraphQL -> importScheduleStatus: OktaProvisioningToggleStatus! (enum)
        [JsonProperty("importScheduleStatus")]
        public OktaProvisioningToggleStatus? ImportScheduleStatus { get; set; }

        //      C# -> OktaProvisioningUsernameFormat? UsernameFormat
        // GraphQL -> usernameFormat: OktaProvisioningUsernameFormat! (enum)
        [JsonProperty("usernameFormat")]
        public OktaProvisioningUsernameFormat? UsernameFormat { get; set; }

        //      C# -> System.Boolean? AllowPartialMatch
        // GraphQL -> allowPartialMatch: Boolean! (scalar)
        [JsonProperty("allowPartialMatch")]
        public System.Boolean? AllowPartialMatch { get; set; }

        //      C# -> System.Boolean? AutoActivateNewUsers
        // GraphQL -> autoActivateNewUsers: Boolean! (scalar)
        [JsonProperty("autoActivateNewUsers")]
        public System.Boolean? AutoActivateNewUsers { get; set; }

        //      C# -> System.Boolean? AutoConfirmExactMatch
        // GraphQL -> autoConfirmExactMatch: Boolean! (scalar)
        [JsonProperty("autoConfirmExactMatch")]
        public System.Boolean? AutoConfirmExactMatch { get; set; }

        //      C# -> System.Boolean? AutoConfirmNewUsers
        // GraphQL -> autoConfirmNewUsers: Boolean! (scalar)
        [JsonProperty("autoConfirmNewUsers")]
        public System.Boolean? AutoConfirmNewUsers { get; set; }

        //      C# -> System.Boolean? AutoConfirmPartialMatch
        // GraphQL -> autoConfirmPartialMatch: Boolean! (scalar)
        [JsonProperty("autoConfirmPartialMatch")]
        public System.Boolean? AutoConfirmPartialMatch { get; set; }

        //      C# -> System.String? FullImportSchedule
        // GraphQL -> fullImportSchedule: String (scalar)
        [JsonProperty("fullImportSchedule")]
        public System.String? FullImportSchedule { get; set; }

        //      C# -> System.String? FullImportTimezone
        // GraphQL -> fullImportTimezone: String (scalar)
        [JsonProperty("fullImportTimezone")]
        public System.String? FullImportTimezone { get; set; }

        //      C# -> System.String? IncrementalImportSchedule
        // GraphQL -> incrementalImportSchedule: String (scalar)
        [JsonProperty("incrementalImportSchedule")]
        public System.String? IncrementalImportSchedule { get; set; }

        //      C# -> System.String? IncrementalImportTimezone
        // GraphQL -> incrementalImportTimezone: String (scalar)
        [JsonProperty("incrementalImportTimezone")]
        public System.String? IncrementalImportTimezone { get; set; }

        //      C# -> System.String? UsernameExpression
        // GraphQL -> usernameExpression: String (scalar)
        [JsonProperty("usernameExpression")]
        public System.String? UsernameExpression { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaInboundProvisioningAttributes";
    }

    public OktaInboundProvisioningAttributes Set(
        OktaProvisioningExactMatchCriteria? ExactMatchCriteria = null,
        OktaProvisioningToggleStatus? ImportScheduleStatus = null,
        OktaProvisioningUsernameFormat? UsernameFormat = null,
        System.Boolean? AllowPartialMatch = null,
        System.Boolean? AutoActivateNewUsers = null,
        System.Boolean? AutoConfirmExactMatch = null,
        System.Boolean? AutoConfirmNewUsers = null,
        System.Boolean? AutoConfirmPartialMatch = null,
        System.String? FullImportSchedule = null,
        System.String? FullImportTimezone = null,
        System.String? IncrementalImportSchedule = null,
        System.String? IncrementalImportTimezone = null,
        System.String? UsernameExpression = null
    ) 
    {
        if ( ExactMatchCriteria != null ) {
            this.ExactMatchCriteria = ExactMatchCriteria;
        }
        if ( ImportScheduleStatus != null ) {
            this.ImportScheduleStatus = ImportScheduleStatus;
        }
        if ( UsernameFormat != null ) {
            this.UsernameFormat = UsernameFormat;
        }
        if ( AllowPartialMatch != null ) {
            this.AllowPartialMatch = AllowPartialMatch;
        }
        if ( AutoActivateNewUsers != null ) {
            this.AutoActivateNewUsers = AutoActivateNewUsers;
        }
        if ( AutoConfirmExactMatch != null ) {
            this.AutoConfirmExactMatch = AutoConfirmExactMatch;
        }
        if ( AutoConfirmNewUsers != null ) {
            this.AutoConfirmNewUsers = AutoConfirmNewUsers;
        }
        if ( AutoConfirmPartialMatch != null ) {
            this.AutoConfirmPartialMatch = AutoConfirmPartialMatch;
        }
        if ( FullImportSchedule != null ) {
            this.FullImportSchedule = FullImportSchedule;
        }
        if ( FullImportTimezone != null ) {
            this.FullImportTimezone = FullImportTimezone;
        }
        if ( IncrementalImportSchedule != null ) {
            this.IncrementalImportSchedule = IncrementalImportSchedule;
        }
        if ( IncrementalImportTimezone != null ) {
            this.IncrementalImportTimezone = IncrementalImportTimezone;
        }
        if ( UsernameExpression != null ) {
            this.UsernameExpression = UsernameExpression;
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
        //      C# -> OktaProvisioningExactMatchCriteria? ExactMatchCriteria
        // GraphQL -> exactMatchCriteria: OktaProvisioningExactMatchCriteria! (enum)
        if (this.ExactMatchCriteria != null) {
            if (conf.Flat) {
                s += conf.Prefix + "exactMatchCriteria\n" ;
            } else {
                s += ind + "exactMatchCriteria\n" ;
            }
        }
        //      C# -> OktaProvisioningToggleStatus? ImportScheduleStatus
        // GraphQL -> importScheduleStatus: OktaProvisioningToggleStatus! (enum)
        if (this.ImportScheduleStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "importScheduleStatus\n" ;
            } else {
                s += ind + "importScheduleStatus\n" ;
            }
        }
        //      C# -> OktaProvisioningUsernameFormat? UsernameFormat
        // GraphQL -> usernameFormat: OktaProvisioningUsernameFormat! (enum)
        if (this.UsernameFormat != null) {
            if (conf.Flat) {
                s += conf.Prefix + "usernameFormat\n" ;
            } else {
                s += ind + "usernameFormat\n" ;
            }
        }
        //      C# -> System.Boolean? AllowPartialMatch
        // GraphQL -> allowPartialMatch: Boolean! (scalar)
        if (this.AllowPartialMatch != null) {
            if (conf.Flat) {
                s += conf.Prefix + "allowPartialMatch\n" ;
            } else {
                s += ind + "allowPartialMatch\n" ;
            }
        }
        //      C# -> System.Boolean? AutoActivateNewUsers
        // GraphQL -> autoActivateNewUsers: Boolean! (scalar)
        if (this.AutoActivateNewUsers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "autoActivateNewUsers\n" ;
            } else {
                s += ind + "autoActivateNewUsers\n" ;
            }
        }
        //      C# -> System.Boolean? AutoConfirmExactMatch
        // GraphQL -> autoConfirmExactMatch: Boolean! (scalar)
        if (this.AutoConfirmExactMatch != null) {
            if (conf.Flat) {
                s += conf.Prefix + "autoConfirmExactMatch\n" ;
            } else {
                s += ind + "autoConfirmExactMatch\n" ;
            }
        }
        //      C# -> System.Boolean? AutoConfirmNewUsers
        // GraphQL -> autoConfirmNewUsers: Boolean! (scalar)
        if (this.AutoConfirmNewUsers != null) {
            if (conf.Flat) {
                s += conf.Prefix + "autoConfirmNewUsers\n" ;
            } else {
                s += ind + "autoConfirmNewUsers\n" ;
            }
        }
        //      C# -> System.Boolean? AutoConfirmPartialMatch
        // GraphQL -> autoConfirmPartialMatch: Boolean! (scalar)
        if (this.AutoConfirmPartialMatch != null) {
            if (conf.Flat) {
                s += conf.Prefix + "autoConfirmPartialMatch\n" ;
            } else {
                s += ind + "autoConfirmPartialMatch\n" ;
            }
        }
        //      C# -> System.String? FullImportSchedule
        // GraphQL -> fullImportSchedule: String (scalar)
        if (this.FullImportSchedule != null) {
            if (conf.Flat) {
                s += conf.Prefix + "fullImportSchedule\n" ;
            } else {
                s += ind + "fullImportSchedule\n" ;
            }
        }
        //      C# -> System.String? FullImportTimezone
        // GraphQL -> fullImportTimezone: String (scalar)
        if (this.FullImportTimezone != null) {
            if (conf.Flat) {
                s += conf.Prefix + "fullImportTimezone\n" ;
            } else {
                s += ind + "fullImportTimezone\n" ;
            }
        }
        //      C# -> System.String? IncrementalImportSchedule
        // GraphQL -> incrementalImportSchedule: String (scalar)
        if (this.IncrementalImportSchedule != null) {
            if (conf.Flat) {
                s += conf.Prefix + "incrementalImportSchedule\n" ;
            } else {
                s += ind + "incrementalImportSchedule\n" ;
            }
        }
        //      C# -> System.String? IncrementalImportTimezone
        // GraphQL -> incrementalImportTimezone: String (scalar)
        if (this.IncrementalImportTimezone != null) {
            if (conf.Flat) {
                s += conf.Prefix + "incrementalImportTimezone\n" ;
            } else {
                s += ind + "incrementalImportTimezone\n" ;
            }
        }
        //      C# -> System.String? UsernameExpression
        // GraphQL -> usernameExpression: String (scalar)
        if (this.UsernameExpression != null) {
            if (conf.Flat) {
                s += conf.Prefix + "usernameExpression\n" ;
            } else {
                s += ind + "usernameExpression\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaProvisioningExactMatchCriteria? ExactMatchCriteria
        // GraphQL -> exactMatchCriteria: OktaProvisioningExactMatchCriteria! (enum)
        if (ec.Includes("exactMatchCriteria",true))
        {
            if(this.ExactMatchCriteria == null) {

                this.ExactMatchCriteria = new OktaProvisioningExactMatchCriteria();

            } else {


            }
        }
        else if (this.ExactMatchCriteria != null && ec.Excludes("exactMatchCriteria",true))
        {
            this.ExactMatchCriteria = null;
        }
        //      C# -> OktaProvisioningToggleStatus? ImportScheduleStatus
        // GraphQL -> importScheduleStatus: OktaProvisioningToggleStatus! (enum)
        if (ec.Includes("importScheduleStatus",true))
        {
            if(this.ImportScheduleStatus == null) {

                this.ImportScheduleStatus = new OktaProvisioningToggleStatus();

            } else {


            }
        }
        else if (this.ImportScheduleStatus != null && ec.Excludes("importScheduleStatus",true))
        {
            this.ImportScheduleStatus = null;
        }
        //      C# -> OktaProvisioningUsernameFormat? UsernameFormat
        // GraphQL -> usernameFormat: OktaProvisioningUsernameFormat! (enum)
        if (ec.Includes("usernameFormat",true))
        {
            if(this.UsernameFormat == null) {

                this.UsernameFormat = new OktaProvisioningUsernameFormat();

            } else {


            }
        }
        else if (this.UsernameFormat != null && ec.Excludes("usernameFormat",true))
        {
            this.UsernameFormat = null;
        }
        //      C# -> System.Boolean? AllowPartialMatch
        // GraphQL -> allowPartialMatch: Boolean! (scalar)
        if (ec.Includes("allowPartialMatch",true))
        {
            if(this.AllowPartialMatch == null) {

                this.AllowPartialMatch = true;

            } else {


            }
        }
        else if (this.AllowPartialMatch != null && ec.Excludes("allowPartialMatch",true))
        {
            this.AllowPartialMatch = null;
        }
        //      C# -> System.Boolean? AutoActivateNewUsers
        // GraphQL -> autoActivateNewUsers: Boolean! (scalar)
        if (ec.Includes("autoActivateNewUsers",true))
        {
            if(this.AutoActivateNewUsers == null) {

                this.AutoActivateNewUsers = true;

            } else {


            }
        }
        else if (this.AutoActivateNewUsers != null && ec.Excludes("autoActivateNewUsers",true))
        {
            this.AutoActivateNewUsers = null;
        }
        //      C# -> System.Boolean? AutoConfirmExactMatch
        // GraphQL -> autoConfirmExactMatch: Boolean! (scalar)
        if (ec.Includes("autoConfirmExactMatch",true))
        {
            if(this.AutoConfirmExactMatch == null) {

                this.AutoConfirmExactMatch = true;

            } else {


            }
        }
        else if (this.AutoConfirmExactMatch != null && ec.Excludes("autoConfirmExactMatch",true))
        {
            this.AutoConfirmExactMatch = null;
        }
        //      C# -> System.Boolean? AutoConfirmNewUsers
        // GraphQL -> autoConfirmNewUsers: Boolean! (scalar)
        if (ec.Includes("autoConfirmNewUsers",true))
        {
            if(this.AutoConfirmNewUsers == null) {

                this.AutoConfirmNewUsers = true;

            } else {


            }
        }
        else if (this.AutoConfirmNewUsers != null && ec.Excludes("autoConfirmNewUsers",true))
        {
            this.AutoConfirmNewUsers = null;
        }
        //      C# -> System.Boolean? AutoConfirmPartialMatch
        // GraphQL -> autoConfirmPartialMatch: Boolean! (scalar)
        if (ec.Includes("autoConfirmPartialMatch",true))
        {
            if(this.AutoConfirmPartialMatch == null) {

                this.AutoConfirmPartialMatch = true;

            } else {


            }
        }
        else if (this.AutoConfirmPartialMatch != null && ec.Excludes("autoConfirmPartialMatch",true))
        {
            this.AutoConfirmPartialMatch = null;
        }
        //      C# -> System.String? FullImportSchedule
        // GraphQL -> fullImportSchedule: String (scalar)
        if (ec.Includes("fullImportSchedule",true))
        {
            if(this.FullImportSchedule == null) {

                this.FullImportSchedule = "FETCH";

            } else {


            }
        }
        else if (this.FullImportSchedule != null && ec.Excludes("fullImportSchedule",true))
        {
            this.FullImportSchedule = null;
        }
        //      C# -> System.String? FullImportTimezone
        // GraphQL -> fullImportTimezone: String (scalar)
        if (ec.Includes("fullImportTimezone",true))
        {
            if(this.FullImportTimezone == null) {

                this.FullImportTimezone = "FETCH";

            } else {


            }
        }
        else if (this.FullImportTimezone != null && ec.Excludes("fullImportTimezone",true))
        {
            this.FullImportTimezone = null;
        }
        //      C# -> System.String? IncrementalImportSchedule
        // GraphQL -> incrementalImportSchedule: String (scalar)
        if (ec.Includes("incrementalImportSchedule",true))
        {
            if(this.IncrementalImportSchedule == null) {

                this.IncrementalImportSchedule = "FETCH";

            } else {


            }
        }
        else if (this.IncrementalImportSchedule != null && ec.Excludes("incrementalImportSchedule",true))
        {
            this.IncrementalImportSchedule = null;
        }
        //      C# -> System.String? IncrementalImportTimezone
        // GraphQL -> incrementalImportTimezone: String (scalar)
        if (ec.Includes("incrementalImportTimezone",true))
        {
            if(this.IncrementalImportTimezone == null) {

                this.IncrementalImportTimezone = "FETCH";

            } else {


            }
        }
        else if (this.IncrementalImportTimezone != null && ec.Excludes("incrementalImportTimezone",true))
        {
            this.IncrementalImportTimezone = null;
        }
        //      C# -> System.String? UsernameExpression
        // GraphQL -> usernameExpression: String (scalar)
        if (ec.Includes("usernameExpression",true))
        {
            if(this.UsernameExpression == null) {

                this.UsernameExpression = "FETCH";

            } else {


            }
        }
        else if (this.UsernameExpression != null && ec.Excludes("usernameExpression",true))
        {
            this.UsernameExpression = null;
        }
    }


    #endregion

    } // class OktaInboundProvisioningAttributes
    
    #endregion

    public static class ListOktaInboundProvisioningAttributesExtensions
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
            this List<OktaInboundProvisioningAttributes> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaInboundProvisioningAttributes> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaInboundProvisioningAttributes> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaInboundProvisioningAttributes());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaInboundProvisioningAttributes> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types