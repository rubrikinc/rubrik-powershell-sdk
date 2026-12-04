// ExchangeDagSummary.cs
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
    #region ExchangeDagSummary
    public class ExchangeDagSummary: BaseType
    {
        #region members

        //      C# -> ExchangeBackupPreference? BackupPreference
        // GraphQL -> backupPreference: ExchangeBackupPreference! (enum)
        [JsonProperty("backupPreference")]
        public ExchangeBackupPreference? BackupPreference { get; set; }

        //      C# -> System.String? ConfiguredSlaDomainId
        // GraphQL -> configuredSlaDomainId: String! (scalar)
        [JsonProperty("configuredSlaDomainId")]
        public System.String? ConfiguredSlaDomainId { get; set; }

        //      C# -> System.String? ConfiguredSlaType
        // GraphQL -> configuredSlaType: String! (scalar)
        [JsonProperty("configuredSlaType")]
        public System.String? ConfiguredSlaType { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        [JsonProperty("name")]
        public System.String? Name { get; set; }

        //      C# -> SlaProtection? SlaProtection
        // GraphQL -> slaProtection: SlaProtection (type)
        [JsonProperty("slaProtection")]
        public SlaProtection? SlaProtection { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ExchangeDagSummary";
    }

    public ExchangeDagSummary Set(
        ExchangeBackupPreference? BackupPreference = null,
        System.String? ConfiguredSlaDomainId = null,
        System.String? ConfiguredSlaType = null,
        System.String? Id = null,
        System.String? Name = null,
        SlaProtection? SlaProtection = null
    ) 
    {
        if ( BackupPreference != null ) {
            this.BackupPreference = BackupPreference;
        }
        if ( ConfiguredSlaDomainId != null ) {
            this.ConfiguredSlaDomainId = ConfiguredSlaDomainId;
        }
        if ( ConfiguredSlaType != null ) {
            this.ConfiguredSlaType = ConfiguredSlaType;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( Name != null ) {
            this.Name = Name;
        }
        if ( SlaProtection != null ) {
            this.SlaProtection = SlaProtection;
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
        //      C# -> ExchangeBackupPreference? BackupPreference
        // GraphQL -> backupPreference: ExchangeBackupPreference! (enum)
        if (this.BackupPreference != null) {
            if (conf.Flat) {
                s += conf.Prefix + "backupPreference\n" ;
            } else {
                s += ind + "backupPreference\n" ;
            }
        }
        //      C# -> System.String? ConfiguredSlaDomainId
        // GraphQL -> configuredSlaDomainId: String! (scalar)
        if (this.ConfiguredSlaDomainId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "configuredSlaDomainId\n" ;
            } else {
                s += ind + "configuredSlaDomainId\n" ;
            }
        }
        //      C# -> System.String? ConfiguredSlaType
        // GraphQL -> configuredSlaType: String! (scalar)
        if (this.ConfiguredSlaType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "configuredSlaType\n" ;
            } else {
                s += ind + "configuredSlaType\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (this.Name != null) {
            if (conf.Flat) {
                s += conf.Prefix + "name\n" ;
            } else {
                s += ind + "name\n" ;
            }
        }
        //      C# -> SlaProtection? SlaProtection
        // GraphQL -> slaProtection: SlaProtection (type)
        if (this.SlaProtection != null) {
            var fspec = this.SlaProtection.AsFieldSpec(conf.Child("slaProtection"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "slaProtection" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> ExchangeBackupPreference? BackupPreference
        // GraphQL -> backupPreference: ExchangeBackupPreference! (enum)
        if (ec.Includes("backupPreference",true))
        {
            if(this.BackupPreference == null) {

                this.BackupPreference = new ExchangeBackupPreference();

            } else {


            }
        }
        else if (this.BackupPreference != null && ec.Excludes("backupPreference",true))
        {
            this.BackupPreference = null;
        }
        //      C# -> System.String? ConfiguredSlaDomainId
        // GraphQL -> configuredSlaDomainId: String! (scalar)
        if (ec.Includes("configuredSlaDomainId",true))
        {
            if(this.ConfiguredSlaDomainId == null) {

                this.ConfiguredSlaDomainId = "FETCH";

            } else {


            }
        }
        else if (this.ConfiguredSlaDomainId != null && ec.Excludes("configuredSlaDomainId",true))
        {
            this.ConfiguredSlaDomainId = null;
        }
        //      C# -> System.String? ConfiguredSlaType
        // GraphQL -> configuredSlaType: String! (scalar)
        if (ec.Includes("configuredSlaType",true))
        {
            if(this.ConfiguredSlaType == null) {

                this.ConfiguredSlaType = "FETCH";

            } else {


            }
        }
        else if (this.ConfiguredSlaType != null && ec.Excludes("configuredSlaType",true))
        {
            this.ConfiguredSlaType = null;
        }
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
        //      C# -> System.String? Name
        // GraphQL -> name: String! (scalar)
        if (ec.Includes("name",true))
        {
            if(this.Name == null) {

                this.Name = "FETCH";

            } else {


            }
        }
        else if (this.Name != null && ec.Excludes("name",true))
        {
            this.Name = null;
        }
        //      C# -> SlaProtection? SlaProtection
        // GraphQL -> slaProtection: SlaProtection (type)
        if (ec.Includes("slaProtection",false))
        {
            if(this.SlaProtection == null) {

                this.SlaProtection = new SlaProtection();
                this.SlaProtection.ApplyExploratoryFieldSpec(ec.NewChild("slaProtection"));

            } else {

                this.SlaProtection.ApplyExploratoryFieldSpec(ec.NewChild("slaProtection"));

            }
        }
        else if (this.SlaProtection != null && ec.Excludes("slaProtection",false))
        {
            this.SlaProtection = null;
        }
    }


    #endregion

    } // class ExchangeDagSummary
    
    #endregion

    public static class ListExchangeDagSummaryExtensions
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
            this List<ExchangeDagSummary> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ExchangeDagSummary> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ExchangeDagSummary> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ExchangeDagSummary());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ExchangeDagSummary> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types