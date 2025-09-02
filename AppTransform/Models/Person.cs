using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppTransform.Models
{
    [Table("People")]
    public class Person
    {
        [Key]
        public virtual int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public virtual string Name { get; set; }
        
        [Required]
        [MaxLength(150)]
        [EmailAddress]
        public virtual string Email { get; set; }
        
        [MaxLength(20)]
        public virtual string Phone { get; set; }
        
        [MaxLength(50)]
        public virtual string City { get; set; }
    }
}