// Ec2InstanceMetadataEndpointState.cs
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
    public enum Ec2InstanceMetadataEndpointState
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "EC2_INSTANCE_METADATA_ENDPOINT_STATE_DISABLED")]
        EC2_INSTANCE_METADATA_ENDPOINT_STATE_DISABLED,

        [EnumMember(Value = "EC2_INSTANCE_METADATA_ENDPOINT_STATE_ENABLED")]
        EC2_INSTANCE_METADATA_ENDPOINT_STATE_ENABLED


    } // enum Ec2InstanceMetadataEndpointState

} // namespace RubrikSecurityCloud.Types