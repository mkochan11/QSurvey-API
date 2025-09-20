using ApplicationCore.WebModels;
using DataModel.Enums;

namespace ApplicationCore.WebModels.Question
{
    public abstract class QuestionWebModel
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string QuestionType { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public int Order { get; set; }
    }
}