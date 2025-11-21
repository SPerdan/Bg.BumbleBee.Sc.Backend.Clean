-- =============================================  
-- Author:      Sergiu Ciurca  
-- Create date: 04-Feb-2022  
-- Description: Get duplicated based on specific fields (@field1id and @fielddid) on items with specific template id (@templateId). Also include Parent name based on parent template Id (@rootParentTemplateId)
-- =============================================  

IF OBJECT_ID ( '[dbo].[GET_TWO_FIELDS_DUPLICATES]', 'P' ) IS NOT NULL
    DROP PROCEDURE [dbo].[GET_TWO_FIELDS_DUPLICATES];
GO  

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GET_TWO_FIELDS_DUPLICATES]
(
	@field1id uniqueidentifier, 
	@field2id uniqueidentifier,
	@templateId uniqueidentifier,
	@rootParentTemplateId uniqueidentifier
) 
AS
BEGIN
	SELECT 
		dbo.[GET_PARENT_NAME](it.ID, @rootParentTemplateId) as 'Parent Name',
		it.[Name] as 'Item Name', 
		Field1Value as 'Field 1',
		Field2Value as 'Field 2',
		it.ID as 'Item ID',
		it.Created, 
		it.Updated
	FROM 
		[dbo].[Items] it
		INNER JOIN [dbo].[SharedFields] sffield1 ON it.ID = sffield1.ItemId AND sffield1.FieldId = @field1id
		INNER JOIN [dbo].[SharedFields] sffield2 ON it.ID = sffield2.ItemId AND sffield2.FieldId = @field2id
		INNER JOIN 
		(
			SELECT 
				sf1.[Value] as Field1Value,
				sf2.[Value] as Field2Value
			FROM 
				[dbo].Items it inner join
				[dbo].[SharedFields] sf1 on sf1.ItemId = it.ID
				INNER JOIN [dbo].[SharedFields] sf2 ON sf1.ItemId = sf2.ItemId
			WHERE it.TemplateID = @templateId  AND
					sf1.FieldId=@field1id AND
					sf2.FieldId=@field2id
			GROUP BY sf1.[Value], SF2.[Value]
			HAVING COUNT(*) >1
		)DV on dv.Field1Value = sffield1.[Value] and dv.Field2Value = sffield2.[Value]

		/* call sample below is used to get all duplicated MHP plots
			
			EXEC [dbo].[GET_TWO_FIELDS_DUPLICATES]
				@field1id = '4231C6AD-B2D2-43B8-B0A7-A501191D7FFA', -- Plot Code
				@field2id = 'B2752B3F-04C1-44C4-B69F-990453185A01', -- Sitec Code
				@templateId = 'D4095036-62DD-4BDF-A986-A404FE276C3E', -- MHP Plot page template 
				@rootParentTemplateId = '9CF396BB-0C31-4346-9C93-31FD327B2603' -- development page template

		
		*/
END