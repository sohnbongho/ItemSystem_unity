using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using NPOI.XSSF.UserModel;

public class ItemExcelConverter : ExcelConverter
{
    public override void CreateSheets(XSSFWorkbook workbook)
    {
        var headerCellStyle = ExcelHelper.CreateHeaderStyle(workbook);

        // 1. 기본 정보 시트 (Information)
        var sheet = workbook.CreateSheet("Information");
        CreateHeaderRow(sheet, headerCellStyle, new[] { "id", "codeName", "icon", "displayName",
                "description", "isDeletable", "maxStack", "isAllowLevelExceedDatas", "maxLevel" });
        sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, sheet.GetRow(0).LastCellNum - 1));

        // 2. 카테고리 정보 시트 (Category)
        sheet = workbook.CreateSheet("Category");
        CreateHeaderRow(sheet, headerCellStyle, new[] { "codeName", "category" });
        sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, sheet.GetRow(0).LastCellNum - 1));

        // 3. 레벨별 데이터 시트 (ItemData) - 아이템의 각 레벨에 따른 상세 정보.
        sheet = workbook.CreateSheet("ItemData");
        CreateHeaderRow(sheet, headerCellStyle, new[] { "codeName", "level", "rarity",
            "assetLoderPath", "assetPath",
            "isUseable", "needStackToUse", "isConsumable", "useAnimationParameter",
            "isEquipable", "equipmentCategory",
            "isSellable" });
        sheet.SetAutoFilter(new NPOI.SS.Util.CellRangeAddress(0, 0, 0, sheet.GetRow(0).LastCellNum - 1));
    }

    public override void WriteWorkbook(XSSFWorkbook workbook, object existingValue)
    {
        var item = existingValue as Item;

        var headerCellStyle = ExcelHelper.CreateHeaderStyle(workbook);
        var defaultCellStyle = ExcelHelper.CreateCellStyle(workbook);

        // 1. "Information" 시트에 아이템의 기본 정보를 기록.
        var infomationSheet = workbook.GetSheet("Information");
        var row = ExcelHelper.CreateNextRow(infomationSheet);
        int column = 0;
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<int>(item, "id"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<string>(item, "codeName"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(AssetDatabase.GetAssetPath(item.Icon));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<string>(item, "displayName"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<string>(item, "description"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<bool>(item, "isDeletable"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<int>(item, "maxStack"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<bool>(item, "isAllowLevelExceedDatas"));
        CreateCell(row, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<int>(item, "maxLevel"));

        ExcelHelper.AutoSizeColumns(infomationSheet);

        // 2. "Category" 시트에 아이템이 속한 카테고리들을 기록.
        var categoriesSheet = workbook.GetSheet("Category");
        foreach (var category in item.Categories)
        {
            row = ExcelHelper.CreateNextRow(categoriesSheet);
            CreateCell(row, defaultCellStyle, 0).SetCellValue(ReflectionHelper.GetValue<string>(item, "codeName"));
            CreateCell(row, defaultCellStyle, 1).SetCellValue(category.name);
        }

        ExcelHelper.AutoSizeColumns(categoriesSheet);

        // 3. "ItemData" 시트에 레벨별 데이터를 기록.
        var levelDatasSheet = workbook.GetSheet("ItemData");
        var itemDatas = ReflectionHelper.GetValue<ItemData[]>(existingValue, "itemDatas");
        for (int i = 0; i < itemDatas.Length; i++)
        {
            var itemData = itemDatas[i];
            var levelDataRow = ExcelHelper.CreateNextRow(levelDatasSheet);

            // 3-1. ItemData의 단순한 값들을 해당 시트에 직접 기록.
            column = 0;
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(ReflectionHelper.GetValue<string>(item, "codeName"));
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.level);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.rarity?.name ?? string.Empty);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.gameObjectLoader.Path.ToString());
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.gameObjectLoader.AssetPath);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.isUseable);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.needStackToUse);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.isConsumable);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.useAnimationParameter);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.isEquipable);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.equipmentCategory?.name ?? string.Empty);
            CreateCell(levelDataRow, defaultCellStyle, column++).SetCellValue(itemData.isSellable);

            // 3-2. ItemData 내의 복잡한 객체/배열 필드들은 ExcelHelper를 통해 별도의 시트에 기록.
            // 예를 들어 `itemData.price`는 `Cost` 타입 객체이므로, `Price.Cost` 시트에 기록됨.
            SetDataToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.price, "Price");
            SetDatasToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.levelUpCosts, "LevelUp");
            SetDataToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.customData);
            SetDatasToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.equipBonusStats);
            SetDatasToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.useConditions, "Use");
            SetDatasToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.useActions);
            SetDatasToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.equipConditions, "Equip");
            SetDatasToSheet(workbook, headerCellStyle, defaultCellStyle, item.CodeName, itemData.level, itemData.equipActions);
        }

        ExcelHelper.AutoSizeColumns(levelDatasSheet);
    }

    public override void ReadWorkbook(XSSFWorkbook workbook, object existingValue)
    {
        var item = existingValue as Item;

        // 1. "Information" 시트에서 이 아이템의 ID와 일치하는 행을 찾아 기본 정보를 읽고, Reflection을 통해 값을 설정.
        var infomationSheet = workbook.GetSheet("Information");
        for (int i = 1; i <= infomationSheet.LastRowNum; i++)
        {
            var row = infomationSheet.GetRow(i);
            var idCell = row.GetCell(0);
            int id = Convert.ToInt32(idCell.NumericCellValue);
            if (item.ID == id)
            {
                int column = 1;
                ReflectionHelper.SetValue(item, "codeName", row.GetCell(column++).StringCellValue);
                var icon = AssetDatabase.LoadAssetAtPath<Sprite>(row.GetCell(column++).StringCellValue);
                ReflectionHelper.SetValue(item, "icon", icon);
                ReflectionHelper.SetValue(item, "displayName", row.GetCell(column++).StringCellValue);
                ReflectionHelper.SetValue(item, "description", row.GetCell(column++).StringCellValue);
                ReflectionHelper.SetValue(item, "isDeletable", row.GetCell(column++).BooleanCellValue);
                ReflectionHelper.SetValue(item, "maxStack", (int)row.GetCell(column++).NumericCellValue);
                ReflectionHelper.SetValue(item, "isAllowLevelExceedDatas", row.GetCell(column++).BooleanCellValue);
                ReflectionHelper.SetValue(item, "maxLevel", (int)row.GetCell(column++).NumericCellValue);
                break;
            }
        }

        // 2. "Category" 시트에서 이 아이템의 codeName과 일치하는 모든 행을 찾아 카테고리 목록을 복원.
        var categorySheet = workbook.GetSheet("Category");
        var categoryRows = ExcelHelper.FindRows(categorySheet, x => x.GetCell(0).StringCellValue == item.CodeName);
        var categories = new List<Category>();
        foreach (var categoryRow in categoryRows)
        {
            var categoryName = categoryRow.GetCell(1).StringCellValue;
            // 카테고리 이름을 이용해 데이터베이스에서 실제 Category를 찾아옴.
            var category = IODatabase.StaticSelect<Category>(x => x.name == categoryName);
            categories.Add(category);
        }

        ReflectionHelper.SetValue(item, "categories", categories.ToArray());

        // 3. "ItemData" 시트에서 이 아이템의 codeName과 일치하는 모든 행을 찾아 레벨별 데이터를 복원.
        var itemDataSheet = workbook.GetSheet("ItemData");
        var itemDataRows = ExcelHelper.FindRows(itemDataSheet, x => x.GetCell(0).StringCellValue == item.CodeName);
        var itemDatas = new List<ItemData>();
        foreach (var itemDataRow in itemDataRows)
        {
            int column = 1;
            var itemData = new ItemData();

            // 3-1. 해당 행에서 ItemData의 단순한 값들을 읽어와 설정.
            int level = (int)itemDataRow.GetCell(column++).NumericCellValue;
            itemData.level = level;

            var rarityCell = itemDataRow.GetCell(column++);
            itemData.rarity = string.IsNullOrEmpty(rarityCell.StringCellValue) ? null :
                IODatabase.StaticSelect<Rarity>(x => x.name == rarityCell.StringCellValue);

            itemData.levelUpCosts = GetDatasFromSheet<Cost>(workbook, item.CodeName, level, "LevelUp");

            var assetLoaderPathName = itemDataRow.GetCell(column++).StringCellValue;
            var assetLoaderPath = (AssetLoaderPath)Enum.Parse(typeof(AssetLoaderPath), assetLoaderPathName);
            var assetPath = itemDataRow.GetCell(column++).StringCellValue;
            itemData.gameObjectLoader = new GameObjectLoader(assetLoaderPath, assetPath);

            itemData.customData = GetDataFromSheet<ItemCustomData>(workbook, item.CodeName, level);
            itemData.isUseable = itemDataRow.GetCell(column++).BooleanCellValue;
            itemData.needStackToUse = (int)itemDataRow.GetCell(column++).NumericCellValue;
            itemData.isConsumable = itemDataRow.GetCell(column++).BooleanCellValue;
            itemData.useAnimationParameter = itemDataRow.GetCell(column++).StringCellValue;
            itemData.useConditions = GetDatasFromSheet<EntityCondition>(workbook, item.CodeName, level, "Use");
            itemData.useActions = GetDatasFromSheet<ItemUseAction>(workbook, item.CodeName, level);
            itemData.isEquipable = itemDataRow.GetCell(column++).BooleanCellValue;
            var equipmentCategoryCell = itemDataRow.GetCell(column++);
            itemData.equipmentCategory = string.IsNullOrEmpty(equipmentCategoryCell.StringCellValue) ? null :
                IODatabase.StaticSelect<Category>(x => x.name == equipmentCategoryCell.StringCellValue);
            itemData.equipBonusStats = GetDatasFromSheet<ItemBonusStat>(workbook, item.CodeName, level);
            itemData.equipConditions = GetDatasFromSheet<EntityCondition>(workbook, item.CodeName, level, "Equip");
            itemData.equipActions = GetDatasFromSheet<ItemEquipAction>(workbook, item.CodeName, level);
            itemData.isSellable = itemDataRow.GetCell(column++).BooleanCellValue;
            itemData.price = GetDataFromSheet<Cost>(workbook, item.CodeName, level, "Price");

            itemDatas.Add(itemData);
        }

        // 최종적으로 복원된 ItemData 배열을 아이템 객체에 설정.
        ReflectionHelper.SetValue(item, "itemDatas", itemDatas.ToArray());
    }
}
