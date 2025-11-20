using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MinecraftTwitchIntegration.Data;

[Index(nameof(VaultSessionId), nameof(PlayerId))]
public class VaultRun
{
    [Key]
    public int Id { get; set; }
    [ForeignKey(nameof(VaultSession)), Required]
    public int VaultSessionId { get; set; }
    [Required]
    public string PlayerId { get; set; } = string.Empty;
    [Required]
    public string PlayerName { get; set; } = string.Empty;
    [Required]
    public string Item { get; set; } = string.Empty;
}