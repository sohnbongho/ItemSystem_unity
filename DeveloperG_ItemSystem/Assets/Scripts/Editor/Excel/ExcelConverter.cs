using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

public abstract class ExcelConverter
{
    // Workbook에 미리 필요한 Sheet들을 생성하는 함수
    public abstract void CreateSheets(XSSFWorkbook workbook);
    // Workbook에 Data를 입력하는 함수
    public abstract void WriteWorkbook(XSSFWorkbook workbook, object existingValue);
    // workbook에 입력된 Data를 불러오는 함수
    public abstract void ReadWorkbook(XSSFWorkbook workbook, object existingValue);

    protected static IRow CreateHeaderRow(ISheet sheet, XSSFCellStyle style, string[] headers)
        => ExcelHelper.CreateHeaderRow(sheet, style, headers);

    protected ICell CreateCell(IRow row, ICellStyle style, int column)
        => ExcelHelper.CreateCell(row, style, column);

    protected void SetDatasToSheet<U>(XSSFWorkbook workbook, XSSFCellStyle headerStyle, XSSFCellStyle cellStyle,
        string codeName, int dataLevel, U[] datas, string dataKey = null)
        => ExcelHelper.SetDatasToSheet(workbook, headerStyle, cellStyle, codeName, dataLevel, datas, dataKey);

    protected void SetDataToSheet<U>(XSSFWorkbook workbook, XSSFCellStyle headerStyle, XSSFCellStyle cellStyle,
        string codeName, int dataLevel, U data, string dataKey = null)
        => ExcelHelper.SetDataToSheet(workbook, headerStyle, cellStyle, codeName, dataLevel, data, dataKey);

    protected U[] GetDatasFromSheet<U>(XSSFWorkbook workbook, string codeName, int level, string dataKey = null)
        => ExcelHelper.GetDatasFromSheet<U>(workbook, codeName, level, dataKey);

    protected U GetDataFromSheet<U>(XSSFWorkbook workbook, string codeName, int level, string dataKey = null)
        => ExcelHelper.GetDataFromSheet<U>(workbook, codeName, level, dataKey);
}