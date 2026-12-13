using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Seed;

/// <summary>
/// Adds sample data when the database is empty. Development only.
/// Veritabanı boşsa örnek veri ekler. Sadece geliştirme ortamı için.
/// </summary>
public static class DbSeeder
{
    // Temporary user ids until Identity is added (Lesson 7). / Identity gelene kadar geçici kullanıcılar (Ders 7).
    private const string Requester = "ayse";
    private const string Approver = "mehmet";

    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var products = await SeedCatalogAsync(context, cancellationToken);
        var suppliers = await SeedSuppliersAsync(context, products, cancellationToken);
        await SeedPurchaseRequestsAsync(context, products, suppliers, cancellationToken);
    }

    /// <summary>
    /// Adds categories and products with initial stock.
    /// Kategorileri ve başlangıç stoklu ürünleri ekler.
    /// </summary>
    private static async Task<List<Product>> SeedCatalogAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var office = new Category("Office Supplies", "Paper, pens and desk items");
        var it = new Category("IT Equipment", "Computers and accessories");
        context.Categories.AddRange(office, it);

        // Save first so the categories get their Ids. / Kategoriler Id alsın diye önce kaydedilir.
        await context.SaveChangesAsync(cancellationToken);

        var products = new List<Product>
        {
            new("A4 Paper (500 sheets)", "OFF-001", 120m, 20, office.Id),
            new("Blue Pen", "OFF-002", 15m, 50, office.Id),
            new("Stapler", "OFF-003", 180m, 5, office.Id),
            new("Wireless Mouse", "IT-001", 450m, 5, it.Id),
            new("24\" Monitor", "IT-002", 5200m, 2, it.Id),
            new("USB-C Cable", "IT-003", 150m, 10, it.Id)
        };

        int[] initialStock = { 8, 200, 12, 3, 10, 40 }; // A4 Paper and Mouse are critical.

        for (var i = 0; i < products.Count; i++)
        {
            products[i].IncreaseStock(initialStock[i], "Initial stock");
        }

        context.Products.AddRange(products);
        await context.SaveChangesAsync(cancellationToken);
        return products;
    }

    /// <summary>
    /// Adds suppliers and the products they sell.
    /// Tedarikçileri ve sattıkları ürünleri ekler.
    /// </summary>
    private static async Task<List<Supplier>> SeedSuppliersAsync(AppDbContext context, List<Product> products, CancellationToken cancellationToken)
    {
        var paper = products[0];
        var pen = products[1];
        var mouse = products[3];
        var monitor = products[4];

        var officeSupplier = new Supplier("Anatolia Office Supply", "1234567890", "sales@anatoliaoffice.example", "0212 555 10 10");
        officeSupplier.AddProduct(paper.Id, 110m, 2);
        officeSupplier.AddProduct(pen.Id, 12m, 2);

        var techSupplier = new Supplier("TechPoint Computers", "9876543210", "info@techpoint.example", "0216 555 20 20");
        techSupplier.AddProduct(mouse.Id, 420m, 5);
        techSupplier.AddProduct(monitor.Id, 4950m, 7);
        techSupplier.AddProduct(paper.Id, 125m, 3); // Same paper, more expensive: useful for the AI agent later.

        context.Suppliers.AddRange(officeSupplier, techSupplier);
        await context.SaveChangesAsync(cancellationToken);
        return new List<Supplier> { officeSupplier, techSupplier };
    }

    /// <summary>
    /// Adds one purchase request in each status.
    /// Her durumdan bir satın alma talebi ekler.
    /// </summary>
    private static async Task SeedPurchaseRequestsAsync(AppDbContext context, List<Product> products,
        List<Supplier> suppliers, CancellationToken cancellationToken)
    {
        var paper = products[0];
        var pen = products[1];
        var mouse = products[3];
        var monitor = products[4];

        // Draft: still being prepared. / Taslak: hâlâ hazırlanıyor.
        var draft = new PurchaseRequest("Pens for new staff", "Three new people start next week.", Requester);
        draft.AddItem(pen.Id, 30, pen.Name, pen.UnitPrice);

        // Submitted: waiting for approval. / Gönderildi: onay bekliyor.
        var submitted = new PurchaseRequest("A4 paper refill", "Paper stock is below minimum.", Requester, suppliers[0].Id);
        submitted.AddItem(paper.Id, 50, paper.Name, paper.UnitPrice);
        submitted.Submit();

        // Approved. / Onaylandı.
        var approved = new PurchaseRequest("Mice for support team", "Old mice are broken.", Requester, suppliers[1].Id);
        approved.AddItem(mouse.Id, 5, mouse.Name, mouse.UnitPrice);
        approved.Submit();
        approved.Approve(Approver);

        // Rejected. / Reddedildi.
        var rejected = new PurchaseRequest("Extra monitors", "Second screen for everyone.", Requester, suppliers[1].Id);
        rejected.AddItem(monitor.Id, 10, monitor.Name, monitor.UnitPrice);
        rejected.Submit();
        rejected.Reject(Approver, "Budget is not available this quarter.");

        context.PurchaseRequests.AddRange(draft, submitted, approved, rejected);
        await context.SaveChangesAsync(cancellationToken);
    }
}