// ReportChartConfigV2.cs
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
    #region ReportChartConfigV2
    public class ReportChartConfigV2: BaseType
    {
        #region members

        //      C# -> List<ReportAttribute>? Attributes
        // GraphQL -> attributes: [ReportAttribute!]! (enum)
        [JsonProperty("attributes")]
        public List<ReportAttribute>? Attributes { get; set; }

        //      C# -> List<ChartType>? ChartType
        // GraphQL -> chartType: [ChartType!]! (enum)
        [JsonProperty("chartType")]
        public List<ChartType>? ChartType { get; set; }

        //      C# -> List<ReportMeasure>? Measures
        // GraphQL -> measures: [ReportMeasure!]! (enum)
        [JsonProperty("measures")]
        public List<ReportMeasure>? Measures { get; set; }

        //      C# -> PolarisReportViewType? ReportType
        // GraphQL -> reportType: PolarisReportViewType! (enum)
        [JsonProperty("reportType")]
        public PolarisReportViewType? ReportType { get; set; }

        //      C# -> SortOrder? SortOrder
        // GraphQL -> sortOrder: SortOrder (enum)
        [JsonProperty("sortOrder")]
        public SortOrder? SortOrder { get; set; }

        //      C# -> ReportGridPosition? GridPosition
        // GraphQL -> gridPosition: ReportGridPosition (type)
        [JsonProperty("gridPosition")]
        public ReportGridPosition? GridPosition { get; set; }


        #endregion

    #region methods

    public override string GetGqlTypeName() {
        return "ReportChartConfigV2";
    }

    public ReportChartConfigV2 Set(
        List<ReportAttribute>? Attributes = null,
        List<ChartType>? ChartType = null,
        List<ReportMeasure>? Measures = null,
        PolarisReportViewType? ReportType = null,
        SortOrder? SortOrder = null,
        ReportGridPosition? GridPosition = null
    ) 
    {
        if ( Attributes != null ) {
            this.Attributes = Attributes;
        }
        if ( ChartType != null ) {
            this.ChartType = ChartType;
        }
        if ( Measures != null ) {
            this.Measures = Measures;
        }
        if ( ReportType != null ) {
            this.ReportType = ReportType;
        }
        if ( SortOrder != null ) {
            this.SortOrder = SortOrder;
        }
        if ( GridPosition != null ) {
            this.GridPosition = GridPosition;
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
        //      C# -> List<ReportAttribute>? Attributes
        // GraphQL -> attributes: [ReportAttribute!]! (enum)
        if (this.Attributes != null) {
            if (conf.Flat) {
                s += conf.Prefix + "attributes\n" ;
            } else {
                s += ind + "attributes\n" ;
            }
        }
        //      C# -> List<ChartType>? ChartType
        // GraphQL -> chartType: [ChartType!]! (enum)
        if (this.ChartType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "chartType\n" ;
            } else {
                s += ind + "chartType\n" ;
            }
        }
        //      C# -> List<ReportMeasure>? Measures
        // GraphQL -> measures: [ReportMeasure!]! (enum)
        if (this.Measures != null) {
            if (conf.Flat) {
                s += conf.Prefix + "measures\n" ;
            } else {
                s += ind + "measures\n" ;
            }
        }
        //      C# -> PolarisReportViewType? ReportType
        // GraphQL -> reportType: PolarisReportViewType! (enum)
        if (this.ReportType != null) {
            if (conf.Flat) {
                s += conf.Prefix + "reportType\n" ;
            } else {
                s += ind + "reportType\n" ;
            }
        }
        //      C# -> SortOrder? SortOrder
        // GraphQL -> sortOrder: SortOrder (enum)
        if (this.SortOrder != null) {
            if (conf.Flat) {
                s += conf.Prefix + "sortOrder\n" ;
            } else {
                s += ind + "sortOrder\n" ;
            }
        }
        //      C# -> ReportGridPosition? GridPosition
        // GraphQL -> gridPosition: ReportGridPosition (type)
        if (this.GridPosition != null) {
            var fspec = this.GridPosition.AsFieldSpec(conf.Child("gridPosition"));
            if(fspec.Replace(" ", "").Replace("\n", "").Length > 0) {
                if (conf.Flat) {
                    s += conf.Prefix + fspec;
                } else {
                    s += ind + "gridPosition" + " " + "{\n" + fspec + ind + "}\n" ;
                }
            }
        }
        return s;
    }


    
    public override void ApplyExploratoryFieldSpec(AutofieldContext ec)
    {
        //      C# -> List<ReportAttribute>? Attributes
        // GraphQL -> attributes: [ReportAttribute!]! (enum)
        if (ec.Includes("attributes",true))
        {
            if(this.Attributes == null) {

                this.Attributes = new List<ReportAttribute>();

            } else {


            }
        }
        else if (this.Attributes != null && ec.Excludes("attributes",true))
        {
            this.Attributes = null;
        }
        //      C# -> List<ChartType>? ChartType
        // GraphQL -> chartType: [ChartType!]! (enum)
        if (ec.Includes("chartType",true))
        {
            if(this.ChartType == null) {

                this.ChartType = new List<ChartType>();

            } else {


            }
        }
        else if (this.ChartType != null && ec.Excludes("chartType",true))
        {
            this.ChartType = null;
        }
        //      C# -> List<ReportMeasure>? Measures
        // GraphQL -> measures: [ReportMeasure!]! (enum)
        if (ec.Includes("measures",true))
        {
            if(this.Measures == null) {

                this.Measures = new List<ReportMeasure>();

            } else {


            }
        }
        else if (this.Measures != null && ec.Excludes("measures",true))
        {
            this.Measures = null;
        }
        //      C# -> PolarisReportViewType? ReportType
        // GraphQL -> reportType: PolarisReportViewType! (enum)
        if (ec.Includes("reportType",true))
        {
            if(this.ReportType == null) {

                this.ReportType = new PolarisReportViewType();

            } else {


            }
        }
        else if (this.ReportType != null && ec.Excludes("reportType",true))
        {
            this.ReportType = null;
        }
        //      C# -> SortOrder? SortOrder
        // GraphQL -> sortOrder: SortOrder (enum)
        if (ec.Includes("sortOrder",true))
        {
            if(this.SortOrder == null) {

                this.SortOrder = new SortOrder();

            } else {


            }
        }
        else if (this.SortOrder != null && ec.Excludes("sortOrder",true))
        {
            this.SortOrder = null;
        }
        //      C# -> ReportGridPosition? GridPosition
        // GraphQL -> gridPosition: ReportGridPosition (type)
        if (ec.Includes("gridPosition",false))
        {
            if(this.GridPosition == null) {

                this.GridPosition = new ReportGridPosition();
                this.GridPosition.ApplyExploratoryFieldSpec(ec.NewChild("gridPosition"));

            } else {

                this.GridPosition.ApplyExploratoryFieldSpec(ec.NewChild("gridPosition"));

            }
        }
        else if (this.GridPosition != null && ec.Excludes("gridPosition",false))
        {
            this.GridPosition = null;
        }
    }


    #endregion

    } // class ReportChartConfigV2
    
    #endregion

    public static class ListReportChartConfigV2Extensions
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
            this List<ReportChartConfigV2> list,
            FieldSpecConfig? conf=null)
        {
            conf=(conf==null)?new FieldSpecConfig():conf;
            return list[0].AsFieldSpec(conf.Child(ignoreComposition: true)); // L-SD
        }

        public static List<string> SelectedFields(this List<ReportChartConfigV2> list)
        {
            return StringUtils.FieldSpecStringToList(
                list.AsFieldSpec(new FieldSpecConfig { Flat = true }));
        }



        public static void ApplyExploratoryFieldSpec(
            this List<ReportChartConfigV2> list, 
            AutofieldContext ec)
        {
            if ( list.Count == 0 ) {
                list.Add(new ReportChartConfigV2());
            }
            list[0].ApplyExploratoryFieldSpec(ec);
        }

        public static void SelectForRetrieval(this List<ReportChartConfigV2> list)
        {
            list.ApplyExploratoryFieldSpec(new AutofieldContext());
        }
    }


} // namespace RubrikSecurityCloud.Types