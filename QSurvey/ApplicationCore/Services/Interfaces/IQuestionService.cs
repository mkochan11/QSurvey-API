using ApplicationCore.Entities;
using ApplicationCore.Requests.Question;
using ApplicationCore.WebModels.Question;

namespace ApplicationCore.Services.Interfaces
{
    public interface IQuestionService
    {
        Task<QuestionWebModel> SaveQuestionAsync(SaveQuestionRequest request, QSurveyUser user);
        Task<QuestionWebModel> UpdateQuestionAsync(UpdateQuestionRequest request, QSurveyUser user);
        Task DeleteQuestionAsync(int questionId, QSurveyUser user);

    }
}
