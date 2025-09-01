using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MagicEntry.Plugins.SheduleParams.Models;

namespace MagicEntry.Plugins.SheduleParams.Forms
{
    /// <summary>
    /// Форма для выбора общих параметров для обновления
    /// </summary>
    public partial class SharedParameterSelectionForm : Form
    {
        #region Properties

        /// <summary>
        /// Выбранные параметры для обновления
        /// </summary>
        public List<ScheduleParameterInfo> SelectedParameters { get; private set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Инициализирует форму выбора общих параметров
        /// </summary>
        public SharedParameterSelectionForm(List<ScheduleParameterInfo> sharedParameters)
        {
            InitializeComponent();
            LoadSharedParameters(sharedParameters);
            SelectedParameters = new List<ScheduleParameterInfo>();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Загружает общие параметры в таблицу
        /// </summary>
        private void LoadSharedParameters(List<ScheduleParameterInfo> sharedParameters)
        {
            dataGridViewSharedParams.Rows.Clear();

            foreach (var param in sharedParameters)
            {
                int rowIndex = dataGridViewSharedParams.Rows.Add();
                DataGridViewRow row = dataGridViewSharedParams.Rows[rowIndex];

                if (row.Cells.Count >= 4)
                {
                    row.Cells[0].Value = false; // Checkbox для выбора
                    row.Cells[1].Value = param.ParameterName;
                    row.Cells[2].Value = param.Definition; // GUID
                    row.Cells[3].Value = string.Join(", ", param.Categories);
                    row.Tag = param; // Сохраняем объект параметра
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки OK
        /// </summary>
        private void buttonOK_Click(object sender, EventArgs e)
        {
            SelectedParameters.Clear();

            foreach (DataGridViewRow row in dataGridViewSharedParams.Rows)
            {
                if (row.Cells[0].Value is bool isSelected && isSelected)
                {
                    if (row.Tag is ScheduleParameterInfo param)
                    {
                        SelectedParameters.Add(param);
                    }
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки Cancel
        /// </summary>
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Выбрать все"
        /// </summary>
        private void buttonSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridViewSharedParams.Rows)
            {
                row.Cells[0].Value = true;
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Снять все"
        /// </summary>
        private void buttonDeselectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridViewSharedParams.Rows)
            {
                row.Cells[0].Value = false;
            }
        }

        #endregion
    }
}
