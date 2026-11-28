using System.Runtime.Versioning;
using lab4.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lab4.Dtos;
using lab4.Data.Entities;
namespace lab4;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase{
    private readonly CompanyDbContext _context;
    public EmployeesController(CompanyDbContext context){
        this._context = context;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll(){
        var employees = await this._context.Employees
            .AsNoTracking()
            .Select(e => new {e.Id, e.FirstName, e.LastName})
            .ToListAsync();

        return Ok(employees);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id){
        var employee = await this._context.Employees
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new {e.Id, e.FirstName, e.LastName})
            .FirstOrDefaultAsync();

        return employee is null ? NotFound() : Ok(employee);
    }
    [HttpPost]
    public async Task<IActionResult> Create(EmployeeRequest request){
        var employee = new Employee {
            FirstName = request.FirstName,
            LastName = request.LastName,
            JobPosition = request.JobPosition,
            Rate = request.Rate,
            Bonus = request.Bonus,
            HireDate = DateTime.Now
        };

        this._context.Employees.Add(employee);
        await this._context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new {id = employee.Id},
            new {employee.Id}); 
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EmployeeRequest request){
        var employee = await this._context.Employees.FindAsync(id);
        if (employee is null)
            return NotFound();

        employee.FirstName = request.FirstName;
        employee.LastName = request.LastName;
        employee.JobPosition = request.JobPosition;
        employee.Rate = request.Rate;
        employee.Bonus = request.Bonus;

        await this._context.SaveChangesAsync();
        return NoContent();
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id){
        var employee = await this._context.Employees.FindAsync(id);
        if (employee is null)
            return NotFound();

        this._context.Employees.Remove(employee);
        await this._context.SaveChangesAsync();
        return NoContent();
    }
}