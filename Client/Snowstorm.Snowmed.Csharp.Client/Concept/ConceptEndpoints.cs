using System.ComponentModel;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Snowstorm.Snowmed.Csharp.Client;

/// <summary>
/// Maps concept search and lookup endpoints.
/// </summary>
public static class ConceptEndpoints
{
    /// <summary>
    /// Maps the concept search and lookup endpoints.
    /// </summary>
    /// <param name="app">The endpoint route builder.</param>
    /// <param name="branch">The Snowstorm branch to query.</param>
    /// <returns>The endpoint route builder.</returns>
    public static IEndpointRouteBuilder MapConceptEndpoints(this IEndpointRouteBuilder app, string branch = "MAIN")
    {

        //GET: Search concepts by name : /api/concepts
        app.MapGet(
         "/api/concepts/{conceptId}/parents",
         [EndpointName("GetConceptParentsById")]
         [EndpointSummary("Get direct parents of a concept")]
         [EndpointDescription("Returns the direct parents of a SNOMED CT concept.")]
         async Task<Results<Ok<IReadOnlyList<ConceptResponse>>, BadRequest<string>>> (
             [Description("The SNOMED CT concept identifier.")] string conceptId,
             ISnowstormClient snowstormClient,
             IEndpointUtil endpointUtil,
             CancellationToken cancellationToken) =>
         {
             return await endpointUtil.GetListAsync(
                 conceptId,
                 (searchTerm, token) => ConceptEndpointsImplementation.SearchConceptParentsAsync(
                     snowstormClient,
                     branch,
                     searchTerm,
                     token),
                 cancellationToken);
         });

        app.MapGet(
                "/api/concepts",
                [EndpointName("SearchConcepts")]
                [EndpointSummary("Search concepts by name")]
                [EndpointDescription("Returns matching active SNOMED CT concepts with their preferred name and concept identifier.")]
                async Task<Results<Ok<IReadOnlyList<ConceptResponse>>, BadRequest<string>>> (
                    [Description("The concept name or term to search for.")] string? term,
                    ISnowstormClient snowstormClient,
                    IEndpointUtil endpointUtil,
                    CancellationToken cancellationToken) =>
                {
                    return await endpointUtil.GetListAsync(
                        term,
                        (searchTerm, token) => ConceptEndpointsImplementation.SearchConceptsAsync(
                            snowstormClient,
                            branch,
                            searchTerm,
                            token),
                        cancellationToken);
                });

        //GET: Search concepts by identifier : /api/concepts/{conceptId}
        app.MapGet(
                "/api/concepts/{conceptId}",
                [EndpointName("GetConceptById")]
                [EndpointSummary("Get a concept by identifier")]
                [EndpointDescription("Returns an active SNOMED CT concept with the requested identifier.")]
                async Task<Results<Ok<ConceptResponse>, NotFound>> (
                    [Description("The SNOMED CT concept identifier.")] string conceptId,
                    ISnowstormClient snowstormClient,
                    CancellationToken cancellationToken) =>
                {
                    var concept = await ConceptEndpointsImplementation.GetConceptByIdAsync(
                        snowstormClient,
                        branch,
                        conceptId,
                        cancellationToken);

                    return concept is null
                        ? TypedResults.NotFound()
                        : TypedResults.Ok(concept);
                });

        app.MapGet(
            "/api/concepts/{conceptId}/descriptions",
            [EndpointName("GetConceptDescriptionsById")]
            [EndpointSummary("Get concept descriptions by identifier")]
            async Task<Results<Ok<IReadOnlyList<ConceptDescriptionResponse>>, BadRequest<string>>> (string conceptId,
            ISnowstormClient snowstormClient,
            IEndpointUtil endpointUtil,
            CancellationToken cancellationToken) =>
            {
                var concepts = await endpointUtil.GetListAsync(
                    conceptId,
                    (searchTerm, token) => ConceptEndpointsImplementation.SearchConceptDescriptionsAsync(
                        snowstormClient,
                        branch,
                        searchTerm,
                        token),
                    cancellationToken);
                return concepts;
            });

        app.MapGet(
            "/api/concepts/{conceptId}/descendants",
            [EndpointName("GetConceptDescendantsById")]
        [EndpointSummary("Get conceptdescendants by identifier")]
        async Task<Results<Ok<IReadOnlyList<ConceptResponse>>, BadRequest<string>>> (string conceptId,
            ISnowstormClient snowstormClient,
            IEndpointUtil endpointUtil,
            CancellationToken cancellationToken) =>
            {
                var descendants = await endpointUtil.GetListAsync(
                    conceptId,
                    (searchTerm, token) => ConceptEndpointsImplementation.SearchConceptDescendantsAsync(
                        snowstormClient,
                        branch,
                        searchTerm,
                        token),
                    cancellationToken);

                return descendants;
            });

           app.MapGet(
            "/api/concepts/{conceptId}/ancestors",
            [EndpointName("GetConceptAncestorsById")]
            [EndpointSummary("Get conceptancestors by identifier")]
            async Task<Results<Ok<IReadOnlyList<ConceptResponse>>, BadRequest<string>>> (string conceptId,
            ISnowstormClient snowstormClient,
            IEndpointUtil endpointUtil,
            CancellationToken cancellationToken) =>
            {
                var ancestors = await endpointUtil.GetListAsync(
                    conceptId,
                    (searchTerm, token) => ConceptEndpointsImplementation.SearchConceptAncestorsAsync(
                        snowstormClient,
                        branch,
                        searchTerm,
                        token),
                    cancellationToken);

                return ancestors;
            });

        return app;
    }
}
