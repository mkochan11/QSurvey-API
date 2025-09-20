using ApplicationCore.WebModels.AnswerOption;
using DataModel.Entities;

namespace ApplicationCore.Extensions
{
    public static class AnswerOptionExtensions
    {
        public static AnswerOptionWebModel PrepareAnswerOptionWebModel(this AnswerOption answerOption)
        {
            return new AnswerOptionWebModel
            {
                Id = answerOption.Id,
                QuestionId = answerOption.QuestionId,
                Content = answerOption.Content,
            };
        }
    }
}
