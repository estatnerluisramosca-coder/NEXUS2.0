using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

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

    public sealed class BaseDatosNexus
    {
        public List<PerfilNexus> Perfiles { get; set; }
        public List<PartidaNexus> Partidas { get; set; }
        public BaseDatosNexus() { Perfiles = new List<PerfilNexus>(); Partidas = new List<PartidaNexus>(); }
    }

    public sealed class PersistenciaNexus
    {
        private readonly string rutaDatos;
        private readonly object sincronizacion = new object();
        private readonly XmlSerializer serializador = new XmlSerializer(typeof(BaseDatosNexus));

        public PersistenciaNexus()
        {
            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NEXUS");
            Directory.CreateDirectory(carpeta);
            rutaDatos = Path.Combine(carpeta, "partidas.xml");
            if (!File.Exists(rutaDatos)) GuardarBase(new BaseDatosNexus());
        }

        public void VerificarConexion()
        {
            lock (sincronizacion) CargarBase();
        }

        public List<PerfilNexus> ObtenerPerfiles()
        {
            lock (sincronizacion)
                return CargarBase().Perfiles.OrderBy(p => p.Nombre, StringComparer.CurrentCultureIgnoreCase)
                    .Select(p => new PerfilNexus { Id = p.Id, Nombre = p.Nombre }).ToList();
        }

        public PerfilNexus CrearPerfil(string nombre)
        {
            if (String.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Escribe un nombre para el perfil.");
            nombre = nombre.Trim();
            if (nombre.Length > 60) throw new ArgumentException("El nombre no puede superar 60 caracteres.");
            lock (sincronizacion)
            {
                BaseDatosNexus datos = CargarBase();
                if (datos.Perfiles.Any(p => String.Equals(p.Nombre, nombre, StringComparison.CurrentCultureIgnoreCase)))
                    throw new InvalidOperationException("Ya existe un perfil con ese nombre.");
                int id = datos.Perfiles.Count == 0 ? 1 : datos.Perfiles.Max(p => p.Id) + 1;
                PerfilNexus perfil = new PerfilNexus { Id = id, Nombre = nombre };
                datos.Perfiles.Add(perfil);
                GuardarBase(datos);
                return new PerfilNexus { Id = perfil.Id, Nombre = perfil.Nombre };
            }
        }

        public List<PartidaNexus> ObtenerPartidas(int perfilId, bool incluirTerminadas)
        {
            lock (sincronizacion)
                return CargarBase().Partidas.Where(p => p.PerfilId == perfilId && (incluirTerminadas || !p.Terminada))
                    .OrderByDescending(p => p.Actualizada).Select(CopiarPartida).ToList();
        }

        public int CrearPartida(int perfilId, Cadete cadete, string muralla)
        {
            if (cadete == null) throw new ArgumentNullException("cadete");
            lock (sincronizacion)
            {
                BaseDatosNexus datos = CargarBase();
                PerfilNexus perfil = datos.Perfiles.FirstOrDefault(p => p.Id == perfilId);
                if (perfil == null) throw new InvalidOperationException("No se encontró el perfil activo.");
                int id = datos.Partidas.Count == 0 ? 1 : datos.Partidas.Max(p => p.Id) + 1;
                datos.Partidas.Add(new PartidaNexus
                {
                    Id = id, PerfilId = perfilId, Perfil = perfil.Nombre, Muralla = muralla,
                    Salud = cadete.Salud, Energia = cadete.Energia, Ataque = cadete.Ataque, Experiencia = cadete.Experiencia,
                    Escudos = cadete.Escudos, Materiales = cadete.Materiales, Suministros = cadete.Suministros,
                    Nivel = 1, Eliminaciones = 0, ExperienciaOleada = 0, TiempoOleada = 0, Fila = 1, Columna = 1,
                    JefeDerrotado = false, Terminada = false, CasillasProcesadas = "", Actualizada = DateTime.Now,
                    Inventario = new List<string>(cadete.Inventario ?? new List<string>())
                });
                GuardarBase(datos);
                return id;
            }
        }

        public void Guardar(PartidaNexus partida)
        {
            if (partida == null) throw new ArgumentNullException("partida");
            lock (sincronizacion)
            {
                BaseDatosNexus datos = CargarBase();
                PartidaNexus existente = datos.Partidas.FirstOrDefault(p => p.Id == partida.Id && p.PerfilId == partida.PerfilId);
                if (existente == null) throw new InvalidOperationException("La partida no existe o pertenece a otro perfil.");
                existente.Perfil = partida.Perfil; existente.Muralla = partida.Muralla;
                existente.Salud = partida.Salud; existente.Energia = partida.Energia; existente.Ataque = partida.Ataque;
                existente.Experiencia = partida.Experiencia; existente.Escudos = partida.Escudos; existente.Materiales = partida.Materiales;
                existente.Suministros = partida.Suministros; existente.Nivel = partida.Nivel; existente.Eliminaciones = partida.Eliminaciones;
                existente.ExperienciaOleada = partida.ExperienciaOleada; existente.TiempoOleada = partida.TiempoOleada;
                existente.Fila = partida.Fila; existente.Columna = partida.Columna; existente.JefeDerrotado = partida.JefeDerrotado;
                existente.Terminada = partida.Terminada; existente.CasillasProcesadas = partida.CasillasProcesadas ?? "";
                existente.Inventario = new List<string>(partida.Inventario ?? new List<string>());
                existente.Actualizada = DateTime.Now;
                GuardarBase(datos);
            }
        }

        public void EliminarPartida(int partidaId, int perfilId)
        {
            lock (sincronizacion)
            {
                BaseDatosNexus datos = CargarBase();
                datos.Partidas.RemoveAll(p => p.Id == partidaId && p.PerfilId == perfilId);
                GuardarBase(datos);
            }
        }

        private BaseDatosNexus CargarBase()
        {
            if (!File.Exists(rutaDatos)) return new BaseDatosNexus();
            using (FileStream archivo = File.OpenRead(rutaDatos))
            {
                BaseDatosNexus datos = serializador.Deserialize(archivo) as BaseDatosNexus;
                if (datos == null) return new BaseDatosNexus();
                if (datos.Perfiles == null) datos.Perfiles = new List<PerfilNexus>();
                if (datos.Partidas == null) datos.Partidas = new List<PartidaNexus>();
                foreach (PartidaNexus partida in datos.Partidas) if (partida.Inventario == null) partida.Inventario = new List<string>();
                return datos;
            }
        }

        private void GuardarBase(BaseDatosNexus datos)
        {
            string temporal = rutaDatos + ".tmp";
            using (FileStream archivo = File.Create(temporal)) serializador.Serialize(archivo, datos);
            if (File.Exists(rutaDatos))
            {
                string respaldo = rutaDatos + ".bak";
                if (File.Exists(respaldo)) File.Delete(respaldo);
                File.Replace(temporal, rutaDatos, respaldo);
            }
            else File.Move(temporal, rutaDatos);
        }

        private static PartidaNexus CopiarPartida(PartidaNexus p)
        {
            return new PartidaNexus
            {
                Id=p.Id, PerfilId=p.PerfilId, Perfil=p.Perfil, Muralla=p.Muralla, Salud=p.Salud, Energia=p.Energia,
                Ataque=p.Ataque, Experiencia=p.Experiencia, Escudos=p.Escudos, Materiales=p.Materiales, Suministros=p.Suministros,
                Nivel=p.Nivel, Eliminaciones=p.Eliminaciones, ExperienciaOleada=p.ExperienciaOleada, TiempoOleada=p.TiempoOleada,
                Fila=p.Fila, Columna=p.Columna, JefeDerrotado=p.JefeDerrotado, Terminada=p.Terminada,
                CasillasProcesadas=p.CasillasProcesadas, Actualizada=p.Actualizada,
                Inventario=new List<string>(p.Inventario ?? new List<string>())
            };
        }
    }
}
