using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyWeddingManager.Application.Common.DTOS
{
    public class ExpenseDTO
    {
        public string Title { get; private set; } = string.Empty;
        public decimal Amount { get; private set; } = 0;
        public DateTime? PaymentDueDate { get; private set; }
        public String Status { get; private set; }
    }
}