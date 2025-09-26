using Microsoft.AspNetCore.Mvc;
using OCadeteria;
using CARGAR;
using DatosCadeteria;
using DatosCadetes;
using DatosPedidos;


namespace MiwebAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CadeteriaController : ControllerBase
    {

        private AccesoADatosCadeteria DatosCadeteria;
        private AccesoADatosCadetes DatosCadetes;
        private AccesoADatosPedidos DatosPedidos;
        private Cadeteria cadeteria;


        public CadeteriaController()
        {
            DatosCadeteria = new();
            DatosCadetes = new();
            DatosPedidos = new();

            cadeteria = DatosCadeteria.Obtener();
            cadeteria.ListaCadetes = DatosCadetes.Obtener();
            cadeteria.ListaPedidos = DatosPedidos.Obtener();
        }

        /// <summary>
        /// Devuelve la lista de pedidos
        /// </summary>
        /// <returns>ok</returns>
        [HttpGet("GetPedidos")]
        public IActionResult GetPedidos()
        {
            List<Pedidos> listaPedidos =  DatosPedidos.Obtener() ?? [];
            return Ok(listaPedidos);
        }

        /// <summary>
        /// Devuelve la lista de cadetes
        /// </summary>
        /// <returns>ok</returns>
        [HttpGet("GetCadetes")]
        public IActionResult GetCadetes()
        {
            List<Cadete> listaCadetes = cadeteria.ListaCadetes ?? [];
            return Ok(listaCadetes);
        }

        /// <summary>
        /// Devuelve un informe de la cadeteria
        /// </summary>
        /// <returns>ok</returns>
        [HttpGet("GetInforme")]
        public IActionResult GetInforme()
        {
            cadeteria.Informe();
            return Ok();
        }

        /// <summary>
        /// Agrega un pedido a la cadeteria
        /// </summary>
        /// <param name="pedido">objeto pedido a agregar a la lista</param>
        /// <returns>ok si se agrego el pedido o </returns>
        [HttpPost("AgregarPedido")]
        public IActionResult AgregarPedido([FromBody] Pedidos pedido)
        {
            cadeteria.ListaPedidos.Add(pedido);
            if (cadeteria.ListaPedidos.Contains(pedido))
            {
                DatosPedidos.Guardar(cadeteria.ListaPedidos);
                return Ok(" Pedido agregado correctamente");
            }
            else
            {
                return BadRequest(" No se pudo agregar el pedido");
            }
        }

        /// <summary>
        /// Asigna un pedido a un cadete
        /// </summary>
        /// <param name="idPedido">id del pedido a asignar</param>
        /// <param name="idCadete">id del cadete a asignar</param>
        /// <returns>ok si se asigno correctamente, sino </returns>
        [HttpPut("AsignarPedido")]
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            cadeteria.AsignarCadeteAPedido(idCadete, idPedido);
            Cadete? cadete = cadeteria.ListaCadetes.Find(p => p.Id == idCadete) ?? null;
            Pedidos? pedido = cadeteria.ListaPedidos.Find(p => p.Nro == idPedido) ?? null;
            if (pedido != null && cadete.Id == idCadete && cadeteria.ListaPedidos.Contains(pedido))
            {
                DatosPedidos.Guardar(cadeteria.ListaPedidos);
                return Ok(" Pedido asignado correctamente");
            }
            else
            {
                return BadRequest(" El pedido no se pudo asignar");
            }
        }

        /// <summary>
        /// Cambia el estado de un pedido
        /// </summary>
        /// <param name="idPedido">id del pedido a cambiar estado</param>
        /// <returns>ok o BadRequest</returns>
        [HttpPut("CambiarEstadoPedido")]
        public IActionResult CambiarEstadoPedido(int idPedido)
        {
            Pedidos pedido = cadeteria.ListaPedidos.Find(p => p.Nro == idPedido) ?? null;
            if (pedido != null)
            {
                pedido.MarcarComoEntregado();
                if (pedido.Estado == true)
                {
                    DatosPedidos.Guardar(cadeteria.ListaPedidos);
                    return Ok(" Pedido marcado como entregado");
                }
            }
            return BadRequest(" No se pudo cambiar el estado del pedido");
        }

        /// <summary>
        /// Cambia el cadete asignado a un pedido
        /// </summary>
        /// <param name="nroPedido">id del pedido a cambiar de cadete</param>
        /// <param name="idNuevoCadete">id del nuevo cadete</param>
        /// <returns>ok o BadRequest</returns>
        [HttpPut("CambiarCadetePedido")]
        public IActionResult CambiarCadetePedido(int nroPedido, int idNuevoCadete)
        {
            cadeteria.reasignarPedido(nroPedido, idNuevoCadete);
            Pedidos? pedido = cadeteria.ListaPedidos?.Find(p => p.Nro == nroPedido) ?? null;
            Cadete? cadeteDestino = cadeteria.ListaCadetes?.Find(c => c.Id == idNuevoCadete) ?? null;
            if (pedido != null && cadeteDestino != null)
            {
                DatosPedidos.Guardar(cadeteria.ListaPedidos);
                return Ok(" Pedido reasignado correctamente");
            }
            else
            {
                return BadRequest(" No se pudo reasignar el pedido");
            }
        }
    }
}