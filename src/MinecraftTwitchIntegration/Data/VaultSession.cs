using System.ComponentModel.DataAnnotations;

namespace MinecraftTwitchIntegration.Data;

public class VaultSession
{
    [Key]
    public int Id { get; set; }
    [Required]
    public bool IsOpen { get; set; }
}