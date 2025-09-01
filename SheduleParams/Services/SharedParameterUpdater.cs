using Autodesk.Revit.DB;
using MagicEntry.Plugins.SheduleParams.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MagicEntry.Plugins.SheduleParams.Services
{
    /// <summary>
    /// Сервис для обновления общих параметров
    /// </summary>
    public static class SharedParameterUpdater
    {
        #region Public Methods

        /// <summary>
        /// Обновляет общие параметры в проекте
        /// </summary>
        public static string UpdateSharedParameters(Document doc, string backupFilePath)
        {
            if (doc == null)
                return "Документ не найден";

            if (string.IsNullOrEmpty(backupFilePath))
                return "Не указан путь для сохранения резервной копии";

            try
            {
                using (var transaction = new Transaction(doc, "Обновление общих параметров"))
                {
                    transaction.Start();

                    // Получаем все общие параметры
                    var sharedParameters = GetSharedParametersData(doc);

                    if (sharedParameters.Count == 0)
                    {
                        transaction.RollBack();
                        return "В проекте не найдено общих параметров";
                    }

                    // Сохраняем данные в файл
                    SaveBackupData(sharedParameters, backupFilePath);

                    // Удаляем параметры из проекта
                    RemoveSharedParameters(doc, sharedParameters);

                    // Добавляем параметры обратно в группу PG_IDENTITY_DATA
                    AddSharedParametersToIdentityGroup(doc, sharedParameters);

                    transaction.Commit();

                    return $"Успешно обновлено {sharedParameters.Count} общих параметров";
                }
            }
            catch (Exception ex)
            {
                return $"Ошибка при обновлении параметров: {ex.Message}";
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Получает данные всех общих параметров в проекте
        /// </summary>
        private static List<SharedParameterBackupData> GetSharedParametersData(Document doc)
        {
            var sharedParameters = new List<SharedParameterBackupData>();
            var bindings = doc.ParameterBindings;
            var iterator = bindings.ForwardIterator();

            while (iterator.MoveNext())
            {
                if (iterator.Key is InternalDefinition definition &&
                    iterator.Current is ElementBinding binding)
                {
                    // Проверяем, является ли параметр общим
                    var paramElement = doc.GetElement(definition.Id) as SharedParameterElement;
                    if (paramElement != null)
                    {
                        var backupData = new SharedParameterBackupData
                        {
                            Guid = paramElement.GuidValue.ToString(),
                            Name = definition.Name,
                            Categories = GetCategoryNames(binding.Categories),
                            InstanceType = binding is InstanceBinding ? "Instance" : "Type",
                            ParameterGroup = definition.ParameterGroup.ToString(),
                            DataType = definition.ParameterType.ToString()
                        };

                        sharedParameters.Add(backupData);
                    }
                }
            }

            return sharedParameters;
        }

        /// <summary>
        /// Получает имена категорий из CategorySet
        /// </summary>
        private static List<string> GetCategoryNames(CategorySet categories)
        {
            var categoryNames = new List<string>();
            foreach (Category category in categories)
            {
                categoryNames.Add(category.Name);
            }
            return categoryNames;
        }

        /// <summary>
        /// Сохраняет данные резервной копии в файл
        /// </summary>
        private static void SaveBackupData(List<SharedParameterBackupData> data, string filePath)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        /// <summary>
        /// Удаляет общие параметры из проекта
        /// </summary>
        private static void RemoveSharedParameters(Document doc, List<SharedParameterBackupData> parameters)
        {
            var bindings = doc.ParameterBindings;
            var iterator = bindings.ForwardIterator();
            var definitionsToRemove = new List<Definition>();

            while (iterator.MoveNext())
            {
                if (iterator.Key is InternalDefinition definition)
                {
                    var paramElement = doc.GetElement(definition.Id) as SharedParameterElement;
                    if (paramElement != null &&
                        parameters.Any(p => p.Guid == paramElement.GuidValue.ToString()))
                    {
                        definitionsToRemove.Add(definition);
                    }
                }
            }

            foreach (var definition in definitionsToRemove)
            {
                bindings.Remove(definition);
            }
        }

        /// <summary>
        /// Добавляет общие параметры обратно в группу PG_IDENTITY_DATA
        /// </summary>
        private static void AddSharedParametersToIdentityGroup(Document doc, List<SharedParameterBackupData> parameters)
        {
            var app = doc.Application;
            var bindings = doc.ParameterBindings;

            foreach (var param in parameters)
            {
                try
                {
                    // Находим определение параметра по GUID
                    if (Guid.TryParse(param.Guid, out var guid))
                    {
                        var sharedParamElement = doc.GetElement(new ElementId(guid.GetHashCode())) as SharedParameterElement;
                        if (sharedParamElement?.GetDefinition() is InternalDefinition definition)
                        {
                            // Создаем привязку к категориям
                            var categorySet = app.Create.NewCategorySet();
                            foreach (var categoryName in param.Categories)
                            {
                                var category = doc.Settings.Categories.get_Item(categoryName);
                                if (category != null)
                                {
                                    categorySet.Insert(category);
                                }
                            }

                            // Создаем привязку
                            Binding binding = param.InstanceType == "Instance"
                                ? app.Create.NewInstanceBinding(categorySet) as Binding
                                : app.Create.NewTypeBinding(categorySet) as Binding;

                            // Добавляем параметр в группу PG_IDENTITY_DATA
                            bindings.Insert(definition, binding, BuiltInParameterGroup.PG_IDENTITY_DATA);
                        }
                    }
                }
                catch
                {
                    // Игнорируем ошибки для отдельных параметров
                }
            }
        }

        #endregion
    }
}
