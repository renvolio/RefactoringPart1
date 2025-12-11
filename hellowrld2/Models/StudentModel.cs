using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hellowrld2.Models;

public class StudentModel
{
    [Column("Id")] public Guid Id { get; set; }
    [Column("Name")] public string Name { get; set; } = String.Empty;
    [Column("Surname")] public string Surname { get; set; } = String.Empty;
}