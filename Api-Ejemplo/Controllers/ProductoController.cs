using Api_Ejemplo.Interface;
using Api_Ejemplo.Models;
using Api_Ejemplo.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Api_Ejemplo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoController(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        [HttpGet("GetProductos")]
        public IEnumerable<Producto> Get()
        {
            return _productoRepository.GetProductos();
        }

        [HttpPost("CreateProducto")]
        public string Post([FromBody] CreateProductoDto item) 
        {
            var respuesta = _productoRepository.CreateProducto(item);

            return respuesta;
        }

        [HttpPut("UpdateProducto/{IdProducto}")]
        public string Put([FromBody] UpdateProductoDto item, [FromRoute] int IdProducto)
        {
            var respuesta = _productoRepository.UpdateProducto(IdProducto, item);

            return respuesta;
        }

        [HttpDelete("DeleteProducto/{IdProducto}")]
        public string Delete([FromRoute] int IdProducto)
        {
            var respuesta = _productoRepository.DeleteProducto(IdProducto);
            return respuesta;
        }
    }
}
