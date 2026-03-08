using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Domain;

public class Wedding
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateTime? Date { get; private set; }
    public ICollection<Guest>? Guests { get; private set; }
    public ICollection<Expense>? Expenses { get; private set; } = new List<Expense>();
    public ICollection<Table>? Tables { get; private set; }

    /// <summary>
    /// Rajouter un capital de départ(Paid -> capital diminue)
    /// Rajouter Mari et femme qui herite de Mariés ? 
    /// </summary>
    public Wedding() { } // EF Core

    public Wedding(int id, string title, DateTime date)
    {
        Id = id;
        Title = title;
        Date = date;
        Guests = new List<Guest>();
        Expenses = new List<Expense>();
        Tables = new List<Table>();
    }

    public void UpdateTitle(String title)
    {
        this.Title = title;
    }

    public void UpdateDate(DateTime date)
    {
        this.Date = date;
    }
    public decimal GetTotalAmount()
    {
        if (Expenses == null)
            return 0;

        return Expenses.Sum(e => e.Amount);
    }

    public void AddGuest(Guest guest)
    {
        Guests?.Add(guest);
    }

    public void AddExpense(Expense expense)
    {
        Expenses?.Add(expense);
    }
}
