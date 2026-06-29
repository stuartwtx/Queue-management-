using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PQMS.Api.Models;

[Table("PatientQueue")]
public class PatientQueue
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int QueueId { get; set; }

    [Required]
    [MaxLength(32)]
    public string QueueNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(16)]
    public string DepartmentCode { get; set; } = string.Empty;

    public int? CounterNumber { get; set; }

    public QueueStatus CurrentStatus { get; set; } = QueueStatus.Waiting;

    public bool IsPriority { get; set; } = false;

    public DateTime ArrivalTimestamp { get; set; } = DateTime.UtcNow;

    public DateTime? CallTimestamp { get; set; }
}
