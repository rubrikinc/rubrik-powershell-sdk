// GpoChangeLabel.cs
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
    public enum GpoChangeLabel
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "GPO_CHANGE_LABEL_KERBEROS_POLICY")]
        GPO_CHANGE_LABEL_KERBEROS_POLICY,

        [EnumMember(Value = "GPO_CHANGE_LABEL_UNSPECIFIED")]
        GPO_CHANGE_LABEL_UNSPECIFIED


    } // enum GpoChangeLabel

} // namespace RubrikSecurityCloud.Types