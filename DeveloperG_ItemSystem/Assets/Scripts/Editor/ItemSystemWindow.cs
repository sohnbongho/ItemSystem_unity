using System.Collections;
using System.Collections.Generic;
using System;
using UnityEditor;
using UnityEngine;
using System.Linq;
using System.Reflection;
using System.IO;
using NPOI.XSSF.UserModel;

public class ItemSystemWindow : EditorWindow
{
    // 현재 보고 있는 database의 index
    private static int toolbarIndex = 0;
    // Database List의 Scroll Position
    private static Dictionary<Type, Vector2> scrollPositionsByType = new();
    // 현재 보여주고 있는 data의 Scroll Posiiton
    private static Vector2 drawingEditorScrollPosition;
    // 현재 선택한 Data
    private static Dictionary<Type, IdentifiedObject> selectedObjectsByType = new();

    // Type별 Database(Category, Stat, Skill 등등...)
    private readonly Dictionary<Type, IODatabase> databasesByType = new();
    // Database Data들의 Type들
    private Type[] databaseTypes;
    // 위 Type들의 string 이름
    private string[] databaseTypeNames;

    // 현재 보여주고 있는 data의 Editor class
    private Editor cachedEditor;

    // Database List의 Selected Style
    private GUIStyle selectedBoxStyle;
    // 위 Style에 사용될 Selected Background Texture
    private Texture2D selectedBoxTexture;

    // Database에서 특정 CodeName을 가진 Data를 찾을 때 사용할 문자열
    private string dataSearchKey = string.Empty;

    // Editor Tools 탭에 Skill System 항목이 추가되고, Click시 Window가 열림
    [MenuItem("Tools/Item System")]
    private static void OpenWindow()
    {
        // Item System이란 명칭을 가진 Window를 생성
        var window = GetWindow<ItemSystemWindow>("Item System");
        // Window의 최소 사이즈는 800x700
        window.minSize = new Vector2(800, 700);
        // Window를 보여줌
        window.Show();
    }

    private void SetupStyle()
    {
        // 1x1 Pixel의 Texture를 만듬
        selectedBoxTexture = new Texture2D(1, 1);
        // Pixel의 Color(=청색)를 설정해줌
        selectedBoxTexture.SetPixel(0, 0, new Color(0.31f, 0.40f, 0.50f));
        // 위에서 설정한 Color값을 실제로 적용함
        selectedBoxTexture.Apply();
        // 이 Texture는 Window에서 관리할 것이기 때문에 Unity에서 자동 관리하지말라(DontSave) Flag를 설정해줌
        // 이 flag가 없다면 Editor에서 Play를 누른채로 SetupStyle 함수가 실행되면
        // texture가 Play 상태에 종속되어 Play를 중지하면 texture가 자동 Destroy되버림
        selectedBoxTexture.hideFlags = HideFlags.DontSave;

        selectedBoxStyle = new GUIStyle();
        // Normal 상태의 Backgorund Texture를 위 Texture로 설정해줌으로써 이 Style을 쓰는 GUI는 Background가 청색으로 나올 것임
        // 즉, Select된 Data의 Background는 청색으로 나와서 강조됨
        selectedBoxStyle.normal.background = selectedBoxTexture;
    }

