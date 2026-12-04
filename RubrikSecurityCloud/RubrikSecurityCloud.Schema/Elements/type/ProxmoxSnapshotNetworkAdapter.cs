// ProxmoxSnapshotNetworkAdapter.cs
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
    #region ProxmoxSnapshotNetworkAdapter
    public class ProxmoxSnapshotNetworkAdapter: BaseType
    {
        #region members

        //      C# -> System.String? Bridge
        // GraphQL -> bridge: String (scalar)
        [JsonProperty("bridge")]
        public System.String? Bridge { get; set; }

        //      C# -> System.Int32? Index
        // GraphQL -> index: Int! (scalar)
        [JsonProperty("index")]
        public System.Int32? Index { get; set; }

        //      C# -> System.String? MacAddress
        // GraphQL -> macAddress: String (scalar)
        [JsonProperty("macAddress")]
        public System.String? MacAddress { get; set; }

        //      C# -> System.String? Model
        // GraphQL -> model: String! (scalar)
        [JsonProperty("model")]
        public System.String? Model { get; set; }

        //      C# -> System.String? NicKey
        // GraphQL -> nicKey: String! (scalar)
        [JsonProperty("nicKey")]
        public System.String? NicKey { get; set; }

        //      C# -> System.Int32? VlanTag
        // GraphQL -> vlanTag: Int (scalar)
        [JsonProperty("vlanTag")]
        public System.Int32? VlanTag { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ProxmoxSnapshotNetworkAdapter";
    }

    public ProxmoxSnapshotNetworkAdapter Set(
        System.String? Bridge = null,
        System.Int32? Index = null,
        System.String? MacAddress = null,
        System.String? Model = null,
        System.String? NicKey = null,
        System.Int32? VlanTag = null
    ) 
    {
        if ( Bridge != null ) {
            this.Bridge = Bridge;
        }
        if ( Index != null ) {
            this.Index = Index;
        }
        if ( MacAddress != null ) {
            this.MacAddress = MacAddress;
        }
        if ( Model != null ) {
            this.Model = Model;
        }
        if ( NicKey != null ) {
            this.NicKey = NicKey;
        }
        if ( VlanTag != null ) {
            this.VlanTag = VlanTag;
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
        //      C# -> System.String? Bridge
        // GraphQL -> bridge: String (scalar)
        if (this.Bridge != null) {
            if (conf.Flat) {
                s += conf.Prefix + "bridge\n" ;
            } else {
                s += ind + "bridge\n" ;
            }
        }
        //      C# -> System.Int32? Index
        // GraphQL -> index: Int! (scalar)
        if (this.Index != null) {
            if (conf.Flat) {
                s += conf.Prefix + "index\n" ;
            } else {
                s += ind + "index\n" ;
            }
        }
        //      C# -> System.String? MacAddress
        // GraphQL -> macAddress: String (scalar)
        if (this.MacAddress != null) {
            if (conf.Flat) {
                s += conf.Prefix + "macAddress\n" ;
            } else {
                s += ind + "macAddress\n" ;
            }
        }
        //      C# -> System.String? Model
        // GraphQL -> model: String! (scalar)
        if (this.Model != null) {
            if (conf.Flat) {
                s += conf.Prefix + "model\n" ;
            } else {
                s += ind + "model\n" ;
            }
        }
        //      C# -> System.String? NicKey
        // GraphQL -> nicKey: String! (scalar)
        if (this.NicKey != null) {
            if (conf.Flat) {
                s += conf.Prefix + "nicKey\n" ;
            } else {
                s += ind + "nicKey\n" ;
            }
        }
        //      C# -> System.Int32? VlanTag
        // GraphQL -> vlanTag: Int (scalar)
        if (this.VlanTag != null) {
            if (conf.Flat) {
                s += conf.Prefix + "vlanTag\n" ;
            } else {
                s += ind + "vlanTag\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? Bridge
        // GraphQL -> bridge: String (scalar)
        if (ec.Includes("bridge",true))
        {
            if(this.Bridge == null) {

                this.Bridge = "FETCH";

            } else {


            }
        }
        else if (this.Bridge != null && ec.Excludes("bridge",true))
        {
            this.Bridge = null;
        }
        //      C# -> System.Int32? Index
        // GraphQL -> index: Int! (scalar)
        if (ec.Includes("index",true))
        {
            if(this.Index == null) {

                this.Index = Int32.MinValue;

            } else {


            }
        }
        else if (this.Index != null && ec.Excludes("index",true))
        {
            this.Index = null;
        }
        //      C# -> System.String? MacAddress
        // GraphQL -> macAddress: String (scalar)
        if (ec.Includes("macAddress",true))
        {
            if(this.MacAddress == null) {

                this.MacAddress = "FETCH";

            } else {


            }
        }
        else if (this.MacAddress != null && ec.Excludes("macAddress",true))
        {
            this.MacAddress = null;
        }
        //      C# -> System.String? Model
        // GraphQL -> model: String! (scalar)
        if (ec.Includes("model",true))
        {
            if(this.Model == null) {

                this.Model = "FETCH";

            } else {


            }
        }
        else if (this.Model != null && ec.Excludes("model",true))
        {
            this.Model = null;
        }
        //      C# -> System.String? NicKey
        // GraphQL -> nicKey: String! (scalar)
        if (ec.Includes("nicKey",true))
        {
            if(this.NicKey == null) {

                this.NicKey = "FETCH";

            } else {


            }
        }
        else if (this.NicKey != null && ec.Excludes("nicKey",true))
        {
            this.NicKey = null;
        }
        //      C# -> System.Int32? VlanTag
        // GraphQL -> vlanTag: Int (scalar)
        if (ec.Includes("vlanTag",true))
        {
            if(this.VlanTag == null) {

                this.VlanTag = Int32.MinValue;

            } else {


            }
        }
        else if (this.VlanTag != null && ec.Excludes("vlanTag",true))
        {
            this.VlanTag = null;
        }
    }


    #endregion

    } // class ProxmoxSnapshotNetworkAdapter
    
    #endregion

    public static class ListProxmoxSnapshotNetworkAdapterExtensions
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
            this List<ProxmoxSnapshotNetworkAdapter> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ProxmoxSnapshotNetworkAdapter> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ProxmoxSnapshotNetworkAdapter> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ProxmoxSnapshotNetworkAdapter());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ProxmoxSnapshotNetworkAdapter> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types