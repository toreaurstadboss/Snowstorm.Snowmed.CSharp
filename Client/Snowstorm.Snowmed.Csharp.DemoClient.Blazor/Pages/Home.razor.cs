using Snowstorm.Snowmed.Csharp.ApiClient;
using Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Models;

namespace Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Pages;

public partial class Home
{
    private HomeModel Model { get; set; } = new();
    private bool _hasSearched;
    private bool _isSearching;
    private string? _errorMessage;

    private async Task SearchSnomed()
    {
        var searchTerm = Model.SearchKey?.Trim();
        if (_isSearching || string.IsNullOrEmpty(searchTerm) || searchTerm.Length < 3)
        {
            return;
        }

        _isSearching = true;
        _errorMessage = null;
        try
        {
            if (long.TryParse(searchTerm, out _))
            {
                var concept = await SnowstormApiClient.GetConceptByIdAsync(searchTerm);
                Model.SearchResults =
                [
                    new HomeModel.HomeResponseModel
                    {
                        ConceptId = concept.ConceptId,
                        ConceptTerm = concept.Name
                    }
                ];
            }
            else
            {
                var concepts = await SnowstormApiClient.SearchConceptsAsync(searchTerm);
                Model.SearchResults = concepts.Select(concept => new HomeModel.HomeResponseModel
                {
                    ConceptId = concept.ConceptId,
                    ConceptTerm = concept.Name
                }).ToList();
            }

            _hasSearched = true;
        }
        catch (ApiException exception)
        {
            Logger.LogWarning(exception, "Concept search failed");
            _hasSearched = false;
            _errorMessage = exception.StatusCode == 404
                ? "No concept was found with that ID."
                : "Search is unavailable. Check that the API and Snowstorm server are running.";
        }
        catch (HttpRequestException exception)
        {
            Logger.LogWarning(exception, "Concept search could not reach the API");
            _hasSearched = false;
            _errorMessage = "Search is unavailable. Check that the API and Snowstorm server are running.";
        }
        finally
        {
            _isSearching = false;
        }
    }
}
