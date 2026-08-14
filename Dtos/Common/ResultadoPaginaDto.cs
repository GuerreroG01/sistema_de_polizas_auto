namespace sistema_de_polizas_auto.Dtos.Common;

public class ResultadoPaginaDto<T>
{
    public List<T> Datos { get; set; } = new();

    public PaginacionDto Paginacion { get; set; } = new();
}

public class PaginacionDto
{
    public int Total { get; set; }

    public int Pagina { get; set; }

    public int Limite { get; set; }

    public int TotalPaginas { get; set; }
}