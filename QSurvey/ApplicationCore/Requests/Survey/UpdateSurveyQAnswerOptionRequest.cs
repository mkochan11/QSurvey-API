namespace ApplicationCore.Requests.Survey
{
    public class UpdateSurveyQAnswerOptionRequest
    {
        public int? Id { get; set; }
        public int? QuestionId { get; set;}
        public string Content { get; set; } = string.Empty;
    }
}
