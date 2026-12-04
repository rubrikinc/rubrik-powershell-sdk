// EmailDomainAllowlistEntry.cs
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
    #region EmailDomainAllowlistEntry
    public class EmailDomainAllowlistEntry: BaseType
    {
        #region members

        //      C# -> EmailDomainAllowlistEntryType? EntryType
        // GraphQL -> entryType: EmailDomainAllowlistEntryType! (enum)
        [JsonProperty("entryType")]
        public EmailDomainAllowlistEntryType? EntryType { get; set; }

        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        [JsonProperty("createdAt")]
        public DateTime? CreatedAt { get; set; }

        //      C# -> System.String? EntryId
        // GraphQL -> entryId: String! (scalar)
        [JsonProperty("entryId")]
        public System.String? EntryId { get; set; }

        //      C# -> System.String? EntryValue
        // GraphQL -> entryValue: String! (scalar)
        [JsonProperty("entryValue")]
        public System.String? EntryValue { get; set; }

        //      C# -> DateTime? UpdatedAt
        // GraphQL -> updatedAt: DateTime (scalar)
        [JsonProperty("updatedAt")]
        public DateTime? UpdatedAt { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "EmailDomainAllowlistEntry";
    }

    public EmailDomainAllowlistEntry Set(
        EmailDomainAllowlistEntryType? EntryType = null,
        DateTime? CreatedAt = null,
        System.String? EntryId = null,
        System.String? EntryValue = null,
        DateTime? UpdatedAt = null
    ) 
    {
        if ( EntryType != null ) {
            this.EntryType = EntryType;
        }
        if ( CreatedAt != null ) {
            this.CreatedAt = CreatedAt;
        }
        if ( EntryId != null ) {
            this.EntryId = EntryId;
        }
        if ( EntryValue != null ) {
            this.EntryValue = EntryValue;
        }
        if ( UpdatedAt != null ) {
            this.UpdatedAt = UpdatedAt;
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
        //      C# -> EmailDomainAllowlistEntryType? EntryType
        // GraphQL -> entryType: EmailDomainAllowlistEntryType! (enum)
        if (this.EntryType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "entryType\n" ;
            } else {
                s += ind + "entryType\n" ;
            }
        }
        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        if (this.CreatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "createdAt\n" ;
            } else {
                s += ind + "createdAt\n" ;
            }
        }
        //      C# -> System.String? EntryId
        // GraphQL -> entryId: String! (scalar)
        if (this.EntryId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "entryId\n" ;
            } else {
                s += ind + "entryId\n" ;
            }
        }
        //      C# -> System.String? EntryValue
        // GraphQL -> entryValue: String! (scalar)
        if (this.EntryValue != null) {
            if (conf.Flat) {
                s += conf.Prefix + "entryValue\n" ;
            } else {
                s += ind + "entryValue\n" ;
            }
        }
        //      C# -> DateTime? UpdatedAt
        // GraphQL -> updatedAt: DateTime (scalar)
        if (this.UpdatedAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "updatedAt\n" ;
            } else {
                s += ind + "updatedAt\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> EmailDomainAllowlistEntryType? EntryType
        // GraphQL -> entryType: EmailDomainAllowlistEntryType! (enum)
        if (ec.Includes("entryType",true))
        {
            if(this.EntryType == null) {

                this.EntryType = new EmailDomainAllowlistEntryType();

            } else {


            }
        }
        else if (this.EntryType != null && ec.Excludes("entryType",true))
        {
            this.EntryType = null;
        }
        //      C# -> DateTime? CreatedAt
        // GraphQL -> createdAt: DateTime (scalar)
        if (ec.Includes("createdAt",true))
        {
            if(this.CreatedAt == null) {

                this.CreatedAt = new DateTime();

            } else {


            }
        }
        else if (this.CreatedAt != null && ec.Excludes("createdAt",true))
        {
            this.CreatedAt = null;
        }
        //      C# -> System.String? EntryId
        // GraphQL -> entryId: String! (scalar)
        if (ec.Includes("entryId",true))
        {
            if(this.EntryId == null) {

                this.EntryId = "FETCH";

            } else {


            }
        }
        else if (this.EntryId != null && ec.Excludes("entryId",true))
        {
            this.EntryId = null;
        }
        //      C# -> System.String? EntryValue
        // GraphQL -> entryValue: String! (scalar)
        if (ec.Includes("entryValue",true))
        {
            if(this.EntryValue == null) {

                this.EntryValue = "FETCH";

            } else {


            }
        }
        else if (this.EntryValue != null && ec.Excludes("entryValue",true))
        {
            this.EntryValue = null;
        }
        //      C# -> DateTime? UpdatedAt
        // GraphQL -> updatedAt: DateTime (scalar)
        if (ec.Includes("updatedAt",true))
        {
            if(this.UpdatedAt == null) {

                this.UpdatedAt = new DateTime();

            } else {


            }
        }
        else if (this.UpdatedAt != null && ec.Excludes("updatedAt",true))
        {
            this.UpdatedAt = null;
        }
    }


    #endregion

    } // class EmailDomainAllowlistEntry
    
    #endregion

    public static class ListEmailDomainAllowlistEntryExtensions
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
            this List<EmailDomainAllowlistEntry> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<EmailDomainAllowlistEntry> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<EmailDomainAllowlistEntry> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new EmailDomainAllowlistEntry());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<EmailDomainAllowlistEntry> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types