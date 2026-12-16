using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsAggregator.Components;
using NewsAggregator.Data;
using NewsAggregator.Data.Interfaces;
using NewsAggregator.Data.Service;

namespace NewsAggregator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultScheme = IdentityConstants.ApplicationScheme;
                options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            })
            .AddIdentityCookies(o =>
            {
                o.ApplicationCookie.Configure(c =>
                {
                    c.LoginPath = "/login";
                    c.AccessDeniedPath = "/login";
                });
            });

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
            builder.Services.AddSingleton<IEmailSender<ApplicationUser>, SmtpEmailSender>();
            builder.Services.AddScoped<INewsService, NewsService>();

            var app = builder.Build();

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
            app.UseAntiforgery();

            app.MapPost("/Account/Login", async (HttpContext context, [FromServices] SignInManager<ApplicationUser> signInManager, [FromForm] string email, [FromForm] string password, [FromForm] string returnUrl) =>
            {
                var result = await signInManager.PasswordSignInAsync(email, password, false, false);
                if (result.Succeeded)
                {
                    return Results.LocalRedirect(string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl);
                }
                if (result.IsNotAllowed)
                {
                    return Results.Redirect("/login?error=confirm");
                }
                return Results.Redirect($"/login?error=1&returnUrl={Uri.EscapeDataString(returnUrl ?? "")}");
            }).DisableAntiforgery();

            app.MapPost("/Account/Register", async (HttpContext context, [FromServices] UserManager<ApplicationUser> userManager, [FromServices] IEmailSender<ApplicationUser> emailSender, [FromForm] string email, [FromForm] string password) =>
            {
                var user = new ApplicationUser { UserName = email, Email = email };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    var encodedUserId = Uri.EscapeDataString(user.Id);
                    var encodedCode = Uri.EscapeDataString(code);
                    var baseUrl = $"{context.Request.Scheme}://{context.Request.Host}";
                    var confirmationLink = $"{baseUrl}/confirm-email?userId={encodedUserId}&code={encodedCode}";
                    await emailSender.SendConfirmationLinkAsync(user, email, confirmationLink);
                    return Results.Redirect($"/register-confirmation?email={Uri.EscapeDataString(email)}");
                }
                var errors = string.Join(",", result.Errors.Select(e => e.Description));
                return Results.Redirect($"/register?error={Uri.EscapeDataString(errors)}");
            }).DisableAntiforgery();

            app.MapPost("/Account/Logout", async (HttpContext context, [FromServices] SignInManager<ApplicationUser> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Redirect("/login");
            }).DisableAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}