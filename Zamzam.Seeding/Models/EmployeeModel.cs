namespace Zamzam.Seeding.Models;

public class EmployeeModel
{
    public int Id { get; set; }
    public Guid EntityId { get; set; }
    public string Name { get; set; }
    public string Phone1 { get; set; }
    public string Phone2 { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public int NationalId { get; set; }
    public string JobTitel { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal Salary { get; set; }
    public string Qualification { get; set; }
    public int DepartmentId { get; set; }
    public Guid DepartmentGuid { get; set; }
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }
}
