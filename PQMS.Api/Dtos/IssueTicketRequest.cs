using System.ComponentModel.DataAnnotations;

namespace PQMS.Api.Dtos;

public sealed class IssueTicketRequest
{
    [Required]
    [StringLength(16, MinimumLength = 2)]
    public string DepartmentCode { get; set; } = string.Empty;

    public bool IsPriority { get; set; }
}