    private void SetupDatabases(Type[] dataTypes)
    {
        if (databasesByType.Count == 0)
        {
            // Resources Folder에 Database Folder가 있는지 확인
            if (!AssetDatabase.IsValidFolder("Assets/Resources/Database"))
            {
                // 없다면 Database Folder를 만들어줌
                AssetDatabase.CreateFolder("Assets/Resources", "Database");
            }

            foreach (var type in dataTypes)
            {
                var database = AssetDatabase.LoadAssetAtPath<IODatabase>($"Assets/Resources/Database/{type.Name}Database.asset");
                if (database == null)
                {
                    database = CreateInstance<IODatabase>();
                    // 지정한 주소에 IODatabase를 생성
                    AssetDatabase.CreateAsset(database, $"Assets/Resources/Database/{type.Name}Database.asset");
                    // 지정한 주소의 하위 Folder를 생성, 이 Folder는 Window에 의해 생성된 IdentifiedObject가 저장될 장소임
                    AssetDatabase.CreateFolder("Assets/Resources", type.Name);
                }

                // 불러온 or 생성된 Database를 Dictionary에 보관
                databasesByType[type] = database;
                // ScrollPosition Data 생성
                scrollPositionsByType[type] = Vector2.zero;
                // SelectedObject Data 생성
                selectedObjectsByType[type] = null;
            }

            databaseTypeNames = dataTypes.Select(x => x.Name).ToArray();
            databaseTypes = dataTypes;
        }
    }

    private void OnEnable()
    {
        SetupStyle();
        SetupDatabases(new[] { typeof(Category), typeof(Rarity), typeof(Stat), typeof(Currency),
            typeof(Item), typeof(ItemSet), typeof(DropTable), typeof(Recipe), typeof(Catalogue) });
    }

    private void OnDisable()
    {
        DestroyImmediate(cachedEditor);
        DestroyImmediate(selectedBoxTexture);
    }

    private void OnGUI()
    {
        // Database들이 관리 중인 IdentifiedObject들의 Type Name으로 Toolbar를 그려줌
        toolbarIndex = GUILayout.Toolbar(toolbarIndex, databaseTypeNames);

        EditorGUILayout.Space(4f);
        CustomEditorUtility.DrawUnderline();
        EditorGUILayout.Space(4f);

        DrawDatabase(databaseTypes[toolbarIndex]);
    }

    private void DrawDatabase(Type dataType)
    {
        // Dictionary에서 Type에 맞는 Database를 찾아옴
        var database = databasesByType[dataType];
        // Editor에 Caching되는 Preview Texture의 수를 최소 32개, 최대 database의 Count까지 늘림
        // 이 작업을 안해주면 그려야하는 IO 객체의 Icon들이 많을 경우 제대로 그려지지 않는 문제가 발생함
        AssetPreview.SetPreviewTextureCacheSize(Mathf.Max(32, 32 + database.Count));

        // 수평 정렬 시작
        // 상단에 여러 작업을 하는 Button들이 있는 Toolbar를 그려줌
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar, GUILayout.ExpandWidth(true), GUILayout.Height(60f));
        {
            // 검색창
            dataSearchKey = EditorGUILayout.TextField(dataSearchKey, EditorStyles.toolbarSearchField, GUILayout.Width(299f));

            DrawToobarButton($"New {dataType.Name}", () => CreateNewData(dataType));
            DrawToobarButton("Remove Last Item", () => RemoveLastData(database));
            DrawToobarButton("Sort By CodeName", () =>
            {
                // 정렬 실행
                database.SortByCodeName();
                // database의 data들의 순서가 바뀌었으니 SetDirty를 설정하여 Unity에 database에 변화가 생겼다고 알림
                EditorUtility.SetDirty(database);
                AssetDatabase.SaveAssets();
            });
            // Excel Import, Export
            DrawToobarButton("Export", () => ExportDatabase(database));
            DrawToobarButton("Import", () => ImportDatabae(database));
            DrawToobarButton("ExportGoogleSheet", () => ExportGoogleSheet(database));
            DrawToobarButton("ImportGoogleSheet", () => ImportGoogleSheet(database));
        }
        EditorGUILayout.EndHorizontal();
        // 수평 정렬 종료

