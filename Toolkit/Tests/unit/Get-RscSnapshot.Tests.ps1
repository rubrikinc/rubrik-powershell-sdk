<#
.SYNOPSIS
Tests for Get-RscSnapshot, including the -AfterTime/-BeforeTime time range
(regression: the TimeRange type no longer exists, use TimeRangeInput).
#>
BeforeAll {
    . "$PSScriptRoot\..\UnitTestInit.ps1"

    $script:vm = New-Object -TypeName RubrikSecurityCloud.Types.VsphereVm
    $script:vm.Id = '00000000-0000-0000-0000-000000000001'
}

Describe -Name "Get-RscSnapshot" -Fixture {

    It -Name '-AfterTime/-BeforeTime sets timeRange as TimeRangeInput' -Test {
        $after = [datetime]'2024-01-01'
        $before = [datetime]'2024-01-15'
        $query = $script:vm | Get-RscSnapshot -AfterTime $after -BeforeTime $before -AsQuery

        $query.var.timeRange | Should -BeOfType ([RubrikSecurityCloud.Types.TimeRangeInput])
        $query.var.timeRange.Start | Should -Be $after
        $query.var.timeRange.End | Should -Be $before
    }

    It -Name 'Without time parameters, timeRange is not set' -Test {
        $query = $script:vm | Get-RscSnapshot -AsQuery
        $query.var.timeRange | Should -BeNullOrEmpty
    }

    It -Name 'Only one of -AfterTime/-BeforeTime is an error' -Test {
        { $script:vm | Get-RscSnapshot -AfterTime ([datetime]'2024-01-01') -AsQuery -ErrorAction Stop } |
            Should -Throw -ExpectedMessage '*both -BeforeTime and -AfterTime*'
    }
}
