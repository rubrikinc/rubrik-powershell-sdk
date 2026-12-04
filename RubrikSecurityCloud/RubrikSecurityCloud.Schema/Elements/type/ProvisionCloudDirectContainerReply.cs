// ProvisionCloudDirectContainerReply.cs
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
    #region ProvisionCloudDirectContainerReply
    public class ProvisionCloudDirectContainerReply: BaseType
    {
        #region members

        //      C# -> System.String? UserData
        // GraphQL -> userData: String! (scalar)
        [JsonProperty("userData")]
        public System.String? UserData { get; set; }

        //      C# -> CloudDirectContainerImage? AwsEcrImage
        // GraphQL -> awsEcrImage: CloudDirectContainerImage (type)
        [JsonProperty("awsEcrImage")]
        public CloudDirectContainerImage? AwsEcrImage { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ProvisionCloudDirectContainerReply";
    }

    public ProvisionCloudDirectContainerReply Set(
        System.String? UserData = null,
        CloudDirectContainerImage? AwsEcrImage = null
    ) 
    {
        if ( UserData != null ) {
            this.UserData = UserData;
        }
        if ( AwsEcrImage != null ) {
            this.AwsEcrImage = AwsEcrImage;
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
        //      C# -> System.String? UserData
        // GraphQL -> userData: String! (scalar)
        if (this.UserData != null) {
            if (conf.Flat) {
                s += conf.Prefix + "userData\n" ;
            } else {
                s += ind + "userData\n" ;
            }
        }
        //      C# -> CloudDirectContainerImage? AwsEcrImage
        // GraphQL -> awsEcrImage: CloudDirectContainerImage (type)
        if (this.AwsEcrImage != null) {
            var fspec = this.AwsEcrImage.AsFieldSpec(conf.Child("awsEcrImage"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "awsEcrImage" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? UserData
        // GraphQL -> userData: String! (scalar)
        if (ec.Includes("userData",true))
        {
            if(this.UserData == null) {

                this.UserData = "FETCH";

            } else {


            }
        }
        else if (this.UserData != null && ec.Excludes("userData",true))
        {
            this.UserData = null;
        }
        //      C# -> CloudDirectContainerImage? AwsEcrImage
        // GraphQL -> awsEcrImage: CloudDirectContainerImage (type)
        if (ec.Includes("awsEcrImage",false))
        {
            if(this.AwsEcrImage == null) {

                this.AwsEcrImage = new CloudDirectContainerImage();
                this.AwsEcrImage.ApplyExploratoryFieldSpec(ec.NewChild("awsEcrImage"));

            } else {

                this.AwsEcrImage.ApplyExploratoryFieldSpec(ec.NewChild("awsEcrImage"));

            }
        }
        else if (this.AwsEcrImage != null && ec.Excludes("awsEcrImage",false))
        {
            this.AwsEcrImage = null;
        }
    }


    #endregion

    } // class ProvisionCloudDirectContainerReply
    
    #endregion

    public static class ListProvisionCloudDirectContainerReplyExtensions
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
            this List<ProvisionCloudDirectContainerReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ProvisionCloudDirectContainerReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ProvisionCloudDirectContainerReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ProvisionCloudDirectContainerReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ProvisionCloudDirectContainerReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types