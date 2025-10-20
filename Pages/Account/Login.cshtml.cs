using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Linq;
 using Microsoft.AspNetCore.Authentication;
using MyApp2.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

public class LoginModel : PageModel
{
    private readonly IUseraccountService _service;
 
   private readonly OnlineUserTracker _onlineTracker;
 
public LoginModel(IUseraccountService service, OnlineUserTracker onlineTracker)
{
    _service = service;
    _onlineTracker = onlineTracker;
}
 
    [BindProperty] public LoginInputDto LoginInput { get; set; } = new();
    [BindProperty] public RegisterInputDto RegisterInput { get; set; } = new();
    public string ErrorMessage { get; set; } = string.Empty;
 
    public async Task<IActionResult> OnPostLoginAsync()
    {
        var user = await _service.ValidateLoginAsync(LoginInput);
        if (user != null)
        {
            if (user.Status != 1)
        {
            TempData["ToastMessage"] = "Tài khoản của bạn đã bị vô hiệu hóa.";
            TempData["ToastType"] = "error";
            return Page();
        }
            HttpContext.Session.SetString("Role", user.Role);
            HttpContext.Session.SetString("FullName", user.Fullname ?? "");
            HttpContext.Session.SetInt32("UserID", user.Userid);
            _onlineTracker.MarkOnline(user.Userid);
 
            if (user.Role == "Admin")
            {
                TempData["ToastMessage"] = "Đăng nhập thành công!";
                TempData["ToastType"] = "success";
                return RedirectToPage("/Admin/Statistics");
            }
            else
            {
                TempData["ToastMessage"] = "Đăng nhập thành công!";
                TempData["ToastType"] = "success";
                return RedirectToPage("/Home");
            }
        }
 
         TempData["ToastMessage"] = "Sai tên đăng nhập hoặc mật khẩu!";
        TempData["ToastType"] = "error";
        return Page();
    }
 
   public async Task<IActionResult> OnPostLogoutAsync()
{
    var userId = HttpContext.Session.GetInt32("UserID");
    if (userId.HasValue)
    {
        _onlineTracker.MarkOffline(userId.Value);
    }

    HttpContext.Session.Clear();

   await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);



    TempData["ToastMessage"] = "Bạn đã đăng xuất thành công.";
    TempData["ToastType"] = "success";

    return RedirectToPage("/Account/Login");
}

    public async Task<IActionResult> OnPostRegisterAsync()
    {
        var result = await _service.RegisterUserAsync(RegisterInput);
        if (result.Succeeded)
        {
 
              TempData["ToastMessage"] = "Tạo tài khoản thành công! Vui lòng đăng nhập.";
        TempData["ToastType"] = "success";
            return RedirectToPage();
        }
        else
        {
            TempData["ToastMessage"] = result.ErrorMessage ?? "Tạo tài khoản thất bại vui lòng thử lại.";
             TempData["ToastType"] = "error";
            // ModelState.AddModelError("RegisterInput", result.ErrorMessage);
            return Page();
        }
    }
      public IActionResult OnGetGoogleLogin()
{
    var redirectUrl = Url.Page("/Account/Login");
    var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
    return new ChallengeResult("Google", properties);
}

public async Task<IActionResult> OnGet()
{
    if (User.Identity != null && User.Identity.IsAuthenticated)
    {
        var googleId = User.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value;
        var name = User.Identity.Name 
                   ?? User.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.GivenName)?.Value
                   ?? "Người dùng";

        if (!string.IsNullOrEmpty(googleId))
        {
            // Kiểm tra user đã có trong DB chưa
            var existingUser = await _service.GetUserByUsernameAsync(googleId);
            if (existingUser == null)
            {
                // Nếu chưa có → tạo mới bằng AddGoogleUserAsync
                existingUser = await _service.AddGoogleUserAsync(googleId, email, name);
            }

            // Lưu session dựa vào user từ DB
            HttpContext.Session.SetString("FullName", existingUser.Fullname ?? "");
            HttpContext.Session.SetString("Email", existingUser.Email ?? "");
            HttpContext.Session.SetString("Role", existingUser.Role ?? "User");

            TempData["ToastMessage"] = $"Chào mừng {existingUser.Fullname}, bạn đã đăng nhập bằng Google!";
            TempData["ToastType"] = "success";

            return RedirectToPage("/Home");
        }
    }

    // Nếu chưa đăng nhập Google → hiển thị trang login bình thường
    return Page();
}

}



    
 
