// ReportGridPositionInput.cs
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
    #region ReportGridPositionInput

    public class ReportGridPositionInput: IInput
    {
        #region members

        //      C# -> System.Int32? X
        // GraphQL -> x: Int! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("x")]
        public System.Int32? X { get; set; }

        //      C# -> System.Int32? Y
        // GraphQL -> y: Int! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("y")]
        public System.Int32? Y { get; set; }

        //      C# -> System.Int32? W
        // GraphQL -> w: Int! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("w")]
        public System.Int32? W { get; set; }

        //      C# -> System.Int32? H
        // GraphQL -> h: Int! (scalar)
        [Required]
        [JsonRequired]
        [JsonProperty("h")]
        public System.Int32? H { get; set; }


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

    } // class ReportGridPositionInput
    #endregion

} // namespace RubrikSecurityCloud.Types