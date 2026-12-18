using MySqlConnector;
namespace SIGCA;

// Genera, guarda y actualiza las alertas en la tabla alertas.
//  - Recordatorios: cada recordatorio tiene su alerta (se mantiene sincronizada).
//  - Gestación: parto estimado (último servicio + 345 días) de hembras que aún no han parido.
//  - Posparto: control de la madre y la cría durante los 30 días posteriores a la parición.
// Las alertas automáticas no se duplican (origen_clave único) y nunca se vuelven a "Pendiente" si ya se atendieron.
public static class AlertaService
{
    private const string SqlRecordatorios = @"INSERT INTO alertas (tipo, titulo, descripcion, fecha_alerta, estado, id_alpaca, id_recordatorio, origen_clave)
SELECT 'Recordatorio', r.titulo, r.descripcion, r.fecha_programada,
       CASE r.estado WHEN 'Realizado' THEN 'Atendida' WHEN 'Cancelado' THEN 'Descartada' ELSE 'Pendiente' END,
       r.id_alpaca, r.id_recordatorio, CONCAT('REC-', r.id_recordatorio)
FROM recordatorios r
ON DUPLICATE KEY UPDATE titulo=VALUES(titulo), descripcion=VALUES(descripcion), fecha_alerta=VALUES(fecha_alerta),
                        id_alpaca=VALUES(id_alpaca), estado=VALUES(estado)";

    private const string SqlGestacion = @"INSERT INTO alertas (tipo, titulo, descripcion, fecha_alerta, estado, id_alpaca, id_empadre, fecha_base, origen_clave)
SELECT 'Gestación', CONCAT('Parto estimado: ', COALESCE(g.arete, g.nombre, '(sin arete)')),
       CONCAT('Último servicio el ', DATE_FORMAT(x.ult, '%d/%m/%Y'), '. Lleva ', DATEDIFF(CURDATE(), x.ult), ' días de gestación.'),
       DATE_ADD(x.ult, INTERVAL 345 DAY), 'Pendiente', x.id_hembra, x.id_empadre, x.ult,
       CONCAT('GEST-', x.id_empadre, '-', DATE_FORMAT(x.ult, '%Y%m%d'))
FROM (SELECT e.id_empadre, e.id_hembra, MAX(s.fecha_empadre) AS ult
      FROM registro_empadre e JOIN empadre_servicios s ON s.id_empadre=e.id_empadre
      GROUP BY e.id_empadre, e.id_hembra) x
JOIN registro_general g ON g.id_alpaca=x.id_hembra
WHERE DATE_ADD(x.ult, INTERVAL 345 DAY) BETWEEN DATE_SUB(CURDATE(), INTERVAL 15 DAY) AND DATE_ADD(CURDATE(), INTERVAL 30 DAY)
  AND g.estado='Activa'
  AND NOT EXISTS (SELECT 1 FROM registro_paricion p WHERE p.id_madre=x.id_hembra AND p.fecha_paricion >= x.ult)
  AND NOT EXISTS (SELECT 1 FROM evaluaciones_empadre v WHERE v.id_empadre=x.id_empadre AND v.resultado IN ('Vacia','Aborto') AND v.fecha_evaluacion >= x.ult)
ON DUPLICATE KEY UPDATE titulo=VALUES(titulo), descripcion=VALUES(descripcion), fecha_alerta=VALUES(fecha_alerta)";

    private const string SqlPosparto = @"INSERT INTO alertas (tipo, titulo, descripcion, fecha_alerta, estado, id_alpaca, id_paricion, fecha_base, origen_clave)
SELECT 'Posparto', CONCAT('Control posparto: ', COALESCE(g.arete, g.nombre, '(sin arete)')),
       CONCAT('Revisar a la madre y a su cría (parición del ', DATE_FORMAT(p.fecha_paricion, '%d/%m/%Y'), ').'),
       p.fecha_paricion, 'Pendiente', p.id_madre, p.id_paricion, p.fecha_paricion, CONCAT('POST-', p.id_paricion)
FROM registro_paricion p JOIN registro_general g ON g.id_alpaca=p.id_madre
WHERE p.fecha_paricion BETWEEN DATE_SUB(CURDATE(), INTERVAL 30 DAY) AND CURDATE()
ON DUPLICATE KEY UPDATE titulo=VALUES(titulo), descripcion=VALUES(descripcion), fecha_alerta=VALUES(fecha_alerta)";

    private static readonly string[] SqlCierre =
    {
        @"UPDATE alertas a SET a.estado='Atendida'
WHERE a.tipo='Gestación' AND a.estado='Pendiente'
  AND EXISTS (SELECT 1 FROM registro_paricion p WHERE p.id_madre=a.id_alpaca AND p.fecha_paricion >= a.fecha_base)",
        @"UPDATE alertas a SET a.estado='Descartada'
WHERE a.tipo='Gestación' AND a.estado='Pendiente'
  AND EXISTS (SELECT 1 FROM evaluaciones_empadre v WHERE v.id_empadre=a.id_empadre AND v.resultado IN ('Vacia','Aborto') AND v.fecha_evaluacion >= a.fecha_base)"
    };

    public static void Sincronizar()
    {
        using var cn = ConexionBD.CrearConexion(); cn.Open();
        foreach (var sql in new[] { SqlRecordatorios, SqlGestacion, SqlPosparto })
        {
            using var cmd = new MySqlCommand(sql, cn);
            cmd.ExecuteNonQuery();
        }
        foreach (var sql in SqlCierre)
        {
            using var cmd = new MySqlCommand(sql, cn);
            cmd.ExecuteNonQuery();
        }
    }

    // Se usa después de guardar o eliminar registros: si falla, no interrumpe el trabajo del usuario.
    public static void SincronizarSilencioso()
    {
        try { Sincronizar(); } catch { /* la próxima sincronización lo volverá a intentar */ }
    }

    // Cambia el estado de una alerta; si viene de un recordatorio, actualiza también el recordatorio.
    public static void CambiarEstado(uint idAlerta, string estado)
    {
        using var cn = ConexionBD.CrearConexion(); cn.Open();
        using var tx = cn.BeginTransaction();
        using (var cmd = new MySqlCommand("UPDATE alertas SET estado=@e WHERE id_alerta=@id", cn, tx))
        {
            cmd.Parameters.AddWithValue("@e", estado);
            cmd.Parameters.AddWithValue("@id", idAlerta);
            cmd.ExecuteNonQuery();
        }
        using (var cmd = new MySqlCommand(@"UPDATE recordatorios r JOIN alertas a ON a.id_recordatorio=r.id_recordatorio
            SET r.estado = CASE @e WHEN 'Atendida' THEN 'Realizado' WHEN 'Descartada' THEN 'Cancelado' ELSE 'Pendiente' END
            WHERE a.id_alerta=@id", cn, tx))
        {
            cmd.Parameters.AddWithValue("@e", estado);
            cmd.Parameters.AddWithValue("@id", idAlerta);
            cmd.ExecuteNonQuery();
        }
        tx.Commit();
    }

    public static long ContarPendientes()
    {
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            using var cmd = new MySqlCommand("SELECT COUNT(*) FROM alertas WHERE estado='Pendiente'", cn);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch { return 0; }
    }
}
