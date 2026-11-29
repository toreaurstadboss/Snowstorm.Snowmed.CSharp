using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Snowstorm.Snowmed.Csharp.ApiClient;
using Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Models;

namespace Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Pages;

public partial class Home
{
    private HomeModel Model { get; set; } = new();
    private bool _hasSearched;
    private bool _isSearching;
    private string? _errorMessage;
    private bool _showDetails;
    private HomeModel.HomeResponseModel? _selectedConcept;
    private ICollection<ConceptDescriptionResponse> _descriptions = [];
    private ICollection<ConceptResponse> _descendants = []; 
    private bool _isLoadingDescriptions;
    private bool _isLoadingDescendants;
    private string? _descriptionError;
    private string? _descendantError;
    private int _descriptionRequestVersion;
    private ElementReference _resultsTab;
    private ElementReference _detailsTab;

    private void ShowResults() => _showDetails = false;

    private void ShowDetails() => _showDetails = true;

    private async Task SearchAncestorAsync(HomeModel.HomeResponseModel concept)
    {
        if (_isSearching || string.IsNullOrWhiteSpace(concept.ConceptId))
        {
            return;
        }

        Model.SearchKey = concept.ConceptId;
        await SearchSnomed();
        if (_hasSearched && Model.SearchResults.Count == 1)
        {
            await SelectConceptAsync(Model.SearchResults[0]);
        }
    }

    private async Task HandleTabKeyDown(KeyboardEventArgs args)
    {
        switch (args.Key)
        {
            case "ArrowLeft":
            case "ArrowRight":
                _showDetails = !_showDetails;
                break;
            case "Home":
                _showDetails = false;
                break;
            case "End":
                _showDetails = true;
                break;
            default:
                return;
        }

        await (_showDetails ? _detailsTab : _resultsTab).FocusAsync();
    }

    private async Task SelectConceptAsync(HomeModel.HomeResponseModel concept)
    {
        var requestVersion = ++_descriptionRequestVersion;
        _selectedConcept = concept;
        _showDetails = true;
        _descriptions = [];
        _descendants = [];
        _descriptionError = null;
        _descendantError = null;
        _isLoadingDescriptions = false;
        _isLoadingDescendants = false;

        if (string.IsNullOrWhiteSpace(concept.ConceptId))
        {
            Logger.LogWarning("Cannot retrieve descriptions for a concept without an identifier");
            _descriptionError = "This concept has no identifier, so descriptions cannot be loaded.";
            return;
        }

        _isLoadingDescriptions = true;
        try
        {
            var descriptions = await SnowstormApiClient.GetConceptDescriptionsByIdAsync(concept.ConceptId);
            if (requestVersion == _descriptionRequestVersion)
            {
                _descriptions = descriptions;
            }
        }
        catch (ApiException exception)
        {
            Logger.LogWarning(exception, "Could not load descriptions for concept {ConceptId}", concept.ConceptId);
            if (requestVersion == _descriptionRequestVersion)
            {
                _descriptionError = "Could not load descriptions. Check that the Minimal API and Snowstorm server are running.";
            }
        }
        catch (HttpRequestException exception)
        {
            Logger.LogWarning(exception, "Could not reach the API for concept {ConceptId}", concept.ConceptId);
            if (requestVersion == _descriptionRequestVersion)
            {
                _descriptionError = "Could not load descriptions. Check that the Minimal API and Snowstorm server are running.";
            }
        }
        finally
        {
            if (requestVersion == _descriptionRequestVersion)
            {
                _isLoadingDescriptions = false;
            }
        }

        if (requestVersion != _descriptionRequestVersion)
        {
            return;
        }

        _isLoadingDescendants = true;
        try
        {
            var descendants = await SnowstormApiClient.GetConceptDescendantsByIdAsync(concept.ConceptId);
            if (requestVersion == _descriptionRequestVersion)
            {
                _descendants = descendants;
            }
        }
        catch (ApiException exception)
        {
            Logger.LogWarning(exception, "Could not load descendants for concept {ConceptId}", concept.ConceptId);
            if (requestVersion == _descriptionRequestVersion)
            {
                _descendantError = "Could not load descendants. Check that the API and Snowstorm server are running.";
            }
        }
        catch (HttpRequestException exception)
        {
            Logger.LogWarning(exception, "Could not reach the API for concept {ConceptId}", concept.ConceptId);
            if (requestVersion == _descriptionRequestVersion)
            {
                _descendantError = "Could not load descendants. Check that the API and Snowstorm server are running.";
            }
        }
        finally
        {
            if (requestVersion == _descriptionRequestVersion)
            {
                _isLoadingDescendants = false;
            }
        }

    }

    private async Task SearchSnomed()
    {
        var searchTerm = Model.SearchKey?.Trim();
        if (_isSearching || string.IsNullOrEmpty(searchTerm) || searchTerm.Length < 3)
        {
            return;
        }

        _isSearching = true;
        _errorMessage = null;
        _showDetails = false;
        _selectedConcept = null;
        _descriptions = [];
        _descendants = [];
        _descriptionError = null;
        _descendantError = null;
        _isLoadingDescriptions = false;
        _isLoadingDescendants = false;
        _descriptionRequestVersion++;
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
