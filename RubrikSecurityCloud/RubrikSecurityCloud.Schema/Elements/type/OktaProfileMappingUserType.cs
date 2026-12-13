// OktaProfileMappingUserType.cs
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
    #region OktaProfileMappingUserType
    public class OktaProfileMappingUserType: BaseType
    {
        #region members

        //      C# -> System.Int32? TotalAttributeCount
        // GraphQL -> totalAttributeCount: Int! (scalar)
        [JsonProperty("totalAttributeCount")]
        public System.Int32? TotalAttributeCount { get; set; }

        //      C# -> OktaUserType? UserType
        // GraphQL -> userType: OktaUserType! (type)
        [JsonProperty("userType")]
        public OktaUserType? UserType { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaProfileMappingUserType";
    }

    public OktaProfileMappingUserType Set(
        System.Int32? TotalAttributeCount = null,
        OktaUserType? UserType = null
    ) 
    {
        if ( TotalAttributeCount != null ) {
            this.TotalAttributeCount = TotalAttributeCount;
        }
        if ( UserType != null ) {
            this.UserType = UserType;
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
        //      C# -> System.Int32? TotalAttributeCount
        // GraphQL -> totalAttributeCount: Int! (scalar)
        if (this.TotalAttributeCount != null) {
            if (conf.Flat) {
                s += conf.Prefix + "totalAttributeCount\n" ;
            } else {
                s += ind + "totalAttributeCount\n" ;
            }
        }
        //      C# -> OktaUserType? UserType
        // GraphQL -> userType: OktaUserType! (type)
        if (this.UserType != null) {
            var fspec = this.UserType.AsFieldSpec(conf.Child("userType"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "userType" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? TotalAttributeCount
        // GraphQL -> totalAttributeCount: Int! (scalar)
        if (ec.Includes("totalAttributeCount",true))
        {
            if(this.TotalAttributeCount == null) {

                this.TotalAttributeCount = Int32.MinValue;

            } else {


            }
        }
        else if (this.TotalAttributeCount != null && ec.Excludes("totalAttributeCount",true))
        {
            this.TotalAttributeCount = null;
        }
        //      C# -> OktaUserType? UserType
        // GraphQL -> userType: OktaUserType! (type)
        if (ec.Includes("userType",false))
        {
            if(this.UserType == null) {

                this.UserType = new OktaUserType();
                this.UserType.ApplyExploratoryFieldSpec(ec.NewChild("userType"));

            } else {

                this.UserType.ApplyExploratoryFieldSpec(ec.NewChild("userType"));

            }
        }
        else if (this.UserType != null && ec.Excludes("userType",false))
        {
            this.UserType = null;
        }
    }


    #endregion

    } // class OktaProfileMappingUserType
    
    #endregion

    public static class ListOktaProfileMappingUserTypeExtensions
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
            this List<OktaProfileMappingUserType> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaProfileMappingUserType> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaProfileMappingUserType> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaProfileMappingUserType());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaProfileMappingUserType> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types