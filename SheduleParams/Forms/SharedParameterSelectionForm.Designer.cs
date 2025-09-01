using System.Windows.Forms;

namespace MagicEntry.Plugins.SheduleParams.Forms
{
    partial class SharedParameterSelectionForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridViewSharedParams;
        private Button buttonOK;
        private Button buttonCancel;
        private Button buttonSelectAll;
        private Button buttonDeselectAll;
        private Label labelTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewSharedParams = new DataGridView();
            this.buttonOK = new Button();
            this.buttonCancel = new Button();
            this.buttonSelectAll = new Button();
            this.buttonDeselectAll = new Button();
            this.labelTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSharedParams)).BeginInit();
            this.SuspendLayout();

            // labelTitle
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(12, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(300, 15);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Выберите общие параметры для обновления:";

            // dataGridViewSharedParams
            this.dataGridViewSharedParams.AllowUserToAddRows = false;
            this.dataGridViewSharedParams.AllowUserToDeleteRows = false;
            this.dataGridViewSharedParams.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) | AnchorStyles.Left) | AnchorStyles.Right)));
            this.dataGridViewSharedParams.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSharedParams.Location = new System.Drawing.Point(12, 35);
            this.dataGridViewSharedParams.Name = "dataGridViewSharedParams";
            this.dataGridViewSharedParams.RowHeadersVisible = false;
            this.dataGridViewSharedParams.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewSharedParams.Size = new System.Drawing.Size(760, 350);
            this.dataGridViewSharedParams.TabIndex = 1;

            // buttonSelectAll
            this.buttonSelectAll.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.buttonSelectAll.Location = new System.Drawing.Point(12, 395);
            this.buttonSelectAll.Name = "buttonSelectAll";
            this.buttonSelectAll.Size = new System.Drawing.Size(100, 30);
            this.buttonSelectAll.TabIndex = 2;
            this.buttonSelectAll.Text = "Выбрать все";
            this.buttonSelectAll.UseVisualStyleBackColor = true;
            this.buttonSelectAll.Click += new System.EventHandler(this.buttonSelectAll_Click);

            // buttonDeselectAll
            this.buttonDeselectAll.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.buttonDeselectAll.Location = new System.Drawing.Point(118, 395);
            this.buttonDeselectAll.Name = "buttonDeselectAll";
            this.buttonDeselectAll.Size = new System.Drawing.Size(100, 30);
            this.buttonDeselectAll.TabIndex = 3;
            this.buttonDeselectAll.Text = "Снять все";
            this.buttonDeselectAll.UseVisualStyleBackColor = true;
            this.buttonDeselectAll.Click += new System.EventHandler(this.buttonDeselectAll_Click);

            // buttonOK
            this.buttonOK.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.buttonOK.Location = new System.Drawing.Point(616, 395);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(75, 30);
            this.buttonOK.TabIndex = 4;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);

            // buttonCancel
            this.buttonCancel.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Right)));
            this.buttonCancel.DialogResult = DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(697, 395);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(75, 30);
            this.buttonCancel.TabIndex = 5;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);

            // SharedParameterSelectionForm
            this.AcceptButton = this.buttonOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(784, 437);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonDeselectAll);
            this.Controls.Add(this.buttonSelectAll);
            this.Controls.Add(this.dataGridViewSharedParams);
            this.Controls.Add(this.labelTitle);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "SharedParameterSelectionForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Выбор общих параметров";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSharedParams)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewSharedParams.Columns.Clear();

            // Столбец для выбора (checkbox)
            var selectColumn = new DataGridViewCheckBoxColumn
            {
                Name = "Select",
                HeaderText = "Выбрать",
                Width = 70,
                ReadOnly = false
            };
            dataGridViewSharedParams.Columns.Add(selectColumn);

            // Столбец имени параметра
            var nameColumn = new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Имя параметра",
                Width = 250,
                ReadOnly = true
            };
            dataGridViewSharedParams.Columns.Add(nameColumn);

            // Столбец GUID
            var guidColumn = new DataGridViewTextBoxColumn
            {
                Name = "GUID",
                HeaderText = "GUID",
                Width = 280,
                ReadOnly = true
            };
            dataGridViewSharedParams.Columns.Add(guidColumn);

            // Столбец категорий
            var categoriesColumn = new DataGridViewTextBoxColumn
            {
                Name = "Categories",
                HeaderText = "Категории",
                Width = 200,
                ReadOnly = true
            };
            dataGridViewSharedParams.Columns.Add(categoriesColumn);
        }
    }
}
