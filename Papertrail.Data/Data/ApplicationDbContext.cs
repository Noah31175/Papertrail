using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Papertrail.Data.Models;

namespace Papertrail.Data.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Client>()
            .HasOne(client => client.User)
            .WithMany(user => user.Clients)
            .HasForeignKey(client => client.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Project>()
            .HasOne(project => project.Client)
            .WithMany(client => client.Projects)
            .HasForeignKey(project => project.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Invoice>()
            .HasOne(invoice => invoice.Client)
            .WithMany(client => client.Invoices)
            .HasForeignKey(invoice => invoice.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Invoice>()
            .HasOne(invoice => invoice.Project)
            .WithMany(project => project.Invoices)
            .HasForeignKey(invoice => invoice.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<InvoiceItem>()
            .HasOne(item => item.Invoice)
            .WithMany(invoice => invoice.Items)
            .HasForeignKey(item => item.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Payment>()
            .HasOne(payment => payment.Invoice)
            .WithMany(invoice => invoice.Payments)
            .HasForeignKey(payment => payment.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Invoice>()
            .Property(invoice => invoice.Total)
            .HasPrecision(18, 2);

        builder.Entity<InvoiceItem>().Property(item => item.Quantity).HasPrecision(18, 2);

        builder.Entity<InvoiceItem>().Property(item => item.UnitPrice).HasPrecision(18, 2);

        builder.Entity<Payment>().Property(payment => payment.Amount).HasPrecision(18, 2);

        builder.Entity<Project>().Property(project => project.StartDate).HasColumnType("date");

        builder.Entity<Project>().Property(project => project.DueDate).HasColumnType("date");

        builder.Entity<Invoice>().Property(invoice => invoice.IssueDate).HasColumnType("date");

        builder.Entity<Invoice>().Property(invoice => invoice.DueDate).HasColumnType("date");

        builder.Entity<Payment>().Property(payment => payment.PaymentDate).HasColumnType("date");
    }
}