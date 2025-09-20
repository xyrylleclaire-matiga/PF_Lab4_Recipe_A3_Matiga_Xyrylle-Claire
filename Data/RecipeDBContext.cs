using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace PF_Lab4_Recipe_A3_Matiga_Xyrylle_Claire.Data
{
    public class RecipeDBContext : DbContext
    {
        public RecipeDBContext(DbContextOptions<RecipeDBContext> options)
            : base(options)
        {
        }
        public DbSet<Recipe> Recipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //        public class Recipe
            //{   [Key]
            //    public int id { get; set; }

            //    [Required]
            //    [StringLength(100)]
            //    public string Name { get; set; }

            //    [StringLength(500)]
            //    public string Ingredients { get; set; }
            //}

            modelBuilder.Entity<Recipe>().HasKey(x => x.id);
            modelBuilder.Entity<Recipe>().Property(x => x.Name).IsRequired();
            modelBuilder.Entity<Recipe>().HasIndex(x => x.Name).IsUnique();

            modelBuilder.Entity<Recipe>().HasData(new[]
            {
                new Recipe
                {
                    id = 1,
                    Name = "Binangkal",
                    Ingredients =  ""
                }
            });
        }
    }
}
