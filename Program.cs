using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DocumentGenerator1.Data;
using DocumentGenerator1.Models;
using DocumentGenerator.Web.Services;
using DocumentGenerator1.Services;
using Microsoft.AspNetCore.Identity.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    //  ﬂÊÌ‰ ≈⁄œ«œ«  ﬂ·„… «·„—Ê—
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    //  ﬂÊÌ‰ ≈⁄œ«œ«  «·„” Œœ„
    options.User.RequireUniqueEmail = true;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IReminderService, ReminderService>();
builder.Services.AddHostedService<ReminderBackgroundService>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole(ApplicationRoles.Admin));

    options.AddPolicy("DistributorOrAdmin", policy =>
        policy.RequireRole(ApplicationRoles.Admin, ApplicationRoles.Distributor));

    options.AddPolicy("EndUserOrAbove", policy =>
        policy.RequireRole(ApplicationRoles.Admin, ApplicationRoles.Distributor, ApplicationRoles.EndUser));
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();

// ≈‰‘«¡ «·√œÊ«— Ê«·„” Œœ„ admin «› —«÷Ì«
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await ApplicationRoles.CreateRoles(services);
    await SeedData.InitializeAsync(services);
}

app.Run();