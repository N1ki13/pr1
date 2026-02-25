using System;

namespace ReportMaster.Models
{
    /// Запись о финансовой операции
    public class FinanceRecord : Record
    {
        public decimal Amount { get; set; }

        public string FormattedAmount
        {
            get
            {
                string sign = Amount >= 0 ? "+" : "";
                return $"{sign}{Amount:N2} ₽";
            }
        }

        public FinanceRecord()
        {
            Category = "Расход";
        }
    }
}