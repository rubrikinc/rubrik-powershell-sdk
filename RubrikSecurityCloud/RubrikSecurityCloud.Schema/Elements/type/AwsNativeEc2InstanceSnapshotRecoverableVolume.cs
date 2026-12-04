// AwsNativeEc2InstanceSnapshotRecoverableVolume.cs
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
    #region AwsNativeEc2InstanceSnapshotRecoverableVolume
    public class AwsNativeEc2InstanceSnapshotRecoverableVolume: BaseType
    {
        #region members

        //      C# -> System.String? DevicePath
        // GraphQL -> devicePath: String! (scalar)
        [JsonProperty("devicePath")]
        public System.String? DevicePath { get; set; }

        //      C# -> System.Boolean? IsRootVolume
        // GraphQL -> isRootVolume: Boolean! (scalar)
        [JsonProperty("isRootVolume")]
        public System.Boolean? IsRootVolume { get; set; }

        //      C# -> System.Int32? SizeInGib
        // GraphQL -> sizeInGib: Int (scalar)
        [JsonProperty("sizeInGib")]
        public System.Int32? SizeInGib { get; set; }

        //      C# -> System.String? VolumeNativeId
        // GraphQL -> volumeNativeId: String! (scalar)
        [JsonProperty("volumeNativeId")]
        public System.String? VolumeNativeId { get; set; }

        //      C# -> System.String? VolumeType
        // GraphQL -> volumeType: String! (scalar)
        [JsonProperty("volumeType")]
        public System.String? VolumeType { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "AwsNativeEc2InstanceSnapshotRecoverableVolume";
    }

    public AwsNativeEc2InstanceSnapshotRecoverableVolume Set(
        System.String? DevicePath = null,
        System.Boolean? IsRootVolume = null,
        System.Int32? SizeInGib = null,
        System.String? VolumeNativeId = null,
        System.String? VolumeType = null
    ) 
    {
        if ( DevicePath != null ) {
            this.DevicePath = DevicePath;
        }
        if ( IsRootVolume != null ) {
            this.IsRootVolume = IsRootVolume;
        }
        if ( SizeInGib != null ) {
            this.SizeInGib = SizeInGib;
        }
        if ( VolumeNativeId != null ) {
            this.VolumeNativeId = VolumeNativeId;
        }
        if ( VolumeType != null ) {
            this.VolumeType = VolumeType;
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
        //      C# -> System.String? DevicePath
        // GraphQL -> devicePath: String! (scalar)
        if (this.DevicePath != null) {
            if (conf.Flat) {
                s += conf.Prefix + "devicePath\n" ;
            } else {
                s += ind + "devicePath\n" ;
            }
        }
        //      C# -> System.Boolean? IsRootVolume
        // GraphQL -> isRootVolume: Boolean! (scalar)
        if (this.IsRootVolume != null) {
            if (conf.Flat) {
                s += conf.Prefix + "isRootVolume\n" ;
            } else {
                s += ind + "isRootVolume\n" ;
            }
        }
        //      C# -> System.Int32? SizeInGib
        // GraphQL -> sizeInGib: Int (scalar)
        if (this.SizeInGib != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sizeInGib\n" ;
            } else {
                s += ind + "sizeInGib\n" ;
            }
        }
        //      C# -> System.String? VolumeNativeId
        // GraphQL -> volumeNativeId: String! (scalar)
        if (this.VolumeNativeId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "volumeNativeId\n" ;
            } else {
                s += ind + "volumeNativeId\n" ;
            }
        }
        //      C# -> System.String? VolumeType
        // GraphQL -> volumeType: String! (scalar)
        if (this.VolumeType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "volumeType\n" ;
            } else {
                s += ind + "volumeType\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? DevicePath
        // GraphQL -> devicePath: String! (scalar)
        if (ec.Includes("devicePath",true))
        {
            if(this.DevicePath == null) {

                this.DevicePath = "FETCH";

            } else {


            }
        }
        else if (this.DevicePath != null && ec.Excludes("devicePath",true))
        {
            this.DevicePath = null;
        }
        //      C# -> System.Boolean? IsRootVolume
        // GraphQL -> isRootVolume: Boolean! (scalar)
        if (ec.Includes("isRootVolume",true))
        {
            if(this.IsRootVolume == null) {

                this.IsRootVolume = true;

            } else {


            }
        }
        else if (this.IsRootVolume != null && ec.Excludes("isRootVolume",true))
        {
            this.IsRootVolume = null;
        }
        //      C# -> System.Int32? SizeInGib
        // GraphQL -> sizeInGib: Int (scalar)
        if (ec.Includes("sizeInGib",true))
        {
            if(this.SizeInGib == null) {

                this.SizeInGib = Int32.MinValue;

            } else {


            }
        }
        else if (this.SizeInGib != null && ec.Excludes("sizeInGib",true))
        {
            this.SizeInGib = null;
        }
        //      C# -> System.String? VolumeNativeId
        // GraphQL -> volumeNativeId: String! (scalar)
        if (ec.Includes("volumeNativeId",true))
        {
            if(this.VolumeNativeId == null) {

                this.VolumeNativeId = "FETCH";

            } else {


            }
        }
        else if (this.VolumeNativeId != null && ec.Excludes("volumeNativeId",true))
        {
            this.VolumeNativeId = null;
        }
        //      C# -> System.String? VolumeType
        // GraphQL -> volumeType: String! (scalar)
        if (ec.Includes("volumeType",true))
        {
            if(this.VolumeType == null) {

                this.VolumeType = "FETCH";

            } else {


            }
        }
        else if (this.VolumeType != null && ec.Excludes("volumeType",true))
        {
            this.VolumeType = null;
        }
    }


    #endregion

    } // class AwsNativeEc2InstanceSnapshotRecoverableVolume
    
    #endregion

    public static class ListAwsNativeEc2InstanceSnapshotRecoverableVolumeExtensions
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
            this List<AwsNativeEc2InstanceSnapshotRecoverableVolume> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<AwsNativeEc2InstanceSnapshotRecoverableVolume> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<AwsNativeEc2InstanceSnapshotRecoverableVolume> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new AwsNativeEc2InstanceSnapshotRecoverableVolume());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<AwsNativeEc2InstanceSnapshotRecoverableVolume> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types