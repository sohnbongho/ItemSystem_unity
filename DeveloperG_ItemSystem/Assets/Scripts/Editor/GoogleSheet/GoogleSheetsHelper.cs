using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

public static class GoogleSheetsHelper
{
    // OAuth 2.0 Client Credentials
    private const string kClientID = "774748128321-m5bm4lonbam7k6e2isvchqo2b1m0ppt7.apps.googleusercontent.com";
    private const string kClientSecret = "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";
    private readonly static string[] kScopes = { SheetsService.Scope.Spreadsheets };

    private static SheetsService CreateSheetsService()
    {
        UserCredential credential = null;
        
        var secrets = new ClientSecrets()
        {
            ClientId = kClientID,
            ClientSecret = kClientSecret
        };

        try
        {
            credential = GoogleWebAuthorizationBroker.AuthorizeAsync(secrets, kScopes, "user", CancellationToken.None).Result;

            Debug.Log("OAuth2.0 Authorization successful or token loaded from storage.");

            // 토큰이 만료되었는지 확인하고 필요한 경우 새로고침.
            if (credential.Token.IsStale)
            {
                Debug.Log("Token is expired, attempting to refresh...");
                if (credential.RefreshTokenAsync(CancellationToken.None).Result) // .Result로 동기 대기
                    Debug.Log("Token refreshed successfully.");
                else
                {
                    Debug.LogError("Failed to refresh token.");
                    throw new Exception("Failed to refresh Google API token.");
                }
            }
        }
        catch (AggregateException ex)
        {
            foreach (var e in ex.InnerExceptions)
                Debug.LogError($"OAuth Authorization Error: {e.Message}");
            throw new Exception("Google Sheets API Authorization failed. Check console for details.", ex);
        }
        catch (Exception ex)
        {
            Debug.LogError($"An unexpected error occurred during OAuth Authorization: {ex.Message}\n{ex.StackTrace}");
            throw;
        }


        return new SheetsService(new BaseClientService.Initializer() { HttpClientInitializer = credential });
    }

    // NPOI Sheet Data를 Google Sheets에 쓰기 위한 IList<IList<object>> 형태로 변환
    // List<Row> => IList<IList<object>>
    // Google Sheet API에는 따로 Row class가 없고 List로 만들어야 함
    private static IList<IList<object>> NPOISheetToGoogleSheetValues(ISheet npoiSheet)
    {
        var googleSheetValues = new List<IList<object>>();

        if (npoiSheet == null || npoiSheet.PhysicalNumberOfRows == 0)
            return googleSheetValues;

        for (int i = 0; i <= npoiSheet.LastRowNum; i++)
        {
            IRow row = npoiSheet.GetRow(i);
            var rowDatas = new List<object>();

            // Cell들의 Data를 rowDatas에 담음
            for (int j = 0; j < row.LastCellNum; j++)
            {
                ICell cell = row.GetCell(j);
                switch (cell.CellType)
                {
                    case CellType.Numeric:
                        rowDatas.Add(cell.NumericCellValue);
                        break;
                    case CellType.Boolean:
                        rowDatas.Add(cell.BooleanCellValue);
                        break;
                    case CellType.String:
                        rowDatas.Add(cell.StringCellValue);
                        break;
                    case CellType.Blank:
                        // 명시적으로 비어있는 셀 (CellType.Blank)
                        rowDatas.Add(null);
                        break;
                    default:
                        // 기타 알 수 없는 타입은 문자열로 변환 시도
                        rowDatas.Add(cell.ToString());
                        break;
                }
            }

            googleSheetValues.Add(rowDatas);
        }

        return googleSheetValues;
    }

    private static void GoogleValuesToNPOISheet(IList<IList<object>> googleSheetValues, ISheet npoiSheet)
    {
        for (int i = 0; i < googleSheetValues.Count; i++)
        {
            var row = npoiSheet.CreateRow(i);
            var googleSheetRow = googleSheetValues[i];
            for (int j = 0; j < googleSheetRow.Count; j++)
            {
                var cell = row.CreateCell(j);
                string cellValue = (string)googleSheetRow[j];

                if (cellValue == null || string.IsNullOrEmpty(cellValue))
                    cell.SetCellType(CellType.Blank);
                else if (int.TryParse(cellValue, out int intValue))
                    cell.SetCellValue(intValue);
                else if (double.TryParse(cellValue, out double doubleValue))
                    cell.SetCellValue(doubleValue);
                else if (bool.TryParse(cellValue, out bool boolValue))
                    cell.SetCellValue(boolValue);
                else
                    cell.SetCellValue(cellValue);
            }
        }
    }

