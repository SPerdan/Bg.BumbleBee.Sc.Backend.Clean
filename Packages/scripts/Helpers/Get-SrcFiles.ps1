###############################################################################

<#
.SYNOPSIS
    Get-SrcFiles

.DESCRIPTION
    Get-SrcFiles

.PARAMETER Path

.PARAMETER Destination

.PARAMETER Include

.NOTES
#>

# ' char inc as Notepad++ language recognition does not like get-help contents
##############################################################################

[CmdletBinding()]
param (
    [Parameter(Mandatory=$true)]
    [string] $Path,
    [Parameter(Mandatory=$false)]
    [string] $Destination,
    [Parameter(Mandatory=$false)]
    [string[]] $Include = @()
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot)  { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    $Verbose = ($PSBoundParameters['Verbose'] -eq $true) -or ($VerbosePreference -eq 'Continue')
    
    if ((-not [System.IO.Path]::IsPathRooted($Path))) { $Path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path) }
    if ((-not [System.IO.Path]::IsPathRooted($Destination))) { $Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination) }
    
    function Remove-ItemIfEmpty {
        [CmdletBinding()]
        param (
            [string] $Path
        )
        process {
            if ($Path -and (Test-Path -Path $Path -PathType Container)) {
                if (($Item = Get-Item -Path $Path) -and ((Get-ChildItem -Path $Item.FullName).Count -eq 0)) {
                    Remove-Item -Path $Item.FullName -Recurse:$false -Force:$true -Confirm:$false -ErrorAction Ignore
                    Remove-ItemIfEmpty -Path $Item.Parent.FullName
                }
            }
        }
    }

    function New-TempFolder {
        [CmdletBinding()]
        param ()
        process {
            $Path = [System.IO.Path]::GetTempFileName()
            Remove-Item -Path $Path -Force:$true -Confirm:$false -Verbose:$false -ErrorAction Stop
            Write-Output (New-Item -Path $Path -ItemType Directory -ErrorAction Stop).FullName 
        }
    }
}
process {
    Write-Verbose -Verbose:$Verbose -Message ('{0}Performing operation "{1}" on Target "{2}"' -F '', 'Get-SrcFiles', ('Path: {0} Destination: {1}' -F $Path, $Destination))

    # this bit of powershell will extract a package file into src, remove all but .config/.disabled files and then remove empty folders.
    $SourcePath = Join-Path -Path (Split-Path -Path $Path -Parent) -ChildPath "src"
    
    # hack fix for SPS
    if ((Split-Path -Path $Path -Leaf) -match "^Sitecore\sPublishing\sService\s.+\.zip$") { $SourcePath += '\Content\Website' }

    Expand-Archive -Path $Path -DestinationPath $SourcePath

    Get-ChildItem -Path $SourcePath -Recurse -File -Exclude $Include | ForEach-Object { Remove-Item -Path $_.FullName }
    (Get-ChildItem -Path $SourcePath -Recurse -Directory) | ForEach-Object { Remove-ItemIfEmpty -Path $_.FullName }
}
