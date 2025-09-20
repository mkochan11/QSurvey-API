using ApplicationCore.Entities;
using ApplicationCore.Requests.Survey;
using ApplicationCore.WebModels.Survey;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationCore.Services.Interfaces
{
    public interface ISurveyService
    {
        Task<IEnumerable<CreatorSurveyWebModel>> GetCreatorSurveysAsync(QSurveyUser user);
        Task<CreatorSurveyWithDetailsWebModel> GetCreatorSurveyByIdAsync(int Id, QSurveyUser user);
        Task<IEnumerable<SurveyWebModel>> GetSurveysAsync();
        Task<SurveyWebModel> GetSurveyByIdAsync(int Id);
        Task<SurveyWebModel> SaveSurveyAsync(SaveSurveyRequest request, QSurveyUser user);
        Task<SurveyWebModel> UpdateSurveyAsync(UpdateSurveyRequest request, QSurveyUser user);
        Task<IActionResult> SubmitSurvey(SubmitSurveyRequest request);
    }
}