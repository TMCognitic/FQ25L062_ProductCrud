using FQ25L062_ProductCrud.Bll.Repositories;
using FQ25L062_ProductCrud.Bll.Services;
using DR = FQ25L062_ProductCrud.Dal.Repositories;
using DE = FQ25L062_ProductCrud.Dal.Entities;
using DS = FQ25L062_ProductCrud.Dal.Services;
using Microsoft.CodeAnalysis.CSharp.Syntax;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IList<DE.Produit>>(sp => new List<DE.Produit>()
{
    new DE.Produit() { Id = 1, Nom = "Cécémel 30cl", Prix = 1.50 },
    new DE.Produit() { Id = 2, Nom = "Coca 33cl", Prix = 1.70 },
});
builder.Services.AddScoped<DR.IProduitRepository, DS.ProduitService>();
builder.Services.AddScoped<IProduitRepository, ProduitService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
