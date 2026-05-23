using System;

namespace Budget_Tracker
{
    public class Expense
    {
        private static int _idCounter = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsMandatory { get; set; }

        public static int NextId()
        {
            return _idCounter++;
        }

        public static void SetCounter(int maxId)
        {
            if (maxId >= _idCounter)
                _idCounter = maxId + 1;
        }
    }

    public class SaveData
    {
        public System.Collections.Generic.List<Expense> Expenses { get; set; }
        public decimal MonthLimit { get; set; }
    }
}