param (
    [string] $Topology = @('sps'), 
    [string] $PackageVersion = '3.1.1', 
    [string] $PackageRevision = 'rev. 180807-x64', 
    [switch] $Revert
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot)  { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    cd "$PSScriptRoot\..\..\.."

    $PackageMapping = @{ 'sps' = 'sps' }
}
process {
    foreach ($Key in $Topology) {
        Write-Host ""
        foreach($Path in (('.\Packages\' + $Key + '\src'), ('.\Packages\' + $Key + '\build\baseline'))) {
            if (-not $Revert) {
                if (Test-Path -Path $Path) {
                    Rename-Item -Path $Path -NewName ((Split-Path -Path $Path -Leaf) + '.old') -Force -Confirm:$false -ErrorAction Ignore | Out-Null
                }
                New-Item -Path ($Path + '\Content\Website') -ItemType Directory -ErrorAction Ignore | Out-Null
            }
            else {
                Remove-Item -Path $Path -ErrorAction Ignore | Out-Null
                if (Test-Path -Path ($Path + '.old')) {
                    Rename-Item -Path ($Path + '.old') -NewName (Split-Path -Path $Path -Leaf) -Force -Confirm:$false -ErrorAction Ignore | Out-Null
                }
            }
        }
        $Path =  '.\Packages\' + $Key + '\src-overrides'
        if (-not $Revert) {
            if (Test-Path -Path $Path) {
                Copy-Item -Path ($Path + '\*') -Destination ($Path + '.old\') -Recurse -Force -Confirm:$false -ErrorAction Ignore | Out-Null
            }
        }
        else {
            if (Test-Path -Path $Path) {
                Remove-Item -Path ($Path + '.old') -Recurse -Force -Confirm:$false -ErrorAction Ignore | Out-Null
            }
        }
        if (-not $Revert) {
            Write-Host -NoNewLine ('Press any key to unpack {0} topology into src...' -F $Key)
            $null = $Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
            & '.\Packages\scripts\Helpers\Get-SrcFiles.ps1' -Path ('.\Packages\' + $Key + '\Sitecore Publishing Service ' + $PackageVersion + ' ' + $PackageRevision + '.zip') -Include ('archive.xml', 'parameters.xml', '*.json', '*.config', '*.config.disabled', '*.xml', '*.xml.disabled')
        }
    }
}
