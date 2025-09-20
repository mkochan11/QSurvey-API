namespace ApplicationCore.Requests.Survey
{
    public class UpdateSurveyRequest
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public UpdateSurveyQuestionRequest[]? Questions { get; set; }
    }
}
