using System.ComponentModel.DataAnnotations;

namespace PF_Lab4_Recipe_A3_Matiga_Xyrylle_Claire.Data
{
    public class Recipe
    {
        public  int id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Ingredients { get; set; }
    }
}
