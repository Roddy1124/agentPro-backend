namespace FootballApi.FbaPlayerProfile.ResponseModels;

public class FbaPlayerProfileModel
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Firstname { get; set; }
    public string? Lastname { get; set; }
    public int? Age { get; set; }
    public FbaBirthModel? Birth { get; set; }
    public string? Nationality { get; set; }
    public string? Height { get; set; }
    public string? Weight { get; set; }
    public bool Injured { get; set; }
    public string? Photo { get; set; }
}