using System.ComponentModel.DataAnnotations;

namespace DataModel.Entities.Base
{
    public abstract class BaseEntity : IEntity
    {
        [Key]
        public int Id { get; set; }
    }
}
