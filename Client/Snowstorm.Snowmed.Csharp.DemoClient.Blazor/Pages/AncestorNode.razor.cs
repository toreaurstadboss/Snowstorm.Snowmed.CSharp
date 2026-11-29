using Microsoft.AspNetCore.Components;
using Snowstorm.Snowmed.Csharp.ApiClient;
using Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Models;

namespace Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Pages
{
    public partial class AncestorNode
    {
        [Parameter, EditorRequired]
        public HomeModel.HomeResponseModel Concept { get; set; } = default!;

        [Parameter, EditorRequired]
        public EventCallback<HomeModel.HomeResponseModel> OnSelect { get; set; }

        [Parameter]
        public bool InitiallyExpanded { get; set; }

        private readonly CancellationTokenSource _cancellation = new();
        private ICollection<ConceptResponse>? _parents;
        private bool _expanded;
        private bool _loading;
        private string? _error;

        protected override async Task OnInitializedAsync()
        {
            if (InitiallyExpanded)
            {
                _expanded = true;
                await LoadParentsAsync();
            }
        }

        private async Task ToggleAsync()
        {
            _expanded = !_expanded;
            if (_expanded && _parents is null && !_loading)
            {
                await LoadParentsAsync();
            }
        }

        private async Task LoadParentsAsync()
        {
            if (string.IsNullOrWhiteSpace(Concept.ConceptId))
            {
                Logger.LogWarning("Cannot retrieve parents for a concept without an identifier");
                _error = "This concept has no identifier.";
                return;
            }

            _loading = true;
            _error = null;
            try
            {
                _parents = await SnowstormApiClient.GetConceptAncestorsByIdAsync(Concept.ConceptId, _cancellation.Token);
            }
            catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
            {
                Logger.LogDebug("Parent lookup cancelled for concept {ConceptId}", Concept.ConceptId);
            }
            catch (ApiException exception)
            {
                Logger.LogWarning(exception, "Could not load parents for concept {ConceptId}", Concept.ConceptId);
                _error = "Could not load direct parents. Check that the API and Snowstorm server are running.";
            }
            catch (HttpRequestException exception)
            {
                Logger.LogWarning(exception, "Could not reach the API for concept {ConceptId}", Concept.ConceptId);
                _error = "Could not load direct parents. Check that the API and Snowstorm server are running.";
            }
            finally
            {
                _loading = false;
            }
        }

        public void Dispose()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }
    }
}