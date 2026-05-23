using Budget_Tracker;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BudgetApp
{
    public partial class Form3 : Form
    {
        public Form3(List<Expense> expenses, DateTime month)
        {
            InitializeComponent();
            this.Text = $"Статистика за {month:MMMM yyyy}";

            var grouped = expenses
                .GroupBy(e => e.Category)
                .Select(g => new { Category = g.Key, Total = g.Sum(x => x.Amount), Count = g.Count() })
                .OrderByDescending(x => x.Total)
                .ToList();

            dgvStats.Rows.Clear();
            var grandTotal = expenses.Sum(e => e.Amount);

            foreach (var g in grouped)
            {
                var percent = grandTotal > 0 ? (g.Total / grandTotal * 100) : 0;
                dgvStats.Rows.Add(g.Category, g.Count, $"{g.Total:F2}", $"{percent:F1}%");
            }

            dgvStats.Rows.Add("ИТОГО", expenses.Count, $"{grandTotal:F2}", "100%");
            var lastRow = dgvStats.Rows[dgvStats.Rows.Count - 1];
            lastRow.DefaultCellStyle.Font = new System.Drawing.Font(dgvStats.Font, System.Drawing.FontStyle.Bold);

            lblTotal.Text = $"Всего потрачено: {grandTotal:F2} руб. | Записей: {expenses.Count}";
        }
    }
}