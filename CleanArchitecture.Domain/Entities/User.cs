using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture.Domain.Entities;

public class User : IdentityUser<Guid>
{
    [StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    public DateOnly? BirthDate { get; set; }

    [StringLength(1024)]
    public string? ImageUrl { get; set; }
}