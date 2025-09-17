using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace SoftwareDesignLab1.Pages;

public class Task3Model : PageModel
{
    [BindProperty] public string A { get; set; } = "";
    [BindProperty] public string B { get; set; } = "";
    [BindProperty] public string Angle { get; set; } = "";
    public List<(double x, double y)>? Points { get; set; }
    public double ParsedA { get; set; }
    public double ParsedB { get; set; }
    public double ParsedAngle { get; set; }

    public void OnPost()
    {
        // Парсим значения с учетом локализации
        if (!TryParseDouble(A, out double aValue) || 
            !TryParseDouble(B, out double bValue) || 
            !TryParseDouble(Angle, out double angleValue))
        {
            Points = null;
            return;
        }

        // Проверяем допустимость значений
        if (aValue <= 0 || bValue <= 0 || angleValue <= 0 || angleValue >= 180)
        {
            Points = null;
            return;
        }

        ParsedA = aValue;
        ParsedB = bValue;
        ParsedAngle = angleValue;

        double rad = angleValue * Math.PI / 180;

        // Вектор a: горизонтально вправо
        double ax = aValue;
        double ay = 0;

        // Вектор b: под углом Angle к a
        double bx = bValue * Math.Cos(rad);
        double by = bValue * Math.Sin(rad);

        // Вершины параллелограмма
        var p0 = (x: 0.0, y: 0.0);
        var p1 = (x: ax, y: ay);
        var p2 = (x: ax + bx, y: ay + by);
        var p3 = (x: bx, y: by);

        // Вычисляем масштаб для Canvas 400x300
        double minX = Math.Min(Math.Min(p0.x, p1.x), Math.Min(p2.x, p3.x));
        double maxX = Math.Max(Math.Max(p0.x, p1.x), Math.Max(p2.x, p3.x));
        double minY = Math.Min(Math.Min(p0.y, p1.y), Math.Min(p2.y, p3.y));
        double maxY = Math.Max(Math.Max(p0.y, p1.y), Math.Max(p2.y, p3.y));

        double canvasWidth = 400;
        double canvasHeight = 300;
        
        // Защита от деления на ноль
        double scaleX = (maxX - minX) > 0 ? canvasWidth * 0.8 / (maxX - minX) : 1;
        double scaleY = (maxY - minY) > 0 ? canvasHeight * 0.8 / (maxY - minY) : 1;
        double scale = Math.Min(scaleX, scaleY);

        double offsetX = (canvasWidth - (maxX - minX) * scale) / 2 - minX * scale;
        double offsetY = (canvasHeight - (maxY - minY) * scale) / 2 - minY * scale;

        // Масштабируем и инвертируем Y для Canvas
        Points = new()
        {
            (p0.x * scale + offsetX, canvasHeight - (p0.y * scale + offsetY)),
            (p1.x * scale + offsetX, canvasHeight - (p1.y * scale + offsetY)),
            (p2.x * scale + offsetX, canvasHeight - (p2.y * scale + offsetY)),
            (p3.x * scale + offsetX, canvasHeight - (p3.y * scale + offsetY))
        };
    }

    private bool TryParseDouble(string value, out double result)
    {
        // Пробуем парсить с текущей культурой
        if (double.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out result))
            return true;
        
        // Пробуем парсить с инвариантной культурой (для точек)
        if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            return true;
        
        return false;
    }
}