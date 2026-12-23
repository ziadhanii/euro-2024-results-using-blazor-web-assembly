namespace EUROResultsWithBlazorWASM.Services;

public class MatchServices(HttpClient http, IConfiguration configuration) : IMatchServices
{
    // Comes from wwwroot/appsettings.json: the deployed API in normal use, "/Euro" in the
    // container stack, where nginx forwards it to the API service.
    private readonly string _baseUrl =
        (configuration["ApiBaseUrl"] ?? "https://footballdata.runasp.net/Euro").TrimEnd('/');

    public async Task<StandingsResponseDto?> GetStandings()
    {
        return await http.GetFromJsonAsync<StandingsResponseDto>($"{_baseUrl}/standings");
    }

    public async Task<MatchesResponseDto?> GetMatches()
    {
        return await http.GetFromJsonAsync<MatchesResponseDto>($"{_baseUrl}/matches/today");
    }
}