        // Database의 Data 목록을 그려주기 시작
        // (1) 가로 정렬 시작
        EditorGUILayout.BeginHorizontal();
        {
            // (2) 세로 정렬 시작
            // 지금부터 Scroll 가능한 Box를 그림, UI 중 ScrollView와 동일함
            // 첫번째 인자는 현재 Scroll Posiiton
            // 두번째 인자는 수평 Scroll 막대를 그릴 것인가?
            // 세번째 인자는 항상 수직 Scroll 막대를 그릴 것인가?
            // 네번째 인자는 수평 Scroll 막대의 Style, none을 넘겨주게되면 해당 막대는 아예 없애버림
            // 다섯번째 인자는 수직 Scroll 막대의 Style
            // return 값은 사용자의 조작에 의해 바뀌게된 Scroll Posiiton
            scrollPositionsByType[dataType] = EditorGUILayout.BeginScrollView(scrollPositionsByType[dataType], false, true,
                GUIStyle.none, GUI.skin.verticalScrollbar, EditorStyles.helpBox, GUILayout.Width(300f));
            {
                // Database의 목록을 그림
                foreach (var data in database.Datas)
                {
                    // 입력된 SearchKey가 있을 경우 CodeName이 SearchKey 문자열로 시작되지 않는 Data들은 건너뜀
                    // Contains 함수의 두번째 인자는 대,소문자 구분을 하지 않겠다는 Option
                    if (!string.IsNullOrEmpty(dataSearchKey) &&
                        !data.CodeName.Contains(dataSearchKey, StringComparison.OrdinalIgnoreCase))
                        continue;

                    // CodeName을 그려줄 넓이을 정함, 만약 Icon이 존재한다면 Icon의 크기를 고려하며 좁은 넓이를 가짐
                    float labelWidth = data.Icon != null ? 200f : 245f;

                    // 현재 Data가 유저가 선택한 Data면 selectedBoxStyle(=배경이 청색)을 가져옴
                    var style = selectedObjectsByType[dataType] == data ? selectedBoxStyle : GUIStyle.none;
                    // (3) 수평 정렬 시작
                    EditorGUILayout.BeginHorizontal(style, GUILayout.Height(40f));
                    {
                        // Data에 Icon이 있다면 40x40 사이즈로 그려줌
                        if (data.Icon)
                        {
                            // Icon의 Preview Texture를 가져옴.
                            // 한번 가져온 Texture는 Unity 내부에 Caching되며, 
                            // Cache된 Texture 수가 위에서 설정한 TextureCacheSize에 도달하면 오래된 Texture부터 지워짐
                            var preview = AssetPreview.GetAssetPreview(data.Icon);
                            GUILayout.Label(preview, GUILayout.Height(40f), GUILayout.Width(40f));
                        }

                        // Data의 CodeName을 그려줌
                        EditorGUILayout.LabelField(data.CodeName, GUILayout.Width(labelWidth), GUILayout.Height(40f));

                        // (4) 수직 정렬 시작, 이건 그려줄 Labe을 중앙 정렬을 하기 위해서임
                        EditorGUILayout.BeginVertical();
                        {
                            // 현재 수직 정렬을 시작한 상태기 때문에 위에서 10칸을 띄우게됨
                            EditorGUILayout.Space(10f);

                            GUI.color = Color.red;
                            // data를 삭제할 수 있는 X Button을 그림
                            if (GUILayout.Button("x", GUILayout.Width(20f)))
                            {
                                database.Remove(data);
                                // data의 Asset 폴더 내 위치를 찾아와서 삭제
                                AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(data));
                                EditorUtility.SetDirty(database);
                                AssetDatabase.SaveAssets();
                            }
                        }
                        // (4) 수직 정렬 종료
                        EditorGUILayout.EndVertical();

                        GUI.color = Color.white;
                    }
                    // (3) 수평 정렬 D종료
                    EditorGUILayout.EndHorizontal();

                    // data가 삭제되었다면 즉시 Database 목록을 그리는걸 멈추고 빠져나옴
                    if (data == null)
                        break;

                    // 마지막으로 그린 GUI의 좌표와 크기를 가져옴
                    // 이 경우 바로 위에 그린 GUI의 좌표와 사이즈임(=BeginHorizontal)
                    var lastRect = GUILayoutUtility.GetLastRect();
                    // MosueDown Event고 mosuePosition이 GUI안에 있다면(=Click) Data를 선택한 것으로 처리함
                    if (Event.current.type == EventType.MouseDown && lastRect.Contains(Event.current.mousePosition))
                    {
                        selectedObjectsByType[dataType] = data;
                        drawingEditorScrollPosition = Vector2.zero;
                        // Event에 대한 처리를 했다고 Unity에 알림
                        Event.current.Use();
                    }
                }
            }
            // ScrollView 종료
            EditorGUILayout.EndScrollView();

