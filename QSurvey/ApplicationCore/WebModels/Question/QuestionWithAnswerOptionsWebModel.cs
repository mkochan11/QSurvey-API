using ApplicationCore.WebModels.AnswerOption;

namespace ApplicationCore.WebModels.Question
{
    public class QuestionWithAnswerOptionsWebModel : QuestionWebModel
    {
        public IEnumerable<AnswerOptionWebModel>? AnswerOptions { get; set; }
    }
}
