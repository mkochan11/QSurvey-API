using DataModel.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace DataModel.Entities
{
    public class Survey : BaseEntity
    {
        [Required]
        public string AuthorId { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime CreationDate { get; set; }

        [Required]
        public DateTime ModificationDate { get; set; }

        public List<Question> Questions { get; set; }
    }
}
