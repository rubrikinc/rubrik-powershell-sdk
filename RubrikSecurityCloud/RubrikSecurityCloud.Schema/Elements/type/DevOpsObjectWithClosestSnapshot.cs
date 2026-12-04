// DevOpsObjectWithClosestSnapshot.cs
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
    #region DevOpsObjectWithClosestSnapshot
    public class DevOpsObjectWithClosestSnapshot: BaseType
    {
        #region members

        //      C# -> DevOpsSnapshot? ClosestSnapshot
        // GraphQL -> closestSnapshot: DevOpsSnapshot (type)
        [JsonProperty("closestSnapshot")]
        public DevOpsSnapshot? ClosestSnapshot { get; set; }

        //      C# -> DevOpsSnapshot? EarliestUnexpiredSnapshot
        // GraphQL -> earliestUnexpiredSnapshot: DevOpsSnapshot (type)
        [JsonProperty("earliestUnexpiredSnapshot")]
        public DevOpsSnapshot? EarliestUnexpiredSnapshot { get; set; }

        //      C# -> DevOpsObject? Object
        // GraphQL -> object: DevOpsObject (type)
        [JsonProperty("object")]
        public DevOpsObject? Object { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "DevOpsObjectWithClosestSnapshot";
    }

    public DevOpsObjectWithClosestSnapshot Set(
        DevOpsSnapshot? ClosestSnapshot = null,
        DevOpsSnapshot? EarliestUnexpiredSnapshot = null,
        DevOpsObject? Object = null
    ) 
    {
        if ( ClosestSnapshot != null ) {
            this.ClosestSnapshot = ClosestSnapshot;
        }
        if ( EarliestUnexpiredSnapshot != null ) {
            this.EarliestUnexpiredSnapshot = EarliestUnexpiredSnapshot;
        }
        if ( Object != null ) {
            this.Object = Object;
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
        //      C# -> DevOpsSnapshot? ClosestSnapshot
        // GraphQL -> closestSnapshot: DevOpsSnapshot (type)
        if (this.ClosestSnapshot != null) {
            var fspec = this.ClosestSnapshot.AsFieldSpec(conf.Child("closestSnapshot"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "closestSnapshot" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> DevOpsSnapshot? EarliestUnexpiredSnapshot
        // GraphQL -> earliestUnexpiredSnapshot: DevOpsSnapshot (type)
        if (this.EarliestUnexpiredSnapshot != null) {
            var fspec = this.EarliestUnexpiredSnapshot.AsFieldSpec(conf.Child("earliestUnexpiredSnapshot"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "earliestUnexpiredSnapshot" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        //      C# -> DevOpsObject? Object
        // GraphQL -> object: DevOpsObject (type)
        if (this.Object != null) {
            var fspec = this.Object.AsFieldSpec(conf.Child("object"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "object" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> DevOpsSnapshot? ClosestSnapshot
        // GraphQL -> closestSnapshot: DevOpsSnapshot (type)
        if (ec.Includes("closestSnapshot",false))
        {
            if(this.ClosestSnapshot == null) {

                this.ClosestSnapshot = new DevOpsSnapshot();
                this.ClosestSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("closestSnapshot"));

            } else {

                this.ClosestSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("closestSnapshot"));

            }
        }
        else if (this.ClosestSnapshot != null && ec.Excludes("closestSnapshot",false))
        {
            this.ClosestSnapshot = null;
        }
        //      C# -> DevOpsSnapshot? EarliestUnexpiredSnapshot
        // GraphQL -> earliestUnexpiredSnapshot: DevOpsSnapshot (type)
        if (ec.Includes("earliestUnexpiredSnapshot",false))
        {
            if(this.EarliestUnexpiredSnapshot == null) {

                this.EarliestUnexpiredSnapshot = new DevOpsSnapshot();
                this.EarliestUnexpiredSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("earliestUnexpiredSnapshot"));

            } else {

                this.EarliestUnexpiredSnapshot.ApplyExploratoryFieldSpec(ec.NewChild("earliestUnexpiredSnapshot"));

            }
        }
        else if (this.EarliestUnexpiredSnapshot != null && ec.Excludes("earliestUnexpiredSnapshot",false))
        {
            this.EarliestUnexpiredSnapshot = null;
        }
        //      C# -> DevOpsObject? Object
        // GraphQL -> object: DevOpsObject (type)
        if (ec.Includes("object",false))
        {
            if(this.Object == null) {

                this.Object = new DevOpsObject();
                this.Object.ApplyExploratoryFieldSpec(ec.NewChild("object"));

            } else {

                this.Object.ApplyExploratoryFieldSpec(ec.NewChild("object"));

            }
        }
        else if (this.Object != null && ec.Excludes("object",false))
        {
            this.Object = null;
        }
    }


    #endregion

    } // class DevOpsObjectWithClosestSnapshot
    
    #endregion

    public static class ListDevOpsObjectWithClosestSnapshotExtensions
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
            this List<DevOpsObjectWithClosestSnapshot> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<DevOpsObjectWithClosestSnapshot> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<DevOpsObjectWithClosestSnapshot> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new DevOpsObjectWithClosestSnapshot());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<DevOpsObjectWithClosestSnapshot> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types