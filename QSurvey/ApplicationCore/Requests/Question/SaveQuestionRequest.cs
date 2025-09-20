namespace ApplicationCore.Requests.Question
{
    public class SaveQuestionRequest
    {
        public int SurveyId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int QuestionType { get; set; }
        public bool IsRequired { get; set; }
        public int Order { get; set; }
        public string[]? AnswerOptions { get; set; }
    }
}
