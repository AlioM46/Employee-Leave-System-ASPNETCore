namespace Domain.Entities;

// I Domain Layer/Entities:
// We do not configure the EF Core Relations or Attributes.
// We Only Write the Navigation Properties and the Properties of the Entity.



public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Department { get; set; }

    // if ManagerId is null, then the employee has no manager
    // else : the Employee will have Subordinates, which is a ..
    // collection of Employees that have this Employee as their Manager
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }


    // if ManagerId is Null, this field will be empty.
    public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();


}