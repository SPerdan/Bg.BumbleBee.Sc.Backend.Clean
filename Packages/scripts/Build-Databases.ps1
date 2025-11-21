###############################################################################

<#
.SYNOPSIS
    Build-Databases

.DESCRIPTION
    Build-Databases

.PARAMETER PackageFile

.PARAMETER Destination

.PARAMETER ExtraFiles

.NOTES

.EXAMPLE

#>

# ' char inc as Notepad++ language recognition does not like get-help contents
##############################################################################

[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)]
    [string[]] $PackageFile,
    [Parameter(Mandatory=$true)]
    [string] $Destination,
    [Parameter(Mandatory=$false)]
    [hashtable[]] $ExtraFiles = @()
)
begin {
    if (-not $PSCommandPath) { $SCRIPT:PSCommandPath = $SCRIPT:MyInvocation.MyCommand.Path }
    if (-not $PSScriptRoot)  { $SCRIPT:PSScriptRoot = Split-Path -Path $PSCommandPath -Parent }

    $Verbose = ($PSBoundParameters['Verbose'] -eq $true) -or ($VerbosePreference -eq 'Continue')

    function Get-DTWFileEncoding {
      #region Function parameters
      [CmdletBinding()]
      param(
        [Parameter(Mandatory = $true,ValueFromPipeline = $true,ValueFromPipelineByPropertyName = $true)]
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
        $encodings = @{}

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
          } else {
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
        } else {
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
          New-Object -TypeName System.Text.UnicodeEncoding $true,$false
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
          New-Object -TypeName System.Text.UnicodeEncoding $false,$false
          return
        }
        #endregion

        #region Check for XML document encoding: <?xml ... encoding="<name>" ?>
        try {
          $XmlReaderSettings = New-Object -TypeName System.Xml.XmlReaderSettings
          $XmlReaderSettings.ConformanceLevel = 'Fragment'
          $XmlReader = [System.Xml.XmlReader]::Create(([System.IO.Path]::GetFullPath($Path)), $XmlReaderSettings)
          $XmlReader.Read()| Out-Null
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
        } else {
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
            DATA MsgText { ConvertFrom-StringData -StringData @'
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
                    $Drive = @{}
                    if ($matches['Drive']) {
                        $Drive, $Path = (@{'PSDrive' = ($matches['Drive'].SubString(0, 1))}, $Path.SubString(2))
                    }
                    $Path = Join-Path -Path (Get-Location -PSProvider 'FileSystem' @Drive).Path -ChildPath $Path
                }
                return ([System.IO.Path]::GetFullPath($Path))
            }

            $ErrorAction = $ErrorActionPreference
            $Verbose, $WhatIf, $Debug = ([bool] ($VerbosePreference -ne 'SilentlyContinue'), [bool] $WhatIfPreference.IsPresent, [bool] ($DebugPreference -ne 'SilentlyContinue'))

            if (!$MSWebXmlTransform -or !(Test-Path -Path $MSWebXmlTransform -PathType 'Leaf')) {
                $MSWebXmlTransform = Resolve-Path -Path (Join-Path $(if (${env:ProgramFiles(x86)}) {${env:ProgramFiles(x86)}} else {${env:ProgramFiles}}) -ChildPath 'MSBuild\Microsoft\VisualStudio\v*\Web\Microsoft.Web.XmlTransform.dll') -ErrorAction 'SilentlyContinue'
                if (!$MSWebXmlTransform -or !(Test-Path -Path $MSWebXmlTransform -PathType 'Leaf')) {
                    throw ($MsgText.error_file_not_found -F 'Microsoft.Web.XmlTransform.dll', $(if ($MSWebXmlTransform) {(' [{0}]' -F $MSWebXmlTransform)} else {''}))
                }

            }

            $Xdt, $XdtExtensionPrefix = $(if ($Xdt) {if ($Xdt -match '^\*\.(?<name>.+)\.\*$') {('', ('.' + $matches["name"]))} else {((Resolve-PathWrapper -Path $Xdt), '')}} else {('', '.xdt')})
            $Destination, $DestinationIsPath = $(if ($Destination) {((Resolve-PathWrapper -Path $Destination), (Test-Path -Path $Destination -PathType 'Container'))} else {'', $false})

            Add-Type -Path $MSWebXmlTransform
        }
        process {
            foreach ($MyPath in $Path) {
                $MyPath = Resolve-PathWrapper -Path $MyPath

                $MyXdt = $(if ($Xdt) {$Xdt} else {([System.IO.Path]::ChangeExtension($MyPath, ($XdtExtensionPrefix + [System.IO.Path]::GetExtension($MyPath))))})
                $MyDestination = $(if (!$Destination) {$MyPath} else {if ($DestinationIsPath) {(Join-Path -Path $Destination -ChildPath (Split-Path -Path $MyPath -Leaf))} else {$Destination}})

                if (!($psCmdlet.ShouldProcess(($MsgText.cmdlet_should_process -F $MyPath, (Split-Path -Path $MyXdt -Leaf), $(if ($MyPath -eq $MyDestination) {''} else {' ' + ($MsgText.cmdlet_should_process_destination -F $MyDestination)}))))) { continue }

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
                        throw ($MsgText.error_xmltransform_failed -F 'Microsoft.Web.XmlTransform.dll', '')
                    }
                }
                catch {
                    throw $_.Exception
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
                $Path = Join-Path -Path $env:Agent_TempDirectory -ChildPath (Split-Path -Path $Path -Leaf)
            }
            Write-Output (New-Item -Path $Path -ItemType Directory -ErrorAction Stop).FullName
        }
    }

    Add-Type -Assembly 'System.IO.Compression'
    Add-Type -Assembly 'System.IO.Compression.FileSystem'

    if ((-not [System.IO.Path]::IsPathRooted($Destination))) {
        $Destination = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
    }
    if (Test-Path -Path $Destination) {
        if (Test-Path -Path $Destination -PathType Leaf) {
             Write-Error -Message ('Path "{0}" not found [file exists].' -F $Destination) -ErrorAction Stop
        }
    }
    else {
        New-Item -Path $Destination -ItemType Directory | Out-Null
    }

    $FileMappings = @{
        'CreateUser.Core.sql' = 'CreateUser.core.sql';
        'CreateUser.Core(Publishing).sql' = 'CreateUser.core(publishing).sql';
        'CreateUser.Security.sql' = 'CreateUser.core(security).sql';
        'CreateUser.ExmMaster.sql' = 'CreateUser.exmmaster.sql';
        'CreateUser.ExperienceForms.sql' = 'CreateUser.forms.sql';
        'CreateUser.Master.sql' = 'CreateUser.master.sql';
        'CreateUser.Master(Publishing).sql' = 'CreateUser.master(publishing).sql';
        'CreateUser.ProcessingTasks.sql' = 'CreateUser.tasks.sql';
        'CreateUser.Reporting.sql' = 'CreateUser.reporting.sql';
        'CreateUser.Web.sql' = 'CreateUser.web.sql';
        'CreateUser.Web(Publishing).sql' = 'CreateUser.web(publishing).sql';
        'createuser_text_processingenginetasks.sql' = 'CreateUser.processingenginetasks.sql';
        'createuser_text_processingenginestorage.sql' = 'CreateUser.processingenginestorage.sql';
        'createuser_text_automation.sql' = 'CreateUser.ma.sql';
        'createuser_text_reporting.sql' = 'CreateUser.reporting.sql';
        'createuser_text_collection_shard0.sql' = 'CreateUser.shard0.sql';
        'createuser_text_collection_shard1.sql' = 'CreateUser.shard1.sql';
        'createuser_text_collection_smm.sql' = 'CreateUser.smm.sql';
        'createuser_text_messaging.sql' = 'CreateUser.messaging.sql';
        'createuser_text_processing.sql' = 'CreateUser.pools.sql';
        'createuser_text_referencedata.sql' = 'CreateUser.refdata.sql';
        'SetCompatibilityLevel.Core.sql' = 'SetCompatibilityLevel.core.sql';
        'SetCompatibilityLevel.ExmMaster.sql' = 'SetCompatibilityLevel.exmmaster.sql';
        'SetCompatibilityLevel.ExperienceForms.sql' = 'SetCompatibilityLevel.forms.sql';
        'SetCompatibilityLevel.Master.sql' = 'SetCompatibilityLevel.master.sql';
        'SetCompatibilityLevel.Processing.Tasks.sql' = 'SetCompatibilityLevel.tasks.sql';
        'SetCompatibilityLevel.Reporting.sql' = 'SetCompatibilityLevel.reporting.sql';
        'SetCompatibilityLevel.Web.sql' = 'SetCompatibilityLevel.web.sql';
        'compatibility_azure_processingenginetasks.sql' = 'SetCompatibilityLevel.processingenginetasks.sql';
        'compatibility_azure_processingenginestorage.sql' = 'SetCompatibilityLevel.processingenginestorage.sql';
        'compatibility_azure_reporting.sql' = 'SetCompatibilityLevel.reporting.sql';
        'compatibility_azure_automation.sql' = 'SetCompatibilityLevel.ma.sql';
        'compatibility_azure_collection_shard0.sql' = 'SetCompatibilityLevel.shard0.sql';
        'compatibility_azure_collection_shard1.sql' = 'SetCompatibilityLevel.shard1.sql';
        'compatibility_azure_collection_smm.sql' = 'SetCompatibilityLevel.smm.sql';
        'compatibility_azure_messaging.sql' = 'SetCompatibilityLevel.messaging.sql';
        'compatibility_azure_processing.sql' = 'SetCompatibilityLevel.pools.sql';
        'compatibility_azure_referencedata.sql' = 'SetCompatibilityLevel.refdata.sql';
        'SetSitecoreAdminPassword.sql' = 'SetSitecoreAdminPassword.sql';
        'Sitecore.Core.dacpac' = 'Sitecore.core.dacpac';
        'Sitecore.EXM.Master.dacpac' = 'Sitecore.exmmaster.dacpac';
        'Sitecore.Experienceforms.dacpac' = 'Sitecore.forms.dacpac';
        'Sitecore.Master.dacpac' = 'Sitecore.master.dacpac';
        'Sitecore.Processing.Tasks.dacpac' = 'Sitecore.tasks.dacpac';
        'Sitecore_Reporting.dacpac' = 'Sitecore.reporting.dacpac';
        'Sitecore.Web.dacpac' = 'Sitecore.web.dacpac';
        'Sitecore_MarketingAutomation.dacpac' = 'Sitecore.ma.dacpac';
        'Sitecore_Messaging.dacpac' = 'Sitecore.messaging.dacpac';
        'Sitecore_Processing_Pools.dacpac' = 'Sitecore.pools.dacpac';
        'Sitecore_ReferenceData.dacpac' = 'Sitecore.refdata.dacpac';
        'Sitecore_Xdb_Collection_Shard0.dacpac' = 'Sitecore.shard0.dacpac';
        'Sitecore_Xdb_Collection_Shard1.dacpac' = 'Sitecore.shard1.dacpac';
        'Sitecore_Processing_Engine_Tasks.dacpac' = 'Sitecore.processingenginetasks.dacpac';
        'Sitecore_Processing_Engine_Storage.dacpac' = 'Sitecore.processingenginestorage.dacpac';
        'shard0_azure.sql' = 'shard0_azure.sql';
        'shard1_azure.sql' = 'shard1_azure.sql';
        'smm_azure.sql' = 'smm_azure.sql'
    }

    $TempPath = New-TempFolder
}
process {
    $ErrorFound = $false
    foreach ($File in $PackageFile) {
        if (-not (Test-Path -Path $File -PathType Leaf)) {
            Write-Error -Message ('File "{0}" not found.' -F $File) -ErrorAction Continue
            $ErrorFound = $true
            continue
        }
        if ((-not [System.IO.Path]::IsPathRooted($File))) {
            $File = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($File)
        }
        $PackageName = Split-Path -Path $File -Leaf
        $Path = Split-Path -Path $File -Parent

        $Zip = [IO.Compression.ZipFile]::OpenRead($File)

        $ArchiveFile = Join-Path -Path $TempPath -ChildPath 'archive.xml'
        if ($null -eq ($ZipEntry = $Zip.Entries | Where-Object { $_.FullName -eq 'archive.xml' })) {
            Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F 'archive.xml', $File) -ErrorAction Continue
            $ErrorFound = $true
            continue
        }
        [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $ArchiveFile, $true)
        [xml]$ArchiveContent = Get-Content -Path $ArchiveFile
        $ArchiveNode = $ArchiveContent.($ArchiveContent.SelectSingleNode('/*').Name)
        foreach ($DBNode in (@($ArchiveNode.dbFullSql) + @($ArchiveNode.dbDacFx) + $ExtraFiles.'*' + $ExtraFiles.$PackageName | Where-Object { $_ })) { 
            if ([System.String]::IsNullOrEmpty($DBNode.path)) {
                Write-Warning -Message ('Excluding unexpected item in package "{0}" [{1}].' -F $PackageName, (($DBNode | Format-List | Out-String).Trim() -replace ('\s+:\s+', ': ')))
                continue
            }
            $FileName = ($ZipName = ($ExtractedName = $DBNode.path))
            if ($DBNode."MSDeploy.MSDeployStreamRelativeFilePath") {
                $ZipName = ($ExtractedName = $DBNode."MSDeploy.MSDeployStreamRelativeFilePath")
            }
            if (($FileMappings.ContainsKey($FileName)) -and (-not [System.String]::IsNullOrEmpty($FileMappings[$FileName]))) {
                $ExtractedName = $FileMappings[$FileName]
            }
            $ExtractedFile = Join-Path -Path $Destination -ChildPath $ExtractedName
            $OverrideFile = Join-Path -Path $Path -ChildPath ('src-overrides\' + $ZipName)
            if (($null -eq ($ZipEntry = $Zip.Entries | Where-Object { $_.FullName -eq $ZipName })) -and (-not (Test-Path -Path $OverrideFile))) {
                Write-Error -Message ('{0}, file not found [in archive file: {1}]' -F $FileName, $File) -ErrorAction Continue
                $ErrorFound = $true
                continue
            }
            if (Test-Path -Path $ExtractedFile) {
                Remove-Item -Path $ExtractedFile -Force -Confirm:$false
            }
            if (Test-Path -Path $OverrideFile) {
                Write-Host ('Extracting "{0}" as "{1}" (using override file) ...' -F $DBNode.path, $ExtractedFile)
                Copy-Item -Path $OverrideFile -Destination $ExtractedFile
            }
            else {
                Write-Host ('Extracting "{0}" as "{1}" ...' -F $DBNode.path, $ExtractedFile)
                [System.IO.Compression.ZipFileExtensions]::ExtractToFile($ZipEntry, $ExtractedFile, $true)
            }
            # comment :SETVAR statements in SQL files
            if ($ExtractedFile -match '\.sql$') {
                $Encoding = Get-DTWFileEncoding -Path $ExtractedFile
                $Contents = [System.IO.File]::ReadAllText($ExtractedFile, $Encoding)
                if ($Contents -ne ($NewContents = $Contents -replace ('(--\s*)?(:SETVAR\s+)', '-- $2'))) {
                    [System.IO.File]::WriteAllText($ExtractedFile, $NewContents, $Encoding)
                }
            }
        }

        $Zip.Dispose()
    }
    if ($ErrorFound) {
        Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
        Write-Error -Message ('Failed to extract database files from packages.') -ErrorAction Stop
    }
}
end {
    Remove-Item -Path $TempPath -Recurse:$true -Force:$true -Confirm:$false -ErrorAction Ignore
}