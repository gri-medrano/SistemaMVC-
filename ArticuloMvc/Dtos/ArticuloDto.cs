namespace ArticuloMvc.Dtos
{
    public class ArticuloDto
    {
        public int IdDto { get; set; }
        public string DescripcionDto { get; set; }
        public int CantidadDto { get; set; }
        public int StockDto { get; set; }
        public decimal PrecioDto { get; set; }

        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; }
    }
}