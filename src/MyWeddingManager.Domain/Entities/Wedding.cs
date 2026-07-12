namespace MyWeddingManager.Domain.Entities;

public class Wedding
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Title { get; private set; } = string.Empty;
    public DateTime? Date { get; private set; }
    public decimal Budget { get; private set; } = 0;
    public ICollection<Partner> Partners { get; private set; } = new List<Partner>();
    public ICollection<Guest>? Guests { get; private set; } = new List<Guest>();
    public ICollection<Expense>? Expenses { get; private set; } = new List<Expense>();
    public ICollection<Table>? Tables { get; private set; } = new List<Table>();

    public Wedding()
    {
        Id = Guid.NewGuid().ToString();
    } // EF Core

    
    public Wedding(string title, DateTime date, decimal budget)
    {
        Title = title;
        Date = date;
        Budget = budget;
    }

    public void UpdateBudget(decimal budget)
    {
        Budget = budget;
    }
    public void UpdateTitle(string title)
    {
        Title = title;
    }

    public void UpdateDate(DateTime date)
    {
        Date = date;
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

    public void AddPartner(Partner partner)
    {
        if (Partners.Count >= 2)
            return;

        var existingBrideOrGroom = Partners.Any(p => p.Role == partner.Role);
        if (existingBrideOrGroom != false)
            return;

        Partners.Add(partner);
    }
}
