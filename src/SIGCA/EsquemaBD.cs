using MySqlConnector;
namespace SIGCA;

// Crea (solo si no existen) las 2 tablas que agrega esta versión: informacion_fondo y alertas.
// Nunca modifica ni elimina tablas existentes. Es el mismo contenido del archivo Actualizacion_BD_v7.sql.
public static class EsquemaBD
{
    private static readonly string[] Sentencias =
    {
        @"CREATE TABLE IF NOT EXISTS informacion_fondo (
    id_fondo INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    nombre_fondo VARCHAR(120) NOT NULL,
    campo VARCHAR(120) NULL,
    comunidad VARCHAR(120) NULL,
    distrito VARCHAR(120) NULL,
    nombre_dueno VARCHAR(120) NOT NULL,
    actualizado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;",
        @"CREATE TABLE IF NOT EXISTS alertas (
    id_alerta INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    tipo ENUM('Recordatorio','Gestación','Posparto','Manual') NOT NULL DEFAULT 'Manual',
    titulo VARCHAR(150) NOT NULL,
    descripcion TEXT NULL,
    fecha_alerta DATE NOT NULL,
    estado ENUM('Pendiente','Atendida','Descartada') NOT NULL DEFAULT 'Pendiente',
    id_alpaca INT UNSIGNED NULL,
    id_empadre INT UNSIGNED NULL,
    id_paricion INT UNSIGNED NULL,
    id_recordatorio INT UNSIGNED NULL,
    fecha_base DATE NULL,
    origen_clave VARCHAR(60) NULL,
    creado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actualizado_en TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    UNIQUE KEY uq_alerta_origen (origen_clave),
    INDEX idx_alerta_estado_fecha (estado, fecha_alerta),
    CONSTRAINT fk_alerta_alpaca FOREIGN KEY (id_alpaca) REFERENCES registro_general(id_alpaca)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_alerta_empadre FOREIGN KEY (id_empadre) REFERENCES registro_empadre(id_empadre)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_alerta_paricion FOREIGN KEY (id_paricion) REFERENCES registro_paricion(id_paricion)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT fk_alerta_recordatorio FOREIGN KEY (id_recordatorio) REFERENCES recordatorios(id_recordatorio)
        ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;"
    };

    // Devuelve null si todo salió bien o el mensaje de error.
    public static string? Asegurar()
    {
        try
        {
            using var cn = ConexionBD.CrearConexion(); cn.Open();
            foreach (var sql in Sentencias)
            {
                using var cmd = new MySqlCommand(sql, cn);
                cmd.ExecuteNonQuery();
            }
            return null;
        }
        catch (Exception ex) { return ex.Message; }
    }
}
