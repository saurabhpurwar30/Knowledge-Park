using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Knowledge_Park.Pages
{
    public class QuizModel : PageModel
    {
        [BindProperty] public string? q1 { get; set; }
        [BindProperty] public string? q2 { get; set; }

        public string? Result { get; set; }

        public void OnPost()
        {
            int score = 0;

            if (q1 == "a") score++;
            if (q2 == "a") score++;

            Result = $"You scored {score} out of 2";
        }
    }
}
