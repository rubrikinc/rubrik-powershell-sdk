// AwsOrgType.cs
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
    #region AwsOrgType
    public class AwsOrgType: BaseType
    {
        #region members

        //      C# -> AwsCloudType? CloudType
        // GraphQL -> cloudType: AwsCloudType! (enum)
        [JsonProperty("cloudType")]
        public AwsCloudType? CloudType { get; set; }

        //      C# -> System.String? AdministratorAccountNativeId
        // GraphQL -> administratorAccountNativeId: String! (scalar)
        [JsonProperty("administratorAccountNativeId")]
        public System.String? AdministratorAccountNativeId { get; set; }

        //      C# -> System.String? OrgArn
        // GraphQL -> orgArn: String! (scalar)
        [JsonProperty("orgArn")]
        public System.String? OrgArn { get; set; }

        //      C# -> System.String? OrgId
        // GraphQL -> orgId: String! (scalar)
        [JsonProperty("orgId")]
        public System.String? OrgId { get; set; }

        //      C# -> System.String? OrgName
        // GraphQL -> orgName: String! (scalar)
        [JsonProperty("orgName")]
        public System.String? OrgName { get; set; }

        //      C# -> System.String? RootId
        // GraphQL -> rootId: String! (scalar)
        [JsonProperty("rootId")]
        public System.String? RootId { get; set; }

        //      C# -> System.String? StackArn
        // GraphQL -> stackArn: String! (scalar)
        [JsonProperty("stackArn")]
        public System.String? StackArn { get; set; }

        //      C# -> System.String? StackSetName
        // GraphQL -> stackSetName: String! (scalar)
        [JsonProperty("stackSetName")]
        public System.String? StackSetName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsOrgType";
    }

    public AwsOrgType Set(
        AwsCloudType? CloudType = null,
        System.String? AdministratorAccountNativeId = null,
        System.String? OrgArn = null,
        System.String? OrgId = null,
        System.String? OrgName = null,
        System.String? RootId = null,
        System.String? StackArn = null,
        System.String? StackSetName = null
    ) 
    {
        if ( CloudType != null ) {
            this.CloudType = CloudType;
        }
        if ( AdministratorAccountNativeId != null ) {
            this.AdministratorAccountNativeId = AdministratorAccountNativeId;
        }
        if ( OrgArn != null ) {
            this.OrgArn = OrgArn;
        }
        if ( OrgId != null ) {
            this.OrgId = OrgId;
        }
        if ( OrgName != null ) {
            this.OrgName = OrgName;
        }
        if ( RootId != null ) {
            this.RootId = RootId;
        }
        if ( StackArn != null ) {
            this.StackArn = StackArn;
        }
        if ( StackSetName != null ) {
            this.StackSetName = StackSetName;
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
        //      C# -> AwsCloudType? CloudType
        // GraphQL -> cloudType: AwsCloudType! (enum)
        if (this.CloudType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "cloudType\n" ;
            } else {
                s += ind + "cloudType\n" ;
            }
        }
        //      C# -> System.String? AdministratorAccountNativeId
        // GraphQL -> administratorAccountNativeId: String! (scalar)
        if (this.AdministratorAccountNativeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "administratorAccountNativeId\n" ;
            } else {
                s += ind + "administratorAccountNativeId\n" ;
            }
        }
        //      C# -> System.String? OrgArn
        // GraphQL -> orgArn: String! (scalar)
        if (this.OrgArn != null) {
            if (conf.Flat) {
                s += conf.Prefix + "orgArn\n" ;
            } else {
                s += ind + "orgArn\n" ;
            }
        }
        //      C# -> System.String? OrgId
        // GraphQL -> orgId: String! (scalar)
        if (this.OrgId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "orgId\n" ;
            } else {
                s += ind + "orgId\n" ;
            }
        }
        //      C# -> System.String? OrgName
        // GraphQL -> orgName: String! (scalar)
        if (this.OrgName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "orgName\n" ;
            } else {
                s += ind + "orgName\n" ;
            }
        }
        //      C# -> System.String? RootId
        // GraphQL -> rootId: String! (scalar)
        if (this.RootId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rootId\n" ;
            } else {
                s += ind + "rootId\n" ;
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
        //      C# -> System.String? StackSetName
        // GraphQL -> stackSetName: String! (scalar)
        if (this.StackSetName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "stackSetName\n" ;
            } else {
                s += ind + "stackSetName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> AwsCloudType? CloudType
        // GraphQL -> cloudType: AwsCloudType! (enum)
        if (ec.Includes("cloudType",true))
        {
            if(this.CloudType == null) {

                this.CloudType = new AwsCloudType();

            } else {


            }
        }
        else if (this.CloudType != null && ec.Excludes("cloudType",true))
        {
            this.CloudType = null;
        }
        //      C# -> System.String? AdministratorAccountNativeId
        // GraphQL -> administratorAccountNativeId: String! (scalar)
        if (ec.Includes("administratorAccountNativeId",true))
        {
            if(this.AdministratorAccountNativeId == null) {

                this.AdministratorAccountNativeId = "FETCH";

            } else {


            }
        }
        else if (this.AdministratorAccountNativeId != null && ec.Excludes("administratorAccountNativeId",true))
        {
            this.AdministratorAccountNativeId = null;
        }
        //      C# -> System.String? OrgArn
        // GraphQL -> orgArn: String! (scalar)
        if (ec.Includes("orgArn",true))
        {
            if(this.OrgArn == null) {

                this.OrgArn = "FETCH";

            } else {


            }
        }
        else if (this.OrgArn != null && ec.Excludes("orgArn",true))
        {
            this.OrgArn = null;
        }
        //      C# -> System.String? OrgId
        // GraphQL -> orgId: String! (scalar)
        if (ec.Includes("orgId",true))
        {
            if(this.OrgId == null) {

                this.OrgId = "FETCH";

            } else {


            }
        }
        else if (this.OrgId != null && ec.Excludes("orgId",true))
        {
            this.OrgId = null;
        }
        //      C# -> System.String? OrgName
        // GraphQL -> orgName: String! (scalar)
        if (ec.Includes("orgName",true))
        {
            if(this.OrgName == null) {

                this.OrgName = "FETCH";

            } else {


            }
        }
        else if (this.OrgName != null && ec.Excludes("orgName",true))
        {
            this.OrgName = null;
        }
        //      C# -> System.String? RootId
        // GraphQL -> rootId: String! (scalar)
        if (ec.Includes("rootId",true))
        {
            if(this.RootId == null) {

                this.RootId = "FETCH";

            } else {


            }
        }
        else if (this.RootId != null && ec.Excludes("rootId",true))
        {
            this.RootId = null;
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
        //      C# -> System.String? StackSetName
        // GraphQL -> stackSetName: String! (scalar)
        if (ec.Includes("stackSetName",true))
        {
            if(this.StackSetName == null) {

                this.StackSetName = "FETCH";

            } else {


            }
        }
        else if (this.StackSetName != null && ec.Excludes("stackSetName",true))
        {
            this.StackSetName = null;
        }
    }


    #endregion

    } // class AwsOrgType
    
    #endregion

    public static class ListAwsOrgTypeExtensions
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
            this List<AwsOrgType> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsOrgType> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsOrgType> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsOrgType());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsOrgType> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types