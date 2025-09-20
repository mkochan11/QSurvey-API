namespace ApplicationCore.WebModels.Answer
{
    public abstract class AnswerWebModel
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
