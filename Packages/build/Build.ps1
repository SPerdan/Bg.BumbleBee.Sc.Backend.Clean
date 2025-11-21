[CmdletBinding(DefaultParameterSetName = 'bld')]
param(
    [Parameter(Mandatory = $false)]
    [string] $Path,
    [Parameter(Mandatory = $false)]
    [string[]] $Topology = @(),
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [string] $PackageVersion = '9.2.0',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [string] $PackageRevision = 'rev. 002893',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [string] $PublishingPackageVersion = '3.1.1',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [string] $PublishingPackageRevision = 'rev. 180807-x64',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [string] $IdentityPackageVersion = '4.0.0',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [string] $IdentityPackageRevision = 'rev. 00257',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $AllPackages = $false,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $PublishingPackage = $false,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $IdentityPackage = $false,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $NoDbSql = $true,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $NoBaselineCheck = $true,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $Build = $true,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $WebApps = $true,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $Databases = $false,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $UseDefaultValue = $false,
    [Parameter(ParameterSetName = 'upd', Mandatory = $false)]
    [switch] $Update = $false,
    [Parameter(ParameterSetName = 'upd', Mandatory = $false)]
    [string] $ReleasePath,
    [Parameter(ParameterSetName = 'upd', Mandatory = $false)]
    [string] $SolutionFolderName = '',
    [Parameter(ParameterSetName = 'rel', Mandatory = $false)]
    [string] $SiteName = 'Default Web Site',
    [Parameter(ParameterSetName = 'rel', Mandatory = $false)]
    [switch] $Deploy = $false
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot) { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    $Verbose = ($PSBoundParameters['Verbose'] -eq $true) -or ($VerbosePreference -eq 'Continue')

    $PublishingPackage = (($PSCmdlet.ParameterSetName -eq 'bld') -and ((($PSBoundParameters['PublishingPackage'] -eq $true) -and $PublishingPackage) -or ($AllPackages -or (($PSBoundParameters['PublishingPackageVersion'] -eq $true) -or ($PSBoundParameters['PublishingPackageRevision'] -eq $true)))))
    $IdentityPackage = (($PSCmdlet.ParameterSetName -eq 'bld') -and ((($PSBoundParameters['IdentityPackage'] -eq $true) -and $IdentityPackage) -or ($AllPackages -or (($PSBoundParameters['IdentityPackageVersion'] -eq $true) -or ($PSBoundParameters['IdentityPackageRevision'] -eq $true)))))

    if ($PSCmdlet.ParameterSetName -eq 'bld') {
        if ((-not ($MyInvocation.BoundParameters.Keys -match 'webapps')) -and $Databases) {
            $WebApps = $false
        }
    }
    else {
        $Build, $WebApps = $false, $false
    }

    $NewWebDeployPackageScript = Join-Path -Path (Split-Path -Path $PSScriptRoot -Parent) -ChildPath ('scripts\New-WebDeployPackage.ps1')
    if (($PSCmdlet.ParameterSetName -eq 'bld') -and (-not (Test-Path -Path $NewWebDeployPackageScript -PathType Leaf))) {
        Write-Error -Message ('{0}, file not found' -F $NewWebDeployPackageScript) -ErrorAction Stop
    }

    $BuildDatabasesScript = Join-Path -Path (Split-Path -Path $PSScriptRoot -Parent) -ChildPath ('scripts\Build-Databases.ps1')
    if (($PSCmdlet.ParameterSetName -eq 'bld') -and (-not (Test-Path -Path $BuildDatabasesScript -PathType Leaf))) {
        Write-Error -Message ('{0}, file not found' -F $BuildDatabasesScript) -ErrorAction Stop
    }

    $BuildCustomPackagesScript = Join-Path -Path (Split-Path -Path $PSScriptRoot -Parent) -ChildPath ('scripts\Build-CustomPackages.ps1')
    if ((($PSCmdlet.ParameterSetName -eq 'bld') -or ($PSCmdlet.ParameterSetName -eq 'upd')) -and (-not (Test-Path -Path $BuildCustomPackagesScript -PathType Leaf))) {
        Write-Error -Message ('{0}, file not found' -F $BuildCustomPackagesScript) -ErrorAction Stop
    }

    $DefaultOutputPath = (Split-Path -Path (Split-Path -Path $PSScriptRoot -Parent) -Parent) + '.package-build'

    if ($PSCmdlet.ParameterSetName -eq 'upd') {
        if ([System.String]::IsNullOrEmpty($ReleasePath)) {
            if (Test-Path -Path $DefaultOutputPath -PathType Container) {
                $ReleasePath = Join-Path -Path $DefaultOutputPath -ChildPath 'release'
                if (-not (Test-Path -Path $ReleasePath -PathType Container)) {
                    New-Item -Path $ReleasePath -ItemType 'Directory' -ErrorAction Ignore | Out-Null
                }
            }
        }
        if (-not (Test-Path -Path $ReleasePath -PathType Container)) {
            Write-Error -Message ('{0}, path not found' -F $ReleasePath) -ErrorAction Stop
        }
        if (-not [System.IO.Path]::IsPathRooted($ReleasePath)) {
            $ReleasePath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ReleasePath)
        }
        $ReleaseDeployPath = Join-Path -Path $ReleasePath -ChildPath 'deploy'
        $ReleaseWwwrootPath = Join-Path -Path $ReleasePath -ChildPath 'wwwroot'

        $ReleaseRepoCopyFile = Join-Path -Path $ReleasePath -ChildPath '.repo-duplicated'
        $ReleaseProbeFile = Join-Path -Path $ReleaseWwwrootPath -ChildPath 'probe.txt'
        if ((Test-Path -Path $ReleaseRepoCopyFile -PathType Leaf) -or (-not (Test-Path -Path $ReleaseDeployPath -PathType Container))) {
            $RobocopyExec = Join-Path -Path (Join-Path -Path $env:systemroot -ChildPath 'system32') -ChildPath 'robocopy.exe'
            if (-not (Test-Path -Path $RobocopyExec -PathType Leaf)) {
                Write-Error -Message ('{0}, file not found' -F $RobocopyExec) -ErrorAction Stop
            }
            $SolutionFolderParent = Split-Path -Path (Split-Path -Path $PSScriptRoot -Parent) -Parent
            if (([System.String]::IsNullOrEmpty($SolutionFolderName)) -or (-not (Test-Path -Path (Join-Path -Path $SolutionFolderParent -ChildPath $SolutionFolderName) -PathType Container))) {
                $SolutionFolderNames = @(Get-ChildItem -Path $SolutionFolderParent -Directory -Exclude ('deploy', 'packages'))
                if (($SolutionFolderNames.Count -ne 1) -and ($SolutionFolderNames[0].Name -notmatch '(Solutions?)|(Applications?)') ) {
                    Write-Error -Message ('Unable to identify solution folder name in "{0}".' -F $SolutionFolderParent)
                }
                $SolutionFolderName = $SolutionFolderNames[0].Name
            }
            $SolutionFolder = Join-Path -Path (Join-Path -Path $SolutionFolderParent -ChildPath $SolutionFolderName) -ChildPath 'deploy'
            & "$RobocopyExec" "$SolutionFolder" "$ReleaseDeployPath" /mir | Out-Null
            if (-not (Test-Path -Path $ReleaseWwwrootPath -PathType Container)) {
                New-Item -Path $ReleaseWwwrootPath -ItemType 'Directory' -ErrorAction Ignore | Out-Null
            }
            Set-Content -Path $ReleaseProbeFile -Value (Get-Date -Format 'probe - yyyyMMddHHmmss') -Force -ErrorAction Ignore | Out-Null
            Set-Content -Path $ReleaseRepoCopyFile -Value '' -Force -ErrorAction Ignore | Out-Null
        }
    }

    $MSDeployExec = Join-Path -Path $env:ProgramFiles -ChildPath 'IIS\Microsoft Web Deploy V3\msdeploy.exe'
    if (($PSCmdlet.ParameterSetName -eq 'rel') -and (-not (Test-Path -Path $MSDeployExec -PathType Leaf))) {
        Write-Error -Message ('{0}, file not found' -F $MSDeployExec) -ErrorAction Stop
    }

    if ($PSCmdlet.ParameterSetName -eq 'rel') {
        if ([System.String]::IsNullOrEmpty($SiteName)) {
            $IISSite = Get-WebSite | Where-Object { ($_.State -eq 'Started') -and ($_.Bindings.Collection.BindingInformation -eq '*:80:') }
            if ($null -eq $IISSite) {
                Write-Error -Message ('No IIS Website available for deployment [Started + Port 80]') -ErrorAction Stop
            }
        }
        else {
            $IISSite = Get-WebSite -Name $SiteName
            if ($null -eq $IISSite) {
                Write-Error -Message ('No IIS Website available for deployment [Name: {0}]' -F $SiteName) -ErrorAction Stop
            }
        }
        $SiteName, $SitePath = $IISSite.Name, $IISSite.PhysicalPath
    }

    $PackagePath = Split-Path -Path $PSScriptRoot -Parent
    if (-not [System.IO.Path]::IsPathRooted($Path)) {
        $PackagePath = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($PackagePath)
    }

    if ([System.String]::IsNullOrEmpty($Path)) {
        $Path = $DefaultOutputPath
    }
    if (-not [System.IO.Path]::IsPathRooted($Path)) {
        $Path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Path)
    }
    if (Test-Path -Path $Path) {
        if (Test-Path -Path $Path -PathType Leaf) {
            Write-Error -Message ('{0}, path not found [file exists]' -F $Path) -ErrorAction Stop
        }
    }
    else {
        if ($PSCmdlet.ParameterSetName -eq 'rel') {
            Write-Error -Message ('{0}, path not found' -F $Path) -ErrorAction Stop
        }
        else {
            New-Item -Path $Path -ItemType Directory -ErrorAction Stop | Out-Null
        }
    }

    if ($PackageVersion -match '^8\.') {
        if ($Topology.Count -eq 0) {
            $Topology = @('xm1-cd', 'xm1-cm')
            if ($PublishingPackage) {
                $Topology += 'sps'
            }
        }
        $Updates = ('xm1-cd', 'xm1-cm')
        if ($PublishingPackage) {
            $Updates += 'sps'
        }
        $Packages = @(@{ 'Topology' = 'xm1-cd';
                'TopologyName'      = 'xmscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION_cd.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'true';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xm1-cm';
                'TopologyName'      = 'xmscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION_cm.scwdp.zip';
                'PackageExtraFiles' = @(@{'*' = @(@{'path' = 'CreateUser.Reporting.sql' }, @{'path' = 'Sitecore.Reporting.dacpac' }) });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'true';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'TopologyName'       = 'sps';
                'Topology'          = 'sps';
                'PackageFile'       = 'Sitecore Publishing Service SITECORE_VERSION SITECORE_REVISION.zip';
                'PackageExtraFiles' = @(@{'*' = @(@{'path' = 'CreateUser.Core(Publishing).sql' }, @{'path' = 'CreateUser.Master(Publishing).sql' }, @{'path' = 'CreateUser.Web(Publishing).sql' }) });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            }
        )
    }
    elseif ($PackageVersion -match '^9\.') {
        if ($Topology.Count -eq 0) {
            $Topology = @('xp0-single', 'xp0-xconnect', 'xp1-cdy', 'xp1-cmt', 'xp1-dds', 'xp1-prc', 'xp1-rep', 'xp1-xcc', 'xp1-xcr', 'xp1-xcs', 'xp1-mao', 'xp1-mar')
            if ($PackageVersion -match '^9\.1\.') {
                $Topology += @('xp1-cortexprc', 'xp1-cortexrep')
            }
            if ($PublishingPackage) {
                $Topology += 'sps'
            }
            if ($IdentityPackage) {
                $Topology += 'ids'
            }
        }
        $Updates = ('xp0-single', 'xp1-cdy', 'xp1-cmt')
        if ($PublishingPackage) {
            $Updates += 'sps'
        }
        $Packages = @(@{ 'Topology' = 'xp0-single';
                'TopologyName'      = 'xpsingle';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_single.scwdp.zip';
                'PackageExtraFiles' = @(@{'*' = @(@{'path' = 'SetCompatibilityLevel.Core.sql' }, @{'path' = 'SetCompatibilityLevel.ExmMaster.sql' }, @{'path' = 'SetCompatibilityLevel.ExperienceForms.sql' }, @{'path' = 'SetCompatibilityLevel.Master.sql' }, @{'path' = 'SetCompatibilityLevel.Processing.Tasks.sql' }, @{'path' = 'SetCompatibilityLevel.Web.sql' }) });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'true';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp0-xconnect';
                'TopologyName'      = 'xpsingle';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp0xconnect.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-cdy';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_cd.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'true';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-cmt';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_cm.scwdp.zip';
                'PackageExtraFiles' = @(@{'*' = @(@{'path' = 'CreateUser.reporting.sql' }, @{'path' = 'CreateUser.processingenginestorage.sql' }, @{'path' = 'CreateUser.processingenginetasks.sql' }, @{'path' = 'SetCompatibilityLevel.Core.sql' }, @{'path' = 'SetCompatibilityLevel.ExmMaster.sql' }, @{'path' = 'SetCompatibilityLevel.ExperienceForms.sql' }, @{'path' = 'SetCompatibilityLevel.Master.sql' }, @{'path' = 'SetCompatibilityLevel.Web.sql' }) });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'true';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-dds';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_dds.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-prc';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_prc.scwdp.zip';
                'PackageExtraFiles' = @(@{'*' = @(@{'path' = 'SetCompatibilityLevel.Processing.Tasks.sql' }) });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-rep';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_rep.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-xcc';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1collection.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-xcr';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1referencedata.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-xcs';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1collectionsearch.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-mao';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1marketingautomation.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-mar';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1marketingautomationreporting.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-cortexprc';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1cortexprocessing.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'Topology'           = 'xp1-cortexrep';
                'TopologyName'      = 'xpscaled';
                'PackageFile'       = 'Sitecore SITECORE_VERSION SITECORE_REVISION (Cloud)_xp1cortexreporting.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'TopologyName'       = 'sps';
                'Topology'          = 'sps';
                'PackageFile'       = 'Sitecore Publishing Service SITECORE_VERSION SITECORE_REVISION.zip';
                'PackageExtraFiles' = @(@{'*' = @(@{'path' = 'CreateUser.Core(Publishing).sql' }, @{'path' = 'CreateUser.Master(Publishing).sql' }, @{'path' = 'CreateUser.Web(Publishing).sql' }) });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            },
            @{ 'TopologyName'       = 'ids';
                'Topology'          = 'ids';
                'PackageFile'       = 'Sitecore Identity Server SITECORE_VERSION SITECORE_REVISION.scwdp.zip';
                'PackageExtraFiles' = @(@{ });
                'CustomFile'        = 'Sitecore-custom.scwdp.zip';
                'DestinationFile'   = 'Sitecore-deploy.scwdp.zip';
                'AddBuildArtifacts' = 'false';
                'IISParam'          = 'IIS Web Application Name'
            }
        )
    }

    $StopWatch = [System.Diagnostics.StopWatch]::StartNew()
    $StopWatch.Stop()

    $NonInteractiveMode = (-not [Environment]::UserInteractive) -or ([Environment]::GetCommandLineArgs() | ? { $_ -like '-noni*' })
}
process {
    $ErrorFound = $false
    foreach ($T in $Topology) {
        $Package = $Packages | Where-Object { $_.Topology -eq $T }
        if ($Package) {
            $IsPackageFileCreated = $false
            $PackageName, $CustomName, $DestinationName = ($Package.Topology + '\' + ($Package.PackageFile -replace ('SITECORE_VERSION', $(if ($T -eq 'sps') { $PublishingPackageVersion } elseif ($T -eq 'ids') { $IdentityPackageVersion } else { $PackageVersion })) -replace ('SITECORE_REVISION', $(if ($T -eq 'sps') { $PublishingPackageRevision } elseif ($T -eq 'ids') { $IdentityPackageRevision } else { $PackageRevision })))), ($Package.Topology + '\' + $Package.CustomFile), ($Package.Topology + '\' + $Package.DestinationFile)
            $PackageFile, $CustomFile, $DestinationFile, $SetParametersFile = (Join-Path -Path $PackagePath -ChildPath $PackageName), (Join-Path -Path $Path -ChildPath ('packages.{0}\{1}' -F $Package.TopologyName, $CustomName)), (Join-Path -Path $Path -ChildPath ('packages.{0}\{1}' -F $Package.TopologyName, $DestinationName)), (Join-Path -Path $Path -ChildPath ('packages.{0}\{1}\SetParameters.xml' -F $Package.TopologyName, $Package.Topology))
            # Sitecore Publishing Service - currently is not a SCWDP file - convert .zip into a .scwdp.zip
            if ($Build -and ($T -eq 'sps') -and ($PackageName -notmatch '\.scwdp\.zip$')) {
                $ZipFile = $PackageFile
                $PackageName, $PackageFile = ($PackageName -replace ('\.zip$', '.scwdp.zip')), ($PackageFile -replace ('\.zip$', '.scwdp.zip'))
                try {
                    if (Test-Path -Path $PackageFile -PathType Leaf) {
                        Write-Error -Message ('{0}, file already exists.' -F $PackageFile) -ErrorAction Stop
                    }
                    else {
                        $StopWatch.Reset()
                        $StopWatch.Start()
                        & "$NewWebDeployPackageScript" -PackageFile "$ZipFile" -Destination "$PackageFile" -Verbose:$Verbose
                        $StopWatch.Stop()
                        if (-not $NonInteractiveMode) {
                            Write-Host ('Package "{0}" created from archive file. [{1:00}:{2:00}:{3:00}.{4:000}]' -F $PackageName, $StopWatch.Elapsed.Hours, $StopWatch.Elapsed.Minutes, $StopWatch.Elapsed.Seconds, $StopWatch.Elapsed.Milliseconds)
                            Write-Host ""
                        }
                        $IsPackageFileCreated = $true
                    }
                }
                catch {
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor $_
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor ('Package "{0}" not created from archive file.' -F $PackageName)
                    $ErrorFound = $true
                }
                Write-Host ''
            }
            if ($Build -and $Databases) {
                $CustomDatabasePath = Join-Path -Path $Path -ChildPath ('databases.' + $Package.TopologyName)
                try {
                    $StopWatch.Reset()
                    $StopWatch.Start()
                    & "$BuildDatabasesScript" -PackageFile "$PackageFile" -Destination "$CustomDatabasePath" -ExtraFiles $Package.PackageExtraFiles -Verbose:$Verbose
                    $StopWatch.Stop()
                    if (-not $NonInteractiveMode) {
                        Write-Host ('Package "{0}" database files extracted. [{1:00}:{2:00}:{3:00}.{4:000}]' -F $PackageName, $StopWatch.Elapsed.Hours, $StopWatch.Elapsed.Minutes, $StopWatch.Elapsed.Seconds, $StopWatch.Elapsed.Milliseconds)
                        Write-Host ""
                    }
                }
                catch {
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor $_
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor ('Package "{0}" database files failed to be extracted.' -F $PackageName)
                    $ErrorFound = $true
                }
                if ((Get-ChildItem -Path $CustomDatabasePath).Count -eq 0) {
                    Remove-Item -Path $CustomDatabasePath -Force -Recurse -Confirm:$false -ErrorAction Ignore
                }
            }
            if ($Build -and $WebApps) {
                try {
                    $StopWatch.Reset()
                    $StopWatch.Start()
                    & "$BuildCustomPackagesScript" -PackageFile "$PackageFile" -DestinationFile "$CustomFile" -NoDbSql:$NoDbSql -NoBaselineCheck:$NoBaselineCheck -Build -UseDefaultValue:$UseDefaultValue -Verbose:$Verbose
                    $StopWatch.Stop()
                    if (-not $NonInteractiveMode) {
                        Write-Host ('Package "{0}" successfully re-packaged. [{1:00}:{2:00}:{3:00}.{4:000}]' -F $PackageName, $StopWatch.Elapsed.Hours, $StopWatch.Elapsed.Minutes, $StopWatch.Elapsed.Seconds, $StopWatch.Elapsed.Milliseconds)
                        Write-Host ""
                    }
                }
                catch {
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor $_
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor ('Package "{0}" failed to be successfully re-packaged.' -F $PackageName)
                    $ErrorFound = $true
                }
            }
            if ($IsPackageFileCreated) {
                Remove-Item -Path $PackageFile -Force -Recurse -Confirm:$false -ErrorAction Ignore
            }
            if ($Update -and ($Updates -contains $T)) {
                $AddBuildArtifacts = ($Package.AddBuildArtifacts -eq 'true')
                try {
                    $StopWatch.Reset()
                    $StopWatch.Start()
                    & "$BuildCustomPackagesScript" -PackageFile "$CustomFile" -DestinationFile "$DestinationFile" -Path "$ReleasePath" -Topology "$T" -AddBuildArtifacts:$AddBuildArtifacts -Update -Verbose:$Verbose
                    $StopWatch.Stop()
                    if (-not $NonInteractiveMode) {
                        Write-Host ('Package "{0}" successfully re-packaged. [{1:00}:{2:00}:{3:00}.{4:000}]' -F $CustomName, $StopWatch.Elapsed.Hours, $StopWatch.Elapsed.Minutes, $StopWatch.Elapsed.Seconds, $StopWatch.Elapsed.Milliseconds)
                        Write-Host ""
                    }
                }
                catch {
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor $_
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor ('Package "{0}" failed to be successfully re-packaged.' -F $PackageName)
                    $ErrorFound = $true
                }
            }
            if ($Deploy) {
                if ((-not (Test-Path -Path $DestinationFile -PathType Leaf)) -and (Test-Path -Path $CustomFile -PathType Leaf)) {
                    Write-Warning -Message ('File "{0}" not found - using custom package [{1}]' -F $DestinationFile, $CustomName)
                    $DestinationName, $DestinationFile = $CustomName, $CustomFile
                }
                if (-not (Test-Path -Path $DestinationFile -PathType Leaf)) {
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor ('File "{0}" not found' -F $DestinationFile)
                    continue
                }
                $Params = ''
                if ($Verbose) {
                    $Params += ' -verbose'
                }
                try {
                    Remove-Item -Path $SitePath -Force -Recurse -Confirm:$false -ErrorAction Ignore
                    New-Item -Path $SitePath -ItemType Directory -ErrorAction Ignore | Out-Null
                    Write-Host ('& "{0}" --% -verb:sync -source:package="{1}" -dest:auto -setParamFile="{2}" -setParam:name="{3}",value="{4}" -replace:objectName=filePath,scopeAttributeName=path,match="^Website\\",replace="{4}\\"{5}' -F $MSDeployExec, $DestinationFile, $SetParametersFile, $Package.IISParam, $SiteName, $Params)
                    $StopWatch.Reset()
                    $StopWatch.Start()
                    Invoke-Expression -Command ('& "{0}" --% -verb:sync -source:package="{1}" -dest:auto -setParamFile="{2}" -setParam:name="{3}",value="{4}" -replace:objectName=filePath,scopeAttributeName=path,match="^Website\\",replace="{4}\\"{5}' -F $MSDeployExec, $DestinationFile, $SetParametersFile, $Package.IISParam, $SiteName, $Params)
                    $StopWatch.Stop()
                    if (-not $NonInteractiveMode) {
                        Write-Host ('Package "{0}" successfully deployed. [{1:00}:{2:00}:{3:00}.{4:000}]' -F $DestinationName, $StopWatch.Elapsed.Hours, $StopWatch.Elapsed.Minutes, $StopWatch.Elapsed.Seconds, $StopWatch.Elapsed.Milliseconds)
                    }
                    $DestinationRootPath = (Join-Path -Path $Path -ChildPath ('packages.{0}\{1}\wwwroot' -F $Package.TopologyName, $Package.Topology))
                    Remove-Item -Path $DestinationRootPath -Force -Recurse -Confirm:$false -ErrorAction Ignore
                    New-Item -Path $DestinationRootPath -ItemType Directory -ErrorAction Ignore | Out-Null
                    Copy-Item -Path "$SitePath\*" -Destination "$DestinationRootPath\" -Recurse -Force -ErrorAction Ignore
                    Write-Host "`n`n`n`n`n"
                }
                catch {
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor $_
                    Write-Host -BackgroundColor $Host.PrivateData.ErrorBackgroundColor -ForegroundColor $Host.PrivateData.ErrorForegroundColor ('Package "{0}" failed to be successfully deployed.' -F $DestinationName)
                    $ErrorFound = $true
                }
            }
        }
        if ($ErrorFound -and ($ErrorActionPreference -eq 'Stop')) { break }
    }
    exit $ErrorFound
}