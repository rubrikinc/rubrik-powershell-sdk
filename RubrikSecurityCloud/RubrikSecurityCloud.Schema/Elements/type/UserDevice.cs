// UserDevice.cs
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
    #region UserDevice
    public class UserDevice: BaseType
    {
        #region members

        //      C# -> DeviceType? DeviceType
        // GraphQL -> deviceType: DeviceType! (enum)
        [JsonProperty("deviceType")]
        public DeviceType? DeviceType { get; set; }

        //      C# -> System.String? Browser
        // GraphQL -> browser: String! (scalar)
        [JsonProperty("browser")]
        public System.String? Browser { get; set; }

        //      C# -> System.String? DeviceId
        // GraphQL -> deviceId: String! (scalar)
        [JsonProperty("deviceId")]
        public System.String? DeviceId { get; set; }

        //      C# -> System.String? DeviceName
        // GraphQL -> deviceName: String! (scalar)
        [JsonProperty("deviceName")]
        public System.String? DeviceName { get; set; }

        //      C# -> System.String? IpAddress
        // GraphQL -> ipAddress: String! (scalar)
        [JsonProperty("ipAddress")]
        public System.String? IpAddress { get; set; }

        //      C# -> DateTime? LastLoginTime
        // GraphQL -> lastLoginTime: DateTime (scalar)
        [JsonProperty("lastLoginTime")]
        public DateTime? LastLoginTime { get; set; }

        //      C# -> System.String? Location
        // GraphQL -> location: String! (scalar)
        [JsonProperty("location")]
        public System.String? Location { get; set; }

        //      C# -> System.String? Os
        // GraphQL -> os: String! (scalar)
        [JsonProperty("os")]
        public System.String? Os { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "UserDevice";
    }

    public UserDevice Set(
        DeviceType? DeviceType = null,
        System.String? Browser = null,
        System.String? DeviceId = null,
        System.String? DeviceName = null,
        System.String? IpAddress = null,
        DateTime? LastLoginTime = null,
        System.String? Location = null,
        System.String? Os = null
    ) 
    {
        if ( DeviceType != null ) {
            this.DeviceType = DeviceType;
        }
        if ( Browser != null ) {
            this.Browser = Browser;
        }
        if ( DeviceId != null ) {
            this.DeviceId = DeviceId;
        }
        if ( DeviceName != null ) {
            this.DeviceName = DeviceName;
        }
        if ( IpAddress != null ) {
            this.IpAddress = IpAddress;
        }
        if ( LastLoginTime != null ) {
            this.LastLoginTime = LastLoginTime;
        }
        if ( Location != null ) {
            this.Location = Location;
        }
        if ( Os != null ) {
            this.Os = Os;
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
        //      C# -> DeviceType? DeviceType
        // GraphQL -> deviceType: DeviceType! (enum)
        if (this.DeviceType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deviceType\n" ;
            } else {
                s += ind + "deviceType\n" ;
            }
        }
        //      C# -> System.String? Browser
        // GraphQL -> browser: String! (scalar)
        if (this.Browser != null) {
            if (conf.Flat) {
                s += conf.Prefix + "browser\n" ;
            } else {
                s += ind + "browser\n" ;
            }
        }
        //      C# -> System.String? DeviceId
        // GraphQL -> deviceId: String! (scalar)
        if (this.DeviceId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deviceId\n" ;
            } else {
                s += ind + "deviceId\n" ;
            }
        }
        //      C# -> System.String? DeviceName
        // GraphQL -> deviceName: String! (scalar)
        if (this.DeviceName != null) {
            if (conf.Flat) {
                s += conf.Prefix + "deviceName\n" ;
            } else {
                s += ind + "deviceName\n" ;
            }
        }
        //      C# -> System.String? IpAddress
        // GraphQL -> ipAddress: String! (scalar)
        if (this.IpAddress != null) {
            if (conf.Flat) {
                s += conf.Prefix + "ipAddress\n" ;
            } else {
                s += ind + "ipAddress\n" ;
            }
        }
        //      C# -> DateTime? LastLoginTime
        // GraphQL -> lastLoginTime: DateTime (scalar)
        if (this.LastLoginTime != null) {
            if (conf.Flat) {
                s += conf.Prefix + "lastLoginTime\n" ;
            } else {
                s += ind + "lastLoginTime\n" ;
            }
        }
        //      C# -> System.String? Location
        // GraphQL -> location: String! (scalar)
        if (this.Location != null) {
            if (conf.Flat) {
                s += conf.Prefix + "location\n" ;
            } else {
                s += ind + "location\n" ;
            }
        }
        //      C# -> System.String? Os
        // GraphQL -> os: String! (scalar)
        if (this.Os != null) {
            if (conf.Flat) {
                s += conf.Prefix + "os\n" ;
            } else {
                s += ind + "os\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> DeviceType? DeviceType
        // GraphQL -> deviceType: DeviceType! (enum)
        if (ec.Includes("deviceType",true))
        {
            if(this.DeviceType == null) {

                this.DeviceType = new DeviceType();

            } else {


            }
        }
        else if (this.DeviceType != null && ec.Excludes("deviceType",true))
        {
            this.DeviceType = null;
        }
        //      C# -> System.String? Browser
        // GraphQL -> browser: String! (scalar)
        if (ec.Includes("browser",true))
        {
            if(this.Browser == null) {

                this.Browser = "FETCH";

            } else {


            }
        }
        else if (this.Browser != null && ec.Excludes("browser",true))
        {
            this.Browser = null;
        }
        //      C# -> System.String? DeviceId
        // GraphQL -> deviceId: String! (scalar)
        if (ec.Includes("deviceId",true))
        {
            if(this.DeviceId == null) {

                this.DeviceId = "FETCH";

            } else {


            }
        }
        else if (this.DeviceId != null && ec.Excludes("deviceId",true))
        {
            this.DeviceId = null;
        }
        //      C# -> System.String? DeviceName
        // GraphQL -> deviceName: String! (scalar)
        if (ec.Includes("deviceName",true))
        {
            if(this.DeviceName == null) {

                this.DeviceName = "FETCH";

            } else {


            }
        }
        else if (this.DeviceName != null && ec.Excludes("deviceName",true))
        {
            this.DeviceName = null;
        }
        //      C# -> System.String? IpAddress
        // GraphQL -> ipAddress: String! (scalar)
        if (ec.Includes("ipAddress",true))
        {
            if(this.IpAddress == null) {

                this.IpAddress = "FETCH";

            } else {


            }
        }
        else if (this.IpAddress != null && ec.Excludes("ipAddress",true))
        {
            this.IpAddress = null;
        }
        //      C# -> DateTime? LastLoginTime
        // GraphQL -> lastLoginTime: DateTime (scalar)
        if (ec.Includes("lastLoginTime",true))
        {
            if(this.LastLoginTime == null) {

                this.LastLoginTime = new DateTime();

            } else {


            }
        }
        else if (this.LastLoginTime != null && ec.Excludes("lastLoginTime",true))
        {
            this.LastLoginTime = null;
        }
        //      C# -> System.String? Location
        // GraphQL -> location: String! (scalar)
        if (ec.Includes("location",true))
        {
            if(this.Location == null) {

                this.Location = "FETCH";

            } else {


            }
        }
        else if (this.Location != null && ec.Excludes("location",true))
        {
            this.Location = null;
        }
        //      C# -> System.String? Os
        // GraphQL -> os: String! (scalar)
        if (ec.Includes("os",true))
        {
            if(this.Os == null) {

                this.Os = "FETCH";

            } else {


            }
        }
        else if (this.Os != null && ec.Excludes("os",true))
        {
            this.Os = null;
        }
    }


    #endregion

    } // class UserDevice
    
    #endregion

    public static class ListUserDeviceExtensions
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
            this List<UserDevice> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<UserDevice> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<UserDevice> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new UserDevice());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<UserDevice> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types