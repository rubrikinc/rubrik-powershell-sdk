// AwsNativeRegionSortFields.cs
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
    public enum AwsNativeRegionSortFields
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "AWS_NATIVE_ACCOUNT_NAME")]
        AWS_NATIVE_ACCOUNT_NAME,

        [EnumMember(Value = "AWS_NATIVE_REGION_DYNAMODB_TABLE_COUNT")]
        AWS_NATIVE_REGION_DYNAMODB_TABLE_COUNT,

        [EnumMember(Value = "AWS_NATIVE_REGION_EBS_VOLUME_COUNT")]
        AWS_NATIVE_REGION_EBS_VOLUME_COUNT,

        [EnumMember(Value = "AWS_NATIVE_REGION_EC2_INSTANCE_COUNT")]
        AWS_NATIVE_REGION_EC2_INSTANCE_COUNT,

        [EnumMember(Value = "AWS_NATIVE_REGION_RDS_INSTANCE_COUNT")]
        AWS_NATIVE_REGION_RDS_INSTANCE_COUNT,

        [EnumMember(Value = "AWS_NATIVE_REGION_S3_BUCKET_COUNT")]
        AWS_NATIVE_REGION_S3_BUCKET_COUNT,

        [EnumMember(Value = "AWS_REGION")]
        AWS_REGION,

        [EnumMember(Value = "NAME")]
        NAME


    } // enum AwsNativeRegionSortFields

} // namespace RubrikSecurityCloud.Types