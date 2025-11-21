:SETVAR SitecoreUser "PlaceHolderForUser"
:SETVAR SitecoreUserPassword "PlaceHolderForPassword"
GO

IF (NOT EXISTS (SELECT 1 FROM [sys].[database_principals] WHERE [name] = '$(SitecoreUser)'))
    CREATE USER [$(SitecoreUser)] WITH PASSWORD = '$(SitecoreUserPassword)'
ELSE
    ALTER USER [$(SitecoreUser)] WITH PASSWORD = '$(SitecoreUserPassword)'
GO

EXECUTE [dbo].[sp_addrolemember] 'db_datareader', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'db_datawriter', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Membership_BasicAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Membership_FullAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Membership_ReportingAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Profile_BasicAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Profile_FullAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Profile_ReportingAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Roles_BasicAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Roles_FullAccess', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'aspnet_Roles_ReportingAccess', [$(SitecoreUser)]
GO

GRANT EXECUTE TO [$(SitecoreUser)]
GO
