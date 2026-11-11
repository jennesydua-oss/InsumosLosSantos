namespace TiendaMVC.Helpers;

/// <summary>Formatos de presentación usados en las vistas.</summary>
public static class Formato
{
    // Colones como en el diseño: ₡27 900 (sin decimales si el monto es entero).
    public static string Colones(decimal monto)
    {
        var texto = monto == Math.Round(monto)
            ? monto.ToString("N0")
            : monto.ToString("N2");

        return "₡" + texto.Replace(",", " ");
    }
}
