using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

[Index(nameof(Version), IsUnique = true)]
public class Release
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Version { get; set; }
    // Version has format of "1.40.0" and is handled by c# app

    [MaxLength(500)]
    public string? Notes { get; set; }
    public ReleaseStatus Status { get; set; } = ReleaseStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ReleasedAt { get; set; } = DateTime.UtcNow;
    // ReleasedAt field is updated by server when changing release status to "Released"

}