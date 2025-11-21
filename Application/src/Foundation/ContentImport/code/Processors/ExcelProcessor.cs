using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Models.Attributes;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace BG.Foundation.ContentImport.Processors
{
    public class ExcelProcessor
    {
        public List<T> Process<T>(Stream stream, ProcessSettings settings) where T : new()
        {
            var result = new List<T>();

            using (var document = SpreadsheetDocument.Open(stream, settings.Editable))
            {
                var workbookPart = document.WorkbookPart;
                var headings = new Dictionary<string, string>();
                var rows = GetRowsFromLastSheet(workbookPart);
                
                if (rows.Count <= 0)
                {
                    return result;
                }

                var headerProcessed = false;

                foreach (var row in rows.Where(row => !settings.SkipHidden || row.Hidden == null || !row.Hidden))
                {
                    if (!headerProcessed) // Process Heading
                    {
                        ProcessHeadings(row, workbookPart, ref headings);

                        headerProcessed = true;
                    }
                    else
                    {
                        ProcessData(row, headings, workbookPart, ref result);
                        
                    }
                }
            }
            return result;
        }

        private void ProcessData<T>(OpenXmlElement row, IReadOnlyDictionary<string, string> headings, WorkbookPart workbookPart, ref List<T> result) where T : new()
        {
            var obj = new T();
            var props = obj.GetType().GetProperties();
            var validProps = new Dictionary<string, PropertyInfo>();
            AddValidProps(props, ref validProps);

            foreach (var cell in row.Descendants<Cell>())
            {
                var column = GetColumnName(cell.CellReference);
                
                if (!headings.ContainsKey(column))
                {
                    continue;
                }

                var property = validProps.Where(x => x.Key.Equals(headings[column], StringComparison.CurrentCultureIgnoreCase)).Select(x => x.Value).FirstOrDefault();
                if (property != null)
                {
                    property.SetValue(obj, GetCellValue(cell, workbookPart));
                }
            }
            result.Add(obj);
        }

        private void ProcessHeadings(OpenXmlElement row, WorkbookPart workbookPart, ref Dictionary<string, string> headings)
        {
            foreach (var cell in row.Descendants<Cell>())
            {
                var text = GetCellValue(cell, workbookPart).Trim().ToLower();
                var letter = GetColumnName(cell.CellReference);
                headings.Add(letter, text);
            }
        }

        private static void AddValidProps(IEnumerable<PropertyInfo> props, ref Dictionary<string, PropertyInfo> validProps)
        {
            foreach (var propertyInfo in props)
            {
                var attrs = propertyInfo.GetCustomAttributes(true);

                foreach (var attr in attrs)
                {
                    if (attr is ImportFieldNameAttribute attribute)
                    {
                        validProps.Add(attribute.Name, propertyInfo);
                    }
                }
            }
        }

        private static string GetColumnName(string cellReference)
        {
            var regex = new Regex("[A-Za-z]+");
            var match = regex.Match(cellReference);

            return match.Value;
        }

        private static string GetCellValue(CellType cell, WorkbookPart workbookPart)
        {
            var cellValue = cell.CellValue;
            var text = (cellValue == null) ? cell.InnerText : cellValue.Text;
            
            if (cell.DataType != null && (cell.DataType == CellValues.SharedString))
            {
                text = workbookPart.SharedStringTablePart.SharedStringTable
                    .Elements<SharedStringItem>().ElementAt(
                        Convert.ToInt32(cell.CellValue.Text)).InnerText;
            }

            return (text ?? string.Empty).Trim();
        }

        private static List<Row> GetRowsFromLastSheet(WorkbookPart workbookPart)
        {
            var sheets = workbookPart.Workbook.Descendants<Sheet>();
            var sheet = sheets.Last();
            var workSheet = ((WorksheetPart)workbookPart.GetPartById(sheet.Id)).Worksheet;
            var sheetData = workSheet.Elements<SheetData>().First();

            return sheetData.Elements<Row>().ToList();
        }
    }
}