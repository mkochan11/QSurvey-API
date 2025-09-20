using ApplicationCore.WebModels.Question;
using DataModel.Entities;

namespace ApplicationCore.Extensions
{
    public static class QuestionExtensions
    {
        public static QuestionWithAnswerOptionsWebModel PrepareQuestionWebModel(this Question question)
        {
            return new QuestionWithAnswerOptionsWebModel
            {
                Id = question.Id,
                SurveyId = question.SurveyId,
                Content = question.Content,
                QuestionType = question.QuestionType.ToString(),
                IsRequired = question.IsRequired,
                Order = question.Order,
                AnswerOptions = [.. question.AnswerOptions?.Select(a => a.PrepareAnswerOptionWebModel()) ?? []]
            };
        }
    }
}
