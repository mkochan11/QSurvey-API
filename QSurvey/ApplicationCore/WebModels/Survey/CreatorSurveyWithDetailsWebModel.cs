using ApplicationCore.WebModels.Question;

namespace ApplicationCore.WebModels.Survey
{
    public class CreatorSurveyWithDetailsWebModel
    {
        public int Id { get; set; }
        public string AuthorId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }
        public int Responses { get; set; }
        public IEnumerable<QuestionWithCountedAnswersWebModel>? CountedQuestions { get; set; }
        public IEnumerable<QuestionWithTextAnswersWebModel>? TextQuestions { get; set; }
    }
}
