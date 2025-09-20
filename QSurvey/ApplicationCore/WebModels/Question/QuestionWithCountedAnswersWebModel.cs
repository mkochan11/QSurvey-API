using ApplicationCore.WebModels.Answer;

namespace ApplicationCore.WebModels.Question
{
    public class QuestionWithCountedAnswersWebModel : QuestionWithAnswersWebModel
    {
        public IEnumerable<CountedAnswerWebModel>? Answers { get; set; }
    }
}
