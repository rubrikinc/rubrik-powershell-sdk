// PermissionInfoRequirement.cs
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
    #region PermissionInfoRequirement
    public class PermissionInfoRequirement: BaseType
    {
        #region members

        //      C# -> Operation? RbacOperationName
        // GraphQL -> rbacOperationName: Operation (enum)
        [JsonProperty("rbacOperationName")]
        public Operation? RbacOperationName { get; set; }

        //      C# -> RbacSpecialCase? RbacSpecialCase
        // GraphQL -> rbacSpecialCase: RbacSpecialCase (enum)
        [JsonProperty("rbacSpecialCase")]
        public RbacSpecialCase? RbacSpecialCase { get; set; }

        //      C# -> System.String? ObjectFid
        // GraphQL -> objectFid: String (scalar)
        [JsonProperty("objectFid")]
        public System.String? ObjectFid { get; set; }

        //      C# -> System.String? ObjectName
        // GraphQL -> objectName: String (scalar)
        [JsonProperty("objectName")]
        public System.String? ObjectName { get; set; }

        //      C# -> System.String? ObjectType
        // GraphQL -> objectType: String (scalar)
        [JsonProperty("objectType")]
        public System.String? ObjectType { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "PermissionInfoRequirement";
    }

    public PermissionInfoRequirement Set(
        Operation? RbacOperationName = null,
        RbacSpecialCase? RbacSpecialCase = null,
        System.String? ObjectFid = null,
        System.String? ObjectName = null,
        System.String? ObjectType = null
    ) 
    {
        if ( RbacOperationName != null ) {
            this.RbacOperationName = RbacOperationName;
        }
        if ( RbacSpecialCase != null ) {
            this.RbacSpecialCase = RbacSpecialCase;
        }
        if ( ObjectFid != null ) {
            this.ObjectFid = ObjectFid;
        }
        if ( ObjectName != null ) {
            this.ObjectName = ObjectName;
        }
        if ( ObjectType != null ) {
            this.ObjectType = ObjectType;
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
        //      C# -> Operation? RbacOperationName
        // GraphQL -> rbacOperationName: Operation (enum)
        if (this.RbacOperationName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rbacOperationName\n" ;
            } else {
                s += ind + "rbacOperationName\n" ;
            }
        }
        //      C# -> RbacSpecialCase? RbacSpecialCase
        // GraphQL -> rbacSpecialCase: RbacSpecialCase (enum)
        if (this.RbacSpecialCase != null) {
            if (conf.Flat) {
                s += conf.Prefix + "rbacSpecialCase\n" ;
            } else {
                s += ind + "rbacSpecialCase\n" ;
            }
        }
        //      C# -> System.String? ObjectFid
        // GraphQL -> objectFid: String (scalar)
        if (this.ObjectFid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "objectFid\n" ;
            } else {
                s += ind + "objectFid\n" ;
            }
        }
        //      C# -> System.String? ObjectName
        // GraphQL -> objectName: String (scalar)
        if (this.ObjectName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "objectName\n" ;
            } else {
                s += ind + "objectName\n" ;
            }
        }
        //      C# -> System.String? ObjectType
        // GraphQL -> objectType: String (scalar)
        if (this.ObjectType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "objectType\n" ;
            } else {
                s += ind + "objectType\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> Operation? RbacOperationName
        // GraphQL -> rbacOperationName: Operation (enum)
        if (ec.Includes("rbacOperationName",true))
        {
            if(this.RbacOperationName == null) {

                this.RbacOperationName = new Operation();

            } else {


            }
        }
        else if (this.RbacOperationName != null && ec.Excludes("rbacOperationName",true))
        {
            this.RbacOperationName = null;
        }
        //      C# -> RbacSpecialCase? RbacSpecialCase
        // GraphQL -> rbacSpecialCase: RbacSpecialCase (enum)
        if (ec.Includes("rbacSpecialCase",true))
        {
            if(this.RbacSpecialCase == null) {

                this.RbacSpecialCase = new RbacSpecialCase();

            } else {


            }
        }
        else if (this.RbacSpecialCase != null && ec.Excludes("rbacSpecialCase",true))
        {
            this.RbacSpecialCase = null;
        }
        //      C# -> System.String? ObjectFid
        // GraphQL -> objectFid: String (scalar)
        if (ec.Includes("objectFid",true))
        {
            if(this.ObjectFid == null) {

                this.ObjectFid = "FETCH";

            } else {


            }
        }
        else if (this.ObjectFid != null && ec.Excludes("objectFid",true))
        {
            this.ObjectFid = null;
        }
        //      C# -> System.String? ObjectName
        // GraphQL -> objectName: String (scalar)
        if (ec.Includes("objectName",true))
        {
            if(this.ObjectName == null) {

                this.ObjectName = "FETCH";

            } else {


            }
        }
        else if (this.ObjectName != null && ec.Excludes("objectName",true))
        {
            this.ObjectName = null;
        }
        //      C# -> System.String? ObjectType
        // GraphQL -> objectType: String (scalar)
        if (ec.Includes("objectType",true))
        {
            if(this.ObjectType == null) {

                this.ObjectType = "FETCH";

            } else {


            }
        }
        else if (this.ObjectType != null && ec.Excludes("objectType",true))
        {
            this.ObjectType = null;
        }
    }


    #endregion

    } // class PermissionInfoRequirement
    
    #endregion

    public static class ListPermissionInfoRequirementExtensions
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
            this List<PermissionInfoRequirement> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<PermissionInfoRequirement> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<PermissionInfoRequirement> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new PermissionInfoRequirement());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<PermissionInfoRequirement> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types