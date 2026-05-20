using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions) 
        {
            
        }

        public DbSet<Book> Book { get; set; }
        public DbSet<Member> Member { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(b =>
            {
                b.HasKey(b => b.BookId).HasName("PK_Book_Id");

                b.HasIndex(b => b.ISBN).IsUnique();
            });

            modelBuilder.Entity<Member>(m => {
                m.HasKey(m => m.MemberId)
                .HasName("PK_Member_Id");

                m.HasIndex(m => m.Phone).IsUnique();
                m.HasIndex(m => m.Email).IsUnique();
            });
        }
    }
}
