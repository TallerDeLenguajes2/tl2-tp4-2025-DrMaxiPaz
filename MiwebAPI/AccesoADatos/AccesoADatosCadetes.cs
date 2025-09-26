using OCadeteria;
using System.Text.Json;

namespace DatosCadetes
{
    
    public class AccesoADatosCadetes 
{
    public List<Cadete> Obtener()
    {
        string path = File.ReadAllText("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller_2/practica/tl2-tp4-2025-DrMaxiPaz/MiwebAPI/json/cadetes.json");
        List<Cadete>? ListaCadetes = JsonSerializer.Deserialize<List<Cadete>>(path);
        ListaCadetes.ForEach(c => c.Id = ListaCadetes.IndexOf(c) + 1);
        return ListaCadetes;
    }
}

}