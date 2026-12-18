using MySqlConnector;
namespace SIGCA;

// Elemento de lista desplegable: guarda el id interno y muestra un texto legible.
public sealed class Opcion
{
    public string? Id { get; }
    public string Texto { get; }
    public Opcion(string? id, string texto) { Id = id; Texto = texto; }
    public override string ToString() => Texto;
}

public static class Listas
{
    public static void Llenar(ComboBox cb, IEnumerable<Opcion> items, bool conVacio)
    {
        cb.BeginUpdate();
        cb.Items.Clear();
        if (conVacio) cb.Items.Add(new Opcion(null, ""));
        foreach (var o in items) cb.Items.Add(o);
        cb.EndUpdate();
    }

    // Alpacas por arete (las crías sin arete aparecen como "(sin arete)").
    public static List<Opcion> Alpacas(MySqlConnection cn, string? sexo = null, uint? excluir = null, bool soloActivas = false)
    {
        var lista = new List<Opcion>();
        var cond = new List<string> { "1=1" };
        if (sexo != null) cond.Add("sexo=@sexo");
        if (soloActivas) cond.Add("estado='Activa'");
        if (excluir != null) cond.Add("id_alpaca<>@ex");
        using var cmd = new MySqlCommand("SELECT id_alpaca, arete, nombre, sexo, estado FROM registro_general WHERE "
            + string.Join(" AND ", cond) + " ORDER BY (arete IS NULL), arete, nombre", cn);
        if (sexo != null) cmd.Parameters.AddWithValue("@sexo", sexo);
        if (excluir != null) cmd.Parameters.AddWithValue("@ex", excluir.Value);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            string arete = rd.IsDBNull(1) ? "(sin arete)" : rd.GetString(1);
            string nombre = rd.IsDBNull(2) ? "" : " · " + rd.GetString(2);
            string estado = rd.GetString(4) == "Activa" ? "" : " · " + rd.GetString(4);
            lista.Add(new Opcion(Convert.ToString(rd.GetValue(0)), arete + nombre + estado));
        }
        return lista;
    }

    // Fichas de empadre: N.º de orden, temporada y arete de la hembra.
    public static List<Opcion> Empadres(MySqlConnection cn)
    {
        var lista = new List<Opcion>();
        using var cmd = new MySqlCommand(@"SELECT e.id_empadre, e.nro_orden, e.temporada_anio, g.arete, g.nombre
            FROM registro_empadre e JOIN registro_general g ON g.id_alpaca=e.id_hembra
            ORDER BY e.temporada_anio DESC, (e.nro_orden IS NULL), e.nro_orden", cn);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            string orden = rd.IsDBNull(1) ? "-" : Convert.ToString(rd.GetValue(1)) ?? "-";
            string anio = Convert.ToString(rd.GetValue(2)) ?? "";
            string arete = rd.IsDBNull(3) ? "(sin arete)" : rd.GetString(3);
            string nombre = rd.IsDBNull(4) ? "" : " · " + rd.GetString(4);
            lista.Add(new Opcion(Convert.ToString(rd.GetValue(0)), $"N.º {orden} · {anio} · {arete}{nombre}"));
        }
        return lista;
    }
}
