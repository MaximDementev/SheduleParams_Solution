using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using MagicEntry.Plugins.SheduleParams.Constants;
using MagicEntry.Plugins.SheduleParams.Models;
using MagicEntry.Plugins.SheduleParams.Services;

namespace MagicEntry.Plugins.SheduleParams.Services
{
    /// <summary>
    /// Сервис для анализа параметров спецификации
    /// </summary>
    public class ScheduleParameterAnalyzer
    {
        #region Fields

        private readonly Document _document;

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует анализатор параметров спецификации
        /// </summary>
        public ScheduleParameterAnalyzer(Document document)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Анализирует параметры указанной спецификации
        /// </summary>
        public List<ScheduleParameterInfo> AnalyzeScheduleParameters(ViewSchedule schedule)
        {
            try
            {
                var result = new List<ScheduleParameterInfo>();
                var definition = schedule.Definition;

                var settings = PluginSettings.Load();
                SharedParametersFileReader sharedParamsReader = null;

                if (!string.IsNullOrEmpty(settings.SharedParametersFilePath))
                {
                    try
                    {
                        sharedParamsReader = new SharedParametersFileReader(settings.SharedParametersFilePath);
                    }
                    catch
                    {
                        // Если не удалось загрузить файл, продолжаем без него
                    }
                }

                for (int i = 0; i < definition.GetFieldCount(); i++)
                {
                    var field = definition.GetField(i);
                    var paramInfo = AnalyzeScheduleField(field, i + 1, sharedParamsReader);
                    result.Add(paramInfo);
                }

                return result.OrderBy(p => p.Order).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(Messages.AnalysisError, ex.Message));
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Анализирует отдельное поле спецификации
        /// </summary>
        private ScheduleParameterInfo AnalyzeScheduleField(ScheduleField field, int order, SharedParametersFileReader sharedParamsReader)
        {
            var paramInfo = new ScheduleParameterInfo
            {
                Order = order,
                ParameterName = field.GetName(),
                IsHidden = field.IsHidden
            };

            // Определяем тип поля
            if (field.FieldType == ScheduleFieldType.Instance || field.FieldType == ScheduleFieldType.ElementType)
            {
                AnalyzeParameterField(field, paramInfo, sharedParamsReader);
            }
            else if (field.FieldType == ScheduleFieldType.CombinedParameter)
            {
                paramInfo.ParameterType = AppConstants.CombinedParameterType;
                paramInfo.Definition = "Комбинированный параметр";
                paramInfo.InstanceType = AppConstants.InstanceParameter;
                paramInfo.Categories = new List<string> { "Все применимые" };
            }
            else if (field.FieldType == ScheduleFieldType.Formula)
            {
                paramInfo.ParameterType = AppConstants.CalculatedParameterType;
                paramInfo.Definition = "Расчетное поле";
                paramInfo.InstanceType = AppConstants.InstanceParameter;
                paramInfo.Categories = new List<string> { "Все применимые" };
            }
            else
            {
                // Для других типов полей (например, Count, Area и т.д.)
                paramInfo.ParameterType = AppConstants.SystemParameterType;
                paramInfo.Definition = "Системное поле";
                paramInfo.InstanceType = AppConstants.InstanceParameter;
                paramInfo.Categories = new List<string> { "Все применимые" };
            }

            return paramInfo;
        }

        /// <summary>
        /// Анализирует параметрическое поле
        /// </summary>
        private void AnalyzeParameterField(ScheduleField field, ScheduleParameterInfo paramInfo, SharedParametersFileReader sharedParamsReader)
        {
            var parameterId = field.ParameterId;

            // Проверяем, является ли параметр системным через ElementId
            if (parameterId.IntegerValue < 0)
            {
                // Отрицательные ID означают системные (встроенные) параметры
                paramInfo.ParameterType = AppConstants.SystemParameterType;

                try
                {
                    var builtInParam = (BuiltInParameter)parameterId.IntegerValue;
                    paramInfo.Definition = builtInParam.ToString();
                }
                catch
                {
                    paramInfo.Definition = $"SystemParameter_{Math.Abs(parameterId.IntegerValue)}";
                }

                paramInfo.InstanceType = field.FieldType == ScheduleFieldType.Instance ?
                    AppConstants.InstanceParameter : AppConstants.TypeParameter;
                paramInfo.Categories = new List<string> { "Системные" };
            }
            else
            {
                // Положительные ID - это пользовательские параметры
                AnalyzeUserParameter(parameterId, paramInfo, field, sharedParamsReader);
            }
        }

        /// <summary>
        /// Анализирует пользовательский параметр (проектный или общий)
        /// </summary>
        private void AnalyzeUserParameter(ElementId parameterId, ScheduleParameterInfo paramInfo, ScheduleField field, SharedParametersFileReader sharedParamsReader)
        {
            try
            {
                var paramElement = _document.GetElement(parameterId) as ParameterElement;

                if (paramElement != null)
                {
                    // Проверяем, является ли параметр общим через SharedParameterElement
                    if (paramElement is SharedParameterElement sharedParam)
                    {
                        // Это общий параметр
                        paramInfo.ParameterType = AppConstants.SharedParameterType;
                        var definition = sharedParam.GetDefinition();

                        string guid = "---";
                        if (sharedParamsReader != null)
                        {
                            var sharedParamInfo = sharedParamsReader.FindParameterByName(definition.Name);
                            if (sharedParamInfo != null)
                            {
                                guid = sharedParamInfo.GUID;
                            }
                        }

                        paramInfo.Definition = guid;
                        paramInfo.Categories = GetSharedParameterCategoriesFromElement(sharedParam);
                    }
                    else
                    {
                        // Это проектный параметр
                        paramInfo.ParameterType = AppConstants.ProjectParameterType;
                        var definition = paramElement.GetDefinition();
                        paramInfo.Definition = definition?.Name ?? paramInfo.ParameterName;
                        paramInfo.Categories = GetProjectParameterCategoriesFromElement(paramElement);
                    }
                }
                else
                {
                    // Если ParameterElement не найден, пытаемся найти через ParameterBindings
                    var bindings = _document.ParameterBindings;
                    var iterator = bindings.ForwardIterator();

                    Definition foundDefinition = null;
                    ElementBinding foundBinding = null;

                    while (iterator.MoveNext())
                    {
                        var definition = iterator.Key as Definition;
                        if (definition != null && definition.Name == paramInfo.ParameterName)
                        {
                            foundDefinition = definition;
                            foundBinding = iterator.Current as ElementBinding;
                            break;
                        }
                    }

                    if (foundDefinition != null)
                    {
                        if (IsSharedParameterByName(foundDefinition.Name))
                        {
                            paramInfo.ParameterType = AppConstants.SharedParameterType;

                            string guid = "---";
                            if (sharedParamsReader != null)
                            {
                                var sharedParamInfo = sharedParamsReader.FindParameterByName(foundDefinition.Name);
                                if (sharedParamInfo != null)
                                {
                                    guid = sharedParamInfo.GUID;
                                }
                            }

                            paramInfo.Definition = guid;
                        }
                        else
                        {
                            paramInfo.ParameterType = AppConstants.ProjectParameterType;
                            paramInfo.Definition = foundDefinition.Name;
                        }

                        paramInfo.Categories = GetCategoriesFromBinding(foundBinding);
                    }
                    else
                    {
                        // Если не удалось найти определение никаким способом
                        paramInfo.ParameterType = AppConstants.ProjectParameterType;
                        paramInfo.Definition = $"Parameter_{parameterId.IntegerValue}";
                        paramInfo.Categories = new List<string> { "Неопределено" };
                    }
                }

                paramInfo.InstanceType = field.FieldType == ScheduleFieldType.Instance ?
                    AppConstants.InstanceParameter : AppConstants.TypeParameter;
            }
            catch (Exception ex)
            {
                // В случае ошибки помечаем как неопределенный
                paramInfo.ParameterType = AppConstants.ProjectParameterType;
                paramInfo.Definition = $"Error_{parameterId.IntegerValue}: {ex.Message}";
                paramInfo.Categories = new List<string> { "Ошибка определения" };
                paramInfo.InstanceType = AppConstants.InstanceParameter;
            }
        }

        /// <summary>
        /// Проверяет, является ли параметр общим по имени
        /// </summary>
        private bool IsSharedParameterByName(string parameterName)
        {
            try
            {
                var collector = new FilteredElementCollector(_document)
                    .OfClass(typeof(SharedParameterElement));

                foreach (SharedParameterElement sharedParam in collector)
                {
                    var definition = sharedParam.GetDefinition();
                    if (definition != null && definition.Name == parameterName)
                    {
                        return true;
                    }
                }
            }
            catch
            {
                // Если произошла ошибка, считаем параметр проектным
            }

            return false;
        }

        /// <summary>
        /// Получает категории общего параметра из элемента
        /// </summary>
        private List<string> GetSharedParameterCategoriesFromElement(SharedParameterElement sharedParam)
        {
            var categories = new List<string>();

            try
            {
                var bindings = _document.ParameterBindings;
                var iterator = bindings.ForwardIterator();
                var definition = sharedParam.GetDefinition();

                while (iterator.MoveNext())
                {
                    var bindingDefinition = iterator.Key as Definition;
                    if (bindingDefinition != null && bindingDefinition.Name == definition.Name)
                    {
                        var binding = iterator.Current as ElementBinding;
                        return GetCategoriesFromBinding(binding);
                    }
                }
            }
            catch
            {
                categories.Add("Не удалось определить");
            }

            return categories.Any() ? categories : new List<string> { "Все применимые" };
        }

        /// <summary>
        /// Получает категории проектного параметра из элемента
        /// </summary>
        private List<string> GetProjectParameterCategoriesFromElement(ParameterElement paramElement)
        {
            var categories = new List<string>();

            try
            {
                var bindings = _document.ParameterBindings;
                var iterator = bindings.ForwardIterator();
                var definition = paramElement.GetDefinition();

                while (iterator.MoveNext())
                {
                    var bindingDefinition = iterator.Key as Definition;
                    if (bindingDefinition != null && bindingDefinition.Name == definition.Name)
                    {
                        var binding = iterator.Current as ElementBinding;
                        return GetCategoriesFromBinding(binding);
                    }
                }
            }
            catch
            {
                categories.Add("Не удалось определить");
            }

            return categories.Any() ? categories : new List<string> { "Все применимые" };
        }

        /// <summary>
        /// Получает список категорий из привязки параметра
        /// </summary>
        private List<string> GetCategoriesFromBinding(ElementBinding binding)
        {
            var categories = new List<string>();

            if (binding?.Categories != null)
            {
                foreach (Category category in binding.Categories)
                {
                    if (category != null)
                    {
                        categories.Add(category.Name);
                    }
                }
            }

            return categories.Any() ? categories : new List<string> { "Все применимые" };
        }

        #endregion
    }
}
