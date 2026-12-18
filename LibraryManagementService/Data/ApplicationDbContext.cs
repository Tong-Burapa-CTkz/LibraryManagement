using LibraryManagementService.models;

namespace LibraryManagementService.data;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext
    : IdentityDbContext<AppUser, IdentityRole, string>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();

    public DbSet<BorrowTransactions> BorrowTransactions => Set<BorrowTransactions>();

    public DbSet<BorrowDetails> BorrowDetails => Set<BorrowDetails>();
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);

            entity.HasIndex(b => b.ISBN)
                .IsUnique();

            entity.Property(b => b.ISBN)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(b => b.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(b => b.Author)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(b => b.Publisher)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(b => b.Category)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(b => b.ShelfLocation)
                .HasMaxLength(100)
                .IsRequired();

            // IsAvailable is calculated from AvailableCopies.
            entity.Ignore(b => b.IsAvailable);

            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Books_Copies",
                "[TotalCopies] >= 0 AND " +
                "[AvailableCopies] >= 0 AND " +
                "[AvailableCopies] <= [TotalCopies]"
            ));
        });
        
        
        builder.Entity<BorrowTransactions>(entity =>
        {
            entity.ToTable("BorrowTransactions");

            entity.HasKey(b => b.Id);

            entity.HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId);

            entity.HasMany(b => b.BorrowDetails)
                .WithOne(b => b.BorrowTransaction)
                .HasForeignKey(b => b.BorrowTransactionId);
        });

        builder.Entity<BorrowDetails>(entity =>
        {
            entity.ToTable("BorrowDetails");

            entity.HasKey(b => b.Id);

            entity.HasOne(b => b.Book)
                .WithMany()
                .HasForeignKey(b => b.BookId);
        });
        
    }
}