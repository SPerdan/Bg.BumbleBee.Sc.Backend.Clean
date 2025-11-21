[CmdletBinding()]
param (
  [Parameter()]
  [string]
  $SQLServer,
  [Parameter()]
  [string]
  $MasterDatabaseName,
  [Parameter()]
  [string]
  $WebDatabaseName,
  [Parameter()]
  [string]
  $CoreDatabaseName,
  [Parameter()]
  [string]
  $AdminPassword,
  [Parameter()]
  [string]
  $AdminUsername,
  [Parameter()]
  [string]
  $PathToSP
)

begin {
  $Matrix = @{'master' = @(); 'web' = @(); 'core' = @() }
  Get-ChildItem -Path $PathToSP -Exclude '.gitkeep' -File -Depth 1 | ForEach-Object { $Matrix.$($_.Directory.Name) += $_.FullName }
}
process {
  foreach ($db in $Matrix.Keys) {
    switch ($db) {
      'master' { $CurrentDb = $MasterDatabaseName }
      'web' { $currentDb = $WebDatabaseName }
      'core' { $currentDb = $CoreDatabaseName }
      Default { Write-Error -Message 'Database not in allowed list.' }
    }
    foreach ($sp in $Matrix.$db) {
      Invoke-Sqlcmd -ServerInstance $SQLServer -Database $CurrentDb -InputFile $sp -Username $AdminUsername -Password $AdminPassword
    }
  }
}