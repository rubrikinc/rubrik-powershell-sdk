// ValidateVpcForRecoveryReply.cs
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
    #region ValidateVpcForRecoveryReply
    public class ValidateVpcForRecoveryReply: BaseType
    {
        #region members

        //      C# -> List<AwsNativeCidrMappingWithSubnets>? CidrMappings
        // GraphQL -> cidrMappings: [AwsNativeCidrMappingWithSubnets!]! (type)
        [JsonProperty("cidrMappings")]
        public List<AwsNativeCidrMappingWithSubnets>? CidrMappings { get; set; }

        //      C# -> AwsNativeVpcValidationStatus? ValidationStatus
        // GraphQL -> validationStatus: AwsNativeVpcValidationStatus (type)
        [JsonProperty("validationStatus")]
        public AwsNativeVpcValidationStatus? ValidationStatus { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ValidateVpcForRecoveryReply";
    }

    public ValidateVpcForRecoveryReply Set(
        List<AwsNativeCidrMappingWithSubnets>? CidrMappings = null,
        AwsNativeVpcValidationStatus? ValidationStatus = null
    ) 
    {
        if ( CidrMappings != null ) {
            this.CidrMappings = CidrMappings;
        }
        if ( ValidationStatus != null ) {
            this.ValidationStatus = ValidationStatus;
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
        //      C# -> List<AwsNativeCidrMappingWithSubnets>? CidrMappings
        // GraphQL -> cidrMappings: [AwsNativeCidrMappingWithSubnets!]! (type)
        if (this.CidrMappings != null) {
            var fspec = this.CidrMappings.AsFieldSpec(conf.Child("cidrMappings"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "cidrMappings" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> AwsNativeVpcValidationStatus? ValidationStatus
        // GraphQL -> validationStatus: AwsNativeVpcValidationStatus (type)
        if (this.ValidationStatus != null) {
            var fspec = this.ValidationStatus.AsFieldSpec(conf.Child("validationStatus"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "validationStatus" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<AwsNativeCidrMappingWithSubnets>? CidrMappings
        // GraphQL -> cidrMappings: [AwsNativeCidrMappingWithSubnets!]! (type)
        if (ec.Includes("cidrMappings",false))
        {
            if(this.CidrMappings == null) {

                this.CidrMappings = new List<AwsNativeCidrMappingWithSubnets>();
                this.CidrMappings.ApplyExploratoryFieldSpec(ec.NewChild("cidrMappings"));

            } else {

                this.CidrMappings.ApplyExploratoryFieldSpec(ec.NewChild("cidrMappings"));

            }
        }
        else if (this.CidrMappings != null && ec.Excludes("cidrMappings",false))
        {
            this.CidrMappings = null;
        }
        //      C# -> AwsNativeVpcValidationStatus? ValidationStatus
        // GraphQL -> validationStatus: AwsNativeVpcValidationStatus (type)
        if (ec.Includes("validationStatus",false))
        {
            if(this.ValidationStatus == null) {

                this.ValidationStatus = new AwsNativeVpcValidationStatus();
                this.ValidationStatus.ApplyExploratoryFieldSpec(ec.NewChild("validationStatus"));

            } else {

                this.ValidationStatus.ApplyExploratoryFieldSpec(ec.NewChild("validationStatus"));

            }
        }
        else if (this.ValidationStatus != null && ec.Excludes("validationStatus",false))
        {
            this.ValidationStatus = null;
        }
    }


    #endregion

    } // class ValidateVpcForRecoveryReply
    
    #endregion

    public static class ListValidateVpcForRecoveryReplyExtensions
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
            this List<ValidateVpcForRecoveryReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ValidateVpcForRecoveryReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ValidateVpcForRecoveryReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ValidateVpcForRecoveryReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ValidateVpcForRecoveryReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types