###############################################################################

<#
.SYNOPSIS
    New-WebDeployPackage

.DESCRIPTION
    New-WebDeployPackage

.PARAMETER PackageFile

.PARAMETER Path

.PARAMETER DestinationFile

.NOTES

.EXAMPLE

#>

# ' char inc as Notepad++ language recognition does not like get-help contents
##############################################################################

[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)]
    [string] $PackageFile,
    [Parameter(Mandatory=$false)]
    [string] $Path,
    [Parameter(Mandatory=$false)]
    [string] $DestinationFile = '',
    [Parameter(Mandatory=$false)]
    [string[]] $DeclareParam = @('name="""Application Path""",kind=ProviderPath,scope=iisApp,defaultValue="""Default Web Site/Content""",tags=iisApp,match=Website')
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot)  { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    $Verbose = ($PSBoundParameters['Verbose'] -eq $true) -or ($VerbosePreference -eq 'Continue')


	function New-TempFolder {
		[CmdletBinding()]
		param ()
		process {
			$Path = [System.IO.Path]::GetTempFileName()
			Remove-Item -Path $Path -Force:$true -Confirm:$false -Verbose:$false -ErrorAction Stop
			if ((-not [System.String]::IsNullOrEmpty($env:Agent_TempDirectory)) -and (Test-Path -Path $env:Agent_TempDirectory -PathType Container)) {
				$AgentTempPath = Join-Path -Path $env:Agent_TempDirectory -ChildPath (Split-Path -Path $Path -Leaf)
				if (-not (Test-Path -Path $AgentTempPath)) {
					$Path = $AgentTempPath
				}
			}
			Write-Output (New-Item -Path $Path -ItemType Directory -ErrorAction Stop).FullName
		}
	}

	$MSDeployExec = Join-Path -Path $env:ProgramFiles -ChildPath 'IIS\Microsoft Web Deploy V3\msdeploy.exe'
    if (-not (Test-Path -Path $MSDeployExec -PathType Leaf)) {
        Write-Error -Message ('File "{0}" not found.' -F $MSDeployExec) -ErrorAction Stop
    }
    if (-not (Test-Path -Path $PackageFile -PathType Leaf)) {
        Write-Error -Message ('File "{0}" not found.' -F $PackageFile) -ErrorAction Stop
    }
    if ((-not [System.IO.Path]::IsPathRooted($PackageFile))) {
        $PackageFile = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($PackageFile)
    }
    $PackageFileName = Split-Path -Path $PackageFile -Leaf

    if ([System.String]::IsNullOrEmpty($Path) -or (-not (Test-Path -Path $Path -PathType Container))) {
        $Path = Split-Path -Path $PackageFile -Parent
    }
    if ((-not [System.IO.Path]::IsPathRooted($Path))) {
        $Path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path)
    }
    if ([System.String]::IsNullOrEmpty($DestinationFile)) {
        $DestinationFile = Join-Path -Path $Path -ChildPath ($PackageFileName -replace ('\.zip$', '.scwdp.zip'))
    }
    if (-not [System.IO.Path]::IsPathRooted($DestinationFile)) {
        $DestinationFile = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($DestinationFile)
    }
    $DestinationFileName = Split-Path -Path $DestinationFile -Leaf
    $DestinationPath = Split-Path -Path $DestinationFile -Parent

	$TempPath = New-TempFolder

	$Replace = ('objectName=iisApp,targetAttributeName=path,replace="Website"', 'objectName=createApp,targetAttributeName=path,replace="Website"', 'objectName=contentPath,targetAttributeName=path,replace="Website"', ('objectName=dirPath,targetAttributeName=path,match="{0}",replace="Website"' -F ('^' + [regex]::Escape($TempPath))))
}
process {
	Expand-Archive -Path $PackageFile -DestinationPath $TempPath
    $Params = ''
    $DeclareParam | ForEach-Object {
        $Params += (' -declareParam:{0}' -F $_)
    }
    $Replace |ForEach-Object {
        $Params += (' -replace:{0}' -F $_)
    }
	[System.Collections.ArrayList] $LogMessages = Invoke-Expression ('& "$MSDeployExec" --% -verb:sync -source:iisApp="{0}" -dest:package="{1}"{2}' -F $TempPath, $DestinationFile, $Params)
    $ErrorFound = ($LastExitCode -ne 0) -or (-not (Test-Path -Path $DestinationFile -PathType Leaf))

    Write-Output $LogMessages

	if ($ErrorFound) {
		Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
		Write-Error -Message ('MSDeploy failed to create "{0}" web deploy package.' -F $DestinationFileName) -ErrorAction Stop
	}

    # update archive.xml to fake packaging as if from IIS Website
    $ArchiveFile, $ArchiveContents = ([System.IO.Path]::GetTempFileName()), @'
<?xml version="1.0" encoding="utf-8"?>
<sitemanifest MSDeploy.MSDeployProviderOptions="H4sIAAAAAAAEAE2Q30rDMBTGW10jQ2/2BnmAGtp1W4fQi+HuZK6o6IUFSdMzDWubkKSd8+U1wfrnwPnykZyT3+F4vud5nzbc6eLixMrzhjMltNgZcoCSVCBrcWygNSF+BKW5aLOUxCQiUYivu9p0CrIWOqNoHeK8K2vObuD4IPbQZklc7pLlfEGrZDGDZB440vQP8GQB61/AP5sr0fMK1FYaC9QjN5wc7m5pAyNJzVvQWqdRT+sOtO8j5MZHp1bOJGV7+grINW7XV8UdSKGL1WrjktxzA0woKPLvMl28N/Elq4qfB7wkU6ygJzhOo1mUvrCKaHaoJPngchzYT8fIyiQYFjdBgzn/Aps8j2RUAQAA" MSDeploy.ObjectResolver.createApp="Microsoft.Web.Deployment.CreateApplicationObjectResolver" MSDeploy.ObjectResolver.dirPath="Microsoft.Web.Deployment.DirPathObjectResolver" MSDeploy.ObjectResolver.filePath="Microsoft.Web.Deployment.FilePathObjectResolver">
  <iisApp path="Website" MSDeploy.path="2" MSDeploy.MSDeployLinkName="Child1" MSDeploy.MSDeployKeyAttributeName="path" MSDeploy.MSDeployProviderOptions="H4sIAAAAAAAEAE2QTW/CMAyG20EjIbjwB6b+gCqClY9pUg8bvU18HLZxoJeUGhERkshJmPj1I5GqgQ+vX1m2H8tRHEXRn4+QQwyevOyWfI/KqIOlv1DTBrRQ1zNIm6U/gIYrWczpmI7oKEsXTliHUEhwFpnI0o2rBd9/wvVLnUAW+bg+5K/TGWvy2QTyaRJIL3fA1gPKf8CD3aC68AZwra0Hmm44Tre1FTtDVzN7TKR3hlyYcGDimJBwPukE4dy8a03C3HP5Vm0Vnqry49sALhBY2Fl5tuEWeonv6REvw6R9w5C0pn8DFeYrhCIBAAA=">
    <createApp path="Website" MSDeploy.path="2" isDest="AA==" MSDeploy.isDest.Type="Microsoft.Web.Deployment.DeploymentObjectBooleanAttributeValue" managedRuntimeVersion="" MSDeploy.managedRuntimeVersion="2" enable32BitAppOnWin64="" MSDeploy.enable32BitAppOnWin64="2" managedPipelineMode="" MSDeploy.managedPipelineMode="2" applicationPool="" MSDeploy.applicationPool="1" appExists="True" MSDeploy.appExists="1" MSDeploy.MSDeployLinkName="createApp" MSDeploy.MSDeployKeyAttributeName="path" />
    <contentPath path="Website" MSDeploy.path="2" MSDeploy.MSDeployLinkName="contentPath" MSDeploy.MSDeployKeyAttributeName="path" MSDeploy.MSDeployProviderOptions="H4sIAAAAAAAEAE2QwW7CMAyG20EjIXbhBaY+QBXBOhhC6mX0No1xgHGgl7Q1WkRIKidh4uk3R6q2+fD7V2T7+5UojqLomyr0UPd3JMc32aCx5uT4F9S8hU6Z2wW0y9IPQCuNLp75jE/5NEvXXjmPUGjwDoXK0q2vlWxe4bYzZ9BFPqtP+XK+EG2+eIJ8ngTS4x/gQIDyF/DPbtFcZQv43jkC2mEI1/VvG3GBYSfcZ6LJWXYVyoONY8ZCfDYgGTdGu3CGplhYfihX1cHguSpf9hZwjSDC4YoCWOlglNDMiJFMkv4vJqw34x+DhCVUJwEAAA==">
      <MSDeploy.dirPath path="Website" MSDeploy.MSDeployLinkName="contentPath" />
    </contentPath>
  </iisApp>
</sitemanifest>
'@
    $ArchiveContents | Out-File -FilePath $ArchiveFile -Encoding 'UTF8' -Force
    $Zip = [System.IO.Compression.ZipFile]::Open($DestinationFile, [IO.Compression.ZipArchiveMode]::Update)
    $ZipEntry = $Zip.Entries | Where-Object { $_.FullName -eq 'archive.xml' }
    if ($null -ne $ZipEntry) {
        $ZipEntry.Delete()
    }
    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($Zip, $ArchiveFile, 'archive.xml', [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
    $Zip.Dispose()
    Remove-Item -Path $ArchiveFile -Force:$true -Confirm:$false -Verbose:$false -ErrorAction Stop
}
end {
    Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
}