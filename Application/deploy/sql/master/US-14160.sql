-- =============================================  
-- Author:      Sergiu Ciurca  
-- Create date: 03-Feb-2022  
-- Description: Get duplicated based a specific field (@fieldId) on items with specific template id (@templateId)
-- =============================================  

IF OBJECT_ID ( '[dbo].[GET_DUPLICATES]', 'P' ) IS NOT NULL
    DROP PROCEDURE [dbo].[GET_DUPLICATES];
GO  

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GET_DUPLICATES]
(
	@fieldId uniqueidentifier,
	@templateId uniqueidentifier
) 
AS
BEGIN
	;WITH Duplicat_DEVELOPMENTS_CTE ([Version], [Language], [Value], LastUpdateOn)  
	AS  
	(
		SELECT 
			vf.[Version], vf.[Language], vf.[Value], MAX(vf.Updated)
		FROM 
			[dbo].[VersionedFields] vf INNER JOIN [dbo].[Items] it ON vf.ItemId = it.ID  
		WHERE 
			 vf.FieldId=@fieldId AND it.TemplateID = @templateId
		GROUP BY
			vf.[Version], vf.[Language], vf.[Value]
		HAVING 
			COUNT(*) > 1
	) 
	SELECT 
		it.[Name], 
		vf.ItemId, 
		vf.Created, 
		vf.Updated, 
		cte.*,
		CASE 
			WHEN vf.Updated = cte.LastUpdateOn THEN 1 
			ELSE 0 END 
		AS [LastVersion]
	FROM 
		Duplicat_DEVELOPMENTS_CTE cte 
			INNER JOIN [dbo].[VersionedFields] vf ON cte.[Value] = vf.[Value] 
			INNER JOIN [dbo].[Items] it ON vf.ItemId = it.ID
	WHERE it.TemplateID = @templateId
	ORDER BY cte.[Value], vf.Updated DESC
END
GO


