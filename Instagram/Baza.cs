using Instagram.Models;
using Microsoft.EntityFrameworkCore;

namespace Instagram
{
    internal class Baza : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=(localdb)\ProjectModels;Initial Catalog=Insta_DB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Post>()
                .HasOne(p => p.User)     
                .WithMany(u => u.Posts)      
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}