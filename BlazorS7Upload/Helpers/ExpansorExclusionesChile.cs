using BlazorS7Upload.Models;

namespace BlazorS7Upload.Helpers
{
    public static class ExpansorExclusionesChile
    {
        public static List<ExclusionesModel> Expandir(IEnumerable<ExclusionesModel> filas)
        {
            var resultado = new List<ExclusionesModel>();

            foreach (var fila in filas)
            {
                var tipo = KpiDetalleChile.Obtener(fila.kpi_name);

                if (tipo == TipoDetalle.Sku && fila.skus_seleccionados?.Count > 0)
                {
                    foreach (var sku in fila.skus_seleccionados)
                    {
                        var copia = fila.Copiar();
                        copia.sku_falabella = sku;
                        copia.numero_caso = null;
                        resultado.Add(copia);
                    }
                }
                else if (tipo == TipoDetalle.Caso && fila.casos_seleccionados?.Count > 0)
                {
                    foreach (var caso in fila.casos_seleccionados)
                    {
                        var copia = fila.Copiar();
                        copia.numero_caso = caso;
                        resultado.Add(copia);
                    }
                }
                else
                {
                    var copia = fila.Copiar();
                    copia.numero_caso = null;
                    resultado.Add(copia);
                }
            }

            return resultado;
        }
    }
}
