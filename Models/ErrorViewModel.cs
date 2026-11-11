namespace TiendaMVC.Models;

public class ErrorViewModel
{
    // Código HTTP del error (500, 400, 405...).
    public int Codigo { get; set; } = 500;

    // Referencia para buscar el error en el log.
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public bool EsErrorDelServidor => Codigo >= 500;
}
