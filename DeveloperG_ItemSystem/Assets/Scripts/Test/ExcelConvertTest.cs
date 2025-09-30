using Newtonsoft.Json.Linq;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class ExcelConvertTest : MonoBehaviour
{
    [SerializeField]
    private IdentifiedObject identifiedObject;

    [System.Serializable]
    public class PlayerProfile
    {
        public int level;
        public string playerName;
        public List<string> achievements= new();
        public Equipment equippedWeapon;
        public List<QuestLog> activeQuests = new();
    }

    [System.Serializable]
    public class QuestLog
    {
        public string questName;
        public List<string> objectives = new();
        public bool isCompleted;
    }

    [System.Serializable]
    public class Equipment
    {
        public string itemName;
        public int attackPower;
    }

    private readonly string excelFileName = "PlayerProfileExport.xlsx";

    private PlayerProfile CreateTestProfile()
    {
        // 단계 1: 테스트용 C# 객체 생성
        PlayerProfile player = new PlayerProfile
        {
            playerName = "TokenTestUser",
            level = 5,
            equippedWeapon = new Equipment { itemName = "Basic Sword", attackPower = 10 }
        };
        player.achievements.Add("Tutorial Finished");
        player.achievements.Add("First Step");

        QuestLog quest1 = new QuestLog { questName = "Gather Herbs", isCompleted = false };
        quest1.objectives.Add("Collect 5 Sunpetal");
        quest1.objectives.Add("Return to Alchemist");
        player.activeQuests.Add(quest1);

        QuestLog quest2 = new QuestLog { questName = "Clear Rat Infestation", isCompleted = true };
        // Objectives가 비어있는 경우
        player.activeQuests.Add(quest2);

        return player;
    }

    [ContextMenu("ShowIOJson")]
    private void ShowIOJson()
    {
        if (identifiedObject == null)
            return;

        string dataToJson = JsonUtility.ToJson(identifiedObject, true); // true는 예쁘게 출력 (들여쓰기)
        Debug.Log(dataToJson);
    }

    [ContextMenu("PlayerProfileJsonToToken")]
    private void PlayerProfileJsonToToken()
    {
        // 단계 1: 테스트용 C# 객체 생성
        PlayerProfile player = CreateTestProfile();

        Debug.Log("\n---- 1. JsonUtility.ToJson(data) 결과 ----");
        string dataToJson = JsonUtility.ToJson(player, true); // true는 예쁘게 출력 (들여쓰기)
        Debug.Log(dataToJson);

        /* 예시 JSON 출력:
        {
            "PlayerName": "TokenTestUser",
            "Level": 5,
            "Achievements": [
                "Tutorial Finished",
                "First Step"
            ],
            "EquippedWeapon": {
                "ItemName": "Basic Sword",
                "AttackPower": 10
            },
            "ActiveQuests": [
                {
                    "QuestName": "Gather Herbs",
                    "Objectives": [
                        "Collect 5 Sunpetal",
                        "Return to Alchemist"
                    ],
                    "IsCompleted": false
                },
                {
                    "QuestName": "Clear Rat Infestation",
                    "Objectives": [],
                    "IsCompleted": true
                }
            ]
        }
        */

        Debug.Log("\n---- 2. JsonToSingleTokens(dataToJson) 결과 ----");
        // 위 JSON 문자열을 단일 토큰으로 변환
        KeyValuePair<string, JToken>[] singleTokens = ExcelTestHelper.JsonToSingleTokens(dataToJson);

        // Log 출력
        if (singleTokens != null && singleTokens.Length > 0)
        {
            Debug.Log($"총 {singleTokens.Length}개의 단일 토큰이 생성되었습니다:");
            foreach (var kvp in singleTokens)
            {
                string valueString;
                if (kvp.Value.Type == JTokenType.Null)
                    valueString = "null";
                else if (kvp.Value.Type == JTokenType.Array)
                    valueString = "[Array]";
                else if (kvp.Value.Type == JTokenType.Object)
                    valueString = "{Object}";
                else
                    valueString = kvp.Value.ToString();

                Debug.Log($"Key: \"{kvp.Key}\", Value: \"{valueString}\", JTokenType: {kvp.Value.Type}");
            }
        }
        else
        {
            Debug.Log("단일 토큰이 생성되지 않았거나 비어있습니다.");
        }
    }

    [ContextMenu("ExportPlayerProfile")]
    private void ExportToExcel()
    {
        PlayerProfile player = CreateTestProfile();

        string filePath = Path.Combine(Application.dataPath, excelFileName);
        ExportPlayerProfileToExcel(player, filePath);
    }

    [ContextMenu("ImpotyPlayerProfile")]
    private void ImportFromExcel()
    {
        string filePath = Path.Combine(Application.dataPath, excelFileName);
        var importedPlayerProfile = ImportProfileFromExcel(filePath, "TokenTestUser", 0, "PlayerProfileData");
        Debug.Log(JsonUtility.ToJson(importedPlayerProfile, true));
    }

    private void ExportPlayerProfileToExcel(PlayerProfile player, string filePath)
    {
        Debug.Log("---- Exporting Player Profile to Excel ----");
        XSSFWorkbook workbook = new XSSFWorkbook(); // 새 워크북 생성

        // ExcelHelper의 스타일 생성 함수 사용
        var headerStyle = ExcelTestHelper.CreateHeaderStyle(workbook);
        var cellStyle = ExcelTestHelper.CreateCellStyle(workbook);

        ExcelTestHelper.SetDataToSheet(workbook, headerStyle, cellStyle, player.playerName, 0, player, "PlayerProfileData");

        try
        {
            using (FileStream file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(file);
            }
            Debug.Log("Player Profile exported to Excel successfully.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error exporting to Excel: {ex.Message}");
        }
    }

    private PlayerProfile ImportProfileFromExcel(string filePath, string codeNameToLoad, int levelToLoad, string dataKeyToLoad)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError($"Excel file not found at: {filePath}");
            return null;
        }

        XSSFWorkbook workbook;
        try
        {
            using (var file = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                workbook = new XSSFWorkbook(file);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error opening Excel file for import: {ex.Message}");
            return null;
        }

        var playerProfiles = ExcelTestHelper.GetDatasFromSheet<PlayerProfile>(
            workbook,
            codeNameToLoad,
            levelToLoad,
            dataKeyToLoad
        );

        return playerProfiles[0];
    }

    [ContextMenu("PlayerProfileJsonToToken2")]
    private void PlayerProfileJsonToToken2()
    {
        // 단계 1: 테스트용 C# 객체 생성
        PlayerProfile player = new PlayerProfile
        {
            playerName = "TokenTestUser",
            level = 5,
            equippedWeapon = new Equipment { itemName = "Basic Sword", attackPower = 10 }
        };
        player.achievements.Add("Tutorial Finished");
        player.achievements.Add("First Step");

        QuestLog quest1 = new QuestLog { questName = "Clear Rat Infestation", isCompleted = true };
        // Objectives가 비어있는 경우
        player.activeQuests.Add(quest1);

        QuestLog quest2 = new QuestLog { questName = "Gather Herbs", isCompleted = false };
        quest2.objectives.Add("Collect 5 Sunpetal");
        quest2.objectives.Add("Return to Alchemist");
        player.activeQuests.Add(quest2);

        Debug.Log("\n---- 1. JsonUtility.ToJson(data) 결과 ----");
        // true는 예쁘게 출력 (들여쓰기)
        string dataToJson = JsonUtility.ToJson(player, true);
        Debug.Log(dataToJson);

        Debug.Log("\n---- 2. JsonToSingleTokens(dataToJson) 결과 ----");
        // 위 JSON 문자열을 단일 토큰으로 변환
        KeyValuePair<string, JToken>[] singleTokens = ExcelTestHelper.JsonToSingleTokens(dataToJson);

        // Log 출력
        if (singleTokens != null && singleTokens.Length > 0)
        {
            Debug.Log($"총 {singleTokens.Length}개의 단일 토큰이 생성되었습니다:");
            foreach (var kvp in singleTokens)
            {
                string valueString;
                if (kvp.Value.Type == JTokenType.Null)
                    valueString = "null";
                else if (kvp.Value.Type == JTokenType.Array)
                    valueString = "[Array]";
                else if (kvp.Value.Type == JTokenType.Object)
                    valueString = "{Object}";
                else
                    valueString = kvp.Value.ToString();

                Debug.Log($"Key: \"{kvp.Key}\", Value: \"{valueString}\", JTokenType: {kvp.Value.Type}");
            }
        }
        else
        {
            Debug.Log("단일 토큰이 생성되지 않았거나 비어있습니다.");
        }
    }

    [ContextMenu("ExportPlayerProfile2")]
    private void ExportToExcel2()
    {
        PlayerProfile player = new PlayerProfile
        {
            playerName = "TokenTestUser",
            level = 5,
            equippedWeapon = new Equipment { itemName = "Basic Sword", attackPower = 10 }
        };
        player.achievements.Add("Tutorial Finished");
        player.achievements.Add("First Step");

        QuestLog quest1 = new QuestLog { questName = "Clear Rat Infestation", isCompleted = true };
        // Objectives가 비어있는 경우
        player.activeQuests.Add(quest1);

        QuestLog quest2 = new QuestLog { questName = "Gather Herbs", isCompleted = false };
        quest2.objectives.Add("Collect 5 Sunpetal");
        quest2.objectives.Add("Return to Alchemist");
        player.activeQuests.Add(quest2);

        string filePath = Path.Combine(Application.dataPath, "PlayerProfileExport2.xlsx");
        ExportPlayerProfileToExcel2(player, filePath);
    }

    private void ExportPlayerProfileToExcel2(PlayerProfile player, string filePath)
    {
        Debug.Log("---- Exporting Player Profile to Excel ----");
        XSSFWorkbook workbook = new XSSFWorkbook(); // 새 워크북 생성

        // ExcelHelper의 스타일 생성 함수 사용
        var headerStyle = ExcelTestHelper.CreateHeaderStyle(workbook);
        var cellStyle = ExcelTestHelper.CreateCellStyle(workbook);

        Debug.Log(JsonUtility.ToJson(player));
        ExcelTestHelper.SetDataToSheet(workbook, headerStyle, cellStyle, player.playerName, 0, player, "PlayerProfileData");

        player.activeQuests[1].objectives.RemoveAt(1);
        Debug.Log(JsonUtility.ToJson(player));
        ExcelTestHelper.SetDataToSheet(workbook, headerStyle, cellStyle, player.playerName + "2", 0, player, "PlayerProfileData");

        try
        {
            using (FileStream file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(file);
            }
        }
        catch (Exception)
        {
        }
    }

    #region Test Helper
    public static class ExcelTestHelper
    {
        // 엑셀의 헤더 행(첫 번째 행)에 적용할 스타일을 생성.
        public static XSSFCellStyle CreateHeaderStyle(XSSFWorkbook workbook)
        {
            var boldFont = workbook.CreateFont();
            boldFont.FontName = "Arial";
            boldFont.Boldweight = (short)FontBoldWeight.Bold;
            boldFont.FontHeightInPoints = 14;

            var boldStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            boldStyle.SetFont(boldFont);
            boldStyle.Alignment = HorizontalAlignment.Center;
            boldStyle.VerticalAlignment = VerticalAlignment.Center;

            var color = new XSSFColor(new byte[] { 0, 153, 0 }); // Green
            boldStyle.SetFillForegroundColor(color);
            boldStyle.FillPattern = FillPattern.SolidForeground;
            boldStyle.BorderTop = BorderStyle.Thin;
            boldStyle.BorderBottom = BorderStyle.Thin;
            boldStyle.BorderLeft = BorderStyle.Thin;
            boldStyle.BorderRight = BorderStyle.Thin;

            return boldStyle;
        }

        // 엑셀의 일반 데이터 셀에 적용할 스타일을 생성.
        public static XSSFCellStyle CreateCellStyle(XSSFWorkbook workbook)
        {
            var font = workbook.CreateFont();
            font.FontName = "Arial";
            font.FontHeightInPoints = 12;

            var cellStyle = (XSSFCellStyle)workbook.CreateCellStyle();
            cellStyle.SetFont(font);
            cellStyle.VerticalAlignment = VerticalAlignment.Center;
            cellStyle.BorderTop = BorderStyle.Thin;
            cellStyle.BorderBottom = BorderStyle.Thin;
            cellStyle.BorderLeft = BorderStyle.Thin;
            cellStyle.BorderRight = BorderStyle.Thin;

            return cellStyle;
        }

        // 제네릭 타입 T를 상속받는 모든 클래스 타입에 대해 각각의 엑셀 시트를 생성.
        public static void CreateTypeSheets<T>(XSSFWorkbook workbook)
        {
            // 유니티의 타입 캐시를 사용해 T의 모든 자식 클래스를 찾음.
            var types = TypeCache.GetTypesDerivedFrom<T>();
            foreach (var type in types)
                workbook.CreateSheet(type.Name);
        }

        // 주어진 헤더 문자열로 시트의 첫 번째 행(헤더 행)을 생성.
        public static IRow CreateHeaderRow(ISheet sheet, XSSFCellStyle style, string[] headers)
        {
            var row = sheet.CreateRow(0);
            row.Height = (short)(row.Height * 1.25f);

            // 각 헤더에 대해 셀을 만들고 값 설정.
            for (int i = 0; i < headers.Length; i++)
                CreateCell(row, style, i).SetCellValue(headers[i]);

            return row;
        }

        // 시트의 마지막 행 다음에 새로운 행을 생성.
        public static IRow CreateNextRow(ISheet sheet)
            => sheet.CreateRow(sheet.LastRowNum + 1);

        // 주어진 행과 열에 스타일이 적용된 셀을 생성. 기본값으로 "null" 문자열을 채워둠.
        public static ICell CreateCell(IRow row, ICellStyle style, int column)
        {
            var cell = row.CreateCell(column);
            cell.CellStyle = style;
            // 값이 없는 셀의 기본 상태.
            cell.SetCellValue("null");
            return cell;
        }

        // 주어진 행에 여러 개의 빈 셀을 생성.
        public static void CreateCells(IRow row, ICellStyle style, int length)
        {
            for (int i = 0; i < length; i++)
                CreateCell(row, style, i);
        }

        // 헤더 이름을 이용해 해당 열을 찾고, 그 위치의 셀에 JToken 값을 설정.
        public static void SetTokenToCell(JToken token, ISheet sheet, IRow row, string cellHeader)
        {
            int column = FindColumnByHeader(sheet, cellHeader);
            var cell = row.GetCell(column);
            SetTokenToCell(token, cell);
        }

        // JToken의 타입에 맞게 셀의 값을 설정.
        public static void SetTokenToCell(JToken token, ICell cell)
        {
            switch (token.Type)
            {
                case JTokenType.Integer:
                    cell.SetCellValue(token.Value<int>());
                    break;

                case JTokenType.Float:
                    cell.SetCellValue(token.Value<float>());
                    break;

                case JTokenType.String:
                    cell.SetCellValue(token.Value<string>());
                    break;

                case JTokenType.Boolean:
                    cell.SetCellValue(token.Value<bool>());
                    break;

                default:
                    Debug.LogError($"{token.Type}은 지원되지 않는 Type입니다.");
                    break;
            }
        }

        // 엑셀 셀의 타입에 맞게 값을 읽어와 JToken으로 변환.
        public static JToken CellToToken(ICell cell)
        {
            switch (cell.CellType)
            {
                case CellType.Numeric:
                    return cell.NumericCellValue;

                case CellType.Boolean:
                    return cell.BooleanCellValue;

                case CellType.String:
                    return cell.StringCellValue;

                case CellType.Blank:
                    return string.Empty;

                default:
                    throw new Exception($"{cell.CellType}은 지원되지 않는 Type입니다.");
            }
        }

        // 단일 데이터를 시트에 쓰는 함수. 내부적으로 배열 버전의 SetDatasToSheet를 호출.
        public static void SetDataToSheet<T>(XSSFWorkbook workbook, XSSFCellStyle headerStyle, XSSFCellStyle cellStyle,
            string codeName, int level, T data, string dataKey = null)
        {
            if (!typeof(T).IsPrimitive && data is null)
                return;

            SetDatasToSheet(workbook, headerStyle, cellStyle, codeName, level, new T[] { data }, dataKey);
        }

        // 객체 배열(datas)을 엑셀 시트에 기록.
        public static void SetDatasToSheet<T>(XSSFWorkbook workbook, XSSFCellStyle headerStyle, XSSFCellStyle cellStyle,
            string codeName, int level, T[] datas, string dataKey = null)
        {
            if (datas.Length == 0)
                return;

            var sheets = new List<ISheet>();
            foreach (var data in datas)
            {
                if (!typeof(T).IsPrimitive && data == null)
                    Debug.LogError($"{codeName}'s data({typeof(T).Name}) is null");

                // 1. 객체를 JSON으로 변환 후, 다시 '단일 토큰' 맵으로 변환.
                //    단일 토큰: 복잡한 중첩 구조를 "a.b.c" 형태의 평탄한 키-값 쌍으로 만든 것.
                var dataToJson = JsonUtility.ToJson(data);
                var singleTokens = JsonToSingleTokens(dataToJson);

                // 2. 엑셀 헤더 목록을 준비. 기본적으로 codeName, level을 포함.
                var headers = new List<string>() { "codeName" };
                if (level != 0)
                    headers.Add("level");
                headers.AddRange(singleTokens.Select(x => x.Key));

                // 3. 시트 이름을 결정하고 가져옴. 없으면 새로 생성.
                string sheetName = data.GetType().Name;
                if (!string.IsNullOrEmpty(dataKey))
                    sheetName = $"{dataKey}.{sheetName}";

                var sheet = workbook.GetSheet(sheetName);
 
                // 시트가 없으면
                if (sheet == null)
                {
                    sheet = workbook.CreateSheet(sheetName);
                    var headerRow = CreateHeaderRow(sheet, headerStyle, headers.ToArray());
                    sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, headerRow.LastCellNum - 1));
                }
                // 4. 시트는 있지만 새로운 헤더(열)가 추가된 경우
                else if (sheet.GetRow(0).Cells.Count < headers.Count)
                {
                    // 기존 데이터를 잠시 보관.
                    var wroteSingleTokensByRow = CollectSingleTokens(sheet);
                    // 헤더를 새롭게 다시 씀.
                    CreateHeaderRow(sheet, headerStyle, headers.ToArray());
                    // 보관했던 기존 데이터를 새 헤더 구조에 맞게 다시 씀.
                    foreach (var wroteSingleTokenByRow in wroteSingleTokensByRow)
                    {
                        var worteRow = wroteSingleTokenByRow.Key;
                        CreateCells(worteRow, cellStyle, headers.Count);

                        foreach (var singleToken in wroteSingleTokenByRow.Value)
                        {
                            var header = singleToken.Key;
                            var value = singleToken.Value;
                            SetTokenToCell(value, sheet, worteRow, header);
                        }
                    }
                }

                // 5. 새 데이터를 위한 행을 만들고 값을 채움.
                var row = CreateNextRow(sheet);

                CreateCells(row, cellStyle, sheet.GetRow(0).Cells.Count);

                row.GetCell(0).SetCellValue(codeName);
                if (level != 0)
                    row.GetCell(1).SetCellValue(level);

                foreach (var singleToken in singleTokens)
                    SetTokenToCell(singleToken.Value, sheet, row, singleToken.Key);

                sheets.Add(sheet);
            };

            // 모든 작업이 끝난 후, 컬럼 너비를 자동으로 조절.
            sheets.ForEach(x => AutoSizeColumns(x));
        }

        // 헤더 이름을 이용해 해당 헤더가 몇 번째 열에 있는지 인덱스를 찾음.
        public static int FindColumnByHeader(ISheet sheet, string header)
        {
            var headerRow = sheet.GetRow(0);
            return headerRow.Cells.FirstOrDefault(x => x.StringCellValue == header)?.ColumnIndex ?? -1;
        }

        // 시트의 모든 데이터 행을 읽어 {행, 단일 토큰 배열} 형태의 딕셔너리로 반환.
        public static Dictionary<IRow, KeyValuePair<string, JToken>[]> CollectSingleTokens(ISheet sheet)
        {
            var singleTokensByRow = new Dictionary<IRow, KeyValuePair<string, JToken>[]>();

            var headers = GetHeaders(sheet);
            for (int i = 1; i <= sheet.LastRowNum; i++)
            {
                var row = sheet.GetRow(i);
                var values = GetRowValues(row, 0, headers.Length);
                // 헤더와 값을 짝지어 단일 토큰 배열을 만듬.
                var singleTokens = Enumerable.Zip(headers, values, (header, value) => new KeyValuePair<string, JToken>(header, value)).ToArray();
                singleTokensByRow[row] = singleTokens;
            }

            return singleTokensByRow;
        }

        // 엑셀 시트에서 데이터를 읽어 객체 배열로 복원.
        public static T[] GetDatasFromSheet<T>(XSSFWorkbook workbook, string codeName, int level, string dataKey = null)
        {
            // 1. 읽어올 데이터의 실제 타입을 결정. (T가 추상 클래스면 자식 클래스들을 모두 대상으로 함)
            var types = new List<Type>();
            if (typeof(T).IsAbstract)
                types.AddRange(TypeCache.GetTypesDerivedFrom<T>());
            else
                types.Add(typeof(T));

            var datas = new List<T>();
            // 실제 데이터가 시작되는 열 인덱스.
            var dataStartColumn = level != 0 ? 2 : 1;

            foreach (var type in types)
            {
                // 2. 타입에 맞는 시트를 찾음.
                string sheetName = type.Name;
                if (!string.IsNullOrEmpty(dataKey))
                    sheetName = $"{dataKey}.{sheetName}";

                var sheet = workbook.GetSheet(sheetName);
                if (sheet == null)
                    continue;

                // 3. 시트에서 헤더를 읽고, 조건(codeName, level)에 맞는 데이터 행들을 찾음.
                var headers = GetHeaders(sheet, dataStartColumn);
                var findedRows = FindRows(sheet, x => x.GetCell(0).StringCellValue == codeName &&
                (level == 0 || Convert.ToInt32(x.GetCell(1).NumericCellValue) == level));

                // 4. 찾은 각 행에 대해
                foreach (var findedRow in findedRows)
                {
                    // 행의 값들을 읽어 '단일 토큰' 배열로 만든 후, 다시 JSON 문자열로 변환.
                    var rowValues = GetRowValues(findedRow, dataStartColumn, headers.Length);
                    var singleTokens = Enumerable.Zip(headers, rowValues, (header, value) => new KeyValuePair<string, JToken>(header, value)).ToArray();
                    string json = SingleTokensToJson(singleTokens);
                    // JSON을 최종적으로 목표 타입의 객체로 역직렬화.
                    var data = (T)JsonUtility.FromJson(json, type);
                    datas.Add(data);
                }
            }

            return datas.ToArray();
        }

        // 단일 데이터를 시트에서 읽는 함수.
        public static T GetDataFromSheet<T>(XSSFWorkbook workbook, string codeName, int level, string dataKey = null)
        {
            var datas = GetDatasFromSheet<T>(workbook, codeName, level, dataKey);
            return datas.Length == 0 ? default : datas[0];
        }

        // 시트의 헤더 행에서 모든 헤더 문자열을 읽어옴.
        public static string[] GetHeaders(ISheet sheet, int startColumn = 0)
        {
            var row = sheet.GetRow(0);
            List<string> headers = new List<string>();

            for (int i = startColumn; i < row.Cells.Count; i++)
                headers.Add(row.Cells[i].StringCellValue);

            return headers.ToArray();
        }

        // 특정 행에서 지정된 범위의 셀 값들을 JToken 배열로 읽어옴.
        public static JToken[] GetRowValues(IRow row, int startColumn, int length)
        {
            var tokens = new List<JToken>();
            for (int i = startColumn; i < startColumn + length; i++)
                tokens.Add(CellToToken(row.GetCell(i)));
            return tokens.ToArray();
        }

        // 조건에 맞는 모든 행을 시트에서 찾아 반환.
        public static IRow[] FindRows(ISheet sheet, Func<IRow, bool> predicate)
        {
            List<IRow> findedRows = new List<IRow>();
            for (int i = 1; i <= sheet.LastRowNum; i++)
            {
                var row = sheet.GetRow(i);
                if (predicate(row))
                    findedRows.Add(row);
            }
            return findedRows.ToArray();
        }

        // 복잡한 JToken(배열, 객체)을 평탄한 단일 토큰 리스트로 변환.
        public static void TokenToSingleToken(string key, JToken token, List<KeyValuePair<string, JToken>> container)
        {
            // 토큰이 배열이면
            if (token.Type == JTokenType.Array)
            {
                var tokenAsArray = (JArray)token;
                for (int i = 0; i < tokenAsArray.Count; i++)
                {
                    // 키를 "key.0", "key.1"과 같이 인덱스를 붙여 확장하고 재귀 호출.
                    var objectName = $"{key}.{i}";
                    TokenToSingleToken(objectName, tokenAsArray[i], container);
                }
            }
            // 토큰이 객체이면
            else if (token.Type == JTokenType.Object)
            {
                var tokenAsObject = (JObject)token;
                // 유니티 오브젝트 참조(ScriptableObject 등)인지 확인.
                if (tokenAsObject.ContainsKey("instanceID"))
                {
                    int instanceID = tokenAsObject["instanceID"].Value<int>();
                    string assetPath = AssetDatabase.GetAssetPath(instanceID);
                    var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
                    // IdentifiedObject면 name으로, 아니면 path로 저장.
                    string value = asset is IdentifiedObject io ? io.name : assetPath;
                    TokenToSingleToken(key, new JValue(value), container);
                }
                // 일반 객체이면
                else
                {
                    foreach (var tokenAsObjectPair in tokenAsObject)
                    {
                        // 키를 "key.childKey"와 같이 확장하고 재귀 호출.
                        var saveKey = $"{key}.{tokenAsObjectPair.Key}";
                        TokenToSingleToken(saveKey, tokenAsObjectPair.Value, container);
                    }
                }
            }
            // 기본 타입(int, string 등)이면
            else
                // 컨테이너에 최종 키-값 쌍을 추가하고 재귀 종료.
                container.Add(new KeyValuePair<string, JToken>(key, token));
        }

        // JSON 문자열을 단일 토큰 배열로 변환하는 시작 메서드.
        public static KeyValuePair<string, JToken>[] JsonToSingleTokens(string json)
        {
            var result = new List<KeyValuePair<string, JToken>>();

            var root = JObject.Parse(json);
            // 루트의 각 프로퍼티에 대해 재귀 시작.
            foreach (var tokenPair in root)
                TokenToSingleToken(tokenPair.Key, tokenPair.Value, result);

            return result.ToArray();
        }

        // 분해된 키 배열을 사용하여 JObject를 재구성.
        public static void SingleTokenToToken(JObject root, string[] keys, int index, JToken value)
        {
            // 키 배열의 마지막에 도달했을 때.
            if (index == keys.Length - 1)
            {
                // 최종 값을 JObject에 설정.
                var token = GetCorrectToken(value);
                if (token != null)
                {
                    // 키가 숫자이고 짝수 번째(배열 인덱스)라면 JArray에 Add.
                    if ((index + 1) % 2 == 0 && int.TryParse(keys[index], out int _))
                    {
                        string prevKey = keys[index - 1];
                        ((JArray)root[prevKey]).Add(token);
                    }
                    // 일반 프로퍼티면 JObject에 Set.
                    else
                    {
                        string currentKey = keys[index];
                        root[currentKey] = token;
                    }
                }

                return;
            }

            // 짝수면 Array Index에 대한 처리를 함
            if ((index + 1) % 2 == 0)
            {
                string key = keys[index];
                bool isCurrentKeyNumeric = int.TryParse(key, out int arrayIndex);
                if (isCurrentKeyNumeric)
                {
                    // 배열에 접근하여 다음 재귀를 위한 root JObject를 설정.
                    var prevKey = keys[index - 1];
                    var array = (JArray)root[prevKey];

                    if (array.Count > arrayIndex)
                        root = (JObject)array[arrayIndex];
                    else
                    {
                        root = new JObject();
                        array.Add(root);
                    }
                }
                else
                {
                    if (!root.ContainsKey(key))
                        root[key] = new JObject();

                    root = (JObject)root[key];
                }
            }
            // 홀수면 JArray를 만듬
            else
            {
                string key = keys[index];
                string nextKey = keys[index + 1];
                bool isNextKeyNumeric = int.TryParse(nextKey, out int _);

                // 다음 키가 숫자이면 JArray를 만들고, 아니면 JObject를 만듬.
                if (!root.ContainsKey(key))
                    root[key] = isNextKeyNumeric ? new JArray() : new JObject();

                if (!isNextKeyNumeric)
                    root = (JObject)root[key];
            }

            // 다음 키로 재귀 호출.
            SingleTokenToToken(root, keys, index + 1, value);
        }

        // 단일 토큰 배열을 다시 완전한 JSON 문자열로 변환하는 함수.
        public static string SingleTokensToJson(IReadOnlyList<KeyValuePair<string, JToken>> singleTokens)
        {
            var root = new JObject();
            // singleTokensPair 예: {"activeQuests.0.objectives.1", "Return to Alchemist"}
            foreach (var singleTokensPair in singleTokens)
            {
                // 점(.)을 기준으로 키를 분해
                // "activeQuests.0.objectives.1" -> {"activeQuests", "0", "objectives", "1"}
                var keys = singleTokensPair.Key.Split('.');
                if (keys.Length == 1)
                    root[keys[0]] = GetCorrectToken(singleTokensPair.Value);
                else
                    SingleTokenToToken(root, keys, 0, singleTokensPair.Value);
            }
            return root.ToString(Newtonsoft.Json.Formatting.None);
        }

        // JToken 값을 읽어, 만약 유니티 에셋 참조라면 instanceID를 포함한 JObject로 변환.
        public static JToken GetCorrectToken(JToken token)
        {
            if (token.Type == JTokenType.String)
            {
                var valueAsString = token.Value<string>();
                // 에셋 경로이면
                if (valueAsString.StartsWith("Assets/"))
                {
                    var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(valueAsString);
                    // example: {"instanceID":123456}
                    return JObject.Parse($"{{\"instanceID\":{asset.GetInstanceID()}}}");
                }
                // "Type_CodeName" 형식의 문자열이면 (예: CATEGORY_ITEM_POTION)
                else if (valueAsString.Contains('_'))
                {
                    // example: CATEGORY_ITEM_POTION => CATEGORY, ITEM, POTION
                    var typeString = valueAsString.Split('_')[0].ToUpper();
                    var ioTypes = TypeCache.GetTypesDerivedFrom<IdentifiedObject>();
                    var ioType = ioTypes.FirstOrDefault(x => x.Name.ToUpper() == typeString);
                    if (ioType != null)
                    {
                        var io = IODatabase.StaticSelect(ioType, x => x.name == valueAsString);
                        return JObject.Parse($"{{\"instanceID\":{io.GetInstanceID()}}}");
                    }
                }
                // "null" 문자열은 실제 null 값으로 변환.
                else if (valueAsString == "null")
                    return null;
            }

            return token;
        }

        // 시트의 모든 열 너비를 내용에 맞게 자동으로 조절.
        public static void AutoSizeColumns(ISheet sheet)
        {
            var firstRow = sheet.GetRow(0);
            for (int i = 0; i < firstRow.LastCellNum; i++)
                sheet.AutoSizeColumn(i);
        }
    }
    #endregion
}
