using Microsoft.Extensions.ML;
using HomeworkWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// Завантаження моделей ML.NET
builder.Services.AddPredictionEnginePool<TitanicData, TitanicPrediction>()
    .FromFile(@"d:\dz\HomeworkWeb\TitanicModel.zip");

builder.Services.AddPredictionEnginePool<ImageModelInput, ImageModelOutput>()
    .FromFile(@"d:\dz\HomeworkWeb\ImageModel.zip");

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
