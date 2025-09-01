using System;
using System.IO;
using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using MagicEntry.Plugins.SheduleParams.Constants;
using MagicEntry.Plugins.SheduleParams.Services;

namespace MagicEntry.Plugins.SheduleParams
{
    /// <summary>
    /// Команда для загрузки параметров из файла резервной копии
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public class LoadParametersCommand : IExternalCommand
    {
        #region IExternalCommand Implementation

        /// <summary>
        /// Выполняет команду загрузки параметров из файла
        /// </summary>
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiApp = commandData.Application;
                var doc = uiApp.ActiveUIDocument.Document;

                // Проверяем, что документ открыт
                if (doc == null)
                {
                    message = Messages.NoActiveDocument;
                    return Result.Failed;
                }

                // Открываем диалог выбора файла резервной копии
                using (var openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                    openFileDialog.Title = "Выберите файл резервной копии параметров";

                    if (openFileDialog.ShowDialog() != DialogResult.OK)
                    {
                        return Result.Cancelled;
                    }

                    if (!File.Exists(openFileDialog.FileName))
                    {
                        message = "Выбранный файл не существует.";
                        return Result.Failed;
                    }

                    // Загружаем параметры из файла
                    var result = SharedParameterUpdater.LoadParametersFromBackup(doc, openFileDialog.FileName);

                    MessageBox.Show(result, "Результат загрузки параметров", MessageBoxButtons.OK,
                        result.StartsWith("Успешно") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                    return result.StartsWith("Успешно") ? Result.Succeeded : Result.Failed;
                }
            }
            catch (Exception ex)
            {
                message = string.Format(Messages.CommandExecutionError, ex.Message);
                return Result.Failed;
            }
        }

        #endregion
    }
}
