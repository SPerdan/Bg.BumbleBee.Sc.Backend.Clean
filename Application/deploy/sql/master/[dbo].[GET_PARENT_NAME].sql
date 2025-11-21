-- =============================================
-- Author:      Sergiu Ciurca
-- Create Date: 04-02-2022
-- Description: Get parent item name (filtered by template - @itemId) for an item (@itemId) 
-- =============================================
IF OBJECT_ID ( '[dbo].[GET_PARENT_NAME]', 'FN' ) IS NOT NULL
    DROP FUNCTION [dbo].[GET_PARENT_NAME];
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[GET_PARENT_NAME]
(
	@itemId uniqueidentifier,
	@rootParentTemplateId uniqueidentifier
)
RETURNS NVARCHAR(256)
AS
BEGIN
    -- Declare the return variable here
    DECLARE @ResultVar NVARCHAR(256)

    -- Add the T-SQL statements to compute the return value here
    ;WITH RCTE AS
	(
		SELECT *, 1 AS Lvl FROM Items 
		WHERE ID = @itemId

		UNION ALL

		SELECT it.*, Lvl+1 AS Lvl FROM Items it
		INNER JOIN RCTE rc ON it.id = rc.ParentId
	)

	SELECT @ResultVar = r.[Name]
	FROM RCTE r
	inner JOIN dbo.Items p ON p.id = r.ParentId
	where r.TemplateID = @rootParentTemplateId
	ORDER BY lvl DESC

    -- Return the result of the function
    RETURN @ResultVar
END
GO

