// DomainControllerOperationMasterRoles.cs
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
    public enum DomainControllerOperationMasterRoles
    {
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN,

        [EnumMember(Value = "DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_DOMAIN_NAMING_MASTER")]
        DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_DOMAIN_NAMING_MASTER,

        [EnumMember(Value = "DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_INFRASTRUCTURE_MASTER")]
        DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_INFRASTRUCTURE_MASTER,

        [EnumMember(Value = "DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_PDC_EMULATOR")]
        DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_PDC_EMULATOR,

        [EnumMember(Value = "DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_RID_MASTER")]
        DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_RID_MASTER,

        [EnumMember(Value = "DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_SCHEMA_MASTER")]
        DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_SCHEMA_MASTER,

        [EnumMember(Value = "DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_UNKNOWN")]
        DOMAIN_CONTROLLER_OPERATION_MASTER_ROLES_UNKNOWN


    } // enum DomainControllerOperationMasterRoles

} // namespace RubrikSecurityCloud.Types