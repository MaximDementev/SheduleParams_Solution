using MagicEntry.Plugins.SheduleParams.Constants;
using MagicEntry.Plugins.SheduleParams.Models;
using MagicEntry.Plugins.SheduleParams.Services;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using Autodesk.Revit.DB;

namespace MagicEntry.Plugins.SheduleParams.Forms
{
    /// <summary>
    /// Форма для отображения параметров спецификации в виде таблицы.
    /// </summary>
    public partial class ScheduleParametersForm : System.Windows.Forms.Form
    {
        #region Fields

        private readonly List<ScheduleParameterInfo> _parameterData;
        private readonly Document _document;
        private PluginSettingsData _settings;
        private List<ScheduleParameterInfo> _filteredParameterData;

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует форму с данными о параметрах спецификации
        /// </summary>
        public ScheduleParametersForm(List<ScheduleParameterInfo> parameterData, Document document)
        {
            _parameterData = parameterData ?? new List<ScheduleParameterInfo>();
            _document = document;
            _filteredParameterData = new List<ScheduleParameterInfo>(_parameterData);

            InitializeComponent();
            LoadSettings();
            ConfigureDataGridView();
            LoadParameterData();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Загружает настройки плагина
        /// </summary>
        private void LoadSettings()
        {
            _settings = PluginSettings.Load();
            textBoxSharedParamsFile.Text = _settings.SharedParametersFilePath;
        }

        /// <summary>
        /// Сохраняет настройки плагина
        /// </summary>
        private void SaveSettings()
        {
            _settings.SharedParametersFilePath = textBoxSharedParamsFile.Text;
            PluginSettings.Save(_settings);
        }

        /// <summary>
        /// Применяет фильтры к данным параметров
        /// </summary>
        private void ApplyFilters()
        {
            _filteredParameterData.Clear();

            foreach (var param in _parameterData)
            {
                bool shouldShow = false;

                if (checkBoxSystemParams.Checked && param.ParameterType == AppConstants.SystemParameterType)
                    shouldShow = true;
                else if (checkBoxSharedParams.Checked && param.ParameterType == AppConstants.SharedParameterType)
                    shouldShow = true;
                else if (checkBoxProjectParams.Checked && param.ParameterType == AppConstants.ProjectParameterType)
                    shouldShow = true;
                else if (checkBoxCalculatedParams.Checked && param.ParameterType == AppConstants.CalculatedParameterType)
                    shouldShow = true;
                else if (checkBoxCombinedParams.Checked && param.ParameterType == AppConstants.CombinedParameterType)
                    shouldShow = true;

                if (shouldShow)
                {
                    _filteredParameterData.Add(param);
                }
            }

            LoadParameterData();
        }

        /// <summary>
        /// Загружает данные о параметрах в таблицу
        /// </summary>
        private void LoadParameterData()
        {
            dataGridViewParameters.Rows.Clear();

            foreach (var param in _filteredParameterData.OrderBy(p => p.Order))
            {
                var row = new DataGridViewRow();
                row.CreateCells(dataGridViewParameters);

                if (row.Cells.Count >= 8)
                {
                    row.Cells[0].Value = param.Order;
                    row.Cells[1].Value = param.ParameterType ?? "";
                    row.Cells[2].Value = param.ParameterName ?? "";
                    row.Cells[3].Value = param.Definition ?? "";
                    row.Cells[4].Value = param.InstanceType ?? "";
                    row.Cells[5].Value = param.Categories != null ? string.Join(", ", param.Categories) : "";
                    row.Cells[6].Value = param.CombinedParameters != null ? string.Join(", ", param.CombinedParameters) : "";
                    row.Cells[7].Value = param.IsHidden;

                    dataGridViewParameters.Rows.Add(row);
                }
            }
        }

        /// <summary>
        /// Обработчик изменения состояния фильтров
        /// </summary>
        private void FilterCheckBox_CheckedChanged(object sender, System.EventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Обработчик нажатия кнопки выбора файла общих параметров
        /// </summary>
        private void buttonBrowseSharedParams_Click(object sender, System.EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Файлы общих параметров (*.txt)|*.txt|Все файлы (*.*)|*.*";
                openFileDialog.Title = "Выберите файл общих параметров";

                if (!string.IsNullOrEmpty(textBoxSharedParamsFile.Text))
                {
                    openFileDialog.InitialDirectory = Path.GetDirectoryName(textBoxSharedParamsFile.Text);
                }

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    textBoxSharedParamsFile.Text = openFileDialog.FileName;
                    SaveSettings();
                    ReloadParameterAnalysis();
                }
            }
        }

        /// <summary>
        /// Перезагружает анализ параметров с учетом нового файла общих параметров
        /// </summary>
        private void ReloadParameterAnalysis()
        {
            try
            {
                // Получаем активную спецификацию из документа
                var activeView = _document.ActiveView;
                if (activeView is ViewSchedule schedule)
                {
                    var analyzer = new ScheduleParameterAnalyzer(_document);
                    var newParameterData = analyzer.AnalyzeScheduleParameters(schedule);

                    _parameterData.Clear();
                    _parameterData.AddRange(newParameterData);

                    ApplyFilters();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при перезагрузке анализа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки обновления общих параметров
        /// </summary>
        private void buttonUpdateSharedParams_Click(object sender, System.EventArgs e)
        {
            var sharedParameters = _parameterData.Where(p => p.ParameterType == AppConstants.SharedParameterType).ToList();

            if (!sharedParameters.Any())
            {
                MessageBox.Show("В спецификации нет общих параметров для обновления.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var selectionForm = new SharedParameterSelectionForm(sharedParameters))
            {
                if (selectionForm.ShowDialog() == DialogResult.OK && selectionForm.SelectedParameters.Any())
                {
                    using (var saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                        saveFileDialog.Title = "Выберите место для сохранения резервной копии";
                        saveFileDialog.FileName = "SharedParametersBackup.json";

                        if (saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            var result = SharedParameterUpdater.UpdateSelectedSharedParameters(
                                _document, selectionForm.SelectedParameters, saveFileDialog.FileName);
                            MessageBox.Show(result, "Результат обновления", MessageBoxButtons.OK,
                                result.StartsWith("Успешно") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки закрытия
        /// </summary>
        private void buttonClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}
