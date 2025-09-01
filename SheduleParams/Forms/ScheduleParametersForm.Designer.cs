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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewParameters)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewParameters
            // 
            this.dataGridViewParameters.AllowUserToAddRows = false;
            this.dataGridViewParameters.AllowUserToDeleteRows = false;
            this.dataGridViewParameters.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewParameters.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewParameters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewParameters.Location = new System.Drawing.Point(12, 70);
            this.dataGridViewParameters.Name = "dataGridViewParameters";
            this.dataGridViewParameters.ReadOnly = true;
            this.dataGridViewParameters.RowHeadersVisible = false;
            this.dataGridViewParameters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewParameters.Size = new System.Drawing.Size(760, 340);
            this.dataGridViewParameters.TabIndex = 4;
            //
            // labelSharedParamsFile
            //
            this.labelSharedParamsFile.AutoSize = true;
            this.labelSharedParamsFile.Location = new System.Drawing.Point(12, 15);
            this.labelSharedParamsFile.Name = "labelSharedParamsFile";
            this.labelSharedParamsFile.Size = new System.Drawing.Size(140, 13);
            this.labelSharedParamsFile.TabIndex = 0;
            this.labelSharedParamsFile.Text = "Файл общих параметров:";
            //
            // textBoxSharedParamsFile
            //
            this.textBoxSharedParamsFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxSharedParamsFile.Location = new System.Drawing.Point(12, 31);
            this.textBoxSharedParamsFile.Name = "textBoxSharedParamsFile";
            this.textBoxSharedParamsFile.ReadOnly = true;
            this.textBoxSharedParamsFile.Size = new System.Drawing.Size(580, 20);
            this.textBoxSharedParamsFile.TabIndex = 1;
            //
            // buttonBrowseSharedParams
            //
            this.buttonBrowseSharedParams.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonBrowseSharedParams.Location = new System.Drawing.Point(598, 29);
            this.buttonBrowseSharedParams.Name = "buttonBrowseSharedParams";
            this.buttonBrowseSharedParams.Size = new System.Drawing.Size(75, 23);
            this.buttonBrowseSharedParams.TabIndex = 2;
            this.buttonBrowseSharedParams.Text = "Обзор...";
            this.buttonBrowseSharedParams.UseVisualStyleBackColor = true;
            this.buttonBrowseSharedParams.Click += new System.EventHandler(this.buttonBrowseSharedParams_Click);
            //
            // buttonUpdateSharedParams
            //
            this.buttonUpdateSharedParams.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonUpdateSharedParams.Location = new System.Drawing.Point(679, 29);
            this.buttonUpdateSharedParams.Name = "buttonUpdateSharedParams";
            this.buttonUpdateSharedParams.Size = new System.Drawing.Size(93, 23);
            this.buttonUpdateSharedParams.TabIndex = 3;
            this.buttonUpdateSharedParams.Text = "Обновить";
            this.buttonUpdateSharedParams.UseVisualStyleBackColor = true;
            this.buttonUpdateSharedParams.Click += new System.EventHandler(this.buttonUpdateSharedParams_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Location = new System.Drawing.Point(697, 425);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 5;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // ScheduleParametersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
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
