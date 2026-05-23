using Budget_Tracker;
using Microsoft.VisualBasic;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BudgetApp
{
    public partial class Form2 : Form
    {
        public Expense Result { get; private set; }
        private Expense _editingExpense;

        public Form2()
        {
            InitializeComponent();
            _editingExpense = null;
            dtpDate.Value = DateTime.Today;
        }

        public Form2(Expense expense)
        {
            InitializeComponent();
            _editingExpense = expense;
            txtName.Text = expense.Name;
            nudAmount.Value = expense.Amount;
            cmbCategory.SelectedItem = expense.Category;
            dtpDate.Value = expense.Date;
            chkMandatory.Checked = expense.IsMandatory;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название траты!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudAmount.Value <= 0)
            {
                MessageBox.Show("Сумма должна быть больше 0!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result = new Expense
            {
                Id = _editingExpense?.Id ?? Expense.NextId(),
                Name = txtName.Text.Trim(),
                Amount = nudAmount.Value,
                Category = cmbCategory.SelectedItem.ToString(),
                Date = dtpDate.Value,
                IsMandatory = chkMandatory.Checked
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}