using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CampusCapstone.Data; using CampusCapstone.Models;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")??"Data Source=campus.db"));
builder.Services.AddIdentity<AppUser,IdentityRole>(o=>{o.Password.RequiredLength=8;o.User.RequireUniqueEmail=true;}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o=>{o.LoginPath="/Account/Login";o.AccessDeniedPath="/Account/Denied";});
builder.Services.AddControllersWithViews();
var app=builder.Build();
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await db.Database.EnsureCreatedAsync();var roles=scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();foreach(var role in new[]{"Admin","Student"})if(!await roles.RoleExistsAsync(role))await roles.CreateAsync(new IdentityRole(role));var adminEmail=Environment.GetEnvironmentVariable("CAPSTONE_ADMIN_EMAIL");var adminPassword=Environment.GetEnvironmentVariable("CAPSTONE_ADMIN_PASSWORD");if(!string.IsNullOrWhiteSpace(adminEmail)&&!string.IsNullOrWhiteSpace(adminPassword)){var um=scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<AppUser>>();var admin=await um.FindByEmailAsync(adminEmail);if(admin==null){admin=new AppUser{UserName=adminEmail,Email=adminEmail,EmailConfirmed=true,DisplayName="Жергілікті Admin"};var created=await um.CreateAsync(admin,adminPassword);if(!created.Succeeded)throw new InvalidOperationException(string.Join("; ",created.Errors.Select(e=>e.Description)));}if(!await um.IsInRoleAsync(admin,"Admin"))await um.AddToRoleAsync(admin,"Admin");}}
if(app.Environment.IsDevelopment())app.UseDeveloperExceptionPage();else{app.UseExceptionHandler("/Home/Error");app.UseHsts();}
app.UseHttpsRedirection();app.UseStaticFiles();app.UseRouting();app.UseAuthentication();app.UseAuthorization();
app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}");app.Run();