            // 선택된 Data가 존재한다면 해당 Data의 Editor를 그려줌
            if (selectedObjectsByType[dataType])
            {
                // ScrollView를 그림, 이번에는 Scroll Position 정보만 넘겨줘서 수직, 수평 막대 다 있는 일반적인 ScrollView를 그림
                // 단, always 옵션이 없으므로 수직, 수평 막대는 Scroll이 가능한 상태일 때만 나타남
                drawingEditorScrollPosition = EditorGUILayout.BeginScrollView(drawingEditorScrollPosition);
                {
                    EditorGUILayout.Space(2f);
                    // 첫번째 인자는 Editor를 만들 Target
                    // 두번째 인자는 Target의 Type
                    // 따로 넣어주지 않으면 Target의 기본 Type이 적용됨
                    // 세번째는 내부에서 만들어진 Editor를 담을 Editor 변수
                    // CreateCachedEditor는 내부에서 만들어야할 Editor와 cachedEditor가 같다면
                    // Editor를 새로 만들지 않고 그냥 cachedEditor를 그대로 반환함
                    // 만약 내부에서 만들어야할 Editor와 cachedEditor가 다르다면
                    // cachedEditor를 Destroy하고 새로 만든 Editor를 넣음
                    Editor.CreateCachedEditor(selectedObjectsByType[dataType], null, ref cachedEditor);
                    // Editor를 그려줌
                    cachedEditor.OnInspectorGUI();
                }
                // ScrollView 종료
                EditorGUILayout.EndScrollView();
            }
        }
        // (1) 수평 정렬 종료
        EditorGUILayout.EndHorizontal();
    }

    private void DrawToobarButton(string label, Action onClicked)
    {
        // 인자로 받은 label의 GUI Size(Vector2)를 구함 
        var textDimensions = GUI.skin.label.CalcSize(new GUIContent(label));
        // 위에서 구한 Size의 넓이(x)로 Toolbar Style의 Button을 그려줌
        if (GUILayout.Button(label, EditorStyles.toolbarButton, GUILayout.Width(textDimensions.x + 5f)))
            onClicked.Invoke();
    }

    private void CreateNewData(Type dataType)
    {
        var database = databasesByType[dataType];
        var newData = CreateInstance(dataType) as IdentifiedObject;

        // Reflection을 이용해 codeName Field를 찾아와서 newData의 codeName을 임시 codeName인 guid로 Set
        var codeNameField = typeof(IdentifiedObject).GetField("codeName", BindingFlags.NonPublic | BindingFlags.Instance);
        // System Namespace의 Guid 구조체를 이용해서 고유 식별자를 생성
        // 고유 식별자라는건 절때로 겹칠 수 없는 어떤 값
        var guid = Guid.NewGuid();
        codeNameField.SetValue(newData, guid.ToString());

        // newData를 Asset 폴더에 저장함 (ScriptableObject)
        AssetDatabase.CreateAsset(newData, $"Assets/Resources/{dataType.Name}/{dataType.Name.ToUpper()}_{guid}.asset");

        database.Add(newData);

        // database에서 data를 추가했으니(= Serialize 변수인 datas 변수에 변화가 생김)
        // SetDirty를 설정하여 Unity에 database의 Serialize 변수가 변했다고 알림
        EditorUtility.SetDirty(database);
        // Dirty flag 대상을 저장함
        AssetDatabase.SaveAssets();

        // 현재 보고 있는 IdentifiedObject는 새로 만들어진 IdentifiedObject로 설정
        selectedObjectsByType[dataType] = newData;
    }

    private void RemoveLastData(IODatabase database)
    {
        var lastData = database.Count > 0 ? database.Datas.Last() : null;
        if (lastData)
        {
            database.Remove(lastData);

            // Data의 Asset 폴더 내 위치를 찾아와서 삭제
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(lastData));
            // database에서 data를 제거했으니 SetDirty를 설정하여 Unity에 database에 변화가 생겼다고 알림
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
        }
    }

    // To Excel
    private void ExportDatabase(IODatabase database)
    {
        if (database.Datas.Count == 0)
            return;

        var firstData = database.Datas[0];
        var excelConverterAttribute = firstData.GetType().GetCustomAttribute<ExcelConverterAttribute>();
        if (excelConverterAttribute == null)
            return;

        // Excel을 저장할 곳을 Path를 지정하는 GUI를 염
        var path = EditorUtility.SaveFilePanel("Select Excel", null, "Items", "xlsx");
        if (path.Length == 0)
            return;

        EditorUtility.DisplayProgressBar("Write Excel", "Creating Sheets...", 0f);

        var workbook = new XSSFWorkbook();
        var excelConverter = (ExcelConverter)Activator.CreateInstance(excelConverterAttribute.ConverterType);
        excelConverter.CreateSheets(workbook);

        for (int i = 0; i < database.Datas.Count; i++)
        {
            EditorUtility.DisplayProgressBar("Write Excel", "Writing Datas...", i / database.Datas.Count);
            excelConverter.WriteWorkbook(workbook, database.Datas[i]);
        }

        EditorUtility.DisplayProgressBar("Write Excel", "Saving...", 1f);

        try
        {
            using (var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
                workbook.Write(fileStream);
        }
        catch (Exception except)
        {
            Debug.LogException(except);
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    // From Excel
    private void ImportDatabae(IODatabase database)
    {
        if (database.Datas.Count == 0)
            return;

        var firstData = database.Datas[0];
        var excelConverterAttribute = firstData.GetType().GetCustomAttribute<ExcelConverterAttribute>();

        if (excelConverterAttribute == null)
            return;

        // 불어올 Excel File을 Path를 지정하는 GUI를 염
        var path = EditorUtility.OpenFilePanel("Select Excel", null, "xlsx");
        if (path.Length == 0)
            return;

        EditorUtility.DisplayProgressBar("Read Excel", "Opening Sheets...", 0f);

        try
        {
            using (var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                var workbook = new XSSFWorkbook(fileStream);
                var excelConterter = (ExcelConverter)Activator.CreateInstance(excelConverterAttribute.ConverterType);

                for (int i = 0; i < database.Datas.Count; i++)
                {
                    EditorUtility.DisplayProgressBar("Read Excel", "Reading Datas...", i / database.Datas.Count);

                    var item = database.Datas[i];
                    excelConterter.ReadWorkbook(workbook, item);
                    EditorUtility.SetDirty(item);
                }

                EditorUtility.DisplayProgressBar("Read Excel", "Complete!", 1f);

                AssetDatabase.SaveAssets();
            }
        }
        catch (Exception except)
        {
            Debug.LogException(except);
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    // To Google Sheet
    public void ExportGoogleSheet(IODatabase database)
    {
        // 실제 개발에 사용할 때는 ItemSystemWindow에 Spread Sheet ID를 입력받는 GUI를 구현해야함
        string googleSpreadsheetId = "1mZ7PSj48QaUVohmAvkIRzq7tnrnF0UI7GdVg_VRLfuQ";

        if (database == null || database.Datas.Count == 0)
            return;

        var excelConverterAttribute = database.Datas[0].GetType().GetCustomAttribute<ExcelConverterAttribute>();
        if (excelConverterAttribute == null)
            return;

        try
        {
            var workbook = new XSSFWorkbook();
            var excelConverter = (ExcelConverter)Activator.CreateInstance(excelConverterAttribute.ConverterType);

            EditorUtility.DisplayProgressBar("Export to Google Sheet", "Preparing data for workbook...", 0.1f);

            // 1. NPOI Workbook에 시트 구조 생성
            excelConverter.CreateSheets(workbook);

            // 2. NPOI Workbook에 데이터 쓰기
            for (int i = 0; i < database.Datas.Count; i++)
            {
                EditorUtility.DisplayProgressBar("Write Excel", "Writing Datas...", i / database.Datas.Count);
                excelConverter.WriteWorkbook(workbook, database.Datas[i]);
            }

            EditorUtility.DisplayProgressBar("Export to Google Sheet", "Uploading to Google Sheet...", 0.75f);

            // 3. Google Sheet로 Export
            GoogleSheetsHelper.ExportWorkbookToGoogleSpreadsheet(workbook, googleSpreadsheetId);

            Debug.Log($"Successfully exported data for '{database.name}' to Google Sheet ID: {googleSpreadsheetId}");

            EditorUtility.DisplayProgressBar("Export to Google Sheet", "Export Complete!", 1f);

        }
        catch (Exception e)
        {
            Debug.LogError($"Error during Google Sheet export for '{database.name}': {e.Message}\n{e.StackTrace}");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    // From Google Sheet
    public void ImportGoogleSheet(IODatabase database)
    {
        // 실제 개발에 사용할 때는 ItemSystemWindow에 Spread Sheet ID를 입력받는 GUI를 구현해야함
        string googleSpreadsheetId = "1mZ7PSj48QaUVohmAvkIRzq7tnrnF0UI7GdVg_VRLfuQ";

        if (database.Datas.Count == 0)
            return;

        var excelConverterAttribute = database.Datas[0].GetType().GetCustomAttribute<ExcelConverterAttribute>();
        if (excelConverterAttribute == null)
            return;

        try
        {
            EditorUtility.DisplayProgressBar("Import from Google Sheet", "Downloading data from Google Sheet...", 0.1f);

            // 1. Google Sheet에서 Data를 읽어와 Workbook을 생성
            var workbook = GoogleSheetsHelper.ImportWorkbookFromGoogleSpreadsheet(googleSpreadsheetId);

            if (workbook == null || workbook.NumberOfSheets == 0)
            {
                Debug.LogError($"Failed to import workbook from Google Sheet ID: {googleSpreadsheetId}, or the workbook is empty.");
                return;
            }

            Debug.Log($"Successfully imported workbook from Google Sheet ID: {googleSpreadsheetId} with {workbook.NumberOfSheets} sheets.");

            // 2. Workbook의 데이터를 IODatabase의 각 항목에 적용
            var excelConverter = (ExcelConverter)Activator.CreateInstance(excelConverterAttribute.ConverterType);
            for (int i = 0; i < database.Datas.Count; i++)
            {
                EditorUtility.DisplayProgressBar("Read Excel", "Reading Datas...", i / database.Datas.Count);

                var item = database.Datas[i];
                excelConverter.ReadWorkbook(workbook, item);

                EditorUtility.SetDirty(item);
            }

            AssetDatabase.SaveAssets();

            Debug.Log($"Successfully imported data for '{database.name}' from Google Sheet and saved assets.");

            EditorUtility.DisplayProgressBar("Import from Google Sheet", "Import Complete!", 1f);

        }
        catch (Exception ex)
        {
            Debug.LogError($"Error during Google Sheet import for '{database.name}': {ex.Message}\n{ex.StackTrace}");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }
}
