// OktaUserProfile.cs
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
    #region OktaUserProfile
    public class OktaUserProfile: BaseType
    {
        #region members

        //      C# -> System.String? Email
        // GraphQL -> email: String! (scalar)
        [JsonProperty("email")]
        public System.String? Email { get; set; }

        //      C# -> System.String? FirstName
        // GraphQL -> firstName: String! (scalar)
        [JsonProperty("firstName")]
        public System.String? FirstName { get; set; }

        //      C# -> System.String? LastName
        // GraphQL -> lastName: String! (scalar)
        [JsonProperty("lastName")]
        public System.String? LastName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaUserProfile";
    }

    public OktaUserProfile Set(
        System.String? Email = null,
        System.String? FirstName = null,
        System.String? LastName = null
    ) 
    {
        if ( Email != null ) {
            this.Email = Email;
        }
        if ( FirstName != null ) {
            this.FirstName = FirstName;
        }
        if ( LastName != null ) {
            this.LastName = LastName;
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
        //      C# -> System.String? Email
        // GraphQL -> email: String! (scalar)
        if (this.Email != null) {
            if (conf.Flat) {
                s += conf.Prefix + "email\n" ;
            } else {
                s += ind + "email\n" ;
            }
        }
        //      C# -> System.String? FirstName
        // GraphQL -> firstName: String! (scalar)
        if (this.FirstName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "firstName\n" ;
            } else {
                s += ind + "firstName\n" ;
            }
        }
        //      C# -> System.String? LastName
        // GraphQL -> lastName: String! (scalar)
        if (this.LastName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastName\n" ;
            } else {
                s += ind + "lastName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Email
        // GraphQL -> email: String! (scalar)
        if (ec.Includes("email",true))
        {
            if(this.Email == null) {

                this.Email = "FETCH";

            } else {


            }
        }
        else if (this.Email != null && ec.Excludes("email",true))
        {
            this.Email = null;
        }
        //      C# -> System.String? FirstName
        // GraphQL -> firstName: String! (scalar)
        if (ec.Includes("firstName",true))
        {
            if(this.FirstName == null) {

                this.FirstName = "FETCH";

            } else {


            }
        }
        else if (this.FirstName != null && ec.Excludes("firstName",true))
        {
            this.FirstName = null;
        }
        //      C# -> System.String? LastName
        // GraphQL -> lastName: String! (scalar)
        if (ec.Includes("lastName",true))
        {
            if(this.LastName == null) {

                this.LastName = "FETCH";

            } else {


            }
        }
        else if (this.LastName != null && ec.Excludes("lastName",true))
        {
            this.LastName = null;
        }
    }


    #endregion

    } // class OktaUserProfile
    
    #endregion

    public static class ListOktaUserProfileExtensions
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
            this List<OktaUserProfile> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaUserProfile> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaUserProfile> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaUserProfile());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaUserProfile> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types