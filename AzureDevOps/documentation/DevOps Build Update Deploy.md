# tl;dr
gulp --gulpfile 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Application\gulpfile-ci.js' --artifactDirectory 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build-webapp' --buildConfiguration 'Release' --loglevel -LLLL
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -WebApps -Topology 'xp1-cdy'
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Update -ReleasePath 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build-webapp\Release' -Topology 'xp1-cdy'
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Deploy -SiteName 'Berkeley.DevOps' -Topology 'xp1-cdy'

# Build it

1. Buld development solution in CI/CD mode:

1.1 Back-End Build:

```Powershell
gulp --gulpfile 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Application\gulpfile-ci.js' --artifactDirectory 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build-webapp' --buildConfiguration 'Release' --loglevel -LLLL
```
<!--     
1.2 Front-End Build:

```Powershell
gulp deploy --artifactDirectory "C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build-webapp\wwwroot\Berkeley"  --gulpfile .\gulpfile.babel.js
``` -->

2. Package Sitecore product files in CI/CD mode:
```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -WebApps -Topology 'xp0-single'
```

Will create folder **'Bg.BumbleBee.Sc.Backend.package-build'** and within this folder will create *Sitecore vanilla package for 'XP0-Single'*.

If you do it like this, then will try to create for all kind of **Sitecore topologies**:

```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -WebApps
```

or

```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -WebApps -Topology ('xp0-single', 'xp0-xconnect')
```

or with **Identity Server**

```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -WebApps -Topology 'sis' -IdentityPackage
```

If you want to try and see what is the result of **Databases** tweak, then you should execute this:

```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -Databases -Topology 'xp0-single'
```

or this if you want to do it for all topologies:

```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Build -Databases 
```

# Update it

3. Update will combine the Sitecore product files with the custom code files into a single Sitecore-deploy.scwdp.zip file 

```Powershell
 C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Update -ReleasePath 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build-webapp\Release' -Topology 'xp0-single'
```

Identity Server

```PowerShell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\scripts\Build-CustomPackages.ps1 -PackageFile 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build\packages.sis\sis\Sitecore-custom.scwdp.zip' -Path 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build-webapp' -DestinationFile 'C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend.package-build\packages.sis\sis\Sitecore-deploy.scwdp.zip' -Topology 'sis' -AddBuildArtifacts -Update
```

# Deploy it

4. Deploy allows you to run multiple topologies at the same time before validating whether the transforms took effect. So if you setup new website in IIS with name 'Berkeley.DevOps' you will see the final result there.

```Powershell
C:\Projects\Berkeley\Bg.BumbleBee.Sc.Backend\Packages\build\Build.ps1 -Deploy -SiteName 'Berkeley.DevOps' -Topology 'xp0-single'
```

It's better to specify topology otherwise you will see errors and it doesn't make sense to put CM on top of CD and etc.