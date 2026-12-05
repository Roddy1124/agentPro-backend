namespace FootballApi.FbaPlayerProfile.ResponseModels;

public class FbaTeamModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Logo { get; set; }
}

public class FbaLeagueModel
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public string? Country { get; set; }
    public string? Logo { get; set; }
    public string? Flag { get; set; }
    public int Season { get; set; }
}

public class FbaGamesModel
{
    public int? Appearences { get; set; }
    public int? Lineups { get; set; }
    public int? Minutes { get; set; }
    public int? Number { get; set; }
    public string? Position { get; set; }
    public decimal? Rating { get; set; }
    public bool? Captain { get; set; }
}

public class FbaSubstitutesModel
{
    public int? In { get; set; }
    public int? Out { get; set; }
    public int? Bench { get; set; }
}

public class FbaShotsModel
{
    public int? Total { get; set; }
    public int? On { get; set; }
}

public class FbaGoalsModel
{
    public int? Total { get; set; }
    public int? Conceded { get; set; }
    public int? Assists { get; set; }
    public int? Saves { get; set; }
}

public class FbaPassesModel
{
    public int? Total { get; set; }
    public int? Key { get; set; }
    public int? Accuracy { get; set; }
}

public class FbaTacklesModel
{
    public int? Total { get; set; }
    public int? Blocks { get; set; }
    public int? Interceptions { get; set; }
}

public class FbaDuelsModel
{
    public int? Total { get; set; }
    public int? Won { get; set; }
}

public class FbaDribblesModel
{
    public int? Attempts { get; set; }
    public int? Success { get; set; }
    public int? Past { get; set; }
}

public class FbaFoulsModel
{
    public int? Drawn { get; set; }
    public int? Committed { get; set; }
}

public class FbaCardsModel
{
    public int? Yellow { get; set; }
    public int? Yellowred { get; set; }
    public int? Red { get; set; }
}

public class FbaPenaltyModel
{
    public int? Won { get; set; }
    public int? Commited { get; set; }
    public int? Scored { get; set; }
    public int? Missed { get; set; }
    public int? Saved { get; set; }
}