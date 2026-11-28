namespace lab4.Dtos;

public class EmployeeRequest {
    public string FirstName {get; set;} = string.Empty;
    public string LastName {get; set;} = string.Empty;
    public int JobPosition {get; set;}
    public decimal Rate {get; set;}
    public int Bonus {get; set;}
    public DateTime HireDate { get; set; }
}