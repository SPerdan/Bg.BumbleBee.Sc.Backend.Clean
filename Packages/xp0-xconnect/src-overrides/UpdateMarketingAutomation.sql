SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID(N'[xdb_ma_pool].[AutomationPool_Stall]') IS NULL
BEGIN
EXEC dbo.sp_executesql @statement = N'
	CREATE PROCEDURE [xdb_ma_pool].[AutomationPool_Stall]
	(
		@WorkItemIDs [xdb_ma].[IDs] READONLY
	)
	WITH EXECUTE AS OWNER
	AS
	BEGIN
		SET NOCOUNT ON;

		DECLARE
			@Now DATETIME2(0) = CAST( SYSUTCDATETIME() AS DATETIME2(0) ),
			@Results [xdb_ma_pool].[WorkItemResults],
			@Id UNIQUEIDENTIFIER

		INSERT INTO
			@Results
		SELECT
			[Id],
			[xdb_ma].[StatusCode_WorkItemNotFound](),
			NULL
		FROM
			@WorkItemIDs AS [source]
		WHERE
			NOT EXISTS
			(
				SELECT 1
				FROM [xdb_ma_pool].[AutomationPool]
				WHERE [Id] = [source].[Id]
			)

		BEGIN TRY

			DELETE
				[xdb_ma_pool].[AutomationPool]
			OUTPUT
				DELETED.[Id],
				DELETED.[ContactId],
				DELETED.[ExecutionData],
				DELETED.[ExecutionDataType],
				DELETED.[Priority],
				@Now,
				DELETED.[Attempts]
			INTO
				[xdb_ma_pool].[StalledAutomationPool]
			WHERE
				[Id] IN (
					SELECT [Id] FROM @WorkItemIDs
				)

			INSERT INTO
				@Results
			SELECT
				[Id],
				[xdb_ma].[StatusCode_Success](),
				NULL
			FROM
				@WorkItemIDs AS [source]
			WHERE
				EXISTS
				(
					SELECT 1
					FROM [xdb_ma_pool].[StalledAutomationPool]
					WHERE [Id] = [source].[Id]
				) AND
				NOT EXISTS (
					SELECT 1
					FROM @Results [results]
					WHERE [source].[Id] = [results].[Id]
				)
		END TRY

		BEGIN CATCH

			DECLARE
				IdRow CURSOR FOR
				SELECT
					[Id]
				FROM
					@WorkItemIDs

			OPEN IdRow

			FETCH NEXT FROM
				IdRow
			INTO
				@Id

			WHILE @@FETCH_STATUS = 0
			BEGIN

				BEGIN TRY

					DELETE
						[xdb_ma_pool].[AutomationPool]
					OUTPUT
						DELETED.[Id],
						DELETED.[ContactId],
						DELETED.[ExecutionData],
						DELETED.[ExecutionDataType],
						DELETED.[Priority],
						@Now,
						DELETED.[Attempts]
					INTO
						[xdb_ma_pool].[StalledAutomationPool]
					WHERE
						[Id] = @Id

					IF @@ROWCOUNT = 1
					BEGIN
						INSERT INTO
							@Results
						SELECT
							@Id,
							[xdb_ma].[StatusCode_Success](),
							NULL
					END

				END TRY

				BEGIN CATCH

					INSERT INTO @Results
					(
						[Id],
						[StatusCode],
						[SystemMessage]
					)
					VALUES
					(
						@Id,
						CASE ERROR_NUMBER()
							WHEN 2627 THEN [xdb_ma].[StatusCode_TheEntryAlreadyExists]()
							WHEN 2601 THEN [xdb_ma].[StatusCode_TheEntryAlreadyExists]()
							ELSE [xdb_ma].[StatusCode_GeneralFailure]()
						END,
						ERROR_MESSAGE()
					)

				END CATCH

				FETCH NEXT FROM
				IdRow
			INTO
				@Id

			END

			CLOSE IdRow
			DEALLOCATE IdRow

		END CATCH

		SELECT
			[Id],
			[StatusCode],
			[SystemMessage]
		FROM
			@Results
		AS
			Results
	END'
END

IF OBJECT_ID(N'[xdb_ma_pool].[ContactWorkerAffinity_ReleaseLease]') IS NULL
BEGIN
EXEC dbo.sp_executesql @statement = N'
	CREATE PROCEDURE [xdb_ma_pool].[ContactWorkerAffinity_ReleaseLease]
	(
		@ContactId UNIQUEIDENTIFIER,
		@WorkerId UNIQUEIDENTIFIER
	)
	WITH EXECUTE AS OWNER
	AS
	BEGIN

		SET NOCOUNT ON

		IF (@ContactId IS NULL)
		BEGIN
			RAISERROR( ''Parameter @ContactId cannot be NULL'', 16, 1) WITH NOWAIT
			RETURN
		END

		IF (@WorkerId IS NULL)
		BEGIN
			RAISERROR( ''Parameter @WorkerId cannot be NULL'', 16, 1) WITH NOWAIT
			RETURN
		END

		DELETE
			[xdb_ma_pool].[ContactWorkerAffinity]
		WHERE
			[WorkerId] = @WorkerId AND
			[ContactId] = @ContactId
	END'
END

IF OBJECT_ID(N'[xdb_ma_pool].[ContactWorkerAffinity_TakeLease]') IS NULL
BEGIN
EXEC dbo.sp_executesql @statement = N'
	CREATE PROCEDURE [xdb_ma_pool].[ContactWorkerAffinity_TakeLease]
	(
		@ContactId UNIQUEIDENTIFIER,
		@WorkerId UNIQUEIDENTIFIER,
		@TimeoutSeconds SMALLINT
	)
	WITH EXECUTE AS OWNER
	AS
	BEGIN

		SET NOCOUNT ON

		IF (@ContactId IS NULL)
		BEGIN
			RAISERROR( ''Parameter @ContactId cannot be NULL'', 16, 1) WITH NOWAIT
			RETURN
		END

		IF (@WorkerId IS NULL)
		BEGIN
			RAISERROR( ''Parameter @WorkerId cannot be NULL'', 16, 1) WITH NOWAIT
			RETURN
		END

		IF ( (@TimeoutSeconds IS NULL) OR (@TimeoutSeconds <= 0) )
		BEGIN
			RAISERROR( ''Parameter @TimeoutSeconds cannot be NULL and must be greater than 0'', 16, 1) WITH NOWAIT
			RETURN
		END

		DECLARE
			@Now DATETIME2(0) = CAST( SYSUTCDATETIME() AS DATETIME2(0) )

		DECLARE
			@Timeout DATETIME2(0) = DATEADD(SECOND, @TimeoutSeconds, @Now)

		DELETE
			[xdb_ma_pool].[ContactWorkerAffinity]
		WHERE
			[LeaseExpiration] <= @Now

		UPDATE
			[xdb_ma_pool].[ContactWorkerAffinity]
		SET
			[LeaseExpiration] = @Timeout
		WHERE
			[WorkerId] = @WorkerId AND
			[ContactId] = @ContactId

		IF @@ROWCOUNT >= 1
		BEGIN
			RETURN 1
		END

		INSERT INTO [xdb_ma_pool].[ContactWorkerAffinity]
		(
			[Id],
			[ContactId],
			[WorkerId],
			[LeaseExpiration]
		)
		SELECT
			NEWID(),
			@ContactId,
			@WorkerId,
			@Timeout
		WHERE
			NOT EXISTS (
				SELECT 1 FROM
					[xdb_ma_pool].[ContactWorkerAffinity]
					WITH (TABLOCK)
				WHERE
					[ContactId] = @ContactId
			)

		IF @@ROWCOUNT >= 1
		BEGIN
			RETURN 1
		END

		RETURN 0
	END'
END

IF OBJECT_ID(N'[xdb_ma_pool].[StalledAutomationPool]') IS NULL
BEGIN
EXEC dbo.sp_executesql @statement = N'
	CREATE TABLE [xdb_ma_pool].[StalledAutomationPool](
		[Id] [uniqueidentifier] NOT NULL,
		[ContactId] [uniqueidentifier] NOT NULL,
		[ExecutionData] [varbinary](max) NOT NULL,
		[ExecutionDataType] [nvarchar](512) NOT NULL,
		[Priority] [tinyint] NOT NULL,
		[StalledDate] [datetime2](0) NOT NULL,
		[Attempts] [smallint] NOT NULL,
	 CONSTRAINT [PK_StalledAutomationPool] PRIMARY KEY NONCLUSTERED
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]'
END

GO
