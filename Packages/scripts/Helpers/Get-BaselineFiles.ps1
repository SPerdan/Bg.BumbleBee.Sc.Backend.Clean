###############################################################################

<#
.SYNOPSIS
    Get-BaselineFiles

.DESCRIPTION
    Get-BaselineFiles

.PARAMETER Path

.PARAMETER Destination

.PARAMETER OverridePath

.PARAMETER Include

.NOTES
#>

# ' char inc as Notepad++ language recognition does not like get-help contents
##############################################################################

[CmdletBinding()]
param (
    [Parameter(Mandatory=$true)]
    [string] $Path,
    [Parameter(Mandatory=$true)]
    [string] $Destination,
    [string] $OverridePath = '',
    [string[]] $Include = @()
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot)  { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    $Verbose = ($PSBoundParameters['Verbose'] -eq $true) -or ($VerbosePreference -eq 'Continue')

    if ((-not [System.IO.Path]::IsPathRooted($Path))) { $Path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path) }
    if ((-not [System.IO.Path]::IsPathRooted($Destination))) { $Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination) }
    if ((-not [System.String]::IsNullOrEmpty($OverridePath)) -and (-not [System.IO.Path]::IsPathRooted($OverridePath))) { $OverridePath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OverridePath) }

    function New-TempFolder {
        [CmdletBinding()]
        param ()
        process {
            $Path = [System.IO.Path]::GetTempFileName()
            Remove-Item -Path $Path -Force:$true -Confirm:$false -Verbose:$false -ErrorAction Stop
            Write-Output (New-Item -Path $Path -ItemType Directory -ErrorAction Stop).FullName
        }
    }

    $TempPath = New-TempFolder
}
process {
    Write-Verbose -Verbose:$Verbose -Message ('{0}Performing operation "{1}" on Target "{2}"' -F '', 'Get-BaselineFiles', ('Path: {0} Destination: {1}' -F $Path, $Destination))

    Expand-Archive -Path $Path -DestinationPath $TempPath

    (Get-ChildItem -Path $TempPath -Recurse:$true -File:$true) | ForEach-Object {
        $SrcFile, $SrcName, $SrcRelative = $_.FullName, $_.Name, ($_.FullName.SubString($TempPath.Length) -replace ('^\\',''))
        $DstFile = Join-Path -Path $Destination -ChildPath ($SrcFile.SubString($TempPath.Length))
        $IsNewItem = ((([System.String]::IsNullOrEmpty($OverridePath)) -or (-not (Test-Path -Path (Join-Path -Path $OverridePath -ChildPath $SrcRelative) -PathType Leaf))) -and
        (([System.String]::IsNullOrEmpty($Include)) -or ($Include -notcontains $SrcRelative)))
        if (Test-Path -Path $DstFile) {
            if ($IsNewItem) {
                if ((Get-Item -Path $DstFile).Length -ne 0) {
                    Write-Warning -Message ('File "{0}" already exists (not zero bytes).' -F $DstFile)
                }
            }
            else {
                if ((Get-Item -Path $DstFile).Length -eq 0) {
                    Copy-Item -Path $SrcFile -Destination $DstFile -Force:$true -ErrorAction Stop -Verbose:$Verbose
                }
                elseif ((Get-FileHash -Path $SrcFile).Hash -ne (Get-FileHash -Path $DstFile).Hash) {
                    Write-Warning -Message ('File "{0}" already exists (different file hash).' -F $DstFile)
                }
            }
        }
        else {
            New-Item -Path (Split-Path -Path $DstFile -Parent) -ItemType Directory -ErrorAction Ignore | Out-Null
            if ($IsNewItem) {
                New-Item -Path $DstFile -ItemType File -ErrorAction Stop | Out-Null
            }
            else {
                Copy-Item -Path $SrcFile -Destination $DstFile -Force:$true -ErrorAction Stop -Verbose:$Verbose
            }
        }
    }
    $MessageText = "Following files have been defined as modified (i.e. different content or transformed)`n"
    (Get-ChildItem -Path $Destination -Recurse:$true -File:$true) | Where-Object { $_.Length -ne 0 } | ForEach-Object {
        Write-Host ("{0}-- {1}" -F $MessageText, ($_.FullName.SubString($Destination.Length) -replace ('^\\','')))
        $MessageText = ""
    }

}
end {
    if ((-not [System.String]::IsNullOrEmpty($TempPath)) -and (Test-Path -Path $TempPath)) {
        Remove-Item -Path $TempPath -Force:$true -Recurse:$true -Confirm:$false -Verbose:$false
    }
}
