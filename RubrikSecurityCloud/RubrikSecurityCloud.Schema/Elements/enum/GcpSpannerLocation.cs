// GcpSpannerLocation.cs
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
    public enum GcpSpannerLocation
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "ASIA1")]
        ASIA1,

        [EnumMember(Value = "ASIA2")]
        ASIA2,

        [EnumMember(Value = "CUSTOM")]
        CUSTOM,

        [EnumMember(Value = "DUAL_REGION_AUSTRALIA1")]
        DUAL_REGION_AUSTRALIA1,

        [EnumMember(Value = "DUAL_REGION_CANADA1")]
        DUAL_REGION_CANADA1,

        [EnumMember(Value = "DUAL_REGION_GERMANY1")]
        DUAL_REGION_GERMANY1,

        [EnumMember(Value = "DUAL_REGION_INDIA1")]
        DUAL_REGION_INDIA1,

        [EnumMember(Value = "DUAL_REGION_JAPAN1")]
        DUAL_REGION_JAPAN1,

        [EnumMember(Value = "EUR3")]
        EUR3,

        [EnumMember(Value = "EUR5")]
        EUR5,

        [EnumMember(Value = "EUR6")]
        EUR6,

        [EnumMember(Value = "EUR7")]
        EUR7,

        [EnumMember(Value = "NAM10")]
        NAM10,

        [EnumMember(Value = "NAM11")]
        NAM11,

        [EnumMember(Value = "NAM12")]
        NAM12,

        [EnumMember(Value = "NAM13")]
        NAM13,

        [EnumMember(Value = "NAM14")]
        NAM14,

        [EnumMember(Value = "NAM15")]
        NAM15,

        [EnumMember(Value = "NAM16")]
        NAM16,

        [EnumMember(Value = "NAM22")]
        NAM22,

        [EnumMember(Value = "NAM23")]
        NAM23,

        [EnumMember(Value = "NAM24")]
        NAM24,

        [EnumMember(Value = "NAM3")]
        NAM3,

        [EnumMember(Value = "NAM6")]
        NAM6,

        [EnumMember(Value = "NAM7")]
        NAM7,

        [EnumMember(Value = "NAM8")]
        NAM8,

        [EnumMember(Value = "NAM9")]
        NAM9,

        [EnumMember(Value = "NAM_EUR_ASIA1")]
        NAM_EUR_ASIA1,

        [EnumMember(Value = "NAM_EUR_ASIA3")]
        NAM_EUR_ASIA3,

        [EnumMember(Value = "REGIONAL_AFRICA_SOUTH1")]
        REGIONAL_AFRICA_SOUTH1,

        [EnumMember(Value = "REGIONAL_ASIA_EAST1")]
        REGIONAL_ASIA_EAST1,

        [EnumMember(Value = "REGIONAL_ASIA_EAST2")]
        REGIONAL_ASIA_EAST2,

        [EnumMember(Value = "REGIONAL_ASIA_NORTHEAST1")]
        REGIONAL_ASIA_NORTHEAST1,

        [EnumMember(Value = "REGIONAL_ASIA_NORTHEAST2")]
        REGIONAL_ASIA_NORTHEAST2,

        [EnumMember(Value = "REGIONAL_ASIA_NORTHEAST3")]
        REGIONAL_ASIA_NORTHEAST3,

        [EnumMember(Value = "REGIONAL_ASIA_SOUTH1")]
        REGIONAL_ASIA_SOUTH1,

        [EnumMember(Value = "REGIONAL_ASIA_SOUTH2")]
        REGIONAL_ASIA_SOUTH2,

        [EnumMember(Value = "REGIONAL_ASIA_SOUTHEAST1")]
        REGIONAL_ASIA_SOUTHEAST1,

        [EnumMember(Value = "REGIONAL_ASIA_SOUTHEAST2")]
        REGIONAL_ASIA_SOUTHEAST2,

        [EnumMember(Value = "REGIONAL_ASIA_SOUTHEAST3")]
        REGIONAL_ASIA_SOUTHEAST3,

        [EnumMember(Value = "REGIONAL_AUSTRALIA_SOUTHEAST1")]
        REGIONAL_AUSTRALIA_SOUTHEAST1,

        [EnumMember(Value = "REGIONAL_AUSTRALIA_SOUTHEAST2")]
        REGIONAL_AUSTRALIA_SOUTHEAST2,

        [EnumMember(Value = "REGIONAL_EUROPE_CENTRAL2")]
        REGIONAL_EUROPE_CENTRAL2,

        [EnumMember(Value = "REGIONAL_EUROPE_NORTH1")]
        REGIONAL_EUROPE_NORTH1,

        [EnumMember(Value = "REGIONAL_EUROPE_NORTH2")]
        REGIONAL_EUROPE_NORTH2,

        [EnumMember(Value = "REGIONAL_EUROPE_SOUTHWEST1")]
        REGIONAL_EUROPE_SOUTHWEST1,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST1")]
        REGIONAL_EUROPE_WEST1,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST10")]
        REGIONAL_EUROPE_WEST10,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST12")]
        REGIONAL_EUROPE_WEST12,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST2")]
        REGIONAL_EUROPE_WEST2,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST3")]
        REGIONAL_EUROPE_WEST3,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST4")]
        REGIONAL_EUROPE_WEST4,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST6")]
        REGIONAL_EUROPE_WEST6,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST8")]
        REGIONAL_EUROPE_WEST8,

        [EnumMember(Value = "REGIONAL_EUROPE_WEST9")]
        REGIONAL_EUROPE_WEST9,

        [EnumMember(Value = "REGIONAL_ME_CENTRAL1")]
        REGIONAL_ME_CENTRAL1,

        [EnumMember(Value = "REGIONAL_ME_CENTRAL2")]
        REGIONAL_ME_CENTRAL2,

        [EnumMember(Value = "REGIONAL_ME_WEST1")]
        REGIONAL_ME_WEST1,

        [EnumMember(Value = "REGIONAL_NORTHAMERICA_NORTHEAST1")]
        REGIONAL_NORTHAMERICA_NORTHEAST1,

        [EnumMember(Value = "REGIONAL_NORTHAMERICA_NORTHEAST2")]
        REGIONAL_NORTHAMERICA_NORTHEAST2,

        [EnumMember(Value = "REGIONAL_NORTHAMERICA_SOUTH1")]
        REGIONAL_NORTHAMERICA_SOUTH1,

        [EnumMember(Value = "REGIONAL_SOUTHAMERICA_EAST1")]
        REGIONAL_SOUTHAMERICA_EAST1,

        [EnumMember(Value = "REGIONAL_SOUTHAMERICA_WEST1")]
        REGIONAL_SOUTHAMERICA_WEST1,

        [EnumMember(Value = "REGIONAL_US_CENTRAL1")]
        REGIONAL_US_CENTRAL1,

        [EnumMember(Value = "REGIONAL_US_EAST1")]
        REGIONAL_US_EAST1,

        [EnumMember(Value = "REGIONAL_US_EAST4")]
        REGIONAL_US_EAST4,

        [EnumMember(Value = "REGIONAL_US_EAST5")]
        REGIONAL_US_EAST5,

        [EnumMember(Value = "REGIONAL_US_SOUTH1")]
        REGIONAL_US_SOUTH1,

        [EnumMember(Value = "REGIONAL_US_WEST1")]
        REGIONAL_US_WEST1,

        [EnumMember(Value = "REGIONAL_US_WEST2")]
        REGIONAL_US_WEST2,

        [EnumMember(Value = "REGIONAL_US_WEST3")]
        REGIONAL_US_WEST3,

        [EnumMember(Value = "REGIONAL_US_WEST4")]
        REGIONAL_US_WEST4


    } // enum GcpSpannerLocation

} // namespace RubrikSecurityCloud.Types