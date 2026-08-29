using Api_Ejemplo.Interface;
using Api_Ejemplo.Models;
using Api_Ejemplo.Models.Dtos;

namespace Api_Ejemplo.Repository
{
    public class ProductoRepository : IProductoRepository
    {
        public static List<Producto> productos = new List<Producto>();
        public string CreateProducto(CreateProductoDto producto)
        {
            if (producto.Cantidad < 0) 
            {
                throw new Exception("La cantidad no permite valores negativos.");
            }

            if (producto.Valor < 0) 
            {
                throw new Exception("El valor del producto no puede ser negativo.");
            }

            Producto newProducto = new()
            {
                Id = productos.Count + 1,
                Nombre = producto.Nombre,
                Valor = producto.Valor,
                Cantidad = producto.Cantidad,
                Estado = true,
            };

            productos.Add(newProducto);

            return $"El producto {producto.Nombre} fue creado exitosamente.";
        }

        public string DeleteProducto(int IdProducto)
        {
            var productoExiste = productos.FirstOrDefault(item => item.Id == IdProducto);

            if (productoExiste == null)
            {
                throw new Exception("El producto no se encuentra registrado.");
            }

            productoExiste.Estado = false;

            return $"El producto {productoExiste.Nombre} fue eliminado exitosamente.";
        }

        public IEnumerable<Producto> GetProductos()
        {
            return productos.Where(item => item.Estado == true);
        }

        public string UpdateProducto(int IdProducto, UpdateProductoDto producto)
        {
            var productoExiste = productos.FirstOrDefault(item => item.Id == IdProducto);

            if(productoExiste == null)
            {
                throw new Exception("El producto no se encuentra registrado.");
            }

            if (producto.Cantidad < 0)
            {
                throw new Exception("La cantidad no permite valores negativos.");
            }

            if (producto.Valor < 0)
            {
                throw new Exception("El valor del producto no puede ser negativo.");
            }

            productoExiste.Valor = producto.Valor;
            productoExiste.Cantidad = producto.Cantidad;

            return $"El producto {productoExiste.Nombre} fue actualizado exitosamente.";
        }
    }
}
