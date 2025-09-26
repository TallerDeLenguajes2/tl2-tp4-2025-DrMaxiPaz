using System.Text.Json.Serialization;

namespace OCadeteria;

public class Cliente
{
    private string nombre;
    private string direccion;
    private double telefono;
    private string datosReferenciaDireccion;

    public Cliente(string nombre, string direccion, double telefono, string datosReferenciaDireccion)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
        this.datosReferenciaDireccion = datosReferenciaDireccion;
    }

    public string Nombre { get => nombre; set => nombre = value; }
    public string Direccion { get => direccion; set => direccion = value; }
    public double Telefono { get => telefono; set => telefono = value; }
    public string DatosReferenciaDireccion { get => datosReferenciaDireccion; set => datosReferenciaDireccion = value; }
}

public class Pedidos
{
    private int nro;
    private string obs;
    private Cliente cliente;
    private bool estado;
    private Cadete cadete;

    public int Nro { get => nro; set => nro = value; }
    public string Obs { get => obs; set => obs = value; }
    public Cliente Cliente { get => cliente; set => cliente = value; }
    public bool Estado { get => estado; set => estado = value; }
    public Cadete Cadete { get => cadete; set => cadete = value; }

    public Pedidos()
    {
    }
    public Pedidos(int nro, string obs, Cliente cliente)
    {
        this.Nro = nro;
        this.Obs = obs;
        this.Cliente = cliente;
        this.Estado = false;
        this.Cadete = null;
    }

    public string? VerDireccionCliente()
    {
        return this.Cliente?.Direccion;
    }

    /*public void VerDatosCliente()
    {
        System.Console.Write("\nLos datos del cliente son:\n\tNombre: " + this.cliente?.Nombre + "\n\tDireccion: " + this.cliente?.Direccion + "\n\tTelefono: " + this.cliente?.Telefono);
    }*/

    public void MarcarComoEntregado()
    {
        this.Estado = true;
    }
}
public class Cadete
{
    private int id;
    private string nombre;
    private string direccion;
    private double telefono;

    public Cadete()
    {
    }
    public Cadete(int id, string nombre, string direccion, double telefono, List<Pedidos> listaPedidos)
    {
        this.id = id;
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
    }

    public int Id { get => id; set => id = value; }
    [JsonPropertyName("nombre")]
    public string Nombre { get => nombre; set => nombre = value; }

    [JsonPropertyName("direccion")]
    public string Direccion { get => direccion; set => direccion = value; }
    [JsonPropertyName("telefono")]
    public double Telefono { get => telefono; set => telefono = value; }
}
public class Cadeteria
{
    private string nombre;
    private double? telefono;
    private List<Pedidos> listaPedidos = [];
    private List<Cadete> listaCadetes = [];

    public Cadeteria()
    { }
    public Cadeteria(string nombre, double telefono)
    {
        this.nombre = nombre;
        this.telefono = telefono;
        this.listaPedidos = new();
    }
    [JsonPropertyName("nombre")]
    public string Nombre { get; set; }
    [JsonPropertyName("telefono")]
    public double? Telefono { get; set; }
    [JsonPropertyName("listaPedidos")]
    public List<Pedidos> ListaPedidos { get; set; }
    [JsonPropertyName("listaCadetes")]
    public List<Cadete> ListaCadetes { get; set; }

    public double? JornalACobrar(int id)
    {
        return ListaPedidos?.FindAll(p => p.Cadete?.Id == id).Count * 500;
    }

    public Pedidos LeerPedido(int nro)
    {
        System.Console.Write("\nIngrese el nombre del cliente: ");
        string nombre = Console.ReadLine() ?? "";
        System.Console.Write("\nIngrese el telefono del cliente: ");
        double telefono = Convert.ToDouble(Console.ReadLine() ?? "0");
        System.Console.Write("\nIngrese la direccion del cliente: ");
        string direccion = Console.ReadLine() ?? "";
        System.Console.Write("\nIngrese las indicaciones del pedido: ");
        string indicaciones = Console.ReadLine() ?? "";
        Pedidos pedido = new(nro, indicaciones, new Cliente(nombre, direccion, telefono, indicaciones));
        Console.WriteLine($"\nPedido Nro {pedido.Nro} creado para el cliente {pedido.Cliente.Nombre}.");
        return pedido;
    }

    public void Informe()
    {
        Console.WriteLine($"************Datos de cadetes de {this.Nombre}************");
        Console.WriteLine($"  Nombre   -   Telefono  -  Cant Pedidos - Pedidos Entregados - ganado ");
        foreach (var cadete in this.ListaCadetes)
        {
            int cantPedidos = this.ListaPedidos.FindAll(p => p.Estado && p.Cadete == cadete).Count;
            int pedidosEntregados = this.ListaPedidos.FindAll(p => p.Estado).FindAll(p => p.Cadete == cadete).Count;
            Console.WriteLine($"{cadete.Nombre}  |   {cadete.Telefono}   |     {cantPedidos}     |    {pedidosEntregados}    |    ${pedidosEntregados * 500}");
        }
    }
    /*
        public void mostrarCadetes()
        {
            Console.WriteLine("\nCadetes disponibles:");
            foreach (var cadete in ListaCadetes)
            {
                System.Console.Write($"{cadete.Id} -  {cadete.Nombre} - Pedidos: ");
                List<Pedidos> pedidosDeCadete = ListaPedidos?.FindAll(p => p.Cadete?.Id == cadete.Id);
                if (pedidosDeCadete != null && pedidosDeCadete.Count > 0)
                {
                    foreach (var pedido in pedidosDeCadete)
                    {
                        System.Console.Write($" {pedido.Nro},");
                    }
                }
                else
                {
                    Console.Write("Sin pedidos");
                }
                Console.WriteLine();
            }
        }
        */
    public void AsignarCadeteAPedido(int IdCadete, int NroPedido)
    {
        if (IdCadete != 0 && NroPedido != 0 && ListaCadetes.Exists(c => c.Id == IdCadete) && ListaPedidos.Exists(p => p.Nro == NroPedido) && ListaPedidos.Find(p => p.Nro == NroPedido).Cadete != null)
        {
            Cadete Cad = ListaCadetes.Find(c => c.Id == IdCadete);
            Pedidos Ped = ListaPedidos.Find(p => p.Nro == NroPedido);
            Console.WriteLine($"\nPedido Nro {Ped.Nro} asignado al cadete {Cad.Nombre}.");
            Ped.Cadete = Cad;
        }
        else
        {
            System.Console.WriteLine("No se pudo asignar el pedido.");
        }
    }

    public void reasignarPedido(int nroPedido, int idNuevoCadete)
    {
        /*verPedidos();
        Console.Write("Ingrese el número del pedido a reasignar: ");
        int nroPedido = Convert.ToInt32(Console.ReadLine() ?? "0");*/
        Pedidos? pedido = ListaPedidos?.Find(p => p.Nro == nroPedido) ?? null;

        /*Console.Write("Ingrese el nombre del cadete destino: ");
        string nombreDestino = Console.ReadLine() ?? "";*/
        Cadete? cadeteDestino = ListaCadetes?.Find(c => c.Id == idNuevoCadete) ?? null;
        if (pedido != null && cadeteDestino != null)
        {
            pedido.Cadete = cadeteDestino;
            Console.WriteLine($"Pedido {pedido.Nro} reasignado al cadete {cadeteDestino.Nombre}.");
        }
        else
        {
            Console.WriteLine("No se pudo reasignar el pedido.");
        }
    }
    public void verPedidos()
    {
        if (ListaPedidos.Count > 0)
        {
            System.Console.WriteLine($"\nPedidos pendientes:");
            foreach (var pedido in ListaPedidos)
            {
                System.Console.WriteLine($"- Pedido Nro: {pedido.Nro}, Cliente: {pedido.Cliente.Nombre} , Direccion: {pedido.Cliente.Direccion} , Telefono: {pedido.Cliente.Telefono} ,  Estado: {pedido.Estado: Entregado  Pendiente}");
            }
        }
        else
        {
            System.Console.WriteLine($"\n******No se realizaron pedidos******\n");
        }
    }
    /*
        public void verPedidosPendientes()
        {
            if (ListaPedidos.Any(p => !p.Estado))
            {
                System.Console.WriteLine($"\nPedidos pendientes:");
                foreach (var pedido in ListaPedidos.Where(p => !p.Estado))
                {
                    System.Console.WriteLine($"- Pedido Nro: {pedido.Nro} , Cliente: {pedido.Cliente.Nombre} , Direccion: {pedido.Cliente.Direccion} , Telefono: {pedido.Cliente.Telefono} , Estado: Pendiente");
                }
            }
            else
            {
                System.Console.WriteLine($"\n******No hay pedidos pendientes******\n");
            }
        }*/
}

