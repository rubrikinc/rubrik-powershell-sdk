// CloudDirectContainerImage.cs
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
    #region CloudDirectContainerImage
    public class CloudDirectContainerImage: BaseType
    {
        #region members

        //      C# -> System.String? Digest
        // GraphQL -> digest: String! (scalar)
        [JsonProperty("digest")]
        public System.String? Digest { get; set; }

        //      C# -> System.String? Repository
        // GraphQL -> repository: String! (scalar)
        [JsonProperty("repository")]
        public System.String? Repository { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "CloudDirectContainerImage";
    }

    public CloudDirectContainerImage Set(
        System.String? Digest = null,
        System.String? Repository = null
    ) 
    {
        if ( Digest != null ) {
            this.Digest = Digest;
        }
        if ( Repository != null ) {
            this.Repository = Repository;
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
        //      C# -> System.String? Digest
        // GraphQL -> digest: String! (scalar)
        if (this.Digest != null) {
            if (conf.Flat) {
                s += conf.Prefix + "digest\n" ;
            } else {
                s += ind + "digest\n" ;
            }
        }
        //      C# -> System.String? Repository
        // GraphQL -> repository: String! (scalar)
        if (this.Repository != null) {
            if (conf.Flat) {
                s += conf.Prefix + "repository\n" ;
            } else {
                s += ind + "repository\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Digest
        // GraphQL -> digest: String! (scalar)
        if (ec.Includes("digest",true))
        {
            if(this.Digest == null) {

                this.Digest = "FETCH";

            } else {


            }
        }
        else if (this.Digest != null && ec.Excludes("digest",true))
        {
            this.Digest = null;
        }
        //      C# -> System.String? Repository
        // GraphQL -> repository: String! (scalar)
        if (ec.Includes("repository",true))
        {
            if(this.Repository == null) {

                this.Repository = "FETCH";

            } else {


            }
        }
        else if (this.Repository != null && ec.Excludes("repository",true))
        {
            this.Repository = null;
        }
    }


    #endregion

    } // class CloudDirectContainerImage
    
    #endregion

    public static class ListCloudDirectContainerImageExtensions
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
            this List<CloudDirectContainerImage> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<CloudDirectContainerImage> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<CloudDirectContainerImage> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new CloudDirectContainerImage());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<CloudDirectContainerImage> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types