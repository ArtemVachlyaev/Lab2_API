// Controllers/CalculatorController.cs
using Microsoft.AspNetCore.Mvc;
using CalculationApi.Models; // Для модели Calculation

[Route("api/[controller]")] // Адрес: /api/calculator
[ApiController]
public class CalculatorController : ControllerBase
{
    private readonly AppDbContext _context; // Принимаем контекст БД

    // Конструктор: DbContext внедряется автоматически
    public CalculatorController(AppDbContext context)
    {
        _context = context;
    }

    // Модель для приема данных от клиента (DTO)
    public class CalcRequest
    {
        public double A { get; set; }
        public double B { get; set; }
    }

    // 1. Метод для вычисления (POST)
    [HttpPost("calculate")] // Адрес: /api/calculator/calculate
    public IActionResult Calculate([FromBody] CalcRequest request)
    {
        if (request == null)
            return BadRequest("Нет данных");

        // Выполнение операции умножения (Вариант 2)
        double result = request.A * request.B;

        // Создание объекта для сохранения в БД
        var calculation = new Calculation
        {
            A = request.A,
            B = request.B,
            Result = result,
            CreatedAt = DateTime.Now // Текущее время
        };

        // Сохранение в базу данных
        _context.Calculations.Add(calculation);
        _context.SaveChanges(); // Фиксация изменений

        // Возвращаем результат клиенту
        return Ok(new { Result = result });
    }

    // 2. Метод для получения истории (GET)
    [HttpGet] // Адрес: /api/calculator
    public List<Calculation> GetAll()
    {
        // Получаем все записи из таблицы
        return _context.Calculations.ToList();
    }
}