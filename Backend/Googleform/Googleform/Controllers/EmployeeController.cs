using ClosedXML.Excel;
using Googleform.Data;
using Googleform.Models;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;  

namespace Googleform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeeController(EmployeeDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Save(Employee employee)
        {
            _context.Employees.Add(employee);

            _context.SaveChanges();

            return Ok("Employee Saved");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Employees.ToList());
        }

       

[HttpGet("download")]
    public IActionResult DownloadExcel()
    {
        var employees = _context.Employees.ToList();

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Employees");

        worksheet.Cell(1, 1).Value = "Id";
        worksheet.Cell(1, 2).Value = "Name";
        worksheet.Cell(1, 3).Value = "Age";
        worksheet.Cell(1, 4).Value = "Gender";
            worksheet.Cell(1, 5).Value = "Morning Food";
            worksheet.Cell(1, 6).Value = "Afternoon Food";
            worksheet.Cell(1, 7).Value = "Evening Food";

            int row = 2;

        foreach (var emp in employees)
        {
            worksheet.Cell(row, 1).Value = emp.Id;
            worksheet.Cell(row, 2).Value = emp.Name;
            worksheet.Cell(row, 3).Value = emp.Age;
            worksheet.Cell(row, 4).Value = emp.Gender;
            worksheet.Cell(row, 5).Value = emp.MorningFood;
            worksheet.Cell(row, 6).Value = emp.AfternoonFood;
            worksheet.Cell(row, 7).Value = emp.EveningFood;

                row++;
        }

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "Employees.xlsx");
    }
}
}