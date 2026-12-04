// AirBlockMessageDisclosure.cs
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
    public enum AirBlockMessageDisclosure
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "BLOCK_MESSAGE_DISCLOSURE_POLICY_NAME")]
        BLOCK_MESSAGE_DISCLOSURE_POLICY_NAME,

        [EnumMember(Value = "BLOCK_MESSAGE_DISCLOSURE_POLICY_NAME_AND_REASONING")]
        BLOCK_MESSAGE_DISCLOSURE_POLICY_NAME_AND_REASONING,

        [EnumMember(Value = "BLOCK_MESSAGE_DISCLOSURE_REF_ID_ONLY")]
        BLOCK_MESSAGE_DISCLOSURE_REF_ID_ONLY,

        [EnumMember(Value = "BLOCK_MESSAGE_DISCLOSURE_UNSPECIFIED")]
        BLOCK_MESSAGE_DISCLOSURE_UNSPECIFIED


    } // enum AirBlockMessageDisclosure

} // namespace RubrikSecurityCloud.Types