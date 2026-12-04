// HypervisorEnvironmentTypeOneof.cs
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
    #region HypervisorEnvironmentTypeOneof
    public class HypervisorEnvironmentTypeOneof: BaseType
    {
        #region members

        //      C# -> HpeVmeEnvironmentDetails? HpeVme
        // GraphQL -> hpeVme: HpeVmeEnvironmentDetails (type)
        [JsonProperty("hpeVme")]
        public HpeVmeEnvironmentDetails? HpeVme { get; set; }

        //      C# -> ProxmoxEnvironmentDetails? Proxmox
        // GraphQL -> proxmox: ProxmoxEnvironmentDetails (type)
        [JsonProperty("proxmox")]
        public ProxmoxEnvironmentDetails? Proxmox { get; set; }

        //      C# -> SangforEnvironmentDetails? Sangfor
        // GraphQL -> sangfor: SangforEnvironmentDetails (type)
        [JsonProperty("sangfor")]
        public SangforEnvironmentDetails? Sangfor { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "HypervisorEnvironmentTypeOneof";
    }

    public HypervisorEnvironmentTypeOneof Set(
        HpeVmeEnvironmentDetails? HpeVme = null,
        ProxmoxEnvironmentDetails? Proxmox = null,
        SangforEnvironmentDetails? Sangfor = null
    ) 
    {
        if ( HpeVme != null ) {
            this.HpeVme = HpeVme;
        }
        if ( Proxmox != null ) {
            this.Proxmox = Proxmox;
        }
        if ( Sangfor != null ) {
            this.Sangfor = Sangfor;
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
        //      C# -> HpeVmeEnvironmentDetails? HpeVme
        // GraphQL -> hpeVme: HpeVmeEnvironmentDetails (type)
        if (this.HpeVme != null) {
            var fspec = this.HpeVme.AsFieldSpec(conf.Child("hpeVme"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "hpeVme" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> ProxmoxEnvironmentDetails? Proxmox
        // GraphQL -> proxmox: ProxmoxEnvironmentDetails (type)
        if (this.Proxmox != null) {
            var fspec = this.Proxmox.AsFieldSpec(conf.Child("proxmox"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "proxmox" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> SangforEnvironmentDetails? Sangfor
        // GraphQL -> sangfor: SangforEnvironmentDetails (type)
        if (this.Sangfor != null) {
            var fspec = this.Sangfor.AsFieldSpec(conf.Child("sangfor"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "sangfor" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> HpeVmeEnvironmentDetails? HpeVme
        // GraphQL -> hpeVme: HpeVmeEnvironmentDetails (type)
        if (ec.Includes("hpeVme",false))
        {
            if(this.HpeVme == null) {

                this.HpeVme = new HpeVmeEnvironmentDetails();
                this.HpeVme.ApplyExploratoryFieldSpec(ec.NewChild("hpeVme"));

            } else {

                this.HpeVme.ApplyExploratoryFieldSpec(ec.NewChild("hpeVme"));

            }
        }
        else if (this.HpeVme != null && ec.Excludes("hpeVme",false))
        {
            this.HpeVme = null;
        }
        //      C# -> ProxmoxEnvironmentDetails? Proxmox
        // GraphQL -> proxmox: ProxmoxEnvironmentDetails (type)
        if (ec.Includes("proxmox",false))
        {
            if(this.Proxmox == null) {

                this.Proxmox = new ProxmoxEnvironmentDetails();
                this.Proxmox.ApplyExploratoryFieldSpec(ec.NewChild("proxmox"));

            } else {

                this.Proxmox.ApplyExploratoryFieldSpec(ec.NewChild("proxmox"));

            }
        }
        else if (this.Proxmox != null && ec.Excludes("proxmox",false))
        {
            this.Proxmox = null;
        }
        //      C# -> SangforEnvironmentDetails? Sangfor
        // GraphQL -> sangfor: SangforEnvironmentDetails (type)
        if (ec.Includes("sangfor",false))
        {
            if(this.Sangfor == null) {

                this.Sangfor = new SangforEnvironmentDetails();
                this.Sangfor.ApplyExploratoryFieldSpec(ec.NewChild("sangfor"));

            } else {

                this.Sangfor.ApplyExploratoryFieldSpec(ec.NewChild("sangfor"));

            }
        }
        else if (this.Sangfor != null && ec.Excludes("sangfor",false))
        {
            this.Sangfor = null;
        }
    }


    #endregion

    } // class HypervisorEnvironmentTypeOneof
    
    #endregion

    public static class ListHypervisorEnvironmentTypeOneofExtensions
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
            this List<HypervisorEnvironmentTypeOneof> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<HypervisorEnvironmentTypeOneof> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<HypervisorEnvironmentTypeOneof> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new HypervisorEnvironmentTypeOneof());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<HypervisorEnvironmentTypeOneof> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types