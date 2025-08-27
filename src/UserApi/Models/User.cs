using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserApi.Models;

[Table("users")]
public class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Required]
    [Column("username")]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [Column("email")]
    [StringLength(255)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    [Column("password")]
    [StringLength(255)]
    public string Password { get; set; } = string.Empty;
    
    [Column("score")]
    public int Score { get; set; } = 0;
    
    [Column("wallet_address")]
    [StringLength(255)]
    public string? WalletAddress { get; set; }
    
    [Column("wallet_type")]
    [StringLength(50)]
    public string? WalletType { get; set; }
    
    [Column("bind_time")]
    public DateTime? BindTime { get; set; }
} 