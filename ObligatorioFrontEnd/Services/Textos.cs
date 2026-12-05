using System.Globalization;

namespace ObligatorioFrontEnd.Services;

/// <summary>
/// Concordancia de número para los textos de indicadores y contadores.
/// Evita frases como «1 eventos» o «1 pendientes» en los tableros.
/// </summary>
public static class Textos
{
    // La moneda no debe depender de la cultura del servidor donde corre la app.
    private static readonly CultureInfo CulturaMoneda = CultureInfo.GetCultureInfo("es-UY");

    public static string Cantidad(int cantidad, string singular, string plural) =>
        $"{cantidad} {(cantidad == 1 ? singular : plural)}";

    /// <summary>Importe en pesos uruguayos, con su símbolo y separadores.</summary>
    public static string Moneda(decimal valor) => valor.ToString("C", CulturaMoneda);

    /// <summary>Importe opcional: muestra <paramref name="vacio"/> cuando no hay valor.</summary>
    public static string Moneda(decimal? valor, string vacio = "—") =>
        valor is decimal importe ? Moneda(importe) : vacio;
}
