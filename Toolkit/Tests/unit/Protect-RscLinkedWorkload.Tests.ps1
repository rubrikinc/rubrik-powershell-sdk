BeforeAll {
    . "$PSScriptRoot\..\UnitTestInit.ps1"

    $script:db1 = New-Object -TypeName RubrikSecurityCloud.Types.MssqlDatabase
    $script:db1.Id = '00000000-0000-0000-0000-000000000001'
    $script:db2 = New-Object -TypeName RubrikSecurityCloud.Types.MssqlDatabase
    $script:db2.Id = '00000000-0000-0000-0000-000000000002'
    $script:linkParams = @{
        LinkedObject     = $script:db2
        LinkingOperation = [RubrikSecurityCloud.Types.ManageProtectionForLinkedObjectsOperationType]::ASSIGN_SLA
        AssignmentType   = [RubrikSecurityCloud.Types.SlaAssignTypeEnum]::DO_NOT_PROTECT
        AsQuery          = $true
    }
}

Describe -Name "Protect-RscLinkedWorkload -AsQuery" -Fixture {

    It -Name '-ExistingSnapshotAction sets AssignSlaReq.existingSnapshotRetention' -Test {
        $query = $script:db1 | Protect-RscLinkedWorkload @script:linkParams -ExistingSnapshotAction KEEP_FOREVER
        $query.Var.Input.AssignSlaReq.ExistingSnapshotRetention |
            Should -Be ([RubrikSecurityCloud.Types.GlobalExistingSnapshotRetention]::KEEP_FOREVER)
    }

    It -Name '-ExistingSnapshotAction is sent in the mutation variables' -Test {
        $query = $script:db1 | Protect-RscLinkedWorkload @script:linkParams -ExistingSnapshotAction EXPIRE_IMMEDIATELY
        $vars = $query.GqlRequest().Variables | ConvertFrom-Json
        $vars.input.assignSlaReq.existingSnapshotRetention | Should -Be 'EXPIRE_IMMEDIATELY'
    }

    It -Name 'Without -ExistingSnapshotAction, existingSnapshotRetention is not set' -Test {
        $query = $script:db1 | Protect-RscLinkedWorkload @script:linkParams
        $query.Var.Input.AssignSlaReq.ExistingSnapshotRetention | Should -BeNullOrEmpty
    }
}
