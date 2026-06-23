


namespace Application.Dtos.Employees
{
    public class CreateEmployeeRequestDto
    {

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; }
        public int? ManagerId { get; set; }
    }
}