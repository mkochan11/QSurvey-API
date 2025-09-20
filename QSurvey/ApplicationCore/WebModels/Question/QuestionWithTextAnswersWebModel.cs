using ApplicationCore.WebModels.Answer;

namespace ApplicationCore.WebModels.Question
{
    public class QuestionWithTextAnswersWebModel : QuestionWithAnswersWebModel
    {
        public IEnumerable<TextAnswerWebModel>? Answers { get; set; }
    }
}
