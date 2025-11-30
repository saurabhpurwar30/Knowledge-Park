using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Knowledge_Park.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public void OnPost()
        {
            if (Email == "admin@knowledgepark.com" && Password == "12345")
            {
                Message = "Login successful!";
            }
            else
            {
                Message = "Invalid Email or Password";
            }
        }
    }
}
