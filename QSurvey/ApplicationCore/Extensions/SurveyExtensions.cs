using ApplicationCore.WebModels.Survey;
using DataModel.Entities;

namespace ApplicationCore.Extensions
{
    public static class SurveyExtensions
    {
        public static SurveyWebModel PrepareSurveyWebModel(this Survey survey)
        {
            return new SurveyWebModel
            {
                Id = survey.Id,
                AuthorId = survey.AuthorId,
                Title = survey.Title,
                Description = survey.Description,
                CreationDate = survey.CreationDate,
                ModificationDate = survey.ModificationDate,
                Questions = [.. survey.Questions?
                    .OrderBy(q => q.Order)
                    .Select(q => q.PrepareQuestionWebModel()) ?? []]
            };
        }
    }
}
