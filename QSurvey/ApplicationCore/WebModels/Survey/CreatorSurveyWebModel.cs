namespace ApplicationCore.WebModels.Survey
{
    public class CreatorSurveyWebModel
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public int Responses { get; set; }
    }
}
