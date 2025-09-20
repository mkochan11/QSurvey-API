namespace ApplicationCore.Requests.Question
{
    public class UpdateQuestionRequest
    {
        public int QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int QuestionType { get; set; }
        public bool IsRequired { get; set; }
        public int Order { get; set; }
        public UpdateQuestionAnswerOptionRequest[]? AnswerOptions { get; set; }
    }
}
