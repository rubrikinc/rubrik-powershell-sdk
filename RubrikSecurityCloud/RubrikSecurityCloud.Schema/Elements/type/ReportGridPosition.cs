// ReportGridPosition.cs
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
    #region ReportGridPosition
    public class ReportGridPosition: BaseType
    {
        #region members

        //      C# -> System.Int32? H
        // GraphQL -> h: Int! (scalar)
        [JsonProperty("h")]
        public System.Int32? H { get; set; }

        //      C# -> System.Int32? W
        // GraphQL -> w: Int! (scalar)
        [JsonProperty("w")]
        public System.Int32? W { get; set; }

        //      C# -> System.Int32? X
        // GraphQL -> x: Int! (scalar)
        [JsonProperty("x")]
        public System.Int32? X { get; set; }

        //      C# -> System.Int32? Y
        // GraphQL -> y: Int! (scalar)
        [JsonProperty("y")]
        public System.Int32? Y { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ReportGridPosition";
    }

    public ReportGridPosition Set(
        System.Int32? H = null,
        System.Int32? W = null,
        System.Int32? X = null,
        System.Int32? Y = null
    ) 
    {
        if ( H != null ) {
            this.H = H;
        }
        if ( W != null ) {
            this.W = W;
        }
        if ( X != null ) {
            this.X = X;
        }
        if ( Y != null ) {
            this.Y = Y;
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
        //      C# -> System.Int32? H
        // GraphQL -> h: Int! (scalar)
        if (this.H != null) {
            if (conf.Flat) {
                s += conf.Prefix + "h\n" ;
            } else {
                s += ind + "h\n" ;
            }
        }
        //      C# -> System.Int32? W
        // GraphQL -> w: Int! (scalar)
        if (this.W != null) {
            if (conf.Flat) {
                s += conf.Prefix + "w\n" ;
            } else {
                s += ind + "w\n" ;
            }
        }
        //      C# -> System.Int32? X
        // GraphQL -> x: Int! (scalar)
        if (this.X != null) {
            if (conf.Flat) {
                s += conf.Prefix + "x\n" ;
            } else {
                s += ind + "x\n" ;
            }
        }
        //      C# -> System.Int32? Y
        // GraphQL -> y: Int! (scalar)
        if (this.Y != null) {
            if (conf.Flat) {
                s += conf.Prefix + "y\n" ;
            } else {
                s += ind + "y\n" ;
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> System.Int32? H
        // GraphQL -> h: Int! (scalar)
        if (ec.Includes("h",true))
        {
            if(this.H == null) {

                this.H = Int32.MinValue;

            } else {


            }
        }
        else if (this.H != null && ec.Excludes("h",true))
        {
            this.H = null;
        }
        //      C# -> System.Int32? W
        // GraphQL -> w: Int! (scalar)
        if (ec.Includes("w",true))
        {
            if(this.W == null) {

                this.W = Int32.MinValue;

            } else {


            }
        }
        else if (this.W != null && ec.Excludes("w",true))
        {
            this.W = null;
        }
        //      C# -> System.Int32? X
        // GraphQL -> x: Int! (scalar)
        if (ec.Includes("x",true))
        {
            if(this.X == null) {

                this.X = Int32.MinValue;

            } else {


            }
        }
        else if (this.X != null && ec.Excludes("x",true))
        {
            this.X = null;
        }
        //      C# -> System.Int32? Y
        // GraphQL -> y: Int! (scalar)
        if (ec.Includes("y",true))
        {
            if(this.Y == null) {

                this.Y = Int32.MinValue;

            } else {


            }
        }
        else if (this.Y != null && ec.Excludes("y",true))
        {
            this.Y = null;
        }
    }


    #endregion

    } // class ReportGridPosition
    
    #endregion

    public static class ListReportGridPositionExtensions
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
            this List<ReportGridPosition> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ReportGridPosition> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ReportGridPosition> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ReportGridPosition());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ReportGridPosition> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types