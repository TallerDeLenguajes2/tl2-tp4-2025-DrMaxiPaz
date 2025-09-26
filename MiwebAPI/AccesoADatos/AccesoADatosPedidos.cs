using OCadeteria;
using System.Text.Json;

namespace DatosPedidos
{
    public class AccesoADatosPedidos
    {
        public List<Pedidos> Obtener()
        {
            string path = File.ReadAllText("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller_2/practica/tl2-tp4-2025-DrMaxiPaz/MiwebAPI/json/pedidos.json");
            List<Pedidos>? ListaPedidos = JsonSerializer.Deserialize<List<Pedidos>>(path);
            return ListaPedidos;
        }

        public void Guardar(List<Pedidos> listaPedidos)
        {
            string path = "C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller_2/practica/tl2-tp4-2025-DrMaxiPaz/MiwebAPI/json/pedidos.json";
            string jsonString = JsonSerializer.Serialize(listaPedidos);
            File.WriteAllText(path, jsonString);
        }
    }
}