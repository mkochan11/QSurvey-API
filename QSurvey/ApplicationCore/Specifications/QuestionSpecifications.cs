using Ardalis.Specification;
using DataModel.Entities;

namespace ApplicationCore.Specifications
{
    public class QuestionWithAnswersSpecification : Specification<Question>, ISingleResultSpecification<Question>
    {
        public QuestionWithAnswersSpecification(int questionId) 
        {
            Query
                .Where(q => q.Id == questionId)
                .Include(a => a.AnswerOptions);
        }
    }

    public class QuestionBySurveyIdSpecification : Specification<Question>, ISingleResultSpecification<Question>
    {
        public QuestionBySurveyIdSpecification(int surveyId)
        {
            Query
                .Where(q => q.SurveyId == surveyId);
        }
    }

    public class QuestionByIdSurveyIdSpecification : Specification<Question>, ISingleResultSpecification<Question>
    {
        public QuestionByIdSurveyIdSpecification(int questionId, int surveyId)
        {
            Query
                .Where(q => q.SurveyId == surveyId && q.Id == questionId);
        }
    }
}
