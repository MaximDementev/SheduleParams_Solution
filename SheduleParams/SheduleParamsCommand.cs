using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MagicEntry.Core.Interfaces;
using MagicEntry.Core.Models;
using MagicEntry.Core.Services;
using MagicEntry.Plugins.SheduleParams.Constants;
using System;
using System.IO;

namespace MagicEntry.Plugins.SheduleParams
{
    /// <summary>
    /// Плагин для анализа и отображения параметров спецификаций в Revit.
    /// Группирует параметры по типам и выводит подробную информацию о каждом параметре.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class SheduleParamsCommand : IExternalCommand, IPlugin
    {
        #region IPlugin Implementation

        /// <summary>
        /// Конфигурационная информация о плагине, устанавливается системой.
        /// </summary>
        public PluginInfo Info { get; set; }

        /// <summary>
        /// Указывает, активен ли плагин.
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// Выполняет внутреннюю инициализацию плагина при загрузке системы.
        /// </summary>
        public bool Initialize()
        {
            try
            {
                var pathService = ServiceProvider.GetService<IPathService>();
                var initService = ServiceProvider.GetService<IPluginInitializationService>();

                if (pathService == null || initService == null)
                    return false;

                var pluginName = Info?.Name ?? "SheduleParams";
                if (!initService.InitializePlugin(pluginName))
                    return false;

                var settingsPath = pathService.GetPluginUserDataFilePath(pluginName, "settings.txt");
                if (!File.Exists(settingsPath))
                {
                    File.WriteAllText(settingsPath, "SheduleParams Plugin Settings\nInitialized: " + DateTime.Now);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Освобождает ресурсы, используемые плагином.
        /// </summary>
        public void Shutdown()
        {
            // Логика завершения работы плагина
        }

        #endregion

        #region IExternalCommand Implementation

        /// <summary>
        /// Точка входа для выполнения команды плагина.
        /// Проверяет активный вид и запускает анализ параметров спецификации.
        /// </summary>
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiDoc = commandData.Application.ActiveUIDocument;
                var doc = uiDoc.Document;
                var activeView = doc.ActiveView;

                // Проверяем, что активный вид - это спецификация
                if (!(activeView is ViewSchedule schedule))
                {
                    TaskDialog.Show(Messages.ErrorTitle, Messages.NotScheduleViewError);
                    return Result.Cancelled;
                }

                // Создаем и показываем форму анализа параметров
                var parameterAnalyzer = new Services.ScheduleParameterAnalyzer(doc);
                var parameterData = parameterAnalyzer.AnalyzeScheduleParameters(schedule);

                var form = new Forms.ScheduleParametersForm(parameterData, doc);
                form.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show(Messages.ErrorTitle, string.Format(Messages.ExecutionError, ex.Message));
                return Result.Failed;
            }
        }

        #endregion
    }
}
