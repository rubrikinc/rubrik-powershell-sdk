// MongoTargetShardToSourceShardEntry.cs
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
    #region MongoTargetShardToSourceShardEntry

    public class MongoTargetShardToSourceShardEntry: IInput
    {
        #region members

        //      C# -> System.String? TargetShard
        // GraphQL -> targetShard: String (scalar)
        [JsonProperty("targetShard")]
        public System.String? TargetShard { get; set; }

        //      C# -> System.String? SourceShard
        // GraphQL -> sourceShard: String (scalar)
        [JsonProperty("sourceShard")]
        public System.String? SourceShard { get; set; }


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

    } // class MongoTargetShardToSourceShardEntry
    #endregion

} // namespace RubrikSecurityCloud.Types