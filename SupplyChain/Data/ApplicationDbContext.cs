using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SupplyChain.Models;
using SupplyChain.Models.Entities;

namespace SupplyChain.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, RoleModel, int>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

      
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SalesPriceConfig> SalesPriceConfigs { get; set; }

   
        public DbSet<Lot> Lots { get; set; }
        public DbSet<Stock> Stocks { get; set; }

       
        public DbSet<PurchaseMaster> PurchaseMasters { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<PurchaseReturn> PurchaseReturns { get; set; }

     
        public DbSet<SalesMaster> SalesMasters { get; set; }
        public DbSet<SalesDetail> SalesDetails { get; set; }
        public DbSet<SalesReturn> SalesReturns { get; set; }

     
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseDetail> ExpenseDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // 1. Identity Configuration (Must be first)
            base.OnModelCreating(builder);

            // Identity Table Names (Cleaner names)
            builder.Entity<User>().ToTable("Users");
            builder.Entity<RoleModel>().ToTable("Roles");
            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<int>>().ToTable("UserRoles");

  
            foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

          

            // Category -> Product (One-to-Many)
            builder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // [FIXED] Unit -> Product (Enabled)
            builder.Entity<Product>()
                .HasOne(p => p.Unit)
                .WithMany()
                .HasForeignKey(p => p.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product Code Unique Constraint
            builder.Entity<Product>()
                .HasIndex(p => p.Code)
                .IsUnique();

       

            // Supplier -> PurchaseMaster (One-to-Many)
            builder.Entity<PurchaseMaster>()
                .HasOne(pm => pm.Supplier)
                .WithMany()
                .HasForeignKey(pm => pm.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseMaster -> PurchaseDetail (One-to-Many)
            builder.Entity<PurchaseDetail>()
                .HasOne(pd => pd.PurchaseMaster)
                .WithMany(pm => pm.PurchaseDetails)
                .HasForeignKey(pd => pd.PurchaseMasterId)
                .OnDelete(DeleteBehavior.Cascade); // Master deleted -> Details deleted

            // Product -> PurchaseDetail (One-to-Many)
            builder.Entity<PurchaseDetail>()
                .HasOne(pd => pd.Product)
                .WithMany()
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

           

            // PurchaseDetail -> Lot (One-to-One)
            builder.Entity<Lot>()
                .HasOne(l => l.PurchaseDetail)
                .WithOne(pd => pd.Lot)
                .HasForeignKey<Lot>(l => l.PurchaseDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            // Lot <-> Stock (One-to-One Bidirectional)
            builder.Entity<Lot>()
                .HasOne(l => l.Stock)
                .WithOne(s => s.Lot)
                .HasForeignKey<Stock>(s => s.LotId)  // Foreign key is in Stock table
                .OnDelete(DeleteBehavior.Restrict);

            // Product -> Stock (One-to-Many)
            builder.Entity<Stock>()
                .HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Lot Number Unique
            builder.Entity<Lot>()
                .HasIndex(l => l.LotNumber)
                .IsUnique();

           


            // Customer -> SalesMaster (One-to-Many)
            builder.Entity<SalesMaster>()
                .HasOne(sm => sm.Customer)
                .WithMany()
                .HasForeignKey(sm => sm.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // SalesMaster -> SalesDetail (One-to-Many)
            builder.Entity<SalesDetail>()
                .HasOne(sd => sd.SalesMaster)
                .WithMany(sm => sm.SalesDetails)
                .HasForeignKey(sd => sd.SalesMasterId)
                .OnDelete(DeleteBehavior.Cascade); // Memo deleted -> Details deleted

            // Stock -> SalesDetail (One-to-Many)
            builder.Entity<SalesDetail>()
                .HasOne(sd => sd.Stock)
                .WithMany()
                .HasForeignKey(sd => sd.StockId)
                .OnDelete(DeleteBehavior.Restrict);

         

            // PaymentTransaction Links (Nullable FKs)
            builder.Entity<PaymentTransaction>()
                .HasOne(pt => pt.SalesMaster)
                .WithMany()
                .HasForeignKey(pt => pt.SalesMasterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PaymentTransaction>()
                .HasOne(pt => pt.PurchaseMaster)
                .WithMany()
                .HasForeignKey(pt => pt.PurchaseMasterId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Returns
            builder.Entity<PurchaseReturn>()
                .HasOne(pr => pr.PurchaseDetail)
                .WithMany()
                .HasForeignKey(pr => pr.PurchaseDetailId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SalesReturn>()
                .HasOne(sr => sr.SalesDetail)
                .WithMany()
                .HasForeignKey(sr => sr.SalesDetailId)
                .OnDelete(DeleteBehavior.Restrict);

           

            // ExpenseCategory -> Expense
            builder.Entity<Expense>()
                .HasOne(e => e.ExpenseCategory)
                .WithMany()
                .HasForeignKey(e => e.ExpenseCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Expense -> ExpenseDetail (Master-Detail)
            builder.Entity<ExpenseDetail>()
                .HasOne(ed => ed.Expense)
                .WithMany(e => e.ExpenseDetails)
                .HasForeignKey(ed => ed.ExpenseId)
                .OnDelete(DeleteBehavior.Cascade);

        
            foreach (var property in builder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                if (property.GetColumnType() == null)
                    property.SetColumnType("decimal(18,2)");
            }
        }
    }
}