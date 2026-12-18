
using DoAnChuyenNganh.Data;
using DoAnChuyenNganh.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddDbContext<CuaHangDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(60);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/TaiKhoan/DangNhap";
        o.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddScoped<GioHangService>();
builder.Services.AddScoped<DonHangService>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    KhoiTaoDuLieu.TaoDuLieuMau(scope.ServiceProvider.GetRequiredService<CuaHangDbContext>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/TrangChu/Loi");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();          
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=TongQuan}/{action=DanhSach}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=TrangChu}/{action=DanhSach}/{id?}")
    .WithStaticAssets();

app.Run();