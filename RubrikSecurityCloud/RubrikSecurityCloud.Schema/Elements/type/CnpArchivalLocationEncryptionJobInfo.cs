// CnpArchivalLocationEncryptionJobInfo.cs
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
    #region CnpArchivalLocationEncryptionJobInfo
    public class CnpArchivalLocationEncryptionJobInfo: BaseType
    {
        #region members

        //      C# -> CnpArchivalLocationEncryptionJobStatus? Status
        // GraphQL -> status: CnpArchivalLocationEncryptionJobStatus! (enum)
        [JsonProperty("status")]
        public CnpArchivalLocationEncryptionJobStatus? Status { get; set; }

        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String! (scalar)
        [JsonProperty("errorMessage")]
        public System.String? ErrorMessage { get; set; }

        //      C# -> DateTime? LastSuccessfulAt
        // GraphQL -> lastSuccessfulAt: DateTime (scalar)
        [JsonProperty("lastSuccessfulAt")]
        public DateTime? LastSuccessfulAt { get; set; }

        //      C# -> DateTime? RequestedTime
        // GraphQL -> requestedTime: DateTime (scalar)
        [JsonProperty("requestedTime")]
        public DateTime? RequestedTime { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "CnpArchivalLocationEncryptionJobInfo";
    }

    public CnpArchivalLocationEncryptionJobInfo Set(
        CnpArchivalLocationEncryptionJobStatus? Status = null,
        System.String? ErrorMessage = null,
        DateTime? LastSuccessfulAt = null,
        DateTime? RequestedTime = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( ErrorMessage != null ) {
            this.ErrorMessage = ErrorMessage;
        }
        if ( LastSuccessfulAt != null ) {
            this.LastSuccessfulAt = LastSuccessfulAt;
        }
        if ( RequestedTime != null ) {
            this.RequestedTime = RequestedTime;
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
        //      C# -> CnpArchivalLocationEncryptionJobStatus? Status
        // GraphQL -> status: CnpArchivalLocationEncryptionJobStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String! (scalar)
        if (this.ErrorMessage != null) {
            if (conf.Flat) {
                s += conf.Prefix + "errorMessage\n" ;
            } else {
                s += ind + "errorMessage\n" ;
            }
        }
        //      C# -> DateTime? LastSuccessfulAt
        // GraphQL -> lastSuccessfulAt: DateTime (scalar)
        if (this.LastSuccessfulAt != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastSuccessfulAt\n" ;
            } else {
                s += ind + "lastSuccessfulAt\n" ;
            }
        }
        //      C# -> DateTime? RequestedTime
        // GraphQL -> requestedTime: DateTime (scalar)
        if (this.RequestedTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "requestedTime\n" ;
            } else {
                s += ind + "requestedTime\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> CnpArchivalLocationEncryptionJobStatus? Status
        // GraphQL -> status: CnpArchivalLocationEncryptionJobStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new CnpArchivalLocationEncryptionJobStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? ErrorMessage
        // GraphQL -> errorMessage: String! (scalar)
        if (ec.Includes("errorMessage",true))
        {
            if(this.ErrorMessage == null) {

                this.ErrorMessage = "FETCH";

            } else {


            }
        }
        else if (this.ErrorMessage != null && ec.Excludes("errorMessage",true))
        {
            this.ErrorMessage = null;
        }
        //      C# -> DateTime? LastSuccessfulAt
        // GraphQL -> lastSuccessfulAt: DateTime (scalar)
        if (ec.Includes("lastSuccessfulAt",true))
        {
            if(this.LastSuccessfulAt == null) {

                this.LastSuccessfulAt = new DateTime();

            } else {


            }
        }
        else if (this.LastSuccessfulAt != null && ec.Excludes("lastSuccessfulAt",true))
        {
            this.LastSuccessfulAt = null;
        }
        //      C# -> DateTime? RequestedTime
        // GraphQL -> requestedTime: DateTime (scalar)
        if (ec.Includes("requestedTime",true))
        {
            if(this.RequestedTime == null) {

                this.RequestedTime = new DateTime();

            } else {


            }
        }
        else if (this.RequestedTime != null && ec.Excludes("requestedTime",true))
        {
            this.RequestedTime = null;
        }
    }


    #endregion

    } // class CnpArchivalLocationEncryptionJobInfo
    
    #endregion

    public static class ListCnpArchivalLocationEncryptionJobInfoExtensions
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
            this List<CnpArchivalLocationEncryptionJobInfo> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<CnpArchivalLocationEncryptionJobInfo> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<CnpArchivalLocationEncryptionJobInfo> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new CnpArchivalLocationEncryptionJobInfo());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<CnpArchivalLocationEncryptionJobInfo> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types