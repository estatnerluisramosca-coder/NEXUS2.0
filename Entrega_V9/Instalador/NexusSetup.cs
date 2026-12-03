using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class NexusSetup : Form
{
    private readonly TextBox ruta;
    private readonly ProgressBar progreso;
    private readonly Button instalar;
    private readonly CheckBox iniciarAlFinal;
    private readonly Label estado;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    private NexusSetup()
    {
        Text = "Instalador de NEXUS";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(580, 370);
        BackColor = Color.FromArgb(17, 20, 27);
        Font = new Font("Segoe UI", 10);
        DoubleBuffered = true;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        Paint += (s,e) => { using (Pen p = new Pen(Color.FromArgb(140,133,91,53))) e.Graphics.DrawRectangle(p,0,0,Width-1,Height-1); };

        Panel cabecera = new Panel { Location = new Point(1,1), Size = new Size(578,42), BackColor = Color.FromArgb(9,12,18) };
        cabecera.MouseDown += Arrastrar;
        Controls.Add(cabecera);
        Label marca = new Label { Text="NEXUS  /  INSTALADOR", Location=new Point(19,0), Size=new Size(480,42), ForeColor=Color.FromArgb(203,166,104), Font=new Font("Segoe UI",9,FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft, BackColor=Color.Transparent };
        marca.MouseDown += Arrastrar;
        cabecera.Controls.Add(marca);
        Button cerrar = new Button { Text="×", Location=new Point(536,5), Size=new Size(32,30), FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(9,12,18), ForeColor=Color.FromArgb(185,190,198), Font=new Font("Segoe UI",14), TabStop=false };
        cerrar.FlatAppearance.BorderSize=0; cerrar.FlatAppearance.MouseOverBackColor=Color.FromArgb(133,48,45); cerrar.Click+=(s,e)=>Close(); cabecera.Controls.Add(cerrar);

        PictureBox miniatura = new PictureBox { Location=new Point(31,65), Size=new Size(132,91), SizeMode=PictureBoxSizeMode.Zoom, BackColor=Color.FromArgb(9,12,18), BorderStyle=BorderStyle.FixedSingle, Image=CargarMiniatura() };
        Controls.Add(miniatura);
        miniatura.Disposed += (s,e) => { if (miniatura.Image != null) miniatura.Image.Dispose(); };
        Label titulo = new Label { Text="Instala NEXUS en tu ordenador", Location=new Point(180,65), Size=new Size(365,34), ForeColor=Color.FromArgb(239,221,187), Font=new Font("Segoe UI",15,FontStyle.Bold), BackColor=Color.Transparent };
        Controls.Add(titulo);
        Label descripcion = new Label { Text="El instalador copiará el juego y creará accesos directos.\r\nLos perfiles y las partidas se guardarán en este equipo; no necesitas SQL Server.", Location=new Point(182,108), Size=new Size(363,49), ForeColor=Color.FromArgb(190,196,204), Font=new Font("Segoe UI",8), BackColor=Color.Transparent };
        Controls.Add(descripcion);
        Label etiquetaRuta = new Label { Text="CARPETA DE INSTALACIÓN", Location=new Point(34,178), Size=new Size(300,20), ForeColor=Color.FromArgb(203,166,104), Font=new Font("Segoe UI",8,FontStyle.Bold), BackColor=Color.Transparent };
        Controls.Add(etiquetaRuta);
        ruta = new TextBox { Location=new Point(34,204), Size=new Size(402,28), Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","NEXUS"), BackColor=Color.FromArgb(26,31,40), ForeColor=Color.FromArgb(232,228,220), BorderStyle=BorderStyle.FixedSingle, Font=new Font("Segoe UI",9) };
        Controls.Add(ruta);
        Button examinar = new Button { Text="EXAMINAR", Location=new Point(446,202), Size=new Size(100,31), FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(34,39,48), ForeColor=Color.FromArgb(220,220,220), Font=new Font("Segoe UI",8,FontStyle.Bold), Cursor=Cursors.Hand };
        examinar.FlatAppearance.BorderColor=Color.FromArgb(76,83,94); examinar.Click+=Examinar; Controls.Add(examinar);
        iniciarAlFinal = new CheckBox { Text="Iniciar NEXUS al terminar", Location=new Point(34,249), Size=new Size(300,25), Checked=true, ForeColor=Color.FromArgb(195,199,205), BackColor=Color.Transparent, Font=new Font("Segoe UI",9) };
        Controls.Add(iniciarAlFinal);
        progreso = new ProgressBar { Location=new Point(34,286), Size=new Size(512,13), Minimum=0, Maximum=100, Value=0, Style=ProgressBarStyle.Continuous };
        Controls.Add(progreso);
        estado = new Label { Text="Listo para instalar", Location=new Point(34,305), Size=new Size(330,22), ForeColor=Color.FromArgb(137,145,156), Font=new Font("Segoe UI",8), BackColor=Color.Transparent };
        Controls.Add(estado);
        instalar = new Button { Text="INSTALAR", Location=new Point(416,329), Size=new Size(130,31), FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(103,43,39), ForeColor=Color.FromArgb(250,226,186), Font=new Font("Segoe UI",9,FontStyle.Bold), Cursor=Cursors.Hand };
        instalar.FlatAppearance.BorderColor=Color.FromArgb(193,144,76); instalar.FlatAppearance.BorderSize=1; instalar.FlatAppearance.MouseOverBackColor=Color.FromArgb(129,52,44); instalar.Click+=Instalar;
        Controls.Add(instalar);
    }

    private void Arrastrar(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture(); SendMessage(Handle,0xA1,new IntPtr(2),IntPtr.Zero);
    }

    private static Image CargarMiniatura()
    {
        try
        {
            using (Stream paquete = Assembly.GetExecutingAssembly().GetManifestResourceStream("Payload.zip"))
            {
                if (paquete == null) return null;
                using (ZipArchive zip = new ZipArchive(paquete, ZipArchiveMode.Read))
                {
                    ZipArchiveEntry portada = zip.GetEntry("portada_nexus.png");
                    if (portada == null) return null;
                    using (Stream origen = portada.Open())
                    using (MemoryStream copia = new MemoryStream())
                    {
                        origen.CopyTo(copia);
                        copia.Position = 0;
                        using (Image imagen = Image.FromStream(copia)) return new Bitmap(imagen);
                    }
                }
            }
        }
        catch { return null; }
    }

    private void Examinar(object sender, EventArgs e)
    {
        using (FolderBrowserDialog selector = new FolderBrowserDialog { Description="Elige dónde instalar NEXUS", SelectedPath=Directory.Exists(Path.GetDirectoryName(ruta.Text)) ? Path.GetDirectoryName(ruta.Text) : Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) })
            if (selector.ShowDialog(this) == DialogResult.OK) ruta.Text = Path.Combine(selector.SelectedPath,"NEXUS");
    }

    private void Instalar(object sender, EventArgs e)
    {
        string destino = Path.GetFullPath(ruta.Text.Trim());
        if (String.IsNullOrWhiteSpace(ruta.Text)) { MessageBox.Show(this,"Elige una carpeta de instalación.","NEXUS",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
        instalar.Enabled = false;
        try
        {
            Directory.CreateDirectory(destino);
            using (Stream zipStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Payload.zip"))
            {
                if (zipStream == null) throw new InvalidOperationException("No se encontró el paquete del juego dentro del instalador.");
                using (ZipArchive zip = new ZipArchive(zipStream,ZipArchiveMode.Read))
                {
                    progreso.Maximum = Math.Max(1,zip.Entries.Count);
                    int n = 0;
                    foreach (ZipArchiveEntry entry in zip.Entries)
                    {
                        string salida = Path.GetFullPath(Path.Combine(destino,entry.FullName.Replace('/',Path.DirectorySeparatorChar)));
                        if (!salida.StartsWith(destino.TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))
                            throw new InvalidDataException("El paquete contiene una ruta inválida.");
                        if (entry.FullName.EndsWith("/")) Directory.CreateDirectory(salida);
                        else
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(salida));
                            using (Stream entrada = entry.Open()) using (FileStream archivo = File.Create(salida)) entrada.CopyTo(archivo);
                        }
                        progreso.Value = Math.Min(progreso.Maximum,++n);
                        estado.Text = "Copiando archivos del juego…";
                        Application.DoEvents();
                    }
                }
            }
            string juego = Path.Combine(destino,"NEXUS.exe");
            CrearAccesoDirecto(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"NEXUS.lnk"),juego,destino);
            string menu = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),"Programs","NEXUS");
            Directory.CreateDirectory(menu);
            CrearAccesoDirecto(Path.Combine(menu,"NEXUS.lnk"),juego,destino);
            estado.Text = "Instalación completada";
            MessageBox.Show(this,"NEXUS quedó instalado. Tus partidas se guardarán en este ordenador.","Instalación completada",MessageBoxButtons.OK,MessageBoxIcon.Information);
            if (iniciarAlFinal.Checked) Process.Start(new ProcessStartInfo(juego) { WorkingDirectory=destino });
            Close();
        }
        catch (Exception ex)
        {
            instalar.Enabled = true;
            estado.Text = "No se pudo completar la instalación";
            MessageBox.Show(this,"No se pudo instalar NEXUS.\r\n\r\n"+ex.Message,"Error del instalador",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
    }

    private static void CrearAccesoDirecto(string rutaAcceso, string ejecutable, string carpeta)
    {
        Type tipo = Type.GetTypeFromProgID("WScript.Shell");
        if (tipo == null) throw new InvalidOperationException("Windows no pudo crear los accesos directos.");
        object shell = Activator.CreateInstance(tipo);
        object enlace = null;
        try
        {
            dynamic automatizacion = shell;
            enlace = automatizacion.CreateShortcut(rutaAcceso);
            dynamic acceso = enlace;
            acceso.TargetPath = ejecutable;
            acceso.WorkingDirectory = carpeta;
            acceso.Description = "NEXUS - El Amanecer de los Gigantes";
            acceso.IconLocation = ejecutable + ",0";
            acceso.Save();
        }
        finally
        {
            if (enlace != null && Marshal.IsComObject(enlace)) Marshal.FinalReleaseComObject(enlace);
            if (Marshal.IsComObject(shell)) Marshal.FinalReleaseComObject(shell);
        }
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new NexusSetup());
    }
}
