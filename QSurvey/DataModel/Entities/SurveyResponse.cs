using DataModel.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataModel.Entities
{
    public class SurveyResponse : BaseEntity
    {
        [Required]
        public int SurveyId { get; set; }

        [ForeignKey("SurveyId")]
        public Survey Survey { get; set; }

        public string? ResponseAuthorId { get; set; }

        [Required]
        public DateTime ResponseDate { get; set; }

        public List<CheckedAnswer> CheckedAnswers { get; set; }
        public List<TextAnswer> TextAnswers { get; set; }
    }
}