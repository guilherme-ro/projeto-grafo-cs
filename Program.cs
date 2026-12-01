using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using projeto_grafos_cs.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte ao Razor Pages
builder.Services.AddRazorPages();

// Registra o grafo em memória como Singleton (persiste os dados enquanto o servidor estiver rodando)
builder.Services.AddSingleton<NetworkGraphService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Mapeia as páginas Razor (Pages/Index.cshtml)
app.MapRazorPages();

app.Run();