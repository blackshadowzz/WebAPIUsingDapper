using System.ComponentModel.DataAnnotations;

namespace WebApplicationAPI1.Entities.Categories
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
