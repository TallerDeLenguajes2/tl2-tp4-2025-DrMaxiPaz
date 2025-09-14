using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[controller]")]


class CadeteriaController : ControllerBase
{

    [HttpGet]
    public List<Pedidos> GetPedidos();

    [HttpGet]
    public List<cadete> GetCadetes();

    [HttpGet]
    public Informe GetInforme();

    [HttpPost]
    public void AgregarPedido(Pedido pedido);

    [HttpPut]
    public void AsignarPedido(int idPedido, int idCadete);

    [HttpPut]
    public void CambiarEstadoPedido(int idPedido, int NuevoEstado);

    [HttpPut]
    public void CambiarCadetePedido(int idPedido, int idNuevoCadete);

}