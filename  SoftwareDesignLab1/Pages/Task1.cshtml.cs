using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SoftwareDesignLab1.Pages;

public class Task1Model : PageModel
{
    [BindProperty] 
    public string DepositInput { get; set; }
    
    [BindProperty] 
    public string YearsInput { get; set; }
    
    public double? Result { get; set; }

    public void OnPost()
    {
        const double rate = 0.03;
        
        // Парсим сумму вклада (может быть целым или вещественным числом)
        if (!double.TryParse(DepositInput?.Replace('.', ','), out double deposit) || deposit <= 0)
        {
            return;
        }

        // Парсим количество лет (только целое число)
        if (!int.TryParse(YearsInput, out int years) || years <= 0)
        {
            return;
        }

        Result = deposit * Math.Pow(1 + rate, years);
    }
}