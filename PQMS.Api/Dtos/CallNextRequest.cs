using System.ComponentModel.DataAnnotations;

namespace PQMS.Api.Dtos;

public sealed class CallNextRequest
{
    [Required]
    [StringLength(16, MinimumLength = 2)]
    public string DepartmentCode { get; set; } = string.Empty;

    [Range(1, 999)]
    public int CounterNumber { get; set; }
}
