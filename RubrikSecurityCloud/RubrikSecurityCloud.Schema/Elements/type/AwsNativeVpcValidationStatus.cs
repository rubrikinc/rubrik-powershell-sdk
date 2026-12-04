// AwsNativeVpcValidationStatus.cs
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
    #region AwsNativeVpcValidationStatus
    public class AwsNativeVpcValidationStatus: BaseType
    {
        #region members

        //      C# -> List<System.String>? Errors
        // GraphQL -> errors: [String!]! (scalar)
        [JsonProperty("errors")]
        public List<System.String>? Errors { get; set; }

        //      C# -> System.Boolean? IsValid
        // GraphQL -> isValid: Boolean! (scalar)
        [JsonProperty("isValid")]
        public System.Boolean? IsValid { get; set; }

        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        [JsonProperty("message")]
        public System.String? Message { get; set; }

        //      C# -> List<System.String>? Warnings
        // GraphQL -> warnings: [String!]! (scalar)
        [JsonProperty("warnings")]
        public List<System.String>? Warnings { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsNativeVpcValidationStatus";
    }

    public AwsNativeVpcValidationStatus Set(
        List<System.String>? Errors = null,
        System.Boolean? IsValid = null,
        System.String? Message = null,
        List<System.String>? Warnings = null
    ) 
    {
        if ( Errors != null ) {
            this.Errors = Errors;
        }
        if ( IsValid != null ) {
            this.IsValid = IsValid;
        }
        if ( Message != null ) {
            this.Message = Message;
        }
        if ( Warnings != null ) {
            this.Warnings = Warnings;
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
        //      C# -> List<System.String>? Errors
        // GraphQL -> errors: [String!]! (scalar)
        if (this.Errors != null) {
            if (conf.Flat) {
                s += conf.Prefix + "errors\n" ;
            } else {
                s += ind + "errors\n" ;
            }
        }
        //      C# -> System.Boolean? IsValid
        // GraphQL -> isValid: Boolean! (scalar)
        if (this.IsValid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isValid\n" ;
            } else {
                s += ind + "isValid\n" ;
            }
        }
        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        if (this.Message != null) {
            if (conf.Flat) {
                s += conf.Prefix + "message\n" ;
            } else {
                s += ind + "message\n" ;
            }
        }
        //      C# -> List<System.String>? Warnings
        // GraphQL -> warnings: [String!]! (scalar)
        if (this.Warnings != null) {
            if (conf.Flat) {
                s += conf.Prefix + "warnings\n" ;
            } else {
                s += ind + "warnings\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<System.String>? Errors
        // GraphQL -> errors: [String!]! (scalar)
        if (ec.Includes("errors",true))
        {
            if(this.Errors == null) {

                this.Errors = new List<System.String>();

            } else {


            }
        }
        else if (this.Errors != null && ec.Excludes("errors",true))
        {
            this.Errors = null;
        }
        //      C# -> System.Boolean? IsValid
        // GraphQL -> isValid: Boolean! (scalar)
        if (ec.Includes("isValid",true))
        {
            if(this.IsValid == null) {

                this.IsValid = true;

            } else {


            }
        }
        else if (this.IsValid != null && ec.Excludes("isValid",true))
        {
            this.IsValid = null;
        }
        //      C# -> System.String? Message
        // GraphQL -> message: String! (scalar)
        if (ec.Includes("message",true))
        {
            if(this.Message == null) {

                this.Message = "FETCH";

            } else {


            }
        }
        else if (this.Message != null && ec.Excludes("message",true))
        {
            this.Message = null;
        }
        //      C# -> List<System.String>? Warnings
        // GraphQL -> warnings: [String!]! (scalar)
        if (ec.Includes("warnings",true))
        {
            if(this.Warnings == null) {

                this.Warnings = new List<System.String>();

            } else {


            }
        }
        else if (this.Warnings != null && ec.Excludes("warnings",true))
        {
            this.Warnings = null;
        }
    }


    #endregion

    } // class AwsNativeVpcValidationStatus
    
    #endregion

    public static class ListAwsNativeVpcValidationStatusExtensions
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
            this List<AwsNativeVpcValidationStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsNativeVpcValidationStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsNativeVpcValidationStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsNativeVpcValidationStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsNativeVpcValidationStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types