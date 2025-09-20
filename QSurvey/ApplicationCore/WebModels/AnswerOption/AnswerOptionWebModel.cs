namespace ApplicationCore.WebModels.AnswerOption
{
    public class AnswerOptionWebModel
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
