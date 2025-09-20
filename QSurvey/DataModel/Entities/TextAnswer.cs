using DataModel.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DataModel.Entities
{
    public class TextAnswer : BaseEntity
    {
        [Required]
        public int SurveyResponseId { get; set; }

        [ForeignKey("SurveyResponseId")]
        public SurveyResponse SurveyResponse { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [ForeignKey("QuestionId")]
        public Question Question { get; set; }

        public string Content { get; set; } = string.Empty;
    }
}
