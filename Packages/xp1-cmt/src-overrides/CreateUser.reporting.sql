-- :SETVAR SitecoreUser "PlaceHolderForUser"
-- :SETVAR SitecoreUserPassword "PlaceHolderForPassword"
GO

IF (NOT EXISTS (SELECT 1 FROM [sys].[database_principals] WHERE [name] = '$(SitecoreUser)'))
    CREATE USER [$(SitecoreUser)] WITH PASSWORD = '$(SitecoreUserPassword)'
ELSE
    ALTER USER [$(SitecoreUser)] WITH PASSWORD = '$(SitecoreUserPassword)'
GO

EXECUTE [dbo].[sp_addrolemember] 'db_datareader', [$(SitecoreUser)]
EXECUTE [dbo].[sp_addrolemember] 'db_datawriter', [$(SitecoreUser)]
GO

GRANT EXECUTE TO [$(SitecoreUser)]
GO
