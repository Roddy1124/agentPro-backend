using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyWeddingManager.Application.Common.Dtos
{
    public class ExpenseDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; } = 0;
        public DateTime? PaymentDueDate { get; set; }
        public string Status { get; set; }
        public String Name { get; set; }
    }
}