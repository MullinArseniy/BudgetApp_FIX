namespace BudgetApp
{
    partial class Form3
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
            this.dgvStats = new System.Windows.Forms.DataGridView();
            this.colStatCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatPercent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).BeginInit();
            this.SuspendLayout();

            // dgvStats
            this.dgvStats.Location = new System.Drawing.Point(12, 12);
            this.dgvStats.Size = new System.Drawing.Size(560, 280);
            this.dgvStats.AllowUserToAddRows = false;
            this.dgvStats.ReadOnly = true;
            this.dgvStats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStats.Name = "dgvStats";

            this.colStatCategory.HeaderText = "Категория";
            this.colStatCategory.Name = "colStatCategory";

            this.colStatCount.HeaderText = "Количество";
            this.colStatCount.Name = "colStatCount";

            this.colStatTotal.HeaderText = "Сумма (руб.)";
            this.colStatTotal.Name = "colStatTotal";

            this.colStatPercent.HeaderText = "% от общего";
            this.colStatPercent.Name = "colStatPercent";

            this.dgvStats.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colStatCategory, this.colStatCount, this.colStatTotal, this.colStatPercent });

            // lblTotal
            this.lblTotal.Location = new System.Drawing.Point(12, 300);
            this.lblTotal.Size = new System.Drawing.Size(560, 20);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "";

            // btnClose
            this.btnClose.Text = "Закрыть";
            this.btnClose.Location = new System.Drawing.Point(242, 330);
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.Name = "btnClose";
            this.btnClose.Click += (s, e) => this.Close();

            // Form3
            this.ClientSize = new System.Drawing.Size(584, 375);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvStats, this.lblTotal, this.btnClose });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form3";
            this.Text = "Статистика";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)(this.dgvStats)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvStats;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatPercent;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnClose;

    }
}