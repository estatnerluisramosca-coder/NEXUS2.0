using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Configuration;

namespace nexus_el_amanecer_de_los_gigantes
{
    public sealed class PerfilNexus
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public override string ToString() { return Nombre; }
    }

    public sealed class PartidaNexus
    {
        public int Id { get; set; }
        public int PerfilId { get; set; }
        public string Perfil { get; set; }
        public string Muralla { get; set; }
        public int Salud { get; set; }
        public int Energia { get; set; }
        public int Ataque { get; set; }
        public int Experiencia { get; set; }
        public int Escudos { get; set; }
        public int Materiales { get; set; }
        public int Suministros { get; set; }
        public int Nivel { get; set; }
        public int Eliminaciones { get; set; }
        public int ExperienciaOleada { get; set; }
        public int TiempoOleada { get; set; }
        public int Fila { get; set; }
        public int Columna { get; set; }
        public bool JefeDerrotado { get; set; }
        public bool Terminada { get; set; }
        public string CasillasProcesadas { get; set; }
        public DateTime Actualizada { get; set; }
        public List<string> Inventario { get; set; }
        public string Descripcion { get { return Muralla + " · Nivel " + Nivel + " · " + Actualizada.ToString("dd/MM/yyyy HH:mm"); } }
        public override string ToString() { return Descripcion; }
    }

    internal static class ConexionNexus
    {
        public static SqlConnection Crear()
        {
            ConnectionStringSettings ajustes = ConfigurationManager.ConnectionStrings["NexusDb"];
            if (ajustes == null || String.IsNullOrWhiteSpace(ajustes.ConnectionString))
                throw new InvalidOperationException("No se encontró la cadena de conexión NexusDb en App.config.");
            return new SqlConnection(ajustes.ConnectionString);
        }

        public static void Abrir(SqlConnection conexion)
        {
            try { conexion.Open(); }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("No se pudo conectar con SQL Server. Comprueba que el servicio esté iniciado y que exista la base NexusMemoria.", ex);
            }
        }
    }

    public sealed class PersistenciaNexus
    {
        public void VerificarConexion()
        {
            using (SqlConnection conexion = ConexionNexus.Crear())
                ConexionNexus.Abrir(conexion);
        }

        public List<PerfilNexus> ObtenerPerfiles()
        {
            List<PerfilNexus> perfiles = new List<PerfilNexus>();
            using (SqlConnection conexion = ConexionNexus.Crear())
            using (SqlCommand comando = new SqlCommand("SELECT PerfilId, Nombre FROM dbo.Perfiles ORDER BY Nombre;", conexion))
            {
                ConexionNexus.Abrir(conexion);
                using (SqlDataReader lector = comando.ExecuteReader())
                    while (lector.Read())
                        perfiles.Add(new PerfilNexus { Id = lector.GetInt32(0), Nombre = lector.GetString(1) });
            }
            return perfiles;
        }

        public PerfilNexus CrearPerfil(string nombre)
        {
            if (String.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Escribe un nombre para el perfil.");
            nombre = nombre.Trim();
            if (nombre.Length > 60) throw new ArgumentException("El nombre no puede superar 60 caracteres.");

            using (SqlConnection conexion = ConexionNexus.Crear())
            {
                ConexionNexus.Abrir(conexion);
                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int id;
                        using (SqlCommand comando = new SqlCommand(
                            "INSERT INTO dbo.Perfiles (Nombre) VALUES (@Nombre); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            conexion, transaccion))
                        {
                            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = nombre;
                            id = (int)comando.ExecuteScalar();
                        }

                        using (SqlCommand comando = new SqlCommand(
                            "INSERT INTO dbo.Cadetes (PerfilId, Nombre) VALUES (@PerfilId, @Nombre);",
                            conexion, transaccion))
                        {
                            comando.Parameters.Add("@PerfilId", SqlDbType.Int).Value = id;
                            comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = nombre;
                            comando.ExecuteNonQuery();
                        }

                        transaccion.Commit();
                        return new PerfilNexus { Id = id, Nombre = nombre };
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<PartidaNexus> ObtenerPartidas(int perfilId, bool incluirTerminadas)
        {
            List<PartidaNexus> partidas = new List<PartidaNexus>();
            using (SqlConnection conexion = ConexionNexus.Crear())
            {
                ConexionNexus.Abrir(conexion);
                using (SqlCommand comando = new SqlCommand(
                    @"SELECT PartidaId, PerfilId, Muralla, Salud, Energia, Ataque, Experiencia, Escudos,
                             Materiales, Suministros, Nivel, Eliminaciones, ExperienciaOleada, TiempoOleada,
                             Fila, Columna, JefeDerrotado, Terminada, CasillasProcesadas, FechaActualizacion
                      FROM dbo.Partidas
                      WHERE PerfilId = @PerfilId AND (@IncluirTerminadas = 1 OR Terminada = 0)
                      ORDER BY FechaActualizacion DESC;", conexion))
                {
                    comando.Parameters.Add("@PerfilId", SqlDbType.Int).Value = perfilId;
                    comando.Parameters.Add("@IncluirTerminadas", SqlDbType.Bit).Value = incluirTerminadas;
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            partidas.Add(new PartidaNexus
                            {
                                Id = lector.GetInt32(0), PerfilId = lector.GetInt32(1), Muralla = lector.GetString(2),
                                Salud = lector.GetInt32(3), Energia = lector.GetInt32(4), Ataque = lector.GetInt32(5),
                                Experiencia = lector.GetInt32(6), Escudos = lector.GetInt32(7), Materiales = lector.GetInt32(8),
                                Suministros = lector.GetInt32(9), Nivel = lector.GetInt32(10), Eliminaciones = lector.GetInt32(11),
                                ExperienciaOleada = lector.GetInt32(12), TiempoOleada = lector.GetInt32(13),
                                Fila = lector.GetInt32(14), Columna = lector.GetInt32(15), JefeDerrotado = lector.GetBoolean(16),
                                Terminada = lector.GetBoolean(17), CasillasProcesadas = lector.GetString(18),
                                Actualizada = lector.GetDateTime(19), Inventario = new List<string>()
                            });
                        }
                    }
                }

                foreach (PartidaNexus partida in partidas)
                {
                    using (SqlCommand comando = new SqlCommand(
                        "SELECT Nombre FROM dbo.Inventario WHERE PartidaId = @PartidaId ORDER BY InventarioId;", conexion))
                    {
                        comando.Parameters.Add("@PartidaId", SqlDbType.Int).Value = partida.Id;
                        using (SqlDataReader lector = comando.ExecuteReader())
                            while (lector.Read()) partida.Inventario.Add(lector.GetString(0));
                    }
                }
            }

            return partidas;
        }

        public int CrearPartida(int perfilId, Cadete cadete, string muralla)
        {
            if (cadete == null) throw new ArgumentNullException("cadete");
            ValidarMuralla(muralla);

            using (SqlConnection conexion = ConexionNexus.Crear())
            {
                ConexionNexus.Abrir(conexion);
                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        int id;
                        using (SqlCommand comando = new SqlCommand(
                            @"INSERT INTO dbo.Partidas
                              (PerfilId, Muralla, Salud, Energia, Ataque, Experiencia, Escudos, Materiales, Suministros,
                               Nivel, Eliminaciones, ExperienciaOleada, TiempoOleada, Fila, Columna, JefeDerrotado,
                               Terminada, CasillasProcesadas)
                              VALUES
                              (@PerfilId, @Muralla, @Salud, @Energia, @Ataque, @Experiencia, @Escudos, @Materiales, @Suministros,
                               1, 0, 0, 0, 1, 1, 0, 0, N'');
                              SELECT CAST(SCOPE_IDENTITY() AS INT);", conexion, transaccion))
                        {
                            AgregarEstadoPartida(comando, perfilId, cadete);
                            comando.Parameters.Add("@Muralla", SqlDbType.VarChar, 10).Value = muralla;
                            id = (int)comando.ExecuteScalar();
                        }

                        GuardarCadete(conexion, transaccion, perfilId, cadete);
                        ReemplazarInventario(conexion, transaccion, id, cadete.Inventario);
                        RegistrarEvento(conexion, transaccion, id, "Nueva partida creada");
                        transaccion.Commit();
                        return id;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Guardar(PartidaNexus partida)
        {
            if (partida == null) throw new ArgumentNullException("partida");
            ValidarMuralla(partida.Muralla);
            using (SqlConnection conexion = ConexionNexus.Crear())
            {
                ConexionNexus.Abrir(conexion);
                using (SqlTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand comando = new SqlCommand(
                            @"UPDATE dbo.Partidas SET Muralla=@Muralla, Salud=@Salud, Energia=@Energia, Ataque=@Ataque,
                              Experiencia=@Experiencia, Escudos=@Escudos, Materiales=@Materiales, Suministros=@Suministros,
                              Nivel=@Nivel, Eliminaciones=@Eliminaciones, ExperienciaOleada=@ExperienciaOleada,
                              TiempoOleada=@TiempoOleada, Fila=@Fila, Columna=@Columna, JefeDerrotado=@JefeDerrotado,
                              Terminada=@Terminada, CasillasProcesadas=@CasillasProcesadas,
                              FechaActualizacion=SYSUTCDATETIME()
                              WHERE PartidaId=@PartidaId AND PerfilId=@PerfilId;", conexion, transaccion))
                        {
                            Cadete parametrosCadete = new Cadete(partida.Perfil ?? "Cadete");
                            parametrosCadete.RestaurarEstado(partida.Salud, partida.Energia, partida.Ataque, partida.Experiencia,
                                partida.Escudos, partida.Materiales, partida.Suministros, partida.Inventario);
                            AgregarEstadoPartida(comando, partida.PerfilId, parametrosCadete);
                            comando.Parameters.Add("@Muralla", SqlDbType.VarChar, 10).Value = partida.Muralla;
                            comando.Parameters.Add("@Nivel", SqlDbType.Int).Value = partida.Nivel;
                            comando.Parameters.Add("@Eliminaciones", SqlDbType.Int).Value = partida.Eliminaciones;
                            comando.Parameters.Add("@ExperienciaOleada", SqlDbType.Int).Value = partida.ExperienciaOleada;
                            comando.Parameters.Add("@TiempoOleada", SqlDbType.Int).Value = partida.TiempoOleada;
                            comando.Parameters.Add("@Fila", SqlDbType.Int).Value = partida.Fila;
                            comando.Parameters.Add("@Columna", SqlDbType.Int).Value = partida.Columna;
                            comando.Parameters.Add("@JefeDerrotado", SqlDbType.Bit).Value = partida.JefeDerrotado;
                            comando.Parameters.Add("@Terminada", SqlDbType.Bit).Value = partida.Terminada;
                            comando.Parameters.Add("@CasillasProcesadas", SqlDbType.NVarChar, 500).Value = partida.CasillasProcesadas ?? "";
                            comando.Parameters.Add("@PartidaId", SqlDbType.Int).Value = partida.Id;
                            if (comando.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("La partida no existe o no pertenece al perfil activo.");
                        }

                        Cadete cadete = new Cadete(partida.Perfil ?? "Cadete");
                        cadete.RestaurarEstado(partida.Salud, partida.Energia, partida.Ataque, partida.Experiencia,
                            partida.Escudos, partida.Materiales, partida.Suministros, partida.Inventario);
                        GuardarCadete(conexion, transaccion, partida.PerfilId, cadete);
                        ReemplazarInventario(conexion, transaccion, partida.Id, partida.Inventario);
                        RegistrarEvento(conexion, transaccion, partida.Id, "Progreso guardado");
                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
        }

        public void EliminarPartida(int partidaId, int perfilId)
        {
            using (SqlConnection conexion = ConexionNexus.Crear())
            using (SqlCommand comando = new SqlCommand(
                "DELETE FROM dbo.Partidas WHERE PartidaId = @PartidaId AND PerfilId = @PerfilId;", conexion))
            {
                comando.Parameters.Add("@PartidaId", SqlDbType.Int).Value = partidaId;
                comando.Parameters.Add("@PerfilId", SqlDbType.Int).Value = perfilId;
                ConexionNexus.Abrir(conexion);
                if (comando.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("La partida no existe o ya fue eliminada.");
            }
        }

        public DataTable ConsultarProgresoPorMuralla(string muralla)
        {
            if (String.IsNullOrWhiteSpace(muralla))
                throw new ArgumentException("Selecciona una muralla para consultar el progreso.");

            ValidarMuralla(muralla);
            DataTable resultado = new DataTable();
            using (SqlConnection conexion = ConexionNexus.Crear())
            using (SqlCommand comando = new SqlCommand(
                @"SELECT p.Nombre AS Perfil, pa.Salud, pa.Energia, pa.Muralla, pa.Nivel,
                         pa.Eliminaciones, pa.FechaActualizacion AS UltimoGuardado
                  FROM dbo.Perfiles AS p
                  INNER JOIN dbo.Partidas AS pa ON pa.PerfilId = p.PerfilId
                  WHERE pa.Muralla = @Muralla
                  ORDER BY pa.FechaActualizacion DESC;", conexion))
            {
                comando.Parameters.Add("@Muralla", SqlDbType.VarChar, 10).Value = muralla;
                ConexionNexus.Abrir(conexion);
                using (SqlDataReader lector = comando.ExecuteReader()) resultado.Load(lector);
            }
            return resultado;
        }

        private static void GuardarCadete(SqlConnection conexion, SqlTransaction transaccion, int perfilId, Cadete cadete)
        {
            using (SqlCommand comando = new SqlCommand(
                @"UPDATE dbo.Cadetes SET Nombre=@Nombre, Salud=@Salud, Energia=@Energia, Ataque=@Ataque,
                    Experiencia=@Experiencia, Escudos=@Escudos, Materiales=@Materiales, Suministros=@Suministros,
                    FechaActualizacion=SYSUTCDATETIME()
                  WHERE PerfilId=@PerfilId;
                  IF @@ROWCOUNT = 0
                    INSERT INTO dbo.Cadetes (PerfilId, Nombre, Salud, Energia, Ataque, Experiencia, Escudos, Materiales, Suministros)
                    VALUES (@PerfilId, @Nombre, @Salud, @Energia, @Ataque, @Experiencia, @Escudos, @Materiales, @Suministros);",
                conexion, transaccion))
            {
                comando.Parameters.Add("@PerfilId", SqlDbType.Int).Value = perfilId;
                comando.Parameters.Add("@Nombre", SqlDbType.NVarChar, 60).Value = cadete.Nombre;
                comando.Parameters.Add("@Salud", SqlDbType.Int).Value = cadete.Salud;
                comando.Parameters.Add("@Energia", SqlDbType.Int).Value = cadete.Energia;
                comando.Parameters.Add("@Ataque", SqlDbType.Int).Value = cadete.Ataque;
                comando.Parameters.Add("@Experiencia", SqlDbType.Int).Value = cadete.Experiencia;
                comando.Parameters.Add("@Escudos", SqlDbType.Int).Value = cadete.Escudos;
                comando.Parameters.Add("@Materiales", SqlDbType.Int).Value = cadete.Materiales;
                comando.Parameters.Add("@Suministros", SqlDbType.Int).Value = cadete.Suministros;
                comando.ExecuteNonQuery();
            }
        }

        private static void AgregarEstadoPartida(SqlCommand comando, int perfilId, Cadete cadete)
        {
            comando.Parameters.Add("@PerfilId", SqlDbType.Int).Value = perfilId;
            comando.Parameters.Add("@Salud", SqlDbType.Int).Value = cadete.Salud;
            comando.Parameters.Add("@Energia", SqlDbType.Int).Value = cadete.Energia;
            comando.Parameters.Add("@Ataque", SqlDbType.Int).Value = cadete.Ataque;
            comando.Parameters.Add("@Experiencia", SqlDbType.Int).Value = cadete.Experiencia;
            comando.Parameters.Add("@Escudos", SqlDbType.Int).Value = cadete.Escudos;
            comando.Parameters.Add("@Materiales", SqlDbType.Int).Value = cadete.Materiales;
            comando.Parameters.Add("@Suministros", SqlDbType.Int).Value = cadete.Suministros;
        }

        private static void ReemplazarInventario(SqlConnection conexion, SqlTransaction transaccion, int partidaId, IEnumerable<string> objetos)
        {
            using (SqlCommand borrar = new SqlCommand("DELETE FROM dbo.Inventario WHERE PartidaId=@PartidaId;", conexion, transaccion))
            {
                borrar.Parameters.Add("@PartidaId", SqlDbType.Int).Value = partidaId;
                borrar.ExecuteNonQuery();
            }

            if (objetos == null) return;
            foreach (string objeto in objetos)
            {
                if (String.IsNullOrWhiteSpace(objeto)) continue;
                using (SqlCommand insertar = new SqlCommand(
                    "INSERT INTO dbo.Inventario (PartidaId, Nombre) VALUES (@PartidaId, @Nombre);", conexion, transaccion))
                {
                    insertar.Parameters.Add("@PartidaId", SqlDbType.Int).Value = partidaId;
                    insertar.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = objeto.Trim();
                    insertar.ExecuteNonQuery();
                }
            }
        }

        private static void RegistrarEvento(SqlConnection conexion, SqlTransaction transaccion, int partidaId, string evento)
        {
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO dbo.EventosPartida (PartidaId, Evento) VALUES (@PartidaId, @Evento);", conexion, transaccion))
            {
                comando.Parameters.Add("@PartidaId", SqlDbType.Int).Value = partidaId;
                comando.Parameters.Add("@Evento", SqlDbType.NVarChar, 240).Value = evento;
                comando.ExecuteNonQuery();
            }
        }

        private static void ValidarMuralla(string muralla)
        {
            if (!new[] { "MARIA", "ROSE", "SINA" }.Contains(muralla))
                throw new ArgumentException("La muralla debe ser MARIA, ROSE o SINA.");
        }
    }
}