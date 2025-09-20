using DataModel.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataModel.Entities
{
    public class CheckedAnswer : BaseEntity
    {
        [Required]
        public int SurveyResponseId { get; set; }

        [ForeignKey("SurveyResponseId")]
        public SurveyResponse SurveyResponse { get; set; }

        [Required]
        public int AnswerOptionId { get; set; }

        [ForeignKey("AnswerOptionId")]
        public AnswerOption AnswerOption { get; set; }
    }
}
