using System;
using System.Text.Json;
using System.IO;
using OCadeteria;

namespace CARGAR;

interface IAccesoADatos
{
    public List<Cadete> LeerCadetes();

    public Cadeteria LeerNegocio(List<Cadete> listaCadetes);


}


public class AccesoADatosCSV : IAccesoADatos
{
    public List<Cadete> LeerCadetes()
    {
        List<Cadete> lista = new();
        using (StreamReader reader = new StreamReader("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller 2/practica/tl2-tp1-2025-DrMaxiPaz/cadeteria/csv/cadetes.csv"))
        {
            int cant = 1;
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] data = line.Split(';');
                lista.Add(new(cant, data[0], data[1], Convert.ToDouble(data[2]), []));
                cant++;
            }
        }
        return lista;
    }
    public Cadeteria LeerNegocio(List<Cadete> listaCadetes)
    {
        using (StreamReader reader = new StreamReader("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller 2/practica/tl2-tp1-2025-DrMaxiPaz/cadeteria/csv/cadeteria.csv"))
        {
            string line = reader.ReadLine();
            string[] data = line.Split(';');
            Cadeteria cad = new(data[0], Convert.ToDouble(data[1]));
            cad.ListaCadetes = listaCadetes;
            return cad;
        }
    }

}

public class AccesoADatosJSON : IAccesoADatos
{
    public List<Cadete> LeerCadetes()
    {
        string path = File.ReadAllText("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller_2/practica/tl2-tp4-2025-DrMaxiPaz/MiwebAPI/json/cadetes.json");
        List<Cadete>? ListaCadetes = JsonSerializer.Deserialize<List<Cadete>>(path);
        ListaCadetes.ForEach(c => c.Id = ListaCadetes.IndexOf(c) + 1);
        return ListaCadetes;
    }
    public Cadeteria LeerNegocio(List<Cadete> listaCadetes)
    {
        string path = File.ReadAllText("C:/Users/maxi0/Documents/facultad/tercer_anio/2_cuatrimestre/taller_2/practica/tl2-tp4-2025-DrMaxiPaz/MiwebAPI/json/cadeteria.json");
        Cadeteria? nuevaCad = JsonSerializer.Deserialize<Cadeteria>(path);
        nuevaCad.ListaCadetes = listaCadetes;
        return nuevaCad;
    }
}
