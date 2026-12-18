using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hellowrld2.Models;

[Table("reports")]
public class Reports
{
    [Key] [Column("id")] public Guid Id { get; set; }
    [Required] [Column("reason")] public string Reason { get; set; }
    [Required] [Column("created_at")] public DateTime CreatedAt { get; set; }
}