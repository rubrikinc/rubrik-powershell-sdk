// GetEc2InstanceTypesByAzReply.cs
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
    #region GetEc2InstanceTypesByAzReply
    public class GetEc2InstanceTypesByAzReply: BaseType
    {
        #region members

        //      C# -> System.Boolean? PermissionsAvailable
        // GraphQL -> permissionsAvailable: Boolean! (scalar)
        [JsonProperty("permissionsAvailable")]
        public System.Boolean? PermissionsAvailable { get; set; }

        //      C# -> List<InstanceTypesPerAz>? InstanceTypesByAz
        // GraphQL -> instanceTypesByAz: [InstanceTypesPerAz!]! (type)
        [JsonProperty("instanceTypesByAz")]
        public List<InstanceTypesPerAz>? InstanceTypesByAz { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "GetEc2InstanceTypesByAzReply";
    }

    public GetEc2InstanceTypesByAzReply Set(
        System.Boolean? PermissionsAvailable = null,
        List<InstanceTypesPerAz>? InstanceTypesByAz = null
    ) 
    {
        if ( PermissionsAvailable != null ) {
            this.PermissionsAvailable = PermissionsAvailable;
        }
        if ( InstanceTypesByAz != null ) {
            this.InstanceTypesByAz = InstanceTypesByAz;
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
        //      C# -> System.Boolean? PermissionsAvailable
        // GraphQL -> permissionsAvailable: Boolean! (scalar)
        if (this.PermissionsAvailable != null) {
            if (conf.Flat) {
                s += conf.Prefix + "permissionsAvailable\n" ;
            } else {
                s += ind + "permissionsAvailable\n" ;
            }
        }
        //      C# -> List<InstanceTypesPerAz>? InstanceTypesByAz
        // GraphQL -> instanceTypesByAz: [InstanceTypesPerAz!]! (type)
        if (this.InstanceTypesByAz != null) {
            var fspec = this.InstanceTypesByAz.AsFieldSpec(conf.Child("instanceTypesByAz"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "instanceTypesByAz" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Boolean? PermissionsAvailable
        // GraphQL -> permissionsAvailable: Boolean! (scalar)
        if (ec.Includes("permissionsAvailable",true))
        {
            if(this.PermissionsAvailable == null) {

                this.PermissionsAvailable = true;

            } else {


            }
        }
        else if (this.PermissionsAvailable != null && ec.Excludes("permissionsAvailable",true))
        {
            this.PermissionsAvailable = null;
        }
        //      C# -> List<InstanceTypesPerAz>? InstanceTypesByAz
        // GraphQL -> instanceTypesByAz: [InstanceTypesPerAz!]! (type)
        if (ec.Includes("instanceTypesByAz",false))
        {
            if(this.InstanceTypesByAz == null) {

                this.InstanceTypesByAz = new List<InstanceTypesPerAz>();
                this.InstanceTypesByAz.ApplyExploratoryFieldSpec(ec.NewChild("instanceTypesByAz"));

            } else {

                this.InstanceTypesByAz.ApplyExploratoryFieldSpec(ec.NewChild("instanceTypesByAz"));

            }
        }
        else if (this.InstanceTypesByAz != null && ec.Excludes("instanceTypesByAz",false))
        {
            this.InstanceTypesByAz = null;
        }
    }


    #endregion

    } // class GetEc2InstanceTypesByAzReply
    
    #endregion

    public static class ListGetEc2InstanceTypesByAzReplyExtensions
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
            this List<GetEc2InstanceTypesByAzReply> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<GetEc2InstanceTypesByAzReply> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<GetEc2InstanceTypesByAzReply> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new GetEc2InstanceTypesByAzReply());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<GetEc2InstanceTypesByAzReply> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types