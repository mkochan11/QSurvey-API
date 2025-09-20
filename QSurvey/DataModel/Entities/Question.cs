using DataModel.Entities.Base;
using DataModel.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataModel.Entities
{
    public class Question : BaseEntity
    {
        [Required]
        public int SurveyId { get; set; }

        [ForeignKey("SurveyId")]
        public Survey Survey { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public QuestionType QuestionType { get; set; }

        [Required]
        public bool IsRequired { get; set; }

        [Required]
        public int Order { get; set; }

        public List<AnswerOption>? AnswerOptions { get; set; } = new List<AnswerOption>();
    }
}