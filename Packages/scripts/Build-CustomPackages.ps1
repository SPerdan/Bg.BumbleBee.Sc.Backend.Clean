###############################################################################

<#
.SYNOPSIS
    Build-CustomPackages

.DESCRIPTION
    Build-CustomPackages

.PARAMETER PackageFile

.PARAMETER Path

.PARAMETER DestinationFile

.PARAMETER NoDbSql

.PARAMETER NoBaselineCheck

.PARAMETER Build

.PARAMETER UseDefaultValue

.PARAMETER PackageParamsFile

.PARAMETER Topology

.PARAMETER AddBuildArtifacts

.PARAMETER Update

.NOTES

.EXAMPLE

#>

# ' char inc as Notepad++ language recognition does not like get-help contents
##############################################################################

[CmdletBinding(DefaultParameterSetName = 'bld')]
param(
    [Parameter(Mandatory = $true)]
    [string] $PackageFile,
    [Parameter(Mandatory = $false)]
    [string] $Path,
    [Parameter(Mandatory = $false)]
    [string] $DestinationFile = '',
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $NoDbSql = $false,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $NoBaselineCheck = $false,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $Build = $true,
    [Parameter(ParameterSetName = 'bld', Mandatory = $false)]
    [switch] $UseDefaultValue = $false,
    [Parameter(ParameterSetName = 'upd', Mandatory = $false)]
    [string] $PackageParamsFile,
    [Parameter(ParameterSetName = 'upd', Mandatory = $true)]
    [string] $Topology,
    [Parameter(ParameterSetName = 'upd', Mandatory = $false)]
    [switch] $AddBuildArtifacts,
    [Parameter(ParameterSetName = 'upd', Mandatory = $false)]
    [switch] $Update = $false
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot) { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    $Verbose = ($PSBoundParameters['Verbose'] -eq $true) -or ($VerbosePreference -eq 'Continue')

    function Get-DTWFileEncoding {
        #region Function parameters
        [CmdletBinding()]
        param(
            [Parameter(Mandatory = $true, ValueFromPipeline = $true, ValueFromPipelineByPropertyName = $true)]
            [ValidateNotNullOrEmpty()]
            [Alias('FullName')]
            [string]$Path,
            [Parameter(Mandatory = $false)]
            [int]$ByteCountToCheck = 10000,
            [Parameter(Mandatory = $false)]
            [decimal]$PercentageMatchUnicode = .5,
            [Parameter(Mandatory = $false)]
            [switch]$UTFBOM = $false
        )
        #endregion
        process {
            # minimum number of characters to check if no BOM
            [int]$MinCharactersToCheck = 400
            #region Parameter validation
            #region SourcePath must exist; if not, exit
            if ($false -eq (Test-Path -Path $Path)) {
                Write-Error -Message "$($MyInvocation.MyCommand.Name) :: Path does not exist: $Path"
                return
            }
            #endregion
            #region ByteCountToCheck should be at least MinCharactersToCheck
            if ($ByteCountToCheck -lt $MinCharactersToCheck) {
                Write-Error -Message "$($MyInvocation.MyCommand.Name) :: ByteCountToCheck should be at least $MinCharactersToCheck : $ByteCountToCheck"
                return
            }
            #endregion
            #endregion

            #region Determine file encoding based on BOM - if exists
            # the code in this section is mostly Lee Holmes' algorithm: http://poshcode.org/2153
            # until we determine the file encoding, assume it is unknown
            $Unknown = 'UNKNOWN'
            $result = $Unknown

            # The hashtable used to store our mapping of encoding bytes to their
            # name. For example, "255-254 = Unicode"
            $encodings = @{ }

            # Find all of the encodings understood by the .NET Framework. For each,
            # determine the bytes at the start of the file (the preamble) that the .NET
            # Framework uses to identify that encoding.
            $encodingMembers = [System.Text.Encoding] | Get-Member -Static -MemberType Property
            $encodingMembers | ForEach-Object {
                $encodingBytes = [System.Text.Encoding]::($_.Name).GetPreamble() -join '-'
                $encodings[$encodingBytes] = $_.Name
            }

            # Find out the lengths of all of the preambles.
            $encodingLengths = $encodings.Keys | Where-Object { $_ } | ForEach-Object { ($_ -split '-').Count }

            # Go through each of the possible preamble lengths, read that many
            # bytes from the file, and then see if it matches one of the encodings
            # we know about.
            foreach ($encodingLength in $encodingLengths | Sort-Object -Descending) {
                # as of PS Core beta 9, if you want to read bytes, you need to use -AsByteStream
                # as -Encoding byte no longer exists
                if (((Get-Command Get-Content).Parameters).Keys -contains "AsByteStream") {
                    $bytes = (Get-Content -Path $Path -AsByteStream -ReadCount $encodingLength)[0]
                }
                else {
                    $bytes = (Get-Content -Path $Path -Encoding byte -ReadCount $encodingLength)[0]
                }
                $encoding = $encodings[$bytes -join '-']

                # If we found an encoding that had the same preamble bytes,
                # save that output and break.
                if ($encoding) {
                    $result = $encoding
                    break
                }
            }
            # if encoding determined from BOM, then return it
            if ($result -ne $Unknown) {
                [System.Text.Encoding]::$result
                return
            }
            #endregion

            #region No BOM on file, attempt to determine based on file content
            #region Determine if Unicode/UTF8 with no BOM algorithm description
            <#
           Looking at the content of many code files, most of it is code or
           spaces.  Sure, there are comments/descriptions and there are variable
           names (which could be double-byte characters) or strings but most of
           the content is code - represented as single-byte characters.  If the
           file is Unicode but the content is mostly code, the single byte
           characters will have a null/value 0 byte as either as the first or
           second byte in each group, depending on Endian type.
           My algorithm uses the existence of these 0s:
            - look at the first ByteCountToCheck bytes of the file
            - if any character is greater than 127, note it (if any are found, the
              file is at least UTF8)
            - count the number of 0s found (in every other character)
              - if a certain percentage (compared to total # of characters) are
                null/value 0, then assume it is Unicode
              - if the percentage of 0s is less than we identify as a Unicode
                file (less than PercentageMatchUnicode) BUT a character greater
                than 127 was found, assume it is UTF8.
              - Else assume it's ASCII.
           Yes, technically speaking, the BOM is really only for identifying the
           byte order of the file but c'mon already... if your file isn't ASCII
           and you don't want it's encoding to be confused just put the BOM in
           there for pete's sake.
           Note: if you have a huge amount of text at the beginning of your file which
           is not code and is not single-byte, this algorithm may fail.  Again, put a
           BOM in.
        #>
            #endregion
            $Content = $null
            # as of PS Core beta 9, if you want to read bytes, you need to use -AsByteStream
            # as -Encoding byte no longer exists
            if (((Get-Command Get-Content).Parameters).Keys -contains "AsByteStream") {
                $Content = Get-Content -Path $Path -AsByteStream -ReadCount $ByteCountToCheck -TotalCount $ByteCountToCheck
            }
            else {
                $Content = Get-Content -Path $Path -Encoding byte -ReadCount $ByteCountToCheck -TotalCount $ByteCountToCheck
            }
            # get actual count of bytes (in case less than $ByteCountToCheck)
            $ByteCount = $Content.Count
            [bool]$NonAsciiFound = $false
            # yes, the big/little endian sections could be combined in one loop
            # sorry, crazy busy right now...

            #region Check if Big Endian
            # check if big endian Unicode first - even-numbered index bytes will be 0)
            $ZeroCount = 0
            for ($i = 0; $i -lt $ByteCount; $i += 2) {
                if ($Content[$i] -eq 0) { $ZeroCount++ }
                if ($Content[$i] -gt 127) { $NonAsciiFound = $true }
            }
            if (($ZeroCount / ($ByteCount / 2)) -ge $PercentageMatchUnicode) {
                # create big-endian Unicode with no BOM
                New-Object -TypeName System.Text.UnicodeEncoding $true, $false
                return
            }
            #endregion

            #region Check if Little Endian
            # check if little endian Unicode next - odd-numbered index bytes will be 0)
            $ZeroCount = 0
            for ($i = 1; $i -lt $ByteCount; $i += 2) {
                if ($Content[$i] -eq 0) { $ZeroCount++ }
                if ($Content[$i] -gt 127) { $NonAsciiFound = $true }
            }
            if (($ZeroCount / ($ByteCount / 2)) -ge $PercentageMatchUnicode) {
                # create little-endian Unicode with no BOM
                New-Object -TypeName System.Text.UnicodeEncoding $false, $false
                return
            }
            #endregion

            #region Check for XML document encoding: <?xml ... encoding="<name>" ?>
            try {
                $XmlReaderSettings = New-Object -TypeName System.Xml.XmlReaderSettings
                $XmlReaderSettings.ConformanceLevel = 'Fragment'
                $XmlReader = [System.Xml.XmlReader]::Create(([System.IO.Path]::GetFullPath($Path)), $XmlReaderSettings)
                $XmlReader.Read() | Out-Null
                if ($XmlReader.NodeType -match 'xml') {
                    [System.Text.Encoding]::GetEncoding(($XmlReader.GetAttribute("encoding")))
                    return
                }
            }
            catch {
                # nop
            }
            finally {
                $XmlReader.Close()
            }
            #endregion

            #region Doesn't appear to be Unicode; either UTF8 or ASCII
            # OK, at this point, it's not a Unicode based on our percentage rules
            # if not Unicode but non-ASCII character found, call it UTF8 (no BOM, alas)
            if ($NonAsciiFound -eq $true) {
                New-Object -TypeName System.Text.UTF8Encoding $UTFBOM
                return
            }
            else {
                # if made it this far, we are calling it ASCII
                New-Object -TypeName System.Text.AsciiEncoding
                return
            }
            #endregion
            #endregion
        }
    }

    function Invoke-MSWebXmlTransform {
        [CmdletBinding(SupportsShouldProcess = $true, ConfirmImpact = 'Medium')]
        param (
            [Parameter(Mandatory = $true, ValueFromPipeline = $True, Position = 0)]
            [string[]] $Path,
            [Parameter(Mandatory = $false)]
            [string] $Xdt,
            [Parameter(Mandatory = $false)]
            [string] $Destination,
            [Parameter(Mandatory = $false)]
            [string] $MSWebXmlTransform
        )
        begin {
            DATA MsgText {
                ConvertFrom-StringData -StringData @'
                cmdlet_performing_operation = {0}Performing the operation "{1}" on target "{2}".
                cmdlet_should_process = Path: {0} Xdt: {1}{2}
                cmdlet_should_process_destination = Destination: {0}
                error_file_not_found = File "{0}" not found{1}.
                error_xmltransform_failed = Process "{0}" was unable to apply transformation{1}.
'@
            }
            Import-LocalizedData -BindingVariable 'MsgText' -FileName 'Messages.psd1' -ErrorAction 'Ignore'

            function Resolve-PathWrapper {
                param ([string] $Path)
                if (Test-Path -LiteralPath $Path) { return (Resolve-Path -LiteralPath $Path) }

                if ($Path -match '^(?<drive>[A-Z]:)?\.') {
                    $Drive = @{ }
                    if ($matches['Drive']) {
                        $Drive, $Path = (@{'PSDrive' = ($matches['Drive'].SubString(0, 1)) }, $Path.SubString(2))
                    }
                    $Path = Join-Path -Path (Get-Location -PSProvider 'FileSystem' @Drive).Path -ChildPath $Path
                }
                return ([System.IO.Path]::GetFullPath($Path))
            }

            $ErrorAction = $ErrorActionPreference
            $Verbose, $WhatIf, $Debug = ([bool] ($VerbosePreference -ne 'SilentlyContinue'), [bool] $WhatIfPreference.IsPresent, [bool] ($DebugPreference -ne 'SilentlyContinue'))

            if (!$MSWebXmlTransform -or !(Test-Path -Path $MSWebXmlTransform -PathType 'Leaf')) {
                $MSWebXmlTransform = Resolve-Path -Path (Join-Path $(if (${env:ProgramFiles(x86)}) { ${env:ProgramFiles(x86)} } else { ${env:ProgramFiles} }) -ChildPath 'MSBuild\Microsoft\VisualStudio\v*\Web\Microsoft.Web.XmlTransform.dll') -ErrorAction 'SilentlyContinue'
                if (!$MSWebXmlTransform -or !(Test-Path -Path $MSWebXmlTransform -PathType 'Leaf')) {
                    Write-Error -Message ($MsgText.error_file_not_found -F 'Microsoft.Web.XmlTransform.dll', $(if ($MSWebXmlTransform) { (' [{0}]' -F $MSWebXmlTransform) } else { '' })) -ErrorAction Stop
                }

            }

            $Xdt, $XdtExtensionPrefix = $(if ($Xdt) { if ($Xdt -match '^\*\.(?<name>.+)\.\*$') { ('', ('.' + $matches["name"])) } else { ((Resolve-PathWrapper -Path $Xdt), '') } } else { ('', '.xdt') })
            $Destination, $DestinationIsPath = $(if ($Destination) { ((Resolve-PathWrapper -Path $Destination), (Test-Path -Path $Destination -PathType 'Container')) } else { '', $false })

            Add-Type -Path $MSWebXmlTransform
        }
        process {
            foreach ($MyPath in $Path) {
                $MyPath = Resolve-PathWrapper -Path $MyPath

                $MyXdt = $(if ($Xdt) { $Xdt } else { ([System.IO.Path]::ChangeExtension($MyPath, ($XdtExtensionPrefix + [System.IO.Path]::GetExtension($MyPath)))) })
                $MyDestination = $(if (!$Destination) { $MyPath } else { if ($DestinationIsPath) { (Join-Path -Path $Destination -ChildPath (Split-Path -Path $MyPath -Leaf)) } else { $Destination } })

                if (!($psCmdlet.ShouldProcess(($MsgText.cmdlet_should_process -F $MyPath, (Split-Path -Path $MyXdt -Leaf), $(if ($MyPath -eq $MyDestination) { '' } else { ' ' + ($MsgText.cmdlet_should_process_destination -F $MyDestination) }))))) { continue }

                if (!$MyPath -or !(Test-Path -Path $MyPath -PathType 'Leaf')) {
                    Write-Error -Message ($MsgText.error_file_not_found -F $MyPath, '') -ErrorAction $ErrorAction
                    continue
                }
                if (!$MyXdt -or !(Test-Path -Path $MyXdt -PathType 'Leaf')) {
                    Write-Error -Message ($MsgText.error_file_not_found -F $MyXdt, '') -ErrorAction $ErrorAction
                    continue
                }

                try {
                    $Doc = New-Object -TypeName 'Microsoft.Web.XmlTransform.XmlTransformableDocument'
                    $Doc.PreserveWhiteSpace = $true
                    # Write-Host ("Loading XML: {0} [{1}]" -F $MyPath, $MyXdt)
                    $Doc.Load($MyPath)
                    $Trn = New-Object -TypeName 'Microsoft.Web.XmlTransform.XmlTransformation' -ArgumentList $MyXdt
                    if ($Trn.Apply($Doc)) {
                        # Write-Host ("-- transformed: {0}" -F $MyDestination)
                        $Doc.Save($MyDestination)
                    }
                    else {
                        Write-Error -Message ($MsgText.error_xmltransform_failed -F 'Microsoft.Web.XmlTransform.dll', '') -ErrorAction Stop
                    }
                }
                catch {
                    Write-Error -Message ($MsgText.error_xmltransform_failed -F 'Microsoft.Web.XmlTransform.dll', (' [{0}]' -F $_.Exception.Message)) -ErrorAction Stop
                }
                finally {
                    if ($Trn -ne $null) { $Trn.Dispose() }
                    if ($Doc -ne $null) { $Doc.Dispose() }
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
            if ((-not [System.String]::IsNullOrEmpty($env:Agent_TempDirectory)) -and (Test-Path -Path $env:Agent_TempDirectory -PathType Container)) {
                $AgentTempPath = Join-Path -Path $env:Agent_TempDirectory -ChildPath (Split-Path -Path $Path -Leaf)
                if (-not (Test-Path -Path $AgentTempPath)) {
                    $Path = $AgentTempPath
                }
            }
            Write-Output (New-Item -Path $Path -ItemType Directory -ErrorAction Stop).FullName
        }
    }

    Add-Type -Assembly 'System.IO.Compression'
    Add-Type -Assembly 'System.IO.Compression.FileSystem'

    $MSDeployExec = Join-Path -Path $env:ProgramFiles -ChildPath 'IIS\Microsoft Web Deploy V3\msdeploy.exe'
    if (-not (Test-Path -Path $MSDeployExec -PathType Leaf)) {
        Write-Error -Message ('File "{0}" not found.' -F $MSDeployExec) -ErrorAction Stop
    }

    $MSWebXmlTransformFile = Join-Path -Path $PSScriptRoot -ChildPath 'Microsoft.Web.XmlTransform.dll'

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
        if ($PSCmdlet.ParameterSetName -eq 'bld') {
            $DestinationFile = Join-Path -Path $Path -ChildPath ($PackageFileName -replace ('\.scwdp\.zip$', '-custom.scwdp.zip'))
        }
        if ($PSCmdlet.ParameterSetName -eq 'upd') {
            $DestinationFile = Join-Path -Path $Path -ChildPath ($PackageFileName -replace ('-custom\.scwdp\.zip$', '-deploy.scwdp.zip'))
        }
    }
    if (-not [System.IO.Path]::IsPathRooted($DestinationFile)) {
        $DestinationFile = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($DestinationFile)
    }
    $DestinationFileName = Split-Path -Path $DestinationFile -Leaf
    $DestinationPath = Split-Path -Path $DestinationFile -Parent

    $Topologies = ('xm1-cd', 'xm1-cm', 'xp0-single', 'xp0-xconnect', 'xp1-cdy', 'xp1-cmt', 'xp1-prc', 'xp1-rep', 'xp1-xcc', 'xp1-xcr', 'xp1-xcs', 'xp1-mao', 'xp1-mar', 'ids')
    if (($PSCmdlet.ParameterSetName -eq 'upd') -and ($Topologies -notcontains $Topology)) {
        Write-Error -Message ('Topology "{0}" is invalid [{1}].' -F $Topology, ($Topologies -join '|')) -ErrorAction Stop
    }

    $DestinationParamsFile = Join-Path -Path $DestinationPath -ChildPath 'SetParameters.xml'
    if ($PSCmdlet.ParameterSetName -eq 'upd') {
        if ([System.String]::IsNullOrEmpty($PackageParamsFile)) {
            $PackageParamsFile = Join-Path -Path (Split-Path -Path $PackageFile -Parent) -ChildPath 'SetParameters.xml'
        }
        if (-not (Test-Path -Path $PackageParamsFile -PathType Leaf)) {
            Write-Error -Message ('File "{0}" not found.' -F $PackageParamsFile) -ErrorAction Stop
        }
    }

    # Sitecore product parameters.xml parameter names - default values or temporary values used in initial package to package sync
    $DefaultValues = @{'DefaultValue'              = 'tmpvalue';
        'Application Path'                         = 'Default Web Site/Content';
        'Core Connection String'                   = 'user id=user;password=password;Data Source=(server);Database=Sitecore_Core';
        'Master Connection String'                 = 'user id=user;password=password;Data Source=(server);Database=Sitecore_Master';
        'Web Connection String'                    = 'user id=user;password=password;Data Source=(server);Database=Sitecore_Web';
        'Cloud Search Connection String'           = 'serviceUrl=https://(server).search.windows.net;apiVersion=2016-09-01;apiKey=apikey';
        'Redis Connection String'                  = '(server).redis.cache.windows.net:6380,password=password,ssl=True,abortConnect=False,connectTimeout=30000';
        'Application Insights Instrumentation Key' = 'instrumentationkey';
        'Application Insights Role'                = 'Single';
        'License Xml'                              = 'LicenseContent';
        'IP Security Client IP'                    = '0.0.0.0';
        'IP Security Client IP Mask'               = '0.0.0.0';
        'KeepAlive Url'                            = '/sitecore/service/keepalive.aspx';
        'AllowedCorsOrigins'                       = 'PlaceholderForClientOriginsGroup';
        'AllowedBerkeleyCorsOrigins'               = 'PlaceholderForClientOriginsGroup2';
        'ClientSecret'                             = 'PlaceholderForClientSecret';
        'Security Connection String'               = 'PlaceholderForConnectionString';
        'PasswordRecoveryUrl'                      = 'PlaceholderForPasswordRecoveryUrl';
        'CertificateThumbprint'                    = 'PlaceholderForCertificateThumbprint';
        'CertificateStoreLocation'                 = 'PlaceholderForCertificateStoreLocation';
        'CertificateStoreName'                     = 'PlaceholderForCertificateStoreName'
    }

    $TempPath = New-TempFolder
}
process {
    if (Test-Path -Path $DestinationPath) {
        if (Test-Path -Path $DestinationPath -PathType Leaf) {
            Write-Error -Message ('{0}, path not found [file exists]' -F $DestinationPath) -ErrorAction Stop
        }
    }
    else {
        New-Item -Path $DestinationPath -ItemType Directory -ErrorAction Stop | Out-Null
    }

    if ($PSCmdlet.ParameterSetName -eq 'bld') {
        $ErrorFound = $false
        $Zip = [IO.Compression.ZipFile]::OpenRead($PackageFile)

        # baseline: verify that the package match saved baseline files
        if (-not $NoBaselineCheck) {
            $BasePath = Join-Path -Path $Path -ChildPath 'build\baseline'
            Write-Host ('Validating "{0}" package file with baseline folder structure "{1}" ...' -F $PackageFileName, $BasePath)
            [System.Collections.ArrayList] $BaseFiles = Get-ChildItem -Path $BasePath -Recurse -File
            $ZipEntries = $Zip.Entries | Where-Object { $_.Name }
            for ($i = 0; $i -lt $ZipEntries.Count; $i++) {
                $ZipEntry = $ZipEntries[$i]
                Write-Progress -Activity ('Package: {0}' -F $PackageFile) -Status $ZipEntry.FullName -PercentComplete ((($i + 1) / $ZipEntries.Count) * 100)
                $Name = Join-Path -Path $BasePath -ChildPath $ZipEntry.FullName
                if ($null -ne ($BaseFile = $BaseFiles | Where-Object { $_.FullName -eq $Name })) {
                    if ($BaseFile.Length -gt 0) {
                        # extract zip file and compare hashes
                        $ExtractedFile = Join-Path -Path $TempPath -ChildPath $ZipEntry.Name
                        [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $ExtractedFile, $true)
                        if (($BaseFileHash = (Get-FileHash -Path $BaseFile.FullName).Hash) -ne ($ZipFileHash = (Get-FileHash -Path $ExtractedFile).Hash)) {
                            $SrcFile, $DstFile = (Get-Item -Path $BaseFile.FullName), (Get-Item -Path $ExtractedFile)
                            if (('.dll') -contains $SrcFile.Extension) {
                                if ($SrcFile.VersionInfo.FileVersion -ne $DstFile.VersionInfo.FileVersion) {
                                    Write-Error -Message ('Files do not match (version): {0} [{1} ({3})| {2} ({4})]' -F $ZipEntry.FullName, $ZipFileHash, $BaseFileHash, $DstFile.VersionInfo.FileVersion, $SrcFile.VersionInfo.FileVersion) -ErrorAction Continue
                                    $ErrorFound = $true
                                }
                            }
                            elseif (('.xml', '.config', '.asax') -contains $SrcFile.Extension) {
                                if ($null -ne (Compare-Object -ReferenceObject (Get-Content -Path $SrcFile.FullName) -DifferenceObject (Get-Content -Path $DstFile.FullName))) {
                                    Write-Error -Message ('Files do not match (content): {0} [{1} | {2}]' -F $ZipEntry.FullName, $ZipFileHash, $BaseFileHash) -ErrorAction Continue
                                    $ErrorFound = $true
                                }
                            }
                            else {
                                Write-Error -Message ('Files do not match (hash): {0} [{1} | {2}]' -F $ZipEntry.FullName, $ZipFileHash, $BaseFileHash) -ErrorAction Continue
                                $ErrorFound = $true
                            }
                        }
                        Remove-Item -Path $ExtractedFile -Force:$true -Confirm:$false
                    }
                    $BaseFiles.Remove($BaseFile)
                }
                else {
                    Write-Error -Message ('New file in package: {0}' -F $ZipEntry.FullName) -ErrorAction Continue
                    $ErrorFound = $true
                }
            }
            foreach ($BaseFile in $BaseFiles) {
                Write-Error -Message ('File no longer exists in package: {0}' -F ($BaseFile.FullName.SubString($BasePath.Length) -replace ('\\', '/'))) -ErrorAction Continue
            }

            if ($ErrorFound -or $BaseFiles.Count -gt 0) {
                $Zip.Dispose()
                Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
                Write-Error -Message ('Package file "{0}" does not meet expected baseline file list.' -F $PackageFile) -ErrorAction Stop
            }
        }

        Write-Host ('Generating "{0}" package file ...' -F $DestinationFileName)
        $Params = ''
        $DeclareParamFile = Join-Path -Path $TempPath -ChildPath 'parameters.xml'

        # msdeploy: include entries from parameters.xml (extracted from package)
        if ($null -eq ($ZipEntry = $Zip.Entries | Where-Object { $_.FullName -eq 'parameters.xml' })) {
            Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F 'parameters.xml', $PackageFile) -ErrorAction Stop
        }
        [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $DeclareParamFile, $true)
        [xml]$ParamContent = Get-Content -Path $DeclareParamFile
        if ($null -eq ($ParamContent.parameters.parameter | Where-Object { $_.Name -eq 'IIS Web Application Name' })) {
            # [required for VSTS 'Azure App Service Deploy' task]
            $Params += ' -declareParam:name="IIS Web Application Name",kind=ProviderPath,scope=iisApp,match=Website,description="Full site path where you would like to install your application (i.e., Default Web Site/Content)",defaultValue="Default Web Site/Content",tags="iisapp"'
        }
        foreach ($ParamName in $ParamContent.parameters.parameter.name) {
            if ((-not $UseDefaultValue) -and ($DefaultValues.ContainsKey($ParamName) -and (-not [System.String]::IsNullOrEmpty($DefaultValues[$ParamName])))) {
                $Params += (' -setParam:"{0}"="{1}"' -F $paramname, $DefaultValues[$ParamName])
            }
            else {
                $Params += (' -setParam:"{0}"="{1}"' -F $paramname, $DefaultValues['DefaultValue'])
            }
        }

        # msdeploy: exclude SQL based objects [required for VSTS 'Azure App Service Deploy' task]
        if ($NoDbSql) {
            $Params += ' -skip:objectName=dbFullSql -skip:objectName=dbDacFx'
        }

        # msdeploy: remove files coming from source package
        $RemoveFile = Join-Path -Path $Path -ChildPath 'build\Remove-File.txt'
        if (Test-Path -Path $RemoveFile -PathType Leaf) {
            $Items = Get-Content -Path $RemoveFile
            foreach ($Item in $Items) {
                if ((-not ([System.String]::IsNullOrEmpty($Item) -or ($Item.Trim() -match '^#'))) -and ($Item.Trim() -match '^(?<FileSpec>[^\|]+)\|?(?<NewName>.+)?')) {
                    $FileSpec, $NewName = $matches['FileSpec'].Trim(), ('' + $matches['NewName']).Trim()
                    if (([System.String]::IsNullOrEmpty($FileSpec)) -or (-not [System.String]::IsNullOrEmpty($NewName))) { continue }
                    $SkipObjectType = 'filePath'
                    if ($FileSpec -match '\\\*(\.\*)$') {
                        $ZipRegEx = ('^{0}/[^/]*$' -F [regex]::Escape(($FileSpec -replace ('\\\*(\.\*)$', '') -replace ('\\', '/'))))
                        $SkipRegEx = $ZipRegEx -replace ('^\^Content/', '^') -replace ('/', '\\')
                    }
                    else {
                        $ZipRegEx = ('^{0}/$' -F [regex]::Escape(($FileSpec -replace ('\\+$', '') -replace ('\\', '/'))))
                        if ($Zip.Entries | Where-Object { ($_.FullName -match $ZipRegEx) }) {
                            $ZipRegEx = ('^{0}/.*$' -F [regex]::Escape(($FileSpec -replace ('\\+$', '') -replace ('\\', '/'))))
                            $SkipRegEx = $ZipRegEx -replace ('/\.\*\$$', '') -replace ('^\^Content/', '^') -replace ('/', '\\')
                            $SkipObjectType = 'dirPath'
                        }
                        else {
                            if ((Split-Path -Path $FileSpec -Leaf) -match '\*|\?') {
                                $ZipRegEx = ('^{0}$' -F ([regex]::Escape(($FileSpec -replace ('\\+$', '') -replace ('\\', '/'))) -replace ('\\\*', '.+') -replace ('\\\?', '.')))
                                $SkipRegEx = $ZipRegEx -replace ('^\^Content/', '^') -replace ('/', '\\')
                            }
                            else {
                                $ZipRegEx = ('^{0}$' -F [regex]::Escape(($FileSpec -replace ('\\+$', '') -replace ('\\', '/'))))
                                $SkipRegEx = $ZipRegEx -replace ('^\^Content/', '^') -replace ('/', '\\')
                            }
                        }
                    }
                    $NoZipEntry = ($null -eq ($Zip.Entries | Where-Object { ($_.FullName -match $ZipRegEx) }))
                    if ($NoZipEntry) {
                        Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F $FileSpec, $PackageFile) -ErrorAction Continue
                        $ErrorFound = $true
                        continue
                    }
                    $Params += (' -skip:objectName={0},absolutePath="{1}"' -F $SkipObjectType, $SkipRegEx)
                }
            }
        }

        if ($ErrorFound) {
            $Zip.Dispose()
            Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
            Write-Error -Message ('Package file "{0}" does not contain expected files [to remove].' -F $PackageFileName) -ErrorAction Stop
        }

        # msdeploy: rename files coming from source package
        # CONCERN: 'match' attribute only appears to work upon filename and not filespec
        $RenameFile = Join-Path -Path $Path -ChildPath 'build\Rename-File.txt'
        if (Test-Path -Path $RenameFile -PathType Leaf) {
            $Items = Get-Content -Path $RenameFile
            foreach ($Item in $Items) {
                if ((-not ([System.String]::IsNullOrEmpty($Item) -or ($Item.Trim() -match '^#'))) -and ($Item.Trim() -match '^(?<FileSpec>[^\|]+)\|?(?<NewName>.+)?')) {
                    $FileSpec, $NewName = $matches['FileSpec'].Trim(), ('' + $matches['NewName']).Trim()
                    if (([System.String]::IsNullOrEmpty($FileSpec)) -or ([System.String]::IsNullOrEmpty($NewName))) { continue }
                    $ZipRegEx = ('^{0}$' -F [regex]::Escape(($FileSpec -replace ('\\', '/'))))
                    $ReplaceRegEx = [regex]::Escape((Split-Path -Path $FileSpec -Leaf))
                    $NoZipEntry = ($null -eq ($Zip.Entries | Where-Object { ($_.FullName -match $ZipRegEx) }))
                    if ($NoZipEntry) {
                        Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F $FileSpec, $PackageFile) -ErrorAction Continue
                        $ErrorFound = $true
                    }
                    $Params += (' -replace:objectName=filePath,scopeAttributeName=path,match="{0}",replace="{1}"' -F $ReplaceRegEx, $NewName)
                }
            }
        }

        $Zip.Dispose()

        if ($ErrorFound) {
            Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
            Write-Error -Message ('Package file "{0}" does not contain expected files [to rename].' -F $PackageFileName) -ErrorAction Stop
        }

        if ($Verbose) {
            $Params += ' -verbose'
        }

        # Write-Host ('& "$MSDeploy" --% -verb:sync -source:package="{0}" -dest:package="{1}" -declareParamFile="{2}"{3}' -F $PackageFile, $DestinationFile, $DeclareParamFile, $Params)
        [System.Collections.ArrayList] $LogMessages = Invoke-Expression ('& "$MSDeployExec" --% -verb:sync -source:package="{0}" -dest:package="{1}" -declareParamFile="{2}"{3}' -F $PackageFile, $DestinationFile, $DeclareParamFile, $Params)
        $ErrorFound = ($LastExitCode -ne 0) -or (-not (Test-Path -Path $DestinationFile -PathType Leaf))

        Remove-Item -Path $DeclareParamFile -Force:$true -Confirm:$false

        if ($ErrorFound) {
            Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
            Write-Output $LogMessages
            Write-Error -Message ('MSDeploy failed to create "{0}" custom package.' -F $DestinationFileName) -ErrorAction Stop
        }

        # msdeploy (custom): setparameters.xml
        $PackageParamsFile = Join-Path -Path $Path -ChildPath 'transforms\#webdeploy\SetParameters.xml'
        if (Test-Path -Path $PackageParamsFile -PathType Leaf) {
            Copy-Item -Path $PackageParamsFile -Destination $DestinationParamsFile -Force:$true -Confirm:$false
        }

        # NOTE: appending custom output log messages to MSDeploy
        if ($LogMessages.Count -gt 0) {
            $LogMessagesLast = $LogMessages[$LogMessages.Count - 1]
            $LogMessages.RemoveAt($LogMessages.Count - 1)
        }

        $ErrorFound = $false
        $Zip = [System.IO.Compression.ZipFile]::Open($DestinationFile, [IO.Compression.ZipArchiveMode]::Update)

        # msdeploy (custom): add override files to target package
        $OverridesPath = Join-Path -Path $Path -ChildPath 'src-overrides'
        (Get-ChildItem -Path $OverridesPath -Recurse:$true -File:$true) | ForEach-Object {
            $SrcFile = $_.FullName
            $ZipFile = $SrcFile.SubString($OverridesPath.Length + 1) -replace ('\\', '/')
            if ((-not $NoDbSql) -or ($NoDbSql -and ($ZipFile -match '^Content/Website/'))) {
                if ($null -ne ($ZipEntry = $Zip.Entries | Where-Object { $_.FullName -match ('^{0}$' -F [regex]::Escape($ZipFile)) })) {
                    $ZipEntry.Delete()
                }
                else {
                    $ZipDir = ((Split-Path -Path $ZipFile -Parent) -replace ('\\', '/')) + '/'
                    if ($null -eq ($Zip.Entries | Where-Object { $_.FullName -match ('^{0}$' -F [regex]::Escape($ZipDir)) })) {
                        $ZipDir = ''
                        (Split-Path -Path $ZipFile -Parent).Split('\', [System.StringSplitOptions]::RemoveEmptyEntries) | ForEach-Object {
                            $ZipDir += $_ + '/'
                            if (($ZipDir -match '^Content/Website/') -and ($null -eq ($Zip.Entries | Where-Object { $_.FullName -match ('^{0}$' -F [regex]::Escape($ZipDir)) }))) {
                                $LogMessages += ("Info: adding child dirPath ({0}." -F ($ZipDir -replace ('^Content/', '')))
                                $Zip.CreateEntry($ZipDir, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
                            }
                        }
                    }
                }
                $LogMessages += ("Info: adding child filePath ({0})." -F ($ZipFile -replace ('^Content/', '')))
                [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($Zip, $SrcFile, $ZipFile, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
            }
        }

        # msdeploy (custom): transform files in target package
        $TransformFile = Join-Path -Path $Path -ChildPath 'build\Transform-File.txt'
        if (Test-Path -Path $TransformFile -PathType Leaf) {
            $Items = Get-Content -Path $TransformFile
            foreach ($Item in $Items) {
                if ((-not ([System.String]::IsNullOrEmpty($Item) -or ($Item.Trim() -match '^#'))) -and ($Item.Trim() -match '^(?<FileSpec>[^\|]+)\|?(?<XDTName>.+)?')) {
                    $FileSpec, $XDTName = $matches['FileSpec'].Trim(), ('' + $matches['XDTName']).Trim()
                    if (([System.String]::IsNullOrEmpty($FileSpec)) -or ([System.String]::IsNullOrEmpty($XDTName))) { continue }
                    $ZipFile = $FileSpec -replace ('\\', '/')
                    $NoZipEntry = ($null -eq ($ZipEntry = $Zip.Entries | Where-Object { $_.FullName -match ('^{0}$' -F [regex]::Escape($ZipFile)) }))
                    if ($NoZipEntry) {
                        Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F $FileSpec, $PackageFile) -ErrorAction Continue
                        $ErrorFound = $true
                        continue
                    }
                    $XDTFile = Join-Path -Path $Path -ChildPath $XDTName
                    if (-not (Test-Path -Path $XDTFile -PathType Leaf)) {
                        Write-Error -Message ('{0}, file not found' -F $XDTFile) -ErrorAction Continue
                        $ErrorFound = $true
                        continue
                    }
                    $ExtractedFile = Join-Path -Path $TempPath -ChildPath $ZipEntry.Name
                    $ExtractedOriginalFile = $ExtractedFile + '.tmp'
                    [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $ExtractedFile, $true)
                    # take a backup for checksum comparison
                    Copy-Item $ExtractedFile -Destination $ExtractedOriginalFile -Force:$true -Confirm:$false
                    # parameters.xml : xml header fix
                    if ($ZipFile -eq 'parameters.xml') {
                        $ParameterFile = Get-Content -Path $ExtractedFile
                        if (-not ($ParameterFile -match '^<\?xml.+\?>')) {
                            ('<?xml version="1.0" encoding="utf-8"?>', $ParameterFile) | Out-File -FilePath $ExtractedFile -Encoding 'UTF8' -Force
                        }
                    }
                    # transform extracted file
                    try {
                        Invoke-MSWebXmlTransform -Path $ExtractedFile -Xdt $XDTFile -MSWebXmlTransform $MSWebXmlTransformFile -Verbose:$Verbose
                    }
                    catch {
                        $ErrorFound = $true
                        Write-Error -Message $_.Exception.Message -ErrorAction Continue
                    }
                    if ((Get-FileHash -Path $ExtractedFile).Hash -eq (Get-FileHash -Path $ExtractedOriginalFile).Hash) {
                        Write-Warning -Message ('File "{0}" not transformed [{1}].' -F $FileSpec, $XDTName)
                    }
                    else {
                        $LogMessages += ("Info: updating child filePath ({0})." -F ($ZipFile -replace ('^Content/', '')))
                        $ZipEntry.Delete()
                        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($Zip, $ExtractedFile, $ZipFile, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
                    }
                    Remove-Item -Path $ExtractedFile -Force:$true -Confirm:$false
                    Remove-Item -Path $ExtractedOriginalFile -Force:$true -Confirm:$false
                }
            }
        }

        $Zip.Dispose()

        Write-Output ($LogMessages, $LogMessagesLast)

        if ($ErrorFound) {
            Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
            Write-Error -Message ('Custom Package file "{0}" does not contain expected files [to transform].' -F $DestinationFileName) -ErrorAction Stop
        }
    }

    if ($PSCmdlet.ParameterSetName -eq 'upd') {

        [System.Collections.ArrayList] $LogMessages = @()

        if ($AddBuildArtifacts) {
            $BuildArtifactsPath = Join-Path -Path $Path -ChildPath 'wwwroot'
            $BuildArtifactsFiles = Get-ChildItem -Path $BuildArtifactsPath -Recurse:$true -File:$true

            # msdeploy: remove files coming from build artifacts
            $RemoveFileRegEx = @()
            $RemoveFile = Join-Path -Path $Path -ChildPath ('deploy\build\' + $Topology + '\Remove-File.txt')
            if (Test-Path -Path $RemoveFile -PathType Leaf) {
                $Items = Get-Content -Path $RemoveFile
                foreach ($Item in $Items) {
                    if ((-not ([System.String]::IsNullOrEmpty($Item) -or ($Item.Trim() -match '^#'))) -and ($Item.Trim() -match '^(?<FileSpec>[^\|]+)\|?(?<NewName>.+)?')) {
                        $FileSpec, $NewName = $matches['FileSpec'].Trim(), ('' + $matches['NewName']).Trim()
                        if (([System.String]::IsNullOrEmpty($FileSpec)) -or (-not [System.String]::IsNullOrEmpty($NewName))) { continue }

                        $File = Join-Path -Path $BuildArtifactsPath -ChildPath ($FileSpec -replace ('^Content\\Website\\', ''))
                        if ($FileSpec -match '\\\*(\.\*)?$') {
                            $FileRegEx = ('^{0}\\[^\\]+$' -F [regex]::Escape(($File -replace ('\\\*(\.\*)?$', ''))))
                        }
                        else {
                            $FileRegEx = ('^{0}$' -F [regex]::Escape($File))
                            if ($null -eq ($BuildArtifactsFiles | Where-Object { ($_.FullName -match $FileRegEx) })) {
                                if ((Split-Path -Path $FileSpec -Leaf) -match '\*|\?') {
                                    $FileRegEx = ('^{0}$' -F ([regex]::Escape($File) -replace ('\\\*', '.+') -replace ('\\\?', '.')))
                                }
                                else {
                                    $FileRegEx = ('^{0}\\.+$' -F [regex]::Escape($File))
                                }
                            }
                        }
                        $NoFile = ($null -eq ($BuildArtifactsFiles | Where-Object { ($_.FullName -match $FileRegEx) }))
                        if ($NoFile) {
                            Write-Error -Message ('{0}, file not found [in build artifacts]' -F $FileSpec) -ErrorAction Continue
                            $ErrorFound = $true
                            continue
                        }
                        $RemoveFileRegEx += $FileRegEx
                    }
                }
            }

            if ($ErrorFound) {
                Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
                Write-Error -Message ('Path "{0}" does not contain expected files [to remove].' -F $BuildArtifactsPath) -ErrorAction Stop
            }

            # msdeploy (deploy): rename files coming from build artifacts
            $RenameFiles = @{ }
            $RenameFile = Join-Path -Path $Path -ChildPath ('deploy\build\' + $Topology + '\Rename-File.txt')
            if (Test-Path -Path $RenameFile -PathType Leaf) {
                $Items = Get-Content -Path $RenameFile
                foreach ($Item in $Items) {
                    if ((-not ([System.String]::IsNullOrEmpty($Item) -or ($Item.Trim() -match '^#'))) -and ($Item.Trim() -match '^(?<FileSpec>[^\|]+)\|?(?<NewName>.+)?')) {
                        $FileSpec, $NewName = $matches['FileSpec'].Trim(), ('' + $matches['NewName']).Trim()
                        if (([System.String]::IsNullOrEmpty($FileSpec)) -or ([System.String]::IsNullOrEmpty($NewName))) { continue }

                        $File = Join-Path -Path $BuildArtifactsPath -ChildPath ($FileSpec -replace ('^Content\\Website\\', ''))
                        $NoFile = ($null -eq ($BuildArtifactsFiles | Where-Object { ($_.FullName -eq $File) }))
                        if ($NoFile) {
                            Write-Error -Message ('{0}, file not found [in build artifacts]' -F $FileSpec) -ErrorAction Continue
                            $ErrorFound = $true
                            continue
                        }
                        $RenameFiles.Add(($FileSpec -replace ('\\', '/')), $NewName) | Out-Null
                    }
                }
            }

            if ($ErrorFound) {
                Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
                Write-Error -Message ('Path "{0}" does not contain expected files [to rename].' -F $BuildArtifactsPath) -ErrorAction Stop
            }
        }

        if ($PackageFile -ne $DestinationFile) {
            Copy-Item -Path $PackageFile -Destination $DestinationFile -Force:$true -Confirm:$false
        }
        if ($PackageParamsFile -ne $DestinationParamsFile) {
            Copy-Item -Path $PackageParamsFile -Destination $DestinationParamsFile -Force:$true -Confirm:$false
        }

        # msdeploy (deploy): add build artifacts to target package
        $Zip = [System.IO.Compression.ZipFile]::Open($DestinationFile, [IO.Compression.ZipArchiveMode]::Update)

        if ($AddBuildArtifacts) {
            $ZipFilesFullName = $Zip.Entries.FullName | Where-Object { $_ -notmatch '/$' }
            $ZipFoldersFullName = $Zip.Entries.FullName | Where-Object { $_ -match '/$' }
            for ($i = 0; $i -lt $BuildArtifactsFiles.Count; $i++) {
                $SrcFile = $BuildArtifactsFiles[$i].FullName
                $ZipFile = (Join-Path -Path 'Content\Website' -ChildPath $SrcFile.SubString($BuildArtifactsPath.Length)) -replace ('\\', '/')

                Write-Progress -Activity ('Package: {0}' -F $DestinationFileName) -Status $ZipFile -PercentComplete ((($i + 1) / $BuildArtifactsFiles.Count) * 100)

                # msdeploy (deploy): remove files coming from build artifacts
                $IsExcluded = $false
                foreach ($FileRegEx in  $RemoveFileRegEx) {
                    if ($BuildArtifactsFiles[$i].FullName -match $FileRegEx) {
                        $IsExcluded = $true
                        break
                    }
                }
                if ($IsExcluded) { continue }

                # msdeploy (deploy): rename files coming from build artifacts
                if ($RenameFiles.ContainsKey($ZipFile)) {
                    $ZipFile = (Join-Path -Path (Split-Path -Path $ZipFile -Parent) -ChildPath $RenameFiles[$ZipFile]) -replace ('\\', '/')
                }
                $NoZipEntry = -not ($ZipFilesFullName -contains $ZipFile)
                if ($NoZipEntry) {
                    $ZipDir = ((Split-Path -Path $ZipFile -Parent) -replace ('\\', '/')) + '/'
                    if (-not ($ZipFoldersFullName -contains $ZipDir)) {
                        $ZipDir = ''
                        (Split-Path -Path $ZipFile -Parent).Split('\', [System.StringSplitOptions]::RemoveEmptyEntries) | ForEach-Object {
                            $ZipDir += $_ + '/'
                            if (($ZipDir -match '^Content/Website/') -and (-not ($ZipFoldersFullName -contains $ZipDir))) {
                                $LogMessages += ("Info: adding child dirPath ({0})." -F ($ZipDir -replace ('^Content/', '')))
                                $Zip.CreateEntry($ZipDir, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
                                $ZipFoldersFullName += $ZipDir
                            }
                        }
                    }
                    $LogMessages += ("Info: {1} child filePath ({0})." -F ($ZipFile -replace ('^Content/', '')), $(if ($NoZipEntry) { 'adding' } else { 'updating' }))
                    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($Zip, $SrcFile, $ZipFile, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
                    $ZipFilesFullName += $ZipFile
                }
                else {
                    # CRLF Vs LF
                    $ZipEntry = $Zip.Entries | Where-Object { $_.FullName -eq $ZipFile }
                    $ExtractedFile = Join-Path -Path $TempPath -ChildPath $ZipEntry.Name
                    [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $ExtractedFile, $true)
                    if ((Get-FileHash -Path $SrcFile).Hash -ne (Get-FileHash -Path $ExtractedFile).Hash) {
                        $SrcFile, $DstFile = (Get-Item -Path $SrcFile), (Get-Item -Path $ExtractedFile)
                        if (('.dll') -contains $SrcFile.Extension) {
                            if ($SrcFile.VersionInfo.FileVersion -ne $DstFile.VersionInfo.FileVersion) {
                                Write-Warning -Message (('Excluding "{0}" as already part of Sitecore package (file version check) ' + "`n-- [{1}]`n-- [{2}].") -F $ZipEntry.Name, $SrcFile.FullName, $ZipFile)
                            }
                        }
                        elseif (('.xml', '.config', '.asax') -contains $SrcFile.Extension) {
                            if ($null -ne (Compare-Object -ReferenceObject (Get-Content -Path $SrcFile.FullName) -DifferenceObject (Get-Content -Path $DstFile.FullName))) {
                                Write-Warning -Message (('Excluding "{0}" as already part of Sitecore package (file content check) ' + "`n-- [{1}]`n-- [{2}].") -F $ZipEntry.Name, $SrcFile.FullName, $ZipFile)
                            }
                        }
                        else {
                            Write-Warning -Message (('Excluding "{0}" as already part of Sitecore package (file hash check) ' + "`n-- [{1}]`n-- [{2}].") -F $ZipEntry.Name, $SrcFile.FullName, $ZipFile)
                        }
                    }
                }
            }
        }

        # msdeploy (deploy): transform files in target package
        $TransformFile = Join-Path -Path $Path -ChildPath ('deploy\build\' + $Topology + '\Transform-File.txt')
        if (Test-Path -Path $TransformFile -PathType Leaf) {
            $Items = Get-Content -Path $TransformFile
            foreach ($Item in $Items) {
                if ((-not ([System.String]::IsNullOrEmpty($Item) -or ($Item.Trim() -match '^#'))) -and ($Item.Trim() -match '^(?<FileSpec>[^\|]+)\|?(?<XDTName>.+)?')) {
                    $FileSpec, $XDTName = $matches['FileSpec'].Trim(), ('' + $matches['XDTName']).Trim()
                    if (([System.String]::IsNullOrEmpty($FileSpec)) -or ([System.String]::IsNullOrEmpty($XDTName))) { continue }

                    # special case - file is not in .zip file but is the SetParameters.xml
                    $IsParamsFile = ($FileSpec -eq '!SetParameters.xml')
                    if (-not $IsParamsFile) {
                        $ZipFile = $FileSpec -replace ('\\', '/')
                        $NoZipEntry = ($null -eq ($ZipEntry = $Zip.Entries | Where-Object { $_.FullName -match ('^{0}$' -F [regex]::Escape($ZipFile)) }))
                        if ($NoZipEntry) {
                            Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F $FileSpec, $DestinationFile) -ErrorAction Continue
                            $ErrorFound = $true
                            continue
                        }
                        $ExtractedFile = Join-Path -Path $TempPath -ChildPath $ZipEntry.Name
                    }
                    else {
                        $ExtractedFile = $DestinationParamsFile
                    }
                    $XDTFile = Join-Path -Path $Path -ChildPath ('deploy\' + $XDTName)
                    if (-not (Test-Path -Path $XDTFile -PathType Leaf)) {
                        if ($XDTFile -notmatch '.+\([^\)]+\)\.transform\..+$') {
                            Write-Error -Message ('{0}, file not found' -F $XDTFile) -ErrorAction Continue
                            $ErrorFound = $true
                        }
                        else {
                            Write-Warning -Message ('{0}, file not found' -F $XDTFile)
                        }
                        continue
                    }
                    $ExtractedOriginalFile = Join-Path -Path $TempPath -ChildPath ((Split-Path -Path $ExtractedFile -Leaf) + '.tmp')
                    if (-not $IsParamsFile) {
                        [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $ExtractedFile, $true)
                    }
                    # take a backup for checksum comparison
                    Copy-Item $ExtractedFile -Destination $ExtractedOriginalFile -Force:$true -Confirm:$false
                    # transform extracted file
                    try {
                        Invoke-MSWebXmlTransform -Path $ExtractedFile -Xdt $XDTFile -MSWebXmlTransform $MSWebXmlTransformFile -Verbose:$Verbose
                    }
                    catch {
                        $ErrorFound = $true
                        Write-Error -Message $_.Exception.Message -ErrorAction Continue
                    }
                    if ((Get-FileHash -Path $ExtractedFile).Hash -eq (Get-FileHash -Path $ExtractedOriginalFile).Hash) {
                        Write-Warning -Message ('File "{0}" not transformed [{1}].' -F $FileSpec, $XDTName)
                    }
                    elseif (-not $IsParamsFile) {
                        $LogMessages += ("Info: updating child filePath ({0})." -F ($ZipFile -replace ('^Content/', '')))
                        $ZipEntry.Delete()
                        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($Zip, $ExtractedFile, $ZipFile, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
                    }
                    if (-not $IsParamsFile) {
                        Remove-Item -Path $ExtractedFile -Force:$true -Confirm:$false -ErrorAction Ignore
                    }
                    Remove-Item -Path $ExtractedOriginalFile -Force:$true -Confirm:$false -ErrorAction Ignore
                }
            }
        }

        $Zip.Dispose()

        Write-Output $LogMessages

        if ($ErrorFound) {
            Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
            Write-Error -Message ('Deploy Package file "{0}" does not contain expected files [to transform].' -F $DestinationFileName) -ErrorAction Stop
        }
    }
}
end {
    Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
}