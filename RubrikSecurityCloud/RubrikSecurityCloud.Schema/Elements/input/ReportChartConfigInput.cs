// ReportChartConfigInput.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using RubrikSecurityCloud;

namespace RubrikSecurityCloud.Types
{
    #region ReportChartConfigInput

    public class ReportChartConfigInput: IInput
    {
        #region members

        //      C# -> PolarisReportViewType? ReportType
        // GraphQL -> reportType: PolarisReportViewType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("reportType")]
        public PolarisReportViewType? ReportType { get; set; }

        //      C# -> List<ReportAttribute>? Attributes
        // GraphQL -> attributes: [ReportAttribute!]! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("attributes")]
        public List<ReportAttribute>? Attributes { get; set; }

        //      C# -> List<ReportMeasure>? Measures
        // GraphQL -> measures: [ReportMeasure!]! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("measures")]
        public List<ReportMeasure>? Measures { get; set; }

        //      C# -> ChartType? ChartType
        // GraphQL -> chartType: ChartType! (enum)
        [Required]
        [JsonRequired]
        [JsonProperty("chartType")]
        public ChartType? ChartType { get; set; }

        //      C# -> ReportGridPositionInput? GridPosition
        // GraphQL -> gridPosition: ReportGridPositionInput (input)
        [JsonProperty("gridPosition")]
        public ReportGridPositionInput? GridPosition { get; set; }

        //      C# -> SortOrder? SortOrder
        // GraphQL -> sortOrder: SortOrder (enum)
        [JsonProperty("sortOrder")]
        public SortOrder? SortOrder { get; set; }


        #endregion

    
        #region methods
        public dynamic GetInputObject()
        {
            IDictionary<string, object> d = new System.Dynamic.ExpandoObject();

            var properties = GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
            foreach (var propertyInfo in properties)
            {
                var value = propertyInfo.GetValue(this);
                var defaultValue = propertyInfo.PropertyType.IsValueType ? Activator.CreateInstance(propertyInfo.PropertyType) : null;

                var requiredProp = propertyInfo.GetCustomAttributes(typeof(JsonRequiredAttribute), false).Length > 0;

                if (requiredProp || value != defaultValue)
                {
                    d[propertyInfo.Name] = value;
                }
            }
            return d;
        }
        #endregion

    } // class ReportChartConfigInput
    #endregion

} // namespace RubrikSecurityCloud.Types