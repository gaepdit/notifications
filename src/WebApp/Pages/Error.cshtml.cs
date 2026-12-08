using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[AllowAnonymous]
public class ErrorModel(IAuthorizationService authorization) : PageModel
{
    public int? Status { get; private set; }
    public void OnGet(int? statusCode) => Status = statusCode;
}
