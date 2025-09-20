namespace ApplicationCore.Requests.Question
{
    public class UpdateQuestionAnswerOptionRequest
    {
        public int? AnswerOptionId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
