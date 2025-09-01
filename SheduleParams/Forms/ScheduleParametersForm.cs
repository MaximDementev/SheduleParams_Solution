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
        private Dictionary<string, string> _sharedParametersGuidMap;

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует форму с данными о параметрах спецификации
        /// </summary>
        public ScheduleParametersForm(List<ScheduleParameterInfo> parameterData, Document document)
        {
            _parameterData = parameterData ?? new List<ScheduleParameterInfo>();
            _document = document;
            _sharedParametersGuidMap = new Dictionary<string, string>();

            InitializeComponent();
            LoadSettings();
            ConfigureDataGridView();
            LoadSharedParametersFile();
            UpdateParameterGuids();
            LoadParameterData();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Загружает настройки плагина
        /// </summary>
        private void LoadSettings()
        {
            _settings = PluginSettings.LoadSettings();
            textBoxSharedParamsFile.Text = _settings.SharedParametersFilePath;
        }

        /// <summary>
        /// Сохраняет настройки плагина
        /// </summary>
        private void SaveSettings()
        {
            _settings.SharedParametersFilePath = textBoxSharedParamsFile.Text;
            PluginSettings.SaveSettings(_settings);
        }

        /// <summary>
        /// Загружает файл общих параметров
        /// </summary>
        private void LoadSharedParametersFile()
        {
            if (!string.IsNullOrEmpty(_settings.SharedParametersFilePath))
            {
                _sharedParametersGuidMap = SharedParametersFileReader.ReadSharedParameters(_settings.SharedParametersFilePath);
            }
        }

        /// <summary>
        /// Обновляет GUID общих параметров в данных
        /// </summary>
        private void UpdateParameterGuids()
        {
            foreach (var param in _parameterData.Where(p => p.ParameterType == AppConstants.SharedParameterType))
            {
                if (_sharedParametersGuidMap.TryGetValue(param.ParameterName, out var guid))
                {
                    param.Definition = $"{param.ParameterName} (GUID: {guid})";
                }
                else
                {
                    param.Definition = $"{param.ParameterName} (GUID: ---)";
                }
            }
        }

        /// <summary>
        /// Загружает данные о параметрах в таблицу
        /// </summary>
        private void LoadParameterData()
        {
            dataGridViewParameters.Rows.Clear();

            foreach (var param in _parameterData.OrderBy(p => p.Order))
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
                    LoadSharedParametersFile();
                    UpdateParameterGuids();
                    LoadParameterData();
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки обновления общих параметров
        /// </summary>
        private void buttonUpdateSharedParams_Click(object sender, System.EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                saveFileDialog.Title = "Выберите место для сохранения резервной копии";
                saveFileDialog.FileName = "SharedParametersBackup.json";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var result = SharedParameterUpdater.UpdateSharedParameters(_document, saveFileDialog.FileName);
                    MessageBox.Show(result, "Результат обновления", MessageBoxButtons.OK,
                        result.StartsWith("Успешно") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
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
