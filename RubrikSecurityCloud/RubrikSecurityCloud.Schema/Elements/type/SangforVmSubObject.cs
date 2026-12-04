// SangforVmSubObject.cs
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
    #region SangforVmSubObject
    public class SangforVmSubObject: BaseType
    {
        #region members

        //      C# -> System.String? AdapterType
        // GraphQL -> adapterType: String! (scalar)
        [JsonProperty("adapterType")]
        public System.String? AdapterType { get; set; }

        //      C# -> System.String? DatastoreId
        // GraphQL -> datastoreId: String! (scalar)
        [JsonProperty("datastoreId")]
        public System.String? DatastoreId { get; set; }

        //      C# -> System.String? DiskId
        // GraphQL -> diskId: String! (scalar)
        [JsonProperty("diskId")]
        public System.String? DiskId { get; set; }

        //      C# -> System.String? DiskType
        // GraphQL -> diskType: String! (scalar)
        [JsonProperty("diskType")]
        public System.String? DiskType { get; set; }

        //      C# -> System.String? DiskUid
        // GraphQL -> diskUid: String! (scalar)
        [JsonProperty("diskUid")]
        public System.String? DiskUid { get; set; }

        //      C# -> System.Int64? FileSizeInBytes
        // GraphQL -> fileSizeInBytes: Long! (scalar)
        [JsonProperty("fileSizeInBytes")]
        public System.Int64? FileSizeInBytes { get; set; }

        //      C# -> System.String? FormatType
        // GraphQL -> formatType: String! (scalar)
        [JsonProperty("formatType")]
        public System.String? FormatType { get; set; }

        //      C# -> System.String? SerialNumber
        // GraphQL -> serialNumber: String! (scalar)
        [JsonProperty("serialNumber")]
        public System.String? SerialNumber { get; set; }

        //      C# -> System.String? Slot
        // GraphQL -> slot: String! (scalar)
        [JsonProperty("slot")]
        public System.String? Slot { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "SangforVmSubObject";
    }

    public SangforVmSubObject Set(
        System.String? AdapterType = null,
        System.String? DatastoreId = null,
        System.String? DiskId = null,
        System.String? DiskType = null,
        System.String? DiskUid = null,
        System.Int64? FileSizeInBytes = null,
        System.String? FormatType = null,
        System.String? SerialNumber = null,
        System.String? Slot = null
    ) 
    {
        if ( AdapterType != null ) {
            this.AdapterType = AdapterType;
        }
        if ( DatastoreId != null ) {
            this.DatastoreId = DatastoreId;
        }
        if ( DiskId != null ) {
            this.DiskId = DiskId;
        }
        if ( DiskType != null ) {
            this.DiskType = DiskType;
        }
        if ( DiskUid != null ) {
            this.DiskUid = DiskUid;
        }
        if ( FileSizeInBytes != null ) {
            this.FileSizeInBytes = FileSizeInBytes;
        }
        if ( FormatType != null ) {
            this.FormatType = FormatType;
        }
        if ( SerialNumber != null ) {
            this.SerialNumber = SerialNumber;
        }
        if ( Slot != null ) {
            this.Slot = Slot;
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
        //      C# -> System.String? AdapterType
        // GraphQL -> adapterType: String! (scalar)
        if (this.AdapterType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "adapterType\n" ;
            } else {
                s += ind + "adapterType\n" ;
            }
        }
        //      C# -> System.String? DatastoreId
        // GraphQL -> datastoreId: String! (scalar)
        if (this.DatastoreId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "datastoreId\n" ;
            } else {
                s += ind + "datastoreId\n" ;
            }
        }
        //      C# -> System.String? DiskId
        // GraphQL -> diskId: String! (scalar)
        if (this.DiskId != null) {
            if (conf.Flat) {
                s += conf.Prefix + "diskId\n" ;
            } else {
                s += ind + "diskId\n" ;
            }
        }
        //      C# -> System.String? DiskType
        // GraphQL -> diskType: String! (scalar)
        if (this.DiskType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "diskType\n" ;
            } else {
                s += ind + "diskType\n" ;
            }
        }
        //      C# -> System.String? DiskUid
        // GraphQL -> diskUid: String! (scalar)
        if (this.DiskUid != null) {
            if (conf.Flat) {
                s += conf.Prefix + "diskUid\n" ;
            } else {
                s += ind + "diskUid\n" ;
            }
        }
        //      C# -> System.Int64? FileSizeInBytes
        // GraphQL -> fileSizeInBytes: Long! (scalar)
        if (this.FileSizeInBytes != null) {
            if (conf.Flat) {
                s += conf.Prefix + "fileSizeInBytes\n" ;
            } else {
                s += ind + "fileSizeInBytes\n" ;
            }
        }
        //      C# -> System.String? FormatType
        // GraphQL -> formatType: String! (scalar)
        if (this.FormatType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "formatType\n" ;
            } else {
                s += ind + "formatType\n" ;
            }
        }
        //      C# -> System.String? SerialNumber
        // GraphQL -> serialNumber: String! (scalar)
        if (this.SerialNumber != null) {
            if (conf.Flat) {
                s += conf.Prefix + "serialNumber\n" ;
            } else {
                s += ind + "serialNumber\n" ;
            }
        }
        //      C# -> System.String? Slot
        // GraphQL -> slot: String! (scalar)
        if (this.Slot != null) {
            if (conf.Flat) {
                s += conf.Prefix + "slot\n" ;
            } else {
                s += ind + "slot\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.String? AdapterType
        // GraphQL -> adapterType: String! (scalar)
        if (ec.Includes("adapterType",true))
        {
            if(this.AdapterType == null) {

                this.AdapterType = "FETCH";

            } else {


            }
        }
        else if (this.AdapterType != null && ec.Excludes("adapterType",true))
        {
            this.AdapterType = null;
        }
        //      C# -> System.String? DatastoreId
        // GraphQL -> datastoreId: String! (scalar)
        if (ec.Includes("datastoreId",true))
        {
            if(this.DatastoreId == null) {

                this.DatastoreId = "FETCH";

            } else {


            }
        }
        else if (this.DatastoreId != null && ec.Excludes("datastoreId",true))
        {
            this.DatastoreId = null;
        }
        //      C# -> System.String? DiskId
        // GraphQL -> diskId: String! (scalar)
        if (ec.Includes("diskId",true))
        {
            if(this.DiskId == null) {

                this.DiskId = "FETCH";

            } else {


            }
        }
        else if (this.DiskId != null && ec.Excludes("diskId",true))
        {
            this.DiskId = null;
        }
        //      C# -> System.String? DiskType
        // GraphQL -> diskType: String! (scalar)
        if (ec.Includes("diskType",true))
        {
            if(this.DiskType == null) {

                this.DiskType = "FETCH";

            } else {


            }
        }
        else if (this.DiskType != null && ec.Excludes("diskType",true))
        {
            this.DiskType = null;
        }
        //      C# -> System.String? DiskUid
        // GraphQL -> diskUid: String! (scalar)
        if (ec.Includes("diskUid",true))
        {
            if(this.DiskUid == null) {

                this.DiskUid = "FETCH";

            } else {


            }
        }
        else if (this.DiskUid != null && ec.Excludes("diskUid",true))
        {
            this.DiskUid = null;
        }
        //      C# -> System.Int64? FileSizeInBytes
        // GraphQL -> fileSizeInBytes: Long! (scalar)
        if (ec.Includes("fileSizeInBytes",true))
        {
            if(this.FileSizeInBytes == null) {

                this.FileSizeInBytes = new System.Int64();

            } else {


            }
        }
        else if (this.FileSizeInBytes != null && ec.Excludes("fileSizeInBytes",true))
        {
            this.FileSizeInBytes = null;
        }
        //      C# -> System.String? FormatType
        // GraphQL -> formatType: String! (scalar)
        if (ec.Includes("formatType",true))
        {
            if(this.FormatType == null) {

                this.FormatType = "FETCH";

            } else {


            }
        }
        else if (this.FormatType != null && ec.Excludes("formatType",true))
        {
            this.FormatType = null;
        }
        //      C# -> System.String? SerialNumber
        // GraphQL -> serialNumber: String! (scalar)
        if (ec.Includes("serialNumber",true))
        {
            if(this.SerialNumber == null) {

                this.SerialNumber = "FETCH";

            } else {


            }
        }
        else if (this.SerialNumber != null && ec.Excludes("serialNumber",true))
        {
            this.SerialNumber = null;
        }
        //      C# -> System.String? Slot
        // GraphQL -> slot: String! (scalar)
        if (ec.Includes("slot",true))
        {
            if(this.Slot == null) {

                this.Slot = "FETCH";

            } else {


            }
        }
        else if (this.Slot != null && ec.Excludes("slot",true))
        {
            this.Slot = null;
        }
    }


    #endregion

    } // class SangforVmSubObject
    
    #endregion

    public static class ListSangforVmSubObjectExtensions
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
            this List<SangforVmSubObject> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<SangforVmSubObject> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<SangforVmSubObject> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new SangforVmSubObject());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<SangforVmSubObject> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types