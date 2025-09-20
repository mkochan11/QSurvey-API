using Ardalis.Specification;
using DataModel.Entities;

namespace ApplicationCore.Specifications
{
    public class CheckedAnswerByAnswerOptionIdSpecification : Specification<CheckedAnswer>, ISingleResultSpecification<CheckedAnswer>
    {
        public CheckedAnswerByAnswerOptionIdSpecification(int answerId)
        {
            Query
                .Where(s => s.AnswerOptionId == answerId);
        }
    }
}
