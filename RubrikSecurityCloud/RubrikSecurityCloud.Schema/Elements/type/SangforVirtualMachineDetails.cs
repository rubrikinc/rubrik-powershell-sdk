// SangforVirtualMachineDetails.cs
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
    #region SangforVirtualMachineDetails
    public class SangforVirtualMachineDetails: BaseType
    {
        #region members

        //      C# -> System.String? AgentStatus
        // GraphQL -> agentStatus: String (scalar)
        [JsonProperty("agentStatus")]
        public System.String? AgentStatus { get; set; }

        //      C# -> System.String? GuestOsName
        // GraphQL -> guestOsName: String (scalar)
        [JsonProperty("guestOsName")]
        public System.String? GuestOsName { get; set; }

        //      C# -> List<System.String>? IpAddresses
        // GraphQL -> ipAddresses: [String!]! (scalar)
        [JsonProperty("ipAddresses")]
        public List<System.String>? IpAddresses { get; set; }

        //      C# -> System.String? OsType
        // GraphQL -> osType: String! (scalar)
        [JsonProperty("osType")]
        public System.String? OsType { get; set; }

        //      C# -> System.String? PowerState
        // GraphQL -> powerState: String! (scalar)
        [JsonProperty("powerState")]
        public System.String? PowerState { get; set; }

        //      C# -> System.String? SangforAvailabilityZoneId
        // GraphQL -> sangforAvailabilityZoneId: String! (scalar)
        [JsonProperty("sangforAvailabilityZoneId")]
        public System.String? SangforAvailabilityZoneId { get; set; }

        //      C# -> System.String? SangforHostId
        // GraphQL -> sangforHostId: String! (scalar)
        [JsonProperty("sangforHostId")]
        public System.String? SangforHostId { get; set; }

        //      C# -> System.String? SangforScpId
        // GraphQL -> sangforScpId: String! (scalar)
        [JsonProperty("sangforScpId")]
        public System.String? SangforScpId { get; set; }

        //      C# -> System.String? SangforVmId
        // GraphQL -> sangforVmId: String! (scalar)
        [JsonProperty("sangforVmId")]
        public System.String? SangforVmId { get; set; }

        //      C# -> System.String? SnapshotConsistencyMandate
        // GraphQL -> snapshotConsistencyMandate: String (scalar)
        [JsonProperty("snapshotConsistencyMandate")]
        public System.String? SnapshotConsistencyMandate { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "SangforVirtualMachineDetails";
    }

    public SangforVirtualMachineDetails Set(
        System.String? AgentStatus = null,
        System.String? GuestOsName = null,
        List<System.String>? IpAddresses = null,
        System.String? OsType = null,
        System.String? PowerState = null,
        System.String? SangforAvailabilityZoneId = null,
        System.String? SangforHostId = null,
        System.String? SangforScpId = null,
        System.String? SangforVmId = null,
        System.String? SnapshotConsistencyMandate = null
    ) 
    {
        if ( AgentStatus != null ) {
            this.AgentStatus = AgentStatus;
        }
        if ( GuestOsName != null ) {
            this.GuestOsName = GuestOsName;
        }
        if ( IpAddresses != null ) {
            this.IpAddresses = IpAddresses;
        }
        if ( OsType != null ) {
            this.OsType = OsType;
        }
        if ( PowerState != null ) {
            this.PowerState = PowerState;
        }
        if ( SangforAvailabilityZoneId != null ) {
            this.SangforAvailabilityZoneId = SangforAvailabilityZoneId;
        }
        if ( SangforHostId != null ) {
            this.SangforHostId = SangforHostId;
        }
        if ( SangforScpId != null ) {
            this.SangforScpId = SangforScpId;
        }
        if ( SangforVmId != null ) {
            this.SangforVmId = SangforVmId;
        }
        if ( SnapshotConsistencyMandate != null ) {
            this.SnapshotConsistencyMandate = SnapshotConsistencyMandate;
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
        //      C# -> System.String? AgentStatus
        // GraphQL -> agentStatus: String (scalar)
        if (this.AgentStatus != null) {
            if (conf.Flat) {
                s += conf.Prefix + "agentStatus\n" ;
            } else {
                s += ind + "agentStatus\n" ;
            }
        }
        //      C# -> System.String? GuestOsName
        // GraphQL -> guestOsName: String (scalar)
        if (this.GuestOsName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "guestOsName\n" ;
            } else {
                s += ind + "guestOsName\n" ;
            }
        }
        //      C# -> List<System.String>? IpAddresses
        // GraphQL -> ipAddresses: [String!]! (scalar)
        if (this.IpAddresses != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ipAddresses\n" ;
            } else {
                s += ind + "ipAddresses\n" ;
            }
        }
        //      C# -> System.String? OsType
        // GraphQL -> osType: String! (scalar)
        if (this.OsType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "osType\n" ;
            } else {
                s += ind + "osType\n" ;
            }
        }
        //      C# -> System.String? PowerState
        // GraphQL -> powerState: String! (scalar)
        if (this.PowerState != null) {
            if (conf.Flat) {
                s += conf.Prefix + "powerState\n" ;
            } else {
                s += ind + "powerState\n" ;
            }
        }
        //      C# -> System.String? SangforAvailabilityZoneId
        // GraphQL -> sangforAvailabilityZoneId: String! (scalar)
        if (this.SangforAvailabilityZoneId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sangforAvailabilityZoneId\n" ;
            } else {
                s += ind + "sangforAvailabilityZoneId\n" ;
            }
        }
        //      C# -> System.String? SangforHostId
        // GraphQL -> sangforHostId: String! (scalar)
        if (this.SangforHostId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sangforHostId\n" ;
            } else {
                s += ind + "sangforHostId\n" ;
            }
        }
        //      C# -> System.String? SangforScpId
        // GraphQL -> sangforScpId: String! (scalar)
        if (this.SangforScpId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sangforScpId\n" ;
            } else {
                s += ind + "sangforScpId\n" ;
            }
        }
        //      C# -> System.String? SangforVmId
        // GraphQL -> sangforVmId: String! (scalar)
        if (this.SangforVmId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sangforVmId\n" ;
            } else {
                s += ind + "sangforVmId\n" ;
            }
        }
        //      C# -> System.String? SnapshotConsistencyMandate
        // GraphQL -> snapshotConsistencyMandate: String (scalar)
        if (this.SnapshotConsistencyMandate != null) {
            if (conf.Flat) {
                s += conf.Prefix + "snapshotConsistencyMandate\n" ;
            } else {
                s += ind + "snapshotConsistencyMandate\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? AgentStatus
        // GraphQL -> agentStatus: String (scalar)
        if (ec.Includes("agentStatus",true))
        {
            if(this.AgentStatus == null) {

                this.AgentStatus = "FETCH";

            } else {


            }
        }
        else if (this.AgentStatus != null && ec.Excludes("agentStatus",true))
        {
            this.AgentStatus = null;
        }
        //      C# -> System.String? GuestOsName
        // GraphQL -> guestOsName: String (scalar)
        if (ec.Includes("guestOsName",true))
        {
            if(this.GuestOsName == null) {

                this.GuestOsName = "FETCH";

            } else {


            }
        }
        else if (this.GuestOsName != null && ec.Excludes("guestOsName",true))
        {
            this.GuestOsName = null;
        }
        //      C# -> List<System.String>? IpAddresses
        // GraphQL -> ipAddresses: [String!]! (scalar)
        if (ec.Includes("ipAddresses",true))
        {
            if(this.IpAddresses == null) {

                this.IpAddresses = new List<System.String>();

            } else {


            }
        }
        else if (this.IpAddresses != null && ec.Excludes("ipAddresses",true))
        {
            this.IpAddresses = null;
        }
        //      C# -> System.String? OsType
        // GraphQL -> osType: String! (scalar)
        if (ec.Includes("osType",true))
        {
            if(this.OsType == null) {

                this.OsType = "FETCH";

            } else {


            }
        }
        else if (this.OsType != null && ec.Excludes("osType",true))
        {
            this.OsType = null;
        }
        //      C# -> System.String? PowerState
        // GraphQL -> powerState: String! (scalar)
        if (ec.Includes("powerState",true))
        {
            if(this.PowerState == null) {

                this.PowerState = "FETCH";

            } else {


            }
        }
        else if (this.PowerState != null && ec.Excludes("powerState",true))
        {
            this.PowerState = null;
        }
        //      C# -> System.String? SangforAvailabilityZoneId
        // GraphQL -> sangforAvailabilityZoneId: String! (scalar)
        if (ec.Includes("sangforAvailabilityZoneId",true))
        {
            if(this.SangforAvailabilityZoneId == null) {

                this.SangforAvailabilityZoneId = "FETCH";

            } else {


            }
        }
        else if (this.SangforAvailabilityZoneId != null && ec.Excludes("sangforAvailabilityZoneId",true))
        {
            this.SangforAvailabilityZoneId = null;
        }
        //      C# -> System.String? SangforHostId
        // GraphQL -> sangforHostId: String! (scalar)
        if (ec.Includes("sangforHostId",true))
        {
            if(this.SangforHostId == null) {

                this.SangforHostId = "FETCH";

            } else {


            }
        }
        else if (this.SangforHostId != null && ec.Excludes("sangforHostId",true))
        {
            this.SangforHostId = null;
        }
        //      C# -> System.String? SangforScpId
        // GraphQL -> sangforScpId: String! (scalar)
        if (ec.Includes("sangforScpId",true))
        {
            if(this.SangforScpId == null) {

                this.SangforScpId = "FETCH";

            } else {


            }
        }
        else if (this.SangforScpId != null && ec.Excludes("sangforScpId",true))
        {
            this.SangforScpId = null;
        }
        //      C# -> System.String? SangforVmId
        // GraphQL -> sangforVmId: String! (scalar)
        if (ec.Includes("sangforVmId",true))
        {
            if(this.SangforVmId == null) {

                this.SangforVmId = "FETCH";

            } else {


            }
        }
        else if (this.SangforVmId != null && ec.Excludes("sangforVmId",true))
        {
            this.SangforVmId = null;
        }
        //      C# -> System.String? SnapshotConsistencyMandate
        // GraphQL -> snapshotConsistencyMandate: String (scalar)
        if (ec.Includes("snapshotConsistencyMandate",true))
        {
            if(this.SnapshotConsistencyMandate == null) {

                this.SnapshotConsistencyMandate = "FETCH";

            } else {


            }
        }
        else if (this.SnapshotConsistencyMandate != null && ec.Excludes("snapshotConsistencyMandate",true))
        {
            this.SnapshotConsistencyMandate = null;
        }
    }


    #endregion

    } // class SangforVirtualMachineDetails
    
    #endregion

    public static class ListSangforVirtualMachineDetailsExtensions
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
            this List<SangforVirtualMachineDetails> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<SangforVirtualMachineDetails> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<SangforVirtualMachineDetails> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new SangforVirtualMachineDetails());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<SangforVirtualMachineDetails> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types