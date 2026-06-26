namespace BankApiDotnet.Models;

public class Transaction
{
    public int Id { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public int AccountId { get; set; }
    public Account Cuenta { get; set; } = null!;
}