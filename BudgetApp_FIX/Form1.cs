using Budget_Tracker;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BudgetApp
{
    public partial class Form1 : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        private List<Expense> expenses = new List<Expense>();
        private const string DataFile = "expenses.json";
        private System.Windows.Forms.Timer autoSaveTimer;

        public Form1()
        {
            InitializeComponent();
            LoadData();
            SetupAutoSave();
            logger.Info("Приложение запущено");
            RefreshGrid();
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(DataFile))
                {
                    var json = File.ReadAllText(DataFile);
                    var data = JsonConvert.DeserializeObject<SaveData>(json);
                    if (data != null)
                    {
                        expenses = data.Expenses ?? new List<Expense>();
                        nudLimit.Value = data.MonthLimit > 0 ? data.MonthLimit : 0;

                        if (expenses.Count > 0)
                        {
                            var maxId = 0;
                            foreach (var exp in expenses)
                            {
                                if (exp.Id > maxId) maxId = exp.Id;
                            }
                            Expense.SetCounter(maxId);
                        }
                    }
                    logger.Info("Данные загружены из файла");
                }
            }
            catch (Exception ex)
            {
                logger.Error("Ошибка загрузки: " + ex.Message);
                MessageBox.Show("Ошибка загрузки файла: " + ex.Message);
            }
        }

        private void SaveData()
        {
            try
            {
                var data = new SaveData
                {
                    Expenses = expenses,
                    MonthLimit = nudLimit.Value
                };
                var json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(DataFile, json);
                logger.Info("Данные сохранены в файл");
            }
            catch (Exception ex)
            {
                logger.Error("Ошибка сохранения: " + ex.Message);
            }
        }

        private void SetupAutoSave()
        {
            autoSaveTimer = new System.Windows.Forms.Timer();
            autoSaveTimer.Interval = 30000;
            autoSaveTimer.Tick += (s, e) =>
            {
                SaveData();
                logger.Info("Автосохранение");
            };
            autoSaveTimer.Start();
        }

        private void RefreshGrid()
        {
            var selectedCategory = cmbFilter.SelectedItem?.ToString();
            var selectedDate = dtpMonth.Value;

            var filtered = expenses.Where(e =>
                e.Date.Year == selectedDate.Year &&
                e.Date.Month == selectedDate.Month
            ).ToList();

            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Все")
                filtered = filtered.Where(e => e.Category == selectedCategory).ToList();

            dgvExpenses.Rows.Clear();
            foreach (var exp in filtered)
            {
                dgvExpenses.Rows.Add(exp.Id, exp.Name, exp.Amount, exp.Category,
                    exp.Date.ToShortDateString(), exp.IsMandatory);
            }

            UpdateBudgetInfo(selectedDate);
        }

        private void UpdateBudgetInfo(DateTime month)
        {
            var total = expenses
                .Where(e => e.Date.Year == month.Year && e.Date.Month == month.Month)
                .Sum(e => e.Amount);

            var limit = nudLimit.Value;
            lblRemaining.Text = $"Остаток: {limit - total:F2} руб.";

            if (limit > 0)
            {
                var percent = (int)Math.Min((total / limit) * 100, 100);
                progressBudget.Value = percent;
            }
            else
            {
                progressBudget.Value = 0;
            }

            if (limit > 0 && total > limit)
            {
                statusStrip1.BackColor = Color.Red;
                lblStatus.Text = $"⚠ ПРЕВЫШЕНИЕ БЮДЖЕТА на {total - limit:F2} руб.!";
                logger.Warn($"Превышение бюджета на {total - limit:F2} руб.");
            }
            else
            {
                statusStrip1.BackColor = SystemColors.Control;
                lblStatus.Text = "Бюджет в норме";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new Form2();
            if (form.ShowDialog() == DialogResult.OK)
            {
                expenses.Add(form.Result);
                logger.Info($"Добавлен расход: {form.Result.Name}, {form.Result.Amount} руб., {form.Result.Category}");
                SaveData();
                RefreshGrid();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow == null) return;

            var id = (int)dgvExpenses.CurrentRow.Cells[0].Value;
            var exp = expenses.FirstOrDefault(x => x.Id == id);
            if (exp == null) return;

            var oldInfo = $"{exp.Name}, {exp.Amount} руб., {exp.Category}";

            var form = new Form2(exp);
            if (form.ShowDialog() == DialogResult.OK)
            {
                var idx = expenses.IndexOf(exp);
                expenses[idx] = form.Result;
                var newInfo = $"{form.Result.Name}, {form.Result.Amount} руб., {form.Result.Category}";
                logger.Info($"Редактирование: [{oldInfo}] → [{newInfo}]");
                SaveData();
                RefreshGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow == null) return;

            var id = (int)dgvExpenses.CurrentRow.Cells[0].Value;
            var exp = expenses.FirstOrDefault(x => x.Id == id);
            if (exp == null) return;

            var res = MessageBox.Show($"Удалить расход «{exp.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                expenses.Remove(exp);
                logger.Info($"Удалён расход: {exp.Name}, {exp.Amount} руб.");
                SaveData();
                RefreshGrid();
            }
        }

        private void btnClearMonth_Click(object sender, EventArgs e)
        {
            var month = dtpMonth.Value;
            var res = MessageBox.Show(
                $"Удалить ВСЕ траты за {month:MMMM yyyy}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                expenses.RemoveAll(x => x.Date.Year == month.Year && x.Date.Month == month.Month);
                logger.Info($"Очищены все траты за {month:MMMM yyyy}");
                SaveData();
                RefreshGrid();
            }
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            var month = dtpMonth.Value;
            var monthExpenses = expenses
                .Where(x => x.Date.Year == month.Year && x.Date.Month == month.Month)
                .ToList();
            var form = new Form3(monthExpenses, month);
            form.ShowDialog();
        }

        private void nudLimit_ValueChanged(object sender, EventArgs e)
        {
            logger.Info($"Изменён лимит бюджета: {nudLimit.Value} руб.");
            UpdateBudgetInfo(dtpMonth.Value);
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e) => RefreshGrid();
        private void dtpMonth_ValueChanged(object sender, EventArgs e) => RefreshGrid();

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveData();
            autoSaveTimer.Stop();
            logger.Info("Приложение закрыто");
            base.OnFormClosing(e);
        }
    }
}