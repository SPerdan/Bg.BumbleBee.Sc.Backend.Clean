$repoRoot = "C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend"
# @('xp0-single', 'xp0-xconnect', 'xp1-cd', 'xp1-cm', 'xp1-dds', 'xp1-prc', 'xp1-rep', 'xp1-xccollect', 'xp1-xcrefdata', 'xp1-xcsearch', 'xp1-maops', 'xp1-marep')
foreach ($Topology in @('xp0-single', 'xp0-xconnect')) {

    $File = "$repoRoot\Packages\{0}\src\parameters.xml" -F $Topology
    $TransformFile = "$repoRoot\Packages\{0}\transforms\#webdeploy\parameters.transform.xml" -F $Topology
    $NewTransformFile = "$repoRoot\Packages\{0}\transforms\#webdeploy\2.parameters.transform.xml" -F $Topology
    Remove-Item -Path $NewTransformFile -ErrorAction Ignore

    $Remove = (Get-Content -Path $TransformFile) | Where-Object { $_ -match 'xdt:Transform="Remove"' }
        
    Write-Host ("Processing {0} ..." -F $File)
    $Lines = Get-Content -Path $File
    $InBlock = $false
    for ($i = 0; $i -lt $Lines.Count; $i++) {
        if (($Lines[$i] -match '^\s*<parameter name="(?<Name>[^"]+)"') -and ($Lines[$i] -notmatch '/>\s*$')) {
            $Name = $matches['Name']
            $Count = 1
            $Lines[$i] = ""
            $InBlock = ($null -eq ($Remove | Where-Object { $_ -match ('name\s*=\s*"{0}"\s*' -F $Name) }))
        }
        elseif ($InBlock -and ($Lines[$i] -match '^(?<Prefix>\s*<parameterEntry ((kind)|(type))\s*=\s*"((XmlFile)|(TextFile))" scope\s*=\s*")(?<Suffix>[^"]+")')) {
            $Lines[$i] = ($matches['Prefix'] + "^Website\\" + $matches['Suffix'] + (' xdt:Transform="SetAttributes(scope)" xdt:Locator="XPath(//parameter[@name={0}{1}{0}]/parameterEntry[{2}])" />' -F "'", $Name, $Count)) -replace ('\s+=', '=') -replace ('=\s+', '=')
            $Count += 1
        }
        elseif ($InBlock -and ($Lines[$i] -match '^\s*</parameter>')) {
            $Lines[$i] = ""
            $InBlock = $false
        }
        else {
            $Lines[$i] = ""
        }
    }
    $Lines | Where-Object { $_ } | Out-File -FilePath $NewTransformFile -Encoding 'ASCII'
}
    
