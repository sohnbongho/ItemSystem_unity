using UnityEngine;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;

public class NPOIExample : MonoBehaviour
{
    [ContextMenu("Create")]
    private void Create()
    {
        // 1. Excel File 생성
        // XSSFWorkbook은 .xlsx 형식의 Excel File 객체
        var workbook = new XSSFWorkbook();

        // 2. Sheet 생성
        var sheet = workbook.CreateSheet("Test");

        // 3. Row 생성
        // Test Sheet에 0번 Index의 Row와 1번 Index의 Row가 만들어짐
        var row0 = sheet.CreateRow(0);
        var row1 = sheet.CreateRow(1);

        var cellA1 = row0.CreateCell(0);
        cellA1.SetCellValue("Test");

        var cellB1 = row0.CreateCell(1);
        cellB1.SetCellValue(10);

        var cellA2 = row1.CreateCell(0);
        cellA2.SetCellValue("Test");

        var cellB2 = row1.CreateCell(1);
        cellB2.SetCellValue(10);

        // 4. 스타일 설정
        var headerStyle = (XSSFCellStyle)workbook.CreateCellStyle();
        // 가로 중앙 정렬
        headerStyle.Alignment = HorizontalAlignment.Center;
        // 세로 중앙 정렬
        headerStyle.VerticalAlignment = VerticalAlignment.Center;

        // 배경색 설정
        var headerBackgroundColor = new XSSFColor(new byte[] { 0, 153, 0 });
        headerStyle.SetFillForegroundColor(headerBackgroundColor);
        headerStyle.FillPattern = FillPattern.SolidForeground;

        // 폰트 설정
        var boldFont = workbook.CreateFont();
        boldFont.FontName = "Arial";
        boldFont.Boldweight = (short)FontBoldWeight.Bold;
        boldFont.FontHeightInPoints = 14;
        boldFont.Color = IndexedColors.White.Index;

        headerStyle.SetFont(boldFont);

        // 테두리 설정
        headerStyle.BorderTop = BorderStyle.Thin;
        headerStyle.BorderBottom = BorderStyle.Thin;
        headerStyle.BorderLeft = BorderStyle.Thin;
        headerStyle.BorderRight = BorderStyle.Thin;

        cellA1.CellStyle = headerStyle;
        cellB1.CellStyle = headerStyle;

        // 5. 파일로 저장
        string filePath = Path.Combine(Application.dataPath, "Test.xlsx");
        using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            workbook.Write(fileStream);
    }

    [ContextMenu("Read")]
    private void Read()
    {
        XSSFWorkbook workbook = null;

        // 1. Path에 있는 Excel File을 읽어옴
        // Excel File이 열려있다면 예외를 return하므로 Excel File이 닫혀있는지 잘 확인해야함
        string filePath = Path.Combine(Application.dataPath, "Test.xlsx");
        using (var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            workbook = new XSSFWorkbook(fileStream);

        // 2. Sheet를 가져옴
        // workbook.GetSheetAt(0)으로도 첫번째 Sheet인 Test Sheet를 찾아올 수 있음
        var sheet = workbook.GetSheet("Test");
        if (sheet == null)
            Debug.Log("Test Sheet를 찾지 못했습니다.");
        
        // 3. Row와 Column들을 가져옴
        for (int i = 0; i <= sheet.LastRowNum; i++)
        {
            var row = sheet.GetRow(i);
            // Sheet에 존재하는 Row인지 확인
            if (row != null)
            {
                foreach (var cell in row.Cells)
                {
                    // Cell에 기록된 Data의 Type에 따라 값을 가져와 사용
                    switch (cell.CellType)
                    {
                        case CellType.String:
                            Debug.Log($"{cell.RowIndex} {cell.ColumnIndex} {cell.StringCellValue}");
                            break;

                        case CellType.Numeric:
                            Debug.Log($"{cell.RowIndex} {cell.ColumnIndex} {(int)cell.NumericCellValue}");
                            break;

                        default:

                            break;
                    }
                }
            }
        }
    }
}
