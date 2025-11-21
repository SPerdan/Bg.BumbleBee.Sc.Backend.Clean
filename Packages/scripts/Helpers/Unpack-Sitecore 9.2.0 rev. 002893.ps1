param (
    #[string[]] $Topology = @('xp0-single', 'xp0-xconnect', 'xp1-cd', 'xp1-cm', 'xp1-dds', 'xp1-prc', 'xp1-rep', 'xp1-xccollect', 'xp1-xcrefdata', 'xp1-xcsearch', 'xp1-maops', 'xp1-marep', 'xp1-cortexprc', 'xp1-cortexrep'), 
    [string[]] $Topology = @('xp0-single', 'xp0-xconnect'), 
    [string] $PackageVersion = '9.2.0', 
    [string] $PackageRevision = 'rev. 002893', 
    [switch] $Revert,
    [switch] $Quiet
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot)  { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    cd "$PSScriptRoot\..\..\.."

    $PackageMapping = @{ 
                   'xp0-single' = 'single'; 'xp0-xconnect' = 'xp0xconnect';
                   'xp1-cdy' = 'cd'; 'xp1-cmt' = 'cm'; 'xp1-dds' = 'dds'; 'xp1-prc' = 'prc'; 'xp1-rep' = 'rep';
                   'xp1-xcc' = 'xp1collection'; 'xp1-xcr' = 'xp1referencedata'; 'xp1-xcs' = 'xp1collectionsearch'; 'xp1-mao' = 'xp1marketingautomation'; 'xp1-mar' = 'xp1marketingautomationreporting'
                 }
}
process {
    foreach ($Key in $Topology) {
        Write-Host ""
        $Path = '.\Packages\' + $Key + '\src'
        if (-not $Revert) {
            if (Test-Path -Path $Path) {
                Rename-Item -Path $Path -NewName ((Split-Path -Path $Path -Leaf) + '.old') -Force -Confirm:$false -ErrorAction Ignore | Out-Null
            }
            New-Item -Path $Path -ItemType Directory -ErrorAction Ignore | Out-Null
        }
        else {
            Remove-Item -Path $Path -Recurse -Force -Confirm:$false -ErrorAction Ignore | Out-Null
            if (Test-Path -Path ($Path + '.old')) {
                Rename-Item -Path ($Path + '.old') -NewName (Split-Path -Path $Path -Leaf) -Force -Confirm:$false -ErrorAction Ignore | Out-Null
            }
        }
        $Path =  '.\Packages\' + $Key + '\src-overrides'
        if (-not $Revert) {
            if (Test-Path -Path $Path) {
                New-Item -Path ($Path + '.old') -ItemType Directory -ErrorAction Ignore | Out-Null
                robocopy.exe "$Path" "$Path.old" /mir | Out-Null
            }
        }
        else {
            if (Test-Path -Path $Path) {
                Remove-Item -Path ($Path + '.old') -Recurse -Force -Confirm:$false -ErrorAction Ignore | Out-Null
            }
        }
        if (-not $Revert) {
            if (-not $Quiet) {
                Write-Host -NoNewLine ('Press any key to unpack {0} topology into src...' -F $Key)
                $null = $Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
            }
            & '.\Packages\scripts\Helpers\Get-SrcFiles.ps1' -Path ('.\Packages\' + $Key + '\Sitecore ' + $PackageVersion + ' ' + $PackageRevision + ' (Cloud)_' + $PackageMapping[$Key] + '.scwdp.zip') -Include ('*.config', '*.config.disabled', '*.config.example', 'archive.xml', 'parameters.xml')
        }
    }
}