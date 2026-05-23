namespace BudgetApp
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.chkMandatory = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            this.SuspendLayout();

            // lblName
            this.lblName.Text = "Название:";
            this.lblName.Location = new System.Drawing.Point(15, 20);
            this.lblName.Size = new System.Drawing.Size(120, 20);

            // txtName
            this.txtName.Location = new System.Drawing.Point(145, 17);
            this.txtName.Size = new System.Drawing.Size(220, 20);
            this.txtName.Name = "txtName";

            // lblAmount
            this.lblAmount.Text = "Сумма (руб.):";
            this.lblAmount.Location = new System.Drawing.Point(15, 55);
            this.lblAmount.Size = new System.Drawing.Size(120, 20);

            // nudAmount
            this.nudAmount.Location = new System.Drawing.Point(145, 52);
            this.nudAmount.Size = new System.Drawing.Size(220, 20);
            this.nudAmount.Minimum = 0;
            this.nudAmount.Maximum = 1000000;
            this.nudAmount.DecimalPlaces = 2;
            this.nudAmount.Increment = (decimal)0.01;
            this.nudAmount.Name = "nudAmount";

            // lblCategory
            this.lblCategory.Text = "Категория:";
            this.lblCategory.Location = new System.Drawing.Point(15, 90);
            this.lblCategory.Size = new System.Drawing.Size(120, 20);

            // cmbCategory
            this.cmbCategory.Location = new System.Drawing.Point(145, 87);
            this.cmbCategory.Size = new System.Drawing.Size(220, 20);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Items.AddRange(new object[] { "Еда", "Транспорт", "Развлечения", "Здоровье", "Остальное" });
            this.cmbCategory.SelectedIndex = 0;

            // lblDate
            this.lblDate.Text = "Дата:";
            this.lblDate.Location = new System.Drawing.Point(15, 125);
            this.lblDate.Size = new System.Drawing.Size(120, 20);

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(145, 122);
            this.dtpDate.Size = new System.Drawing.Size(220, 20);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Name = "dtpDate";

            // chkMandatory
            this.chkMandatory.Text = "Обязательная трата (коммуналка, кредит и т.п.)";
            this.chkMandatory.Location = new System.Drawing.Point(15, 158);
            this.chkMandatory.Size = new System.Drawing.Size(350, 20);
            this.chkMandatory.Name = "chkMandatory";

            // btnSave
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(110, 195);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Name = "btnSave";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(225, 195);
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // Form2
            this.ClientSize = new System.Drawing.Size(390, 240);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblName, this.txtName,
                this.lblAmount, this.nudAmount,
                this.lblCategory, this.cmbCategory,
                this.lblDate, this.dtpDate,
                this.chkMandatory,
                this.btnSave, this.btnCancel
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.Text = "Расход";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.CheckBox chkMandatory;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        #region Windows Form Designer generated code

        #endregion
    }
}