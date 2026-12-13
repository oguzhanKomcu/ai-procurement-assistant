using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Domain.Enums;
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
    private const string Requester = "ayse";           // Employee / Çalışan
    private const string DepartmentManager = "mehmet"; // Approves department requests / Departman taleplerini onaylar
    private const string Buyer = "zeynep";             // Purchasing: replenishment, orders, receiving / Satın alma: stok yenileme, sipariş, mal kabul
    private const string PurchasingManager = "selin";  // Approves replenishment requests / Stok yenileme taleplerini onaylar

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
    /// Adds department and replenishment requests in every status.
    /// Her durumda departman ve stok yenileme talepleri ekler.
    /// </summary>
    private static async Task SeedPurchaseRequestsAsync(AppDbContext context, List<Product> products,
        List<Supplier> suppliers, CancellationToken cancellationToken)
    {
        var paper = products[0];
        var pen = products[1];
        var mouse = products[3];
        var monitor = products[4];
        var cable = products[5];
        var officeSupplier = suppliers[0];
        var techSupplier = suppliers[1];

        // --- Department requests (Ayşe → Mehmet) / Departman talepleri (Ayşe → Mehmet) ---

        // Draft: still being prepared. / Taslak: hâlâ hazırlanıyor.
        var draft = new PurchaseRequest(RequestType.Department, "Pens for new staff",
            "Three new people start next week.", Requester);
        draft.AddItem(pen.Id, 30, pen.Name, pen.UnitPrice);

        // Submitted: waiting for the department manager. / Gönderildi: departman yöneticisini bekliyor.
        var submitted = new PurchaseRequest(RequestType.Department, "USB-C cables for meeting rooms",
            "Laptops in meeting rooms cannot connect to the screens.", Requester);
        submitted.AddItem(cable.Id, 6, cable.Name, cable.UnitPrice);
        submitted.Submit();

        // Approved: waiting for purchasing to order. / Onaylandı: satın almanın sipariş vermesini bekliyor.
        var approved = new PurchaseRequest(RequestType.Department, "Mice for support team",
            "Old mice are broken.", Requester);
        approved.AddItem(mouse.Id, 5, mouse.Name, mouse.UnitPrice);
        approved.Submit();
        approved.Approve(DepartmentManager);

        // Rejected. / Reddedildi.
        var rejected = new PurchaseRequest(RequestType.Department, "Extra monitors",
            "Second screen for everyone.", Requester);
        rejected.AddItem(monitor.Id, 10, monitor.Name, monitor.UnitPrice);
        rejected.Submit();
        rejected.Reject(DepartmentManager, "Budget is not available this quarter.");

        // Ordered: purchasing chose the supplier. / Sipariş verildi: satın alma tedarikçiyi seçti.
        var ordered = new PurchaseRequest(RequestType.Department, "Monitor for the new designer",
            "The new designer needs a second screen.", Requester);
        ordered.AddItem(monitor.Id, 1, monitor.Name, monitor.UnitPrice);
        ordered.Submit();
        ordered.Approve(DepartmentManager);
        ordered.PlaceOrder(techSupplier.Id, Buyer, PricesOf(techSupplier));

        // Fulfilled: enough stock, so it was given from the warehouse. / Stok yeterli, depodan verildi.
        var stapler = products[2];
        var fulfilled = new PurchaseRequest(RequestType.Department, "Stapler for reception",
            "The reception desk has no stapler.", Requester);
        fulfilled.AddItem(stapler.Id, 1, stapler.Name, stapler.UnitPrice);
        fulfilled.Submit();
        fulfilled.Approve(DepartmentManager);
        fulfilled.FulfillFromStock(Buyer);
        stapler.DecreaseStock(1, "Given to: Stapler for reception");

        // --- Replenishment requests (Zeynep → purchasing manager) / Stok yenileme talepleri (Zeynep → satın alma yöneticisi) ---

        // Submitted: A4 paper is below minimum (8 / 20). / Gönderildi: A4 kağıt minimumun altında (8 / 20).
        var paperRefill = new PurchaseRequest(RequestType.Replenishment, "A4 paper refill",
            $"Stock {paper.CurrentStock} / minimum {paper.MinimumStock}.", Buyer);
        paperRefill.AddItem(paper.Id, paper.MinimumStock * 2 - paper.CurrentStock, paper.Name, paper.UnitPrice);
        paperRefill.Submit();

        // Received: goods arrived, so stock goes up. / Teslim alındı: mal geldi, stok artar.
        var penRefill = new PurchaseRequest(RequestType.Replenishment, "Blue pen restock",
            "Monthly pen restock.", Buyer);
        penRefill.AddItem(pen.Id, 100, pen.Name, pen.UnitPrice);
        penRefill.Submit();
        penRefill.Approve(PurchasingManager);
        penRefill.PlaceOrder(officeSupplier.Id, Buyer, PricesOf(officeSupplier));
        penRefill.MarkReceived(Buyer);
        pen.IncreaseStock(100, "Received: Blue pen restock");

        context.PurchaseRequests.AddRange(draft, submitted, approved, rejected, ordered, fulfilled, paperRefill, penRefill);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Product id → price list of a supplier.
    /// Bir tedarikçinin ürün Id → fiyat listesi.
    /// </summary>
    private static Dictionary<int, decimal> PricesOf(Supplier supplier)
    {
        return supplier.Products.ToDictionary(sp => sp.ProductId, sp => sp.Price);
    }
}
