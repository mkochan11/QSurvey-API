namespace ApplicationCore.Requests.Survey
{
    public class UpdateSurveyQuestionRequest
    {
        public int? Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public int QuestionType { get; set; }
        public bool IsRequired { get; set; }
        public int Order { get; set; }
        public UpdateSurveyQAnswerOptionRequest[]? AnswerOptions { get; set; }
    }
}
