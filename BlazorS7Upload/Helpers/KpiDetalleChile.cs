namespace BlazorS7Upload.Helpers
{
    public enum TipoDetalle
    {
        Ninguno,
        Sku,
        Caso
    }

    public static class KpiDetalleChile
    {
        private static readonly Dictionary<string, TipoDetalle> Mapa =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["ontime"] = TipoDetalle.Sku,
                ["cancel"] = TipoDetalle.Sku,
                ["claim"] = TipoDetalle.Caso,
            };

        public static TipoDetalle Obtener(string kpiName) =>
            !string.IsNullOrWhiteSpace(kpiName)
            && Mapa.TryGetValue(kpiName.Trim(), out var tipo)
                ? tipo
                : TipoDetalle.Ninguno;

        public static List<string> Separar(string valores) =>
            string.IsNullOrWhiteSpace(valores)
                ? new()
                : valores.Split(
                        '|',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Distinct()
                    .ToList();
    }
}
