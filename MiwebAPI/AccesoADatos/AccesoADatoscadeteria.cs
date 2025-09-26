using OCadeteria;
using System.Text.Json;

namespace DatosCadeteria
{
    public class AccesoADatosCadeteria
    {
        public Cadeteria Obtener()
        {
            string path = File.ReadAllText("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller_2/practica/tl2-tp4-2025-DrMaxiPaz/MiwebAPI/json/cadeteria.json");
            Cadeteria? nuevaCad = JsonSerializer.Deserialize<Cadeteria>(path);
            return nuevaCad;
        }
    }
}