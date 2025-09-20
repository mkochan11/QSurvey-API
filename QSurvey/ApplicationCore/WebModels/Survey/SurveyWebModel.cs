using ApplicationCore.WebModels.Question;

namespace ApplicationCore.WebModels.Survey
{
    public class SurveyWebModel
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }
        public IEnumerable<QuestionWithAnswerOptionsWebModel>? Questions { get; set; }
    }
}