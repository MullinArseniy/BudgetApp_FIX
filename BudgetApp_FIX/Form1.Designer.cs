using static System.Net.Mime.MediaTypeNames;

namespace BudgetApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.dgvExpenses = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMandatory = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClearMonth = new System.Windows.Forms.Button();
            this.lblLimit = new System.Windows.Forms.Label();
            this.nudLimit = new System.Windows.Forms.NumericUpDown();
            this.progressBudget = new System.Windows.Forms.ProgressBar();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblFilterCat = new System.Windows.Forms.Label();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.dtpMonth = new System.Windows.Forms.DateTimePicker();
            this.btnStats = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.grpBudget = new System.Windows.Forms.GroupBox();
            this.grpFilter = new System.Windows.Forms.GroupBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.grpBudget.SuspendLayout();
            this.grpFilter.SuspendLayout();
            this.SuspendLayout();

            // dgvExpenses
            this.dgvExpenses.Location = new System.Drawing.Point(12, 12);
            this.dgvExpenses.Size = new System.Drawing.Size(760, 300);
            this.dgvExpenses.AllowUserToAddRows = false;
            this.dgvExpenses.ReadOnly = true;
            this.dgvExpenses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpenses.MultiSelect = false;
            this.dgvExpenses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExpenses.Name = "dgvExpenses";
            this.dgvExpenses.TabIndex = 0;

            // Columns
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.Visible = false;

            this.colName.HeaderText = "Название";
            this.colName.Name = "colName";

            this.colAmount.HeaderText = "Сумма (руб.)";
            this.colAmount.Name = "colAmount";

            this.colCategory.HeaderText = "Категория";
            this.colCategory.Name = "colCategory";

            this.colDate.HeaderText = "Дата";
            this.colDate.Name = "colDate";

            this.colMandatory.HeaderText = "Обязательная";
            this.colMandatory.Name = "colMandatory";

            this.dgvExpenses.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colName, this.colAmount, this.colCategory,
                this.colDate, this.colMandatory });

            // grpButtons
            this.grpButtons.Text = "Управление";
            this.grpButtons.Location = new System.Drawing.Point(12, 320);
            this.grpButtons.Size = new System.Drawing.Size(760, 60);
            this.grpButtons.Name = "grpButtons";

            // btnAdd
            this.btnAdd.Text = "Добавить расход";
            this.btnAdd.Location = new System.Drawing.Point(10, 20);
            this.btnAdd.Size = new System.Drawing.Size(150, 30);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.Location = new System.Drawing.Point(170, 20);
            this.btnEdit.Size = new System.Drawing.Size(150, 30);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Location = new System.Drawing.Point(330, 20);
            this.btnDelete.Size = new System.Drawing.Size(150, 30);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnClearMonth
            this.btnClearMonth.Text = "Очистить за месяц";
            this.btnClearMonth.Location = new System.Drawing.Point(490, 20);
            this.btnClearMonth.Size = new System.Drawing.Size(160, 30);
            this.btnClearMonth.Name = "btnClearMonth";
            this.btnClearMonth.Click += new System.EventHandler(this.btnClearMonth_Click);

            this.grpButtons.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnAdd, this.btnEdit, this.btnDelete, this.btnClearMonth });

            // grpBudget
            this.grpBudget.Text = "Бюджет";
            this.grpBudget.Location = new System.Drawing.Point(12, 390);
            this.grpBudget.Size = new System.Drawing.Size(370, 100);
            this.grpBudget.Name = "grpBudget";

            // lblLimit
            this.lblLimit.Text = "Лимит на месяц (руб.):";
            this.lblLimit.Location = new System.Drawing.Point(10, 25);
            this.lblLimit.Size = new System.Drawing.Size(150, 20);
            this.lblLimit.Name = "lblLimit";

            // nudLimit
            this.nudLimit.Location = new System.Drawing.Point(170, 22);
            this.nudLimit.Size = new System.Drawing.Size(150, 20);
            this.nudLimit.Maximum = 10000000;
            this.nudLimit.Minimum = 0;
            this.nudLimit.DecimalPlaces = 2;
            this.nudLimit.Name = "nudLimit";
            this.nudLimit.ValueChanged += new System.EventHandler(this.nudLimit_ValueChanged);

            // progressBudget
            this.progressBudget.Location = new System.Drawing.Point(10, 50);
            this.progressBudget.Size = new System.Drawing.Size(310, 20);
            this.progressBudget.Name = "progressBudget";

            // lblRemaining
            this.lblRemaining.Text = "Остаток: 0 руб.";
            this.lblRemaining.Location = new System.Drawing.Point(10, 75);
            this.lblRemaining.Size = new System.Drawing.Size(310, 20);
            this.lblRemaining.Name = "lblRemaining";

            this.grpBudget.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLimit, this.nudLimit, this.progressBudget, this.lblRemaining });

            // grpFilter
            this.grpFilter.Text = "Фильтры и статистика";
            this.grpFilter.Location = new System.Drawing.Point(400, 390);
            this.grpFilter.Size = new System.Drawing.Size(372, 100);
            this.grpFilter.Name = "grpFilter";

            // lblFilterCat
            this.lblFilterCat.Text = "Категория:";
            this.lblFilterCat.Location = new System.Drawing.Point(10, 25);
            this.lblFilterCat.Size = new System.Drawing.Size(80, 20);
            this.lblFilterCat.Name = "lblFilterCat";

            // cmbFilter
            this.cmbFilter.Location = new System.Drawing.Point(95, 22);
            this.cmbFilter.Size = new System.Drawing.Size(130, 20);
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Items.AddRange(new object[] { "Все", "Еда", "Транспорт", "Развлечения", "Здоровье", "Остальное" });
            this.cmbFilter.SelectedIndex = 0;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);

            // lblMonth
            this.lblMonth.Text = "Месяц:";
            this.lblMonth.Location = new System.Drawing.Point(10, 55);
            this.lblMonth.Size = new System.Drawing.Size(80, 20);
            this.lblMonth.Name = "lblMonth";

            // dtpMonth
            this.dtpMonth.Location = new System.Drawing.Point(95, 52);
            this.dtpMonth.Size = new System.Drawing.Size(130, 20);
            this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMonth.CustomFormat = "MMMM yyyy";
            this.dtpMonth.ShowUpDown = true;
            this.dtpMonth.Name = "dtpMonth";
            this.dtpMonth.ValueChanged += new System.EventHandler(this.dtpMonth_ValueChanged);

            // btnStats
            this.btnStats.Text = "Статистика";
            this.btnStats.Location = new System.Drawing.Point(240, 35);
            this.btnStats.Size = new System.Drawing.Size(120, 40);
            this.btnStats.Name = "btnStats";
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);

            this.grpFilter.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFilterCat, this.cmbFilter, this.lblMonth, this.dtpMonth, this.btnStats });

            // statusStrip1
            this.statusStrip1.Name = "statusStrip1";
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Бюджет в норме";
            this.statusStrip1.Items.Add(this.lblStatus);

            // Form1
            this.ClientSize = new System.Drawing.Size(784, 511);
            this.Controls.Add(this.dgvExpenses);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpBudget);
            this.Controls.Add(this.grpFilter);
            this.Controls.Add(this.statusStrip1);
            this.Name = "Form1";
            this.Text = "Учёт личных финансов";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dgvExpenses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.grpBudget.ResumeLayout(false);
            this.grpFilter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvExpenses;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colMandatory;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClearMonth;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.NumericUpDown nudLimit;
        private System.Windows.Forms.ProgressBar progressBudget;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblFilterCat;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.DateTimePicker dtpMonth;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.GroupBox grpButtons;
        private System.Windows.Forms.GroupBox grpBudget;
        private System.Windows.Forms.GroupBox grpFilter;

        #region Windows Form Designer generated code


        #endregion
    }
}