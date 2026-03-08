using System.Text.Json.Serialization;

namespace MyWeddingManager.Domain.Entities
{
    public static class ExpenseStatus
    {
        public const string Paid = "paid";
        public const string Unpaid = "unpaid";
    }
    public class Expense
    {

        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public decimal Amount { get; private set; } = 0;
        public DateTime? PaymentDueDate { get; private set; }
        public String Status { get; private set; } = ExpenseStatus.Unpaid;
        public required int IdWedding { get; init; }
        public Wedding? Wedding { get; init; }

        //Rajouter une dépendance vers mari ou femme qui peut etre null si jamais si une depense commune 

        public Expense() { } //EF

        public Expense(int id, String title, decimal amount, DateTime paymentDueDate, int idWedding)
        {
            this.Id = id;
            this.Title = title;
            this.Amount = amount;
            this.PaymentDueDate = paymentDueDate;
            this.IdWedding = idWedding;
        }

        public void UpdateAmount(decimal amount)
        {
            this.Amount = amount;
        }

        public void UpdateTitle(String title)
        {
            this.Title = title;
        }

    }


}