using Api_Ejemplo.Models;
using Api_Ejemplo.Models.Dtos;

namespace Api_Ejemplo.Interface
{
    public interface IProductoRepository
    {
        public IEnumerable<Producto> GetProductos();
        public string CreateProducto(CreateProductoDto producto);
        public string UpdateProducto(int IdProducto, UpdateProductoDto producto);
        public string DeleteProducto(int IdProducto);
    }
}
