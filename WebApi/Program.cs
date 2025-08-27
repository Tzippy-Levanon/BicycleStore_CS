using Dal_Repository;
using IDal_Repository;
using Bll_Services;
using IBll_Services;
using Microsoft.EntityFrameworkCore;
using Dal_Repository.Models;
using Dto_Common_Enteties;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//cors- פתירת בעית ה
builder.Services.AddCors(x => x.AddPolicy("all", a => a.AllowAnyHeader()
.AllowAnyMethod().AllowAnyOrigin()));

// dependencies
builder.Services.AddScoped<IProd_IDalRepository, ProductDal>();
builder.Services.AddScoped<IProductBll, ProductBll>();
builder.Services.AddScoped<ICust_IDalRepository, CustomerDal>();
builder.Services.AddScoped<ICustomerBll, CustomerBll>();
builder.Services.AddScoped<IShop_IDalRepository, ShoppingDal>();
builder.Services.AddScoped<IShoppingBll, ShoppingBll>();
builder.Services.AddScoped<IShoppingDetails_IDalRepository, ShoppingDetailsDal>();
builder.Services.AddScoped<IShoppingDetailsBll, ShoppingDetailsBll>();
builder.Services.AddScoped<ICategory_IDalRepository, CategoryDal>();
builder.Services.AddScoped<ICategoryBll, CategoryBll>();
builder.Services.AddScoped<ICompany_IDalRepository, CompanyDal>();
builder.Services.AddScoped<ICompanyBll, CompanyBll>();

//(הזרקה של מחלקת המסד בעזרת פונקציה יעודית ( ישנן מספר כאלו
builder.Services.AddDbContext<OurStoreContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("StoreConnection")));

//כדי שנוכל בלקוח ג"כ להגדיר חברי מחלקה באותיות גדולות
//כלומר השרת ישלח את הנתונים בדיוק כמו שהם
//נוסיף את השורות הבאות
builder.Services.AddControllers()
           .AddJsonOptions(opts => opts.JsonSerializerOptions.PropertyNamingPolicy = null);

var app = builder.Build();
app.UseCors("all");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// עבור הצגת תמונה לכל מוצר
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),
    RequestPath = "/Uploads"
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
