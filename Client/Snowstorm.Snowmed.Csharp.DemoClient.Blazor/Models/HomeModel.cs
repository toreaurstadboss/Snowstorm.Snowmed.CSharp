namespace Snowstorm.Snowmed.Csharp.DemoClient.Blazor.Models
{

    public class HomeModel
    {

        public List<HomeResponseModel> SearchResults { get; set; } = new();

        public string SearchKey { get; set; } = string.Empty;

        public class HomeResponseModel
        {
            public string? ConceptId { get; set; }
            public string? ConceptTerm { get; set; }
        }



    }
}
