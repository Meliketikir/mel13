using mel13.Models;

public class ProductDepartment
{
    public int ManageId { get; set; }         // PK
    public int ProductId { get; set; }        // FK
    public int DepartmentId { get; set; }     // FK
    public bool IsActive { get; set; }

    public Product Product { get; set; } = null!;
    public Department Department { get; set; } = null!;
}

