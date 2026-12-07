BeforeAll {
    . "$PSScriptRoot\..\UnitTestInit.ps1"
}

Describe -Name "Get-RscWorkload -AsQuery filter" -Fixture {

    It -Name '-SearchTerm sets filter.searchTerm' -Test {
        $query = Get-RscWorkload -SearchTerm 'sql01' -AsQuery
        $query.var.filter.searchTerm | Should -Be 'sql01'
    }

    It -Name '-ExcludeType sets filter.excludedObjectTypes' -Test {
        $exclude = @(
            [RubrikSecurityCloud.Types.ObjectTypeEnum]::VMWARE_VIRTUAL_MACHINE,
            [RubrikSecurityCloud.Types.ObjectTypeEnum]::MSSQL
        )
        $query = Get-RscWorkload -ExcludeType $exclude -AsQuery
        $query.var.filter.excludedObjectTypes | Should -Be $exclude
        $query.var.filter.objectType | Should -BeNullOrEmpty
    }

    It -Name '-SearchTerm and -ExcludeType are sent in the query variables like -Type' -Test {
        $typeVars = (Get-RscWorkload -Type VMWARE_VIRTUAL_MACHINE -AsQuery).GqlRequest().Variables | ConvertFrom-Json
        $query = Get-RscWorkload -SearchTerm 'sql01' -ExcludeType VMWARE_VIRTUAL_MACHINE -AsQuery
        $vars = $query.GqlRequest().Variables | ConvertFrom-Json
        $vars.filter.searchTerm | Should -Be 'sql01'
        $vars.filter.excludedObjectTypes | Should -Be $typeVars.filter.objectType
        $vars.filter.excludedObjectTypes | Should -Not -BeNullOrEmpty
    }

    It -Name 'Without -SearchTerm and -ExcludeType, neither filter is set' -Test {
        $query = Get-RscWorkload -AsQuery
        $query.var.filter.searchTerm | Should -BeNullOrEmpty
        $query.var.filter.excludedObjectTypes | Should -BeNullOrEmpty
    }
}
