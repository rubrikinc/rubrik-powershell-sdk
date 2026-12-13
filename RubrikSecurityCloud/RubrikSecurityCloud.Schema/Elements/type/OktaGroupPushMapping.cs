// OktaGroupPushMapping.cs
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
    #region OktaGroupPushMapping
    public class OktaGroupPushMapping: BaseType
    {
        #region members

        //      C# -> OktaGroupPushSyncStatus? Status
        // GraphQL -> status: OktaGroupPushSyncStatus! (enum)
        [JsonProperty("status")]
        public OktaGroupPushSyncStatus? Status { get; set; }

        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        [JsonProperty("id")]
        public System.String? Id { get; set; }

        //      C# -> System.String? OktaGroupName
        // GraphQL -> oktaGroupName: String! (scalar)
        [JsonProperty("oktaGroupName")]
        public System.String? OktaGroupName { get; set; }

        //      C# -> System.String? TargetAppGroupName
        // GraphQL -> targetAppGroupName: String! (scalar)
        [JsonProperty("targetAppGroupName")]
        public System.String? TargetAppGroupName { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "OktaGroupPushMapping";
    }

    public OktaGroupPushMapping Set(
        OktaGroupPushSyncStatus? Status = null,
        System.String? Id = null,
        System.String? OktaGroupName = null,
        System.String? TargetAppGroupName = null
    ) 
    {
        if ( Status != null ) {
            this.Status = Status;
        }
        if ( Id != null ) {
            this.Id = Id;
        }
        if ( OktaGroupName != null ) {
            this.OktaGroupName = OktaGroupName;
        }
        if ( TargetAppGroupName != null ) {
            this.TargetAppGroupName = TargetAppGroupName;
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
        //      C# -> OktaGroupPushSyncStatus? Status
        // GraphQL -> status: OktaGroupPushSyncStatus! (enum)
        if (this.Status != null) {
            if (conf.Flat) {
                s += conf.Prefix + "status\n" ;
            } else {
                s += ind + "status\n" ;
            }
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (this.Id != null) {
            if (conf.Flat) {
                s += conf.Prefix + "id\n" ;
            } else {
                s += ind + "id\n" ;
            }
        }
        //      C# -> System.String? OktaGroupName
        // GraphQL -> oktaGroupName: String! (scalar)
        if (this.OktaGroupName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "oktaGroupName\n" ;
            } else {
                s += ind + "oktaGroupName\n" ;
            }
        }
        //      C# -> System.String? TargetAppGroupName
        // GraphQL -> targetAppGroupName: String! (scalar)
        if (this.TargetAppGroupName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "targetAppGroupName\n" ;
            } else {
                s += ind + "targetAppGroupName\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> OktaGroupPushSyncStatus? Status
        // GraphQL -> status: OktaGroupPushSyncStatus! (enum)
        if (ec.Includes("status",true))
        {
            if(this.Status == null) {

                this.Status = new OktaGroupPushSyncStatus();

            } else {


            }
        }
        else if (this.Status != null && ec.Excludes("status",true))
        {
            this.Status = null;
        }
        //      C# -> System.String? Id
        // GraphQL -> id: String! (scalar)
        if (ec.Includes("id",true))
        {
            if(this.Id == null) {

                this.Id = "FETCH";

            } else {


            }
        }
        else if (this.Id != null && ec.Excludes("id",true))
        {
            this.Id = null;
        }
        //      C# -> System.String? OktaGroupName
        // GraphQL -> oktaGroupName: String! (scalar)
        if (ec.Includes("oktaGroupName",true))
        {
            if(this.OktaGroupName == null) {

                this.OktaGroupName = "FETCH";

            } else {


            }
        }
        else if (this.OktaGroupName != null && ec.Excludes("oktaGroupName",true))
        {
            this.OktaGroupName = null;
        }
        //      C# -> System.String? TargetAppGroupName
        // GraphQL -> targetAppGroupName: String! (scalar)
        if (ec.Includes("targetAppGroupName",true))
        {
            if(this.TargetAppGroupName == null) {

                this.TargetAppGroupName = "FETCH";

            } else {


            }
        }
        else if (this.TargetAppGroupName != null && ec.Excludes("targetAppGroupName",true))
        {
            this.TargetAppGroupName = null;
        }
    }


    #endregion

    } // class OktaGroupPushMapping
    
    #endregion

    public static class ListOktaGroupPushMappingExtensions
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
            this List<OktaGroupPushMapping> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<OktaGroupPushMapping> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<OktaGroupPushMapping> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new OktaGroupPushMapping());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<OktaGroupPushMapping> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types