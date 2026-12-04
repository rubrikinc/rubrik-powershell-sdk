// AwsExocomputeKmsMappingStatus.cs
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
    #region AwsExocomputeKmsMappingStatus
    public class AwsExocomputeKmsMappingStatus: BaseType
    {
        #region members

        //      C# -> KmsSharingMode? KmsSharingMode
        // GraphQL -> kmsSharingMode: KmsSharingMode! (enum)
        [JsonProperty("kmsSharingMode")]
        public KmsSharingMode? KmsSharingMode { get; set; }

        //      C# -> KmsMappingProvisioningStatus? ProvisioningStatus
        // GraphQL -> provisioningStatus: KmsMappingProvisioningStatus! (enum)
        [JsonProperty("provisioningStatus")]
        public KmsMappingProvisioningStatus? ProvisioningStatus { get; set; }

        //      C# -> System.String? ApplicationCloudAccountId
        // GraphQL -> applicationCloudAccountId: UUID! (scalar)
        [JsonProperty("applicationCloudAccountId")]
        public System.String? ApplicationCloudAccountId { get; set; }

        //      C# -> System.String? GatewayKmsKeyArn
        // GraphQL -> gatewayKmsKeyArn: String! (scalar)
        [JsonProperty("gatewayKmsKeyArn")]
        public System.String? GatewayKmsKeyArn { get; set; }

        //      C# -> System.String? StackArn
        // GraphQL -> stackArn: String! (scalar)
        [JsonProperty("stackArn")]
        public System.String? StackArn { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsExocomputeKmsMappingStatus";
    }

    public AwsExocomputeKmsMappingStatus Set(
        KmsSharingMode? KmsSharingMode = null,
        KmsMappingProvisioningStatus? ProvisioningStatus = null,
        System.String? ApplicationCloudAccountId = null,
        System.String? GatewayKmsKeyArn = null,
        System.String? StackArn = null
    ) 
    {
        if ( KmsSharingMode != null ) {
            this.KmsSharingMode = KmsSharingMode;
        }
        if ( ProvisioningStatus != null ) {
            this.ProvisioningStatus = ProvisioningStatus;
        }
        if ( ApplicationCloudAccountId != null ) {
            this.ApplicationCloudAccountId = ApplicationCloudAccountId;
        }
        if ( GatewayKmsKeyArn != null ) {
            this.GatewayKmsKeyArn = GatewayKmsKeyArn;
        }
        if ( StackArn != null ) {
            this.StackArn = StackArn;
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
        //      C# -> KmsSharingMode? KmsSharingMode
        // GraphQL -> kmsSharingMode: KmsSharingMode! (enum)
        if (this.KmsSharingMode != null) {
            if (conf.Flat) {
                s += conf.Prefix + "kmsSharingMode\n" ;
            } else {
                s += ind + "kmsSharingMode\n" ;
            }
        }
        //      C# -> KmsMappingProvisioningStatus? ProvisioningStatus
        // GraphQL -> provisioningStatus: KmsMappingProvisioningStatus! (enum)
        if (this.ProvisioningStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "provisioningStatus\n" ;
            } else {
                s += ind + "provisioningStatus\n" ;
            }
        }
        //      C# -> System.String? ApplicationCloudAccountId
        // GraphQL -> applicationCloudAccountId: UUID! (scalar)
        if (this.ApplicationCloudAccountId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "applicationCloudAccountId\n" ;
            } else {
                s += ind + "applicationCloudAccountId\n" ;
            }
        }
        //      C# -> System.String? GatewayKmsKeyArn
        // GraphQL -> gatewayKmsKeyArn: String! (scalar)
        if (this.GatewayKmsKeyArn != null) {
            if (conf.Flat) {
                s += conf.Prefix + "gatewayKmsKeyArn\n" ;
            } else {
                s += ind + "gatewayKmsKeyArn\n" ;
            }
        }
        //      C# -> System.String? StackArn
        // GraphQL -> stackArn: String! (scalar)
        if (this.StackArn != null) {
            if (conf.Flat) {
                s += conf.Prefix + "stackArn\n" ;
            } else {
                s += ind + "stackArn\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> KmsSharingMode? KmsSharingMode
        // GraphQL -> kmsSharingMode: KmsSharingMode! (enum)
        if (ec.Includes("kmsSharingMode",true))
        {
            if(this.KmsSharingMode == null) {

                this.KmsSharingMode = new KmsSharingMode();

            } else {


            }
        }
        else if (this.KmsSharingMode != null && ec.Excludes("kmsSharingMode",true))
        {
            this.KmsSharingMode = null;
        }
        //      C# -> KmsMappingProvisioningStatus? ProvisioningStatus
        // GraphQL -> provisioningStatus: KmsMappingProvisioningStatus! (enum)
        if (ec.Includes("provisioningStatus",true))
        {
            if(this.ProvisioningStatus == null) {

                this.ProvisioningStatus = new KmsMappingProvisioningStatus();

            } else {


            }
        }
        else if (this.ProvisioningStatus != null && ec.Excludes("provisioningStatus",true))
        {
            this.ProvisioningStatus = null;
        }
        //      C# -> System.String? ApplicationCloudAccountId
        // GraphQL -> applicationCloudAccountId: UUID! (scalar)
        if (ec.Includes("applicationCloudAccountId",true))
        {
            if(this.ApplicationCloudAccountId == null) {

                this.ApplicationCloudAccountId = "FETCH";

            } else {


            }
        }
        else if (this.ApplicationCloudAccountId != null && ec.Excludes("applicationCloudAccountId",true))
        {
            this.ApplicationCloudAccountId = null;
        }
        //      C# -> System.String? GatewayKmsKeyArn
        // GraphQL -> gatewayKmsKeyArn: String! (scalar)
        if (ec.Includes("gatewayKmsKeyArn",true))
        {
            if(this.GatewayKmsKeyArn == null) {

                this.GatewayKmsKeyArn = "FETCH";

            } else {


            }
        }
        else if (this.GatewayKmsKeyArn != null && ec.Excludes("gatewayKmsKeyArn",true))
        {
            this.GatewayKmsKeyArn = null;
        }
        //      C# -> System.String? StackArn
        // GraphQL -> stackArn: String! (scalar)
        if (ec.Includes("stackArn",true))
        {
            if(this.StackArn == null) {

                this.StackArn = "FETCH";

            } else {


            }
        }
        else if (this.StackArn != null && ec.Excludes("stackArn",true))
        {
            this.StackArn = null;
        }
    }


    #endregion

    } // class AwsExocomputeKmsMappingStatus
    
    #endregion

    public static class ListAwsExocomputeKmsMappingStatusExtensions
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
            this List<AwsExocomputeKmsMappingStatus> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsExocomputeKmsMappingStatus> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsExocomputeKmsMappingStatus> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsExocomputeKmsMappingStatus());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsExocomputeKmsMappingStatus> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types