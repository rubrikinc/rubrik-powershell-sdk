// AirConnectionType.cs
//
// This generated file is part of the Rubrik PowerShell SDK.
// Manual changes to this file may be lost.

#nullable enable
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace RubrikSecurityCloud.Types
{
    public enum AirConnectionType
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "CONNECTION_TYPE_AI_SENSOR_ENROLLMENT")]
        CONNECTION_TYPE_AI_SENSOR_ENROLLMENT,

        [EnumMember(Value = "CONNECTION_TYPE_ANTHROPIC_COMPLIANCE")]
        CONNECTION_TYPE_ANTHROPIC_COMPLIANCE,

        [EnumMember(Value = "CONNECTION_TYPE_AWS_BEDROCK")]
        CONNECTION_TYPE_AWS_BEDROCK,

        [EnumMember(Value = "CONNECTION_TYPE_AWS_BEDROCK_AGENTCORE")]
        CONNECTION_TYPE_AWS_BEDROCK_AGENTCORE,

        [EnumMember(Value = "CONNECTION_TYPE_BROWSER_EXTENSION")]
        CONNECTION_TYPE_BROWSER_EXTENSION,

        [EnumMember(Value = "CONNECTION_TYPE_CHATGPT_ENTERPRISE")]
        CONNECTION_TYPE_CHATGPT_ENTERPRISE,

        [EnumMember(Value = "CONNECTION_TYPE_CLAUDE")]
        CONNECTION_TYPE_CLAUDE,

        [EnumMember(Value = "CONNECTION_TYPE_LITELLM")]
        CONNECTION_TYPE_LITELLM,

        [EnumMember(Value = "CONNECTION_TYPE_M365_COPILOT")]
        CONNECTION_TYPE_M365_COPILOT,

        [EnumMember(Value = "CONNECTION_TYPE_MCP")]
        CONNECTION_TYPE_MCP,

        [EnumMember(Value = "CONNECTION_TYPE_MCP_GATEWAY")]
        CONNECTION_TYPE_MCP_GATEWAY,

        [EnumMember(Value = "CONNECTION_TYPE_MDM")]
        CONNECTION_TYPE_MDM,

        [EnumMember(Value = "CONNECTION_TYPE_MICROSOFT_FOUNDRY")]
        CONNECTION_TYPE_MICROSOFT_FOUNDRY,

        [EnumMember(Value = "CONNECTION_TYPE_MODEL_GATEWAY")]
        CONNECTION_TYPE_MODEL_GATEWAY,

        [EnumMember(Value = "CONNECTION_TYPE_MS_COPILOT_STUDIO")]
        CONNECTION_TYPE_MS_COPILOT_STUDIO,

        [EnumMember(Value = "CONNECTION_TYPE_OTLP")]
        CONNECTION_TYPE_OTLP,

        [EnumMember(Value = "CONNECTION_TYPE_RUBY")]
        CONNECTION_TYPE_RUBY,

        [EnumMember(Value = "CONNECTION_TYPE_UNSPECIFIED")]
        CONNECTION_TYPE_UNSPECIFIED,

        [EnumMember(Value = "CONNECTION_TYPE_VERTEX_AI")]
        CONNECTION_TYPE_VERTEX_AI


    } // enum AirConnectionType

} // namespace RubrikSecurityCloud.Types