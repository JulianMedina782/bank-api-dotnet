namespace BankApiDotnet.Models;

public class Account
{
    public int Id { get; set; }
    public string NumeroCuenta { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }
    public User Usuario { get; set; } = null!;
}