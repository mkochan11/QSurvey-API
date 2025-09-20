using Ardalis.Specification;
using DataModel.Entities;

namespace ApplicationCore.Specifications
{
    public class TextAnswerByQuestionIdSpecification : Specification<TextAnswer>, ISingleResultSpecification<TextAnswer>
    {
        public TextAnswerByQuestionIdSpecification(int questionId)
        {
            Query
                .Where(a => a.QuestionId == questionId);
        }
    }
}