    private static Sheet FindOrCreateSheet(SheetsService service, string spreadsheetId, string sheetTitle)
    {
        // Drive에서 Google SpreadSheet를 불러옴
        // 이 Spreadsheet 객체는 Spreadsheet를 다루는데 필요한 Meta Data만 가지고 있을 뿐 실제 Sheet와 Cell 값들을 가지고 있진 않음.
        var spreadsheet = service.Spreadsheets.Get(spreadsheetId).Execute();
        var existingSheet = spreadsheet.Sheets.FirstOrDefault(s => s.Properties.Title == sheetTitle);

        if (existingSheet != null)
            return existingSheet;
        else
        {
            // Google SpreadSheet에 Sheet 추가 요청 생성
            var addSheetRequest = new AddSheetRequest();
            addSheetRequest.Properties = new SheetProperties { Title = sheetTitle };

            var batchUpdateSpreadsheetRequest = new BatchUpdateSpreadsheetRequest();
            batchUpdateSpreadsheetRequest.Requests = new List<Request> { new Request { AddSheet = addSheetRequest } };
            batchUpdateSpreadsheetRequest.IncludeSpreadsheetInResponse = true;

            // Sheet 추가 요청 보낸 뒤, Update된 Spreadsheet를 가져옴
            spreadsheet = service.Spreadsheets.BatchUpdate(batchUpdateSpreadsheetRequest, spreadsheetId).Execute().UpdatedSpreadsheet;

            // Google SpreadSheet에 있는 Sheet 중 sheetTitle과 동일한 이름을 가진 Sheet를 찾아 반환
            return spreadsheet.Sheets.First(sheet => sheet.Properties.Title == sheetTitle);
        }
    }

    private static Google.Apis.Sheets.v4.Data.Color NPOIColorToGoogleColor(XSSFColor xssfColor)
    {
        if (xssfColor == null)
            return null;

        byte[] rgb = xssfColor.RGB;
        return new Google.Apis.Sheets.v4.Data.Color
        {
            Red = rgb[0] / 255f,
            Green = rgb[1] / 255f,
            Blue = rgb[2] / 255f
        };
    }


    public static void ExportWorkbookToGoogleSpreadsheet(XSSFWorkbook workbook, string spreadsheetId)
    {
        var service = CreateSheetsService();
        var batchUpdateRequests = new List<Request>();

        for (int i = 0; i < workbook.NumberOfSheets; i++)
        {
            var sheet = workbook.GetSheetAt(i);
            string sheetTitle = sheet.SheetName;
            Debug.Log($"Processing sheet: {sheetTitle} for export to Google Spreadsheet ID: {spreadsheetId}");

            try
            {
                var googleSheet = FindOrCreateSheet(service, spreadsheetId, sheetTitle);
                int googleSheetId = (int)googleSheet.Properties.SheetId;

                var valuesForGoogleSheet = NPOISheetToGoogleSheetValues(sheet);

                // $"{sheetTitle}!A:ZZZ" => sheetTitle(이름) Sheet에 있는 모든 Cell을 선택함
                var clearRange = $"{sheetTitle}!A:ZZZ";
                service.Spreadsheets.Values.Clear(new ClearValuesRequest(), spreadsheetId, clearRange).Execute();

                // Header의 갯수
                int headerColumnCount = sheet.GetRow(0).LastCellNum;
                // Google Sheet에 쓰여질 총 행의 수
                int totalRowCount = valuesForGoogleSheet.Count;

                // 데이터가 있을 때만 작업 수행
                if (totalRowCount > 0 && headerColumnCount > 0) 
                {
                    var valueRange = new ValueRange { Values = valuesForGoogleSheet };
                    var updateRequest = service.Spreadsheets.Values.Update(valueRange, spreadsheetId, $"{sheetTitle}!A1");
                    updateRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.USERENTERED;
                    updateRequest.Execute();

                    Debug.Log($"Successfully exported data to Google Sheet tab: {sheetTitle}");

                    var thinBlackBorder = new Border { Style = "SOLID", Color = new Google.Apis.Sheets.v4.Data.Color { Red = 0, Green = 0, Blue = 0 } };
                    var allSideBorders = new Borders { Top = thinBlackBorder, Bottom = thinBlackBorder, Left = thinBlackBorder, Right = thinBlackBorder };
                    var headerColor = ((XSSFCellStyle)sheet.GetRow(0).Cells[0].CellStyle).FillForegroundXSSFColor;

                    // Header Cell Style 요청
                    var headerCellFormat = new CellFormat
                    {
                        BackgroundColor = NPOIColorToGoogleColor(headerColor),
                        TextFormat = new TextFormat { FontSize = 14, Bold = true },
                        HorizontalAlignment = "CENTER", // 수평 중앙 정렬
                        VerticalAlignment = "MIDDLE", // 수직 중앙 정렬
                        Borders = allSideBorders // 테두리 적용

                    };

                    var headerStyleRequest = new Request
                    {
                        RepeatCell = new RepeatCellRequest
                        {
                            Range = new GridRange
                            {
                                SheetId = googleSheetId,
                                StartRowIndex = 0,
                                EndRowIndex = 1,
                                StartColumnIndex = 0,
                                EndColumnIndex = headerColumnCount
                            },
                            Cell = new CellData { UserEnteredFormat = headerCellFormat },
                            Fields = "userEnteredFormat(backgroundColor,textFormat,horizontalAlignment,verticalAlignment,borders)"
                        }
                    };
                    batchUpdateRequests.Add(headerStyleRequest);

                    // Data Cell Style 요청
                    if (totalRowCount > 1)
                    {
                        var dataCellFormat = new CellFormat
                        {
                            HorizontalAlignment = "LEFT", // 수평 왼쪽 정렬
                            VerticalAlignment = "MIDDLE", // 수직 가운데 정렬
                            Borders = allSideBorders      // 테두리 적용
                        };

                        var dataStyleRequest = new Request
                        {
                            RepeatCell = new RepeatCellRequest
                            {
                                Range = new GridRange
                                {
                                    SheetId = googleSheetId,
                                    StartRowIndex = 1,              // 1번째 행부터 (0번째는 Header)
                                    EndRowIndex = totalRowCount,    // 마지막 데이터 행까지
                                    StartColumnIndex = 0,
                                    EndColumnIndex = headerColumnCount // 데이터가 있는 열까지만
                                },
                                Cell = new CellData { UserEnteredFormat = dataCellFormat },
                                // 위 dataCellFormat의 변수들 중 어떤 변수들을 사용할 것인지 명시
                                // Fields에 명시한 변수들만 Google Sheet에 적용됨.
                                Fields = "userEnteredFormat(horizontalAlignment,verticalAlignment,borders)"
                            }
                        };
                        batchUpdateRequests.Add(dataStyleRequest);
                    }


                    // Filter 적용
                    if (sheet.PhysicalNumberOfRows > 0)
                    {
                        var setBasicFilterRequest = new Request
                        {
                            SetBasicFilter = new SetBasicFilterRequest
                            {
                                Filter = new BasicFilter
                                {
                                    Range = new GridRange
                                    {
                                        SheetId = googleSheetId,
                                        StartRowIndex = 0,
                                        StartColumnIndex = 0,
                                    }
                                }
                            }
                        };
                        batchUpdateRequests.Add(setBasicFilterRequest);
                    }

                    // AutoResizeColumns 요청
                    var autoResizeDimensionsRequest = new Request
                    {
                        AutoResizeDimensions = new AutoResizeDimensionsRequest
                        {
                            Dimensions = new DimensionRange
                            {
                                SheetId = googleSheetId,
                                Dimension = "COLUMNS",
                                StartIndex = 0,
                                EndIndex = headerColumnCount
                            }
                        }
                    };
                    batchUpdateRequests.Add(autoResizeDimensionsRequest);
                }
                else
                    Debug.Log($"Sheet '{sheetTitle}' is empty or has no columns. No data/styles/filter applied.");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Error processing sheet '{sheetTitle}' for Google Sheet export: {exception.Message}\n{exception.StackTrace}");
            }
        }

        if (batchUpdateRequests.Count > 0)
        {
            try
            {
                var batchUpdateRequest = new BatchUpdateSpreadsheetRequest { Requests = batchUpdateRequests };
                service.Spreadsheets.BatchUpdate(batchUpdateRequest, spreadsheetId).Execute();
                Debug.Log("Successfully executed batch update requests (styles, filter, autoResize).");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Error executing batch update: {exception.Message}\n{exception.StackTrace}");
            }
        }
    }

    public static XSSFWorkbook ImportWorkbookFromGoogleSpreadsheet(string spreadsheetId)
    {
        var service = CreateSheetsService();
        var npoiWorkbook = new XSSFWorkbook();

        Spreadsheet spreadsheet;
        try
        {
            spreadsheet = service.Spreadsheets.Get(spreadsheetId).Execute();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error getting spreadsheet properties for ID '{spreadsheetId}': {e.Message}\n{e.StackTrace}");
            return npoiWorkbook;
        }

        if (spreadsheet.Sheets == null || !spreadsheet.Sheets.Any())
        {
            Debug.LogWarning($"No sheets found in Google Spreadsheet ID: {spreadsheetId}. Returning empty NPOI workbook.");
            return npoiWorkbook;
        }

        foreach (var sheet in spreadsheet.Sheets)
        {
            string sheetTitle = sheet.Properties.Title;
            Debug.Log($"Importing sheet: {sheetTitle} from Google Spreadsheet ID: {spreadsheetId}");

            try
            {
                var range = $"{sheetTitle}!A1:ZZZ";
                var values = service.Spreadsheets.Values.Get(spreadsheetId, range).Execute().Values;

                var npoiSheet = npoiWorkbook.CreateSheet(sheetTitle);

                if (values != null && values.Count > 0)
                {
                    GoogleValuesToNPOISheet(values, npoiSheet);
                    Debug.Log($"Successfully imported data from Google Sheet tab: {sheetTitle} into NPOI sheet.");
                }
                else
                    Debug.LogWarning($"No data found in Google Sheet tab: {sheetTitle}. Created empty NPOI sheet.");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Error importing sheet '{sheetTitle}' from Google Sheet: {exception.Message}\n{exception.StackTrace}");
            }
        }

        return npoiWorkbook;
    }
}