namespace ObligatorioFrontEnd.Services;

/// <summary>
/// Concordancia de número para los textos de indicadores y contadores.
/// Evita frases como «1 eventos» o «1 pendientes» en los tableros.
/// </summary>
public static class Textos
{
    public static string Cantidad(int cantidad, string singular, string plural) =>
        $"{cantidad} {(cantidad == 1 ? singular : plural)}";
}
