namespace MagicEntry.Plugins.SheduleParams.Forms
{
    partial class ScheduleParametersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewParameters;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.TextBox textBoxSharedParamsFile;
        private System.Windows.Forms.Button buttonBrowseSharedParams;
        private System.Windows.Forms.Button buttonUpdateSharedParams;
        private System.Windows.Forms.Label labelSharedParamsFile;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.CheckBox checkBoxSystemParams;
        private System.Windows.Forms.CheckBox checkBoxSharedParams;
        private System.Windows.Forms.CheckBox checkBoxProjectParams;
        private System.Windows.Forms.CheckBox checkBoxCalculatedParams;
        private System.Windows.Forms.CheckBox checkBoxCombinedParams;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewParameters = new System.Windows.Forms.DataGridView();
            this.buttonClose = new System.Windows.Forms.Button();
            this.textBoxSharedParamsFile = new System.Windows.Forms.TextBox();
            this.buttonBrowseSharedParams = new System.Windows.Forms.Button();
            this.buttonUpdateSharedParams = new System.Windows.Forms.Button();
            this.labelSharedParamsFile = new System.Windows.Forms.Label();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.checkBoxSystemParams = new System.Windows.Forms.CheckBox();
            this.checkBoxSharedParams = new System.Windows.Forms.CheckBox();
            this.checkBoxProjectParams = new System.Windows.Forms.CheckBox();
            this.checkBoxCalculatedParams = new System.Windows.Forms.CheckBox();
            this.checkBoxCombinedParams = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParameters)).BeginInit();
            this.groupBoxFilters.SuspendLayout();
            this.SuspendLayout();

            // dataGridViewParameters
            this.dataGridViewParameters.AllowUserToAddRows = false;
            this.dataGridViewParameters.AllowUserToDeleteRows = false;
            this.dataGridViewParameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewParameters.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewParameters.Location = new System.Drawing.Point(12, 130);
            this.dataGridViewParameters.Name = "dataGridViewParameters";
            this.dataGridViewParameters.ReadOnly = true;
            this.dataGridViewParameters.RowHeadersVisible = false;
            this.dataGridViewParameters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewParameters.Size = new System.Drawing.Size(760, 280);
            this.dataGridViewParameters.TabIndex = 6;

            // labelSharedParamsFile
            this.labelSharedParamsFile.AutoSize = true;
            this.labelSharedParamsFile.Location = new System.Drawing.Point(12, 15);
            this.labelSharedParamsFile.Name = "labelSharedParamsFile";
            this.labelSharedParamsFile.Size = new System.Drawing.Size(140, 13);
            this.labelSharedParamsFile.TabIndex = 0;
            this.labelSharedParamsFile.Text = "Файл общих параметров:";

            // textBoxSharedParamsFile
            this.textBoxSharedParamsFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSharedParamsFile.Location = new System.Drawing.Point(12, 31);
            this.textBoxSharedParamsFile.Name = "textBoxSharedParamsFile";
            this.textBoxSharedParamsFile.ReadOnly = true;
            this.textBoxSharedParamsFile.Size = new System.Drawing.Size(580, 20);
            this.textBoxSharedParamsFile.TabIndex = 1;

            // buttonBrowseSharedParams
            this.buttonBrowseSharedParams.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonBrowseSharedParams.Location = new System.Drawing.Point(598, 29);
            this.buttonBrowseSharedParams.Name = "buttonBrowseSharedParams";
            this.buttonBrowseSharedParams.Size = new System.Drawing.Size(75, 23);
            this.buttonBrowseSharedParams.TabIndex = 2;
            this.buttonBrowseSharedParams.Text = "Обзор...";
            this.buttonBrowseSharedParams.UseVisualStyleBackColor = true;
            this.buttonBrowseSharedParams.Click += new System.EventHandler(this.buttonBrowseSharedParams_Click);

            // buttonUpdateSharedParams
            this.buttonUpdateSharedParams.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonUpdateSharedParams.Location = new System.Drawing.Point(679, 29);
            this.buttonUpdateSharedParams.Name = "buttonUpdateSharedParams";
            this.buttonUpdateSharedParams.Size = new System.Drawing.Size(93, 23);
            this.buttonUpdateSharedParams.TabIndex = 3;
            this.buttonUpdateSharedParams.Text = "Обновить";
            this.buttonUpdateSharedParams.UseVisualStyleBackColor = true;
            this.buttonUpdateSharedParams.Click += new System.EventHandler(this.buttonUpdateSharedParams_Click);

            // groupBoxFilters
            this.groupBoxFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilters.Controls.Add(this.checkBoxCombinedParams);
            this.groupBoxFilters.Controls.Add(this.checkBoxCalculatedParams);
            this.groupBoxFilters.Controls.Add(this.checkBoxProjectParams);
            this.groupBoxFilters.Controls.Add(this.checkBoxSharedParams);
            this.groupBoxFilters.Controls.Add(this.checkBoxSystemParams);
            this.groupBoxFilters.Location = new System.Drawing.Point(12, 60);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(760, 60);
            this.groupBoxFilters.TabIndex = 4;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Фильтры типов параметров";

            // checkBoxSystemParams
            this.checkBoxSystemParams.AutoSize = true;
            this.checkBoxSystemParams.Checked = true;
            this.checkBoxSystemParams.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxSystemParams.Location = new System.Drawing.Point(15, 25);
            this.checkBoxSystemParams.Name = "checkBoxSystemParams";
            this.checkBoxSystemParams.Size = new System.Drawing.Size(140, 17);
            this.checkBoxSystemParams.TabIndex = 0;
            this.checkBoxSystemParams.Text = "Системные параметры";
            this.checkBoxSystemParams.UseVisualStyleBackColor = true;
            this.checkBoxSystemParams.CheckedChanged += new System.EventHandler(this.FilterCheckBox_CheckedChanged);

            // checkBoxSharedParams
            this.checkBoxSharedParams.AutoSize = true;
            this.checkBoxSharedParams.Checked = true;
            this.checkBoxSharedParams.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxSharedParams.Location = new System.Drawing.Point(170, 25);
            this.checkBoxSharedParams.Name = "checkBoxSharedParams";
            this.checkBoxSharedParams.Size = new System.Drawing.Size(120, 17);
            this.checkBoxSharedParams.TabIndex = 1;
            this.checkBoxSharedParams.Text = "Общие параметры";
            this.checkBoxSharedParams.UseVisualStyleBackColor = true;
            this.checkBoxSharedParams.CheckedChanged += new System.EventHandler(this.FilterCheckBox_CheckedChanged);

            // checkBoxProjectParams
            this.checkBoxProjectParams.AutoSize = true;
            this.checkBoxProjectParams.Checked = true;
            this.checkBoxProjectParams.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxProjectParams.Location = new System.Drawing.Point(305, 25);
            this.checkBoxProjectParams.Name = "checkBoxProjectParams";
            this.checkBoxProjectParams.Size = new System.Drawing.Size(140, 17);
            this.checkBoxProjectParams.TabIndex = 2;
            this.checkBoxProjectParams.Text = "Параметры проекта";
            this.checkBoxProjectParams.UseVisualStyleBackColor = true;
            this.checkBoxProjectParams.CheckedChanged += new System.EventHandler(this.FilterCheckBox_CheckedChanged);

            // checkBoxCalculatedParams
            this.checkBoxCalculatedParams.AutoSize = true;
            this.checkBoxCalculatedParams.Checked = true;
            this.checkBoxCalculatedParams.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCalculatedParams.Location = new System.Drawing.Point(460, 25);
            this.checkBoxCalculatedParams.Name = "checkBoxCalculatedParams";
            this.checkBoxCalculatedParams.Size = new System.Drawing.Size(180, 17);
            this.checkBoxCalculatedParams.TabIndex = 3;
            this.checkBoxCalculatedParams.Text = "Расчетные параметры";
            this.checkBoxCalculatedParams.UseVisualStyleBackColor = true;
            this.checkBoxCalculatedParams.CheckedChanged += new System.EventHandler(this.FilterCheckBox_CheckedChanged);

            // checkBoxCombinedParams
            this.checkBoxCombinedParams.AutoSize = true;
            this.checkBoxCombinedParams.Checked = true;
            this.checkBoxCombinedParams.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxCombinedParams.Location = new System.Drawing.Point(15, 45);
            this.checkBoxCombinedParams.Name = "checkBoxCombinedParams";
            this.checkBoxCombinedParams.Size = new System.Drawing.Size(200, 17);
            this.checkBoxCombinedParams.TabIndex = 4;
            this.checkBoxCombinedParams.Text = "Комбинированные параметры";
            this.checkBoxCombinedParams.UseVisualStyleBackColor = true;
            this.checkBoxCombinedParams.CheckedChanged += new System.EventHandler(this.FilterCheckBox_CheckedChanged);

            // buttonClose
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Location = new System.Drawing.Point(697, 425);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 7;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);

            // ScheduleParametersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.groupBoxFilters);
            this.Controls.Add(this.labelSharedParamsFile);
            this.Controls.Add(this.textBoxSharedParamsFile);
            this.Controls.Add(this.buttonBrowseSharedParams);
            this.Controls.Add(this.buttonUpdateSharedParams);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.dataGridViewParameters);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ScheduleParametersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Параметры спецификации";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParameters)).EndInit();
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// Настройка колонок DataGridView (вынесена отдельно)
        /// </summary>
        private void ConfigureDataGridView()
        {
            this.dataGridViewParameters.Columns.Clear();

            this.dataGridViewParameters.Columns.Add("Order", "№");
            this.dataGridViewParameters.Columns.Add("Type", "Тип параметра");
            this.dataGridViewParameters.Columns.Add("Name", "Имя параметра");
            this.dataGridViewParameters.Columns.Add("Definition", "Определение/GUID");
            this.dataGridViewParameters.Columns.Add("InstanceType", "Тип/Экземпляр");
            this.dataGridViewParameters.Columns.Add("Categories", "Категории");
            this.dataGridViewParameters.Columns.Add("CombinedParams", "Составные параметры");

            var hiddenColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn
            {
                Name = "Hidden",
                HeaderText = "Скрыт",
                ReadOnly = true
            };
            this.dataGridViewParameters.Columns.Add(hiddenColumn);

            this.dataGridViewParameters.Columns[0].Width = 50;
            this.dataGridViewParameters.Columns[1].Width = 120;
            this.dataGridViewParameters.Columns[2].Width = 200;
            this.dataGridViewParameters.Columns[3].Width = 150;
            this.dataGridViewParameters.Columns[4].Width = 100;
            this.dataGridViewParameters.Columns[5].Width = 200;
            this.dataGridViewParameters.Columns[6].Width = 200;
            this.dataGridViewParameters.Columns[7].Width = 80;
        }
    }
}
