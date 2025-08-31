using Microsoft.EntityFrameworkCore;
using LibrarySystem.Models;

namespace LibrarySystem.Data
{
    public class LibraryDBContext : DbContext
    {
        public DbSet<LibraryUser> LibraryUser { get; set; }
        public DbSet<Book> Book { get; set; }
        public DbSet<BorrowRecord> BorrowRecord { get; set; }

        public LibraryDBContext(DbContextOptions<LibraryDBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 指定主鍵（修正 keyless 問題）
            modelBuilder.Entity<LibraryUser>().HasKey(u => u.UserId);
            modelBuilder.Entity<Book>().HasKey(b => b.ISBN);
            modelBuilder.Entity<BorrowRecord>().HasKey(r => r.BorrowId);

            // 選配：對應資料庫欄位名稱（處理大小寫差異，雖非必要）
            modelBuilder.Entity<LibraryUser>().Property(u => u.UserId).HasColumnName("UserID");
            modelBuilder.Entity<BorrowRecord>().Property(r => r.UserId).HasColumnName("UserID");
            modelBuilder.Entity<BorrowRecord>().Property(r => r.BookISBN).HasColumnName("BookISBN");
            modelBuilder.Entity<BorrowRecord>().Property(r => r.BorrowId).HasColumnName("BorrowID");

            // 選配：預設值與檢查（EF 不強制 CHECK，但可添加 fluent API 驗證）
            modelBuilder.Entity<Book>().Property(b => b.BookValue)
                .HasDefaultValue(1)
                .IsRequired();

            // 外鍵關係（已由資料庫定義，但可強化）
            modelBuilder.Entity<BorrowRecord>()
                .HasOne<Book>()
                .WithMany()
                .HasForeignKey(r => r.BookISBN)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BorrowRecord>()
                .HasOne<LibraryUser>()
                .WithMany()
                .HasForeignKey(r => r.UserId);

            base.OnModelCreating(modelBuilder);
        }
    }
}