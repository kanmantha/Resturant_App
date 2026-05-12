// Dominos.Web - View model for the login page

using System.ComponentModel.DataAnnotations;

namespace Dominos.Web.Models;

/// <summary>
/// View model used for authenticating staff members
/// </summary>
public class LoginViewModel
{
    /// <summary>Staff username (e.g. "admin" or employee ID)</summary>
    [Required(ErrorMessage = "Username is required")]
    public string Username { get; set; } = string.Empty;

    /// <summary>Staff password</summary>
    [Required(ErrorMessage = "Password is required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Persist the login cookie across browser sessions</summary>
    public bool RememberMe { get; set; }
}
