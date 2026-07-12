// Domain/Entities/Expense.cs
using MyWeddingManager.Domain.constants;

namespace MyWeddingManager.Domain.Entities
{
    public class Expense
    {
        public string Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public decimal Amount { get; private set; }
        public DateTime? PaymentDueDate { get; private set; }
        public ExpenseStatus Status { get; private set; } = ExpenseStatus.Unpaid;
        public string? IdPartner { get; private set; }
        public Partner? Partner { get; private set; }

        public string WeddingId { get; private set; }
        public Wedding? Wedding { get; private set; }

        private Expense()
        {
            Id = Guid.NewGuid().ToString();
        } // EF Core

        public Expense(string title, decimal amount, DateTime? paymentDueDate, Partner partner)
        {

            Title = title;
            Amount = amount;
            PaymentDueDate = paymentDueDate;
            Partner = partner;
            IdPartner = partner.Id;
        }

        public void UpdateAmount(decimal amount)
        {
            Amount = amount;
        }

        public void UpdateTitle(string title)
        {
            Title = title;
        }

        public void UpdatePaymentDueDate(DateTime? paymentDueDate)
        {
            PaymentDueDate = paymentDueDate;
        }

        public void MarkAsPaid()
        {
            Status = ExpenseStatus.Paid;
        }

        public void MarkAsUnpaid()
        {
            Status = ExpenseStatus.Unpaid;
        }

        public void AssignPartner(Partner partner)
        {
            IdPartner = partner.Id;
        }

        public void RemovePartner(Partner partner)
        {
            IdPartner = null;
            Partner = null;
        }
    }
}
