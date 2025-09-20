using Ardalis.Specification;
using DataModel.Entities;

namespace ApplicationCore.Specifications
{
    public class CreatorSurveySpecification : Specification<Survey>, ISingleResultSpecification<Survey>
    {
        public CreatorSurveySpecification(string userId)
        {
            Query
                .Where(s => s.AuthorId == userId);
        }
    }
    public class CreatorSurveyByIdSpecification : Specification<Survey>, ISingleResultSpecification<Survey>
    {
        public CreatorSurveyByIdSpecification(string userId, int id)
        {
            Query
                .Where(s => s.AuthorId == userId && s.Id == id);
        }
    }


    public class SurveyResponseSpecification : Specification<SurveyResponse>, ISingleResultSpecification<SurveyResponse>
    {
        public SurveyResponseSpecification(int surveyId)
        {
            Query
                .Where(s => s.SurveyId == surveyId);
        }
    }

    public class SurveyWithQuestionsAnswersSpecification : Specification<Survey>, ISingleResultSpecification<Survey>
    {
        public SurveyWithQuestionsAnswersSpecification(int surveyId)
        {
            Query
                .Where(s => s.Id == surveyId)
                .Include(q => q.Questions)
                .ThenInclude(a => a.AnswerOptions);
        }
    }
}