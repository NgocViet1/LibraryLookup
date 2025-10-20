using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient(); // Dùng để gọi API
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
builder.Services.AddControllersWithViews();
// builder.Services.AddHttpClient<ChatModel>();

// Kết nối Database
builder.Services.AddDbContext<Books2Context>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

// Đăng ký Repository & Service
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUseraccountRepository, UseraccountRepository>();
builder.Services.AddScoped<IUseraccountService, UseraccountService>();
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
builder.Services.AddScoped<IPublisherService, PublisherService>();
builder.Services.AddScoped<IBookFeedbackRepository, BookFeedbackRepository>();
builder.Services.AddScoped<IBookFeedbackService, BookFeedbackService>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddScoped<OnlineUserTracker>();

// Chat Service
builder.Services.AddScoped<MyApp.Services.IChatService, MyApp.Services.ChatService>();

builder.Services.AddRazorPages();

// ✅ Google Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie() // Cookie mặc định, không cần đặt tên "Cookies"
.AddGoogle(options =>
{
    IConfigurationSection googleAuthSection = builder.Configuration.GetSection("Authentication:Google");
    options.ClientId = googleAuthSection["ClientId"];
    options.ClientSecret = googleAuthSection["ClientSecret"];

    // ✅ Rất quan trọng: phải trùng với redirect URI trong Google Cloud Console
    options.CallbackPath = "/signin-google";
});

builder.Services.AddHttpContextAccessor();

// ✅ Session (đặt SameSite=Lax để Google redirect không bị lỗi)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ⚠️ Thứ tự phải như sau:
app.UseSession();          // 1️⃣
app.UseAuthentication();   // 2️⃣
app.UseAuthorization();    // 3️⃣

app.UseMiddleware<AdminOnlyMiddleware>();

app.MapControllers(); // Thêm mapping cho Controllers
app.MapRazorPages();
app.MapFallbackToPage("/Account/Login");

app.Run();
