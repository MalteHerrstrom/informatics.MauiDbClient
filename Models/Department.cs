using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Informatics.MauiDbClient.Models;

[Table("Department")]
public class Department
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("DepartmentID")]
    public int Id { get; set; }

    [Required]
    [Column("DeptName")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column("DeptBudget")]
    public int Budget { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
