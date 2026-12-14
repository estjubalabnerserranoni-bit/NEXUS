using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

internal static class NexusSetup
{
    private const string PayloadUrl =
        "https://github.com/estjubalabnerserranoni-bit/NEXUS/releases/latest/download/NEXUS-Windows-x64.zip";

    [STAThread]
    private static void Main()
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new InstallerForm());
    }

    private sealed class InstallerForm : Form
    {
        private readonly Label status;
        private readonly ProgressBar progress;
        private readonly Button installButton;

        public InstallerForm()
        {
            Text = "NEXUS - Instalador";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(480, 265);
            BackColor = Color.FromArgb(8, 18, 34);
            ForeColor = Color.White;

            string iconPath = Path.Combine(Application.StartupPath, "NEXUS.ico");
            if (File.Exists(iconPath))
                Icon = new Icon(iconPath);

            Label heading = new Label();
            heading.Text = "NEXUS  //  INSTALADOR";
            heading.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(72, 220, 255);
            heading.Location = new Point(28, 28);
            heading.Size = new Size(420, 40);

            Label description = new Label();
            description.Text = "Instala el videojuego y crea un acceso directo en el escritorio.";
            description.Font = new Font("Segoe UI", 10);
            description.Location = new Point(30, 82);
            description.Size = new Size(420, 42);

            status = new Label();
            status.Text = "Listo para instalar NEXUS.";
            status.Font = new Font("Segoe UI", 9);
            status.Location = new Point(30, 142);
            status.Size = new Size(420, 24);

            progress = new ProgressBar();
            progress.Location = new Point(30, 170);
            progress.Size = new Size(420, 18);
            progress.Minimum = 0;
            progress.Maximum = 100;

            installButton = new Button();
            installButton.Text = "Instalar NEXUS";
            installButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            installButton.BackColor = Color.FromArgb(0, 142, 204);
            installButton.ForeColor = Color.White;
            installButton.FlatStyle = FlatStyle.Flat;
            installButton.FlatAppearance.BorderSize = 0;
            installButton.Location = new Point(30, 207);
            installButton.Size = new Size(180, 38);
            installButton.Click += async delegate { await InstallAsync(); };

            Controls.Add(heading);
            Controls.Add(description);
            Controls.Add(status);
            Controls.Add(progress);
            Controls.Add(installButton);
        }

        private async Task InstallAsync()
        {
            installButton.Enabled = false;
            string payloadPath = Path.Combine(Application.StartupPath, "Payload.zip");
            bool downloadedPayload = false;
            string stagingPath = Path.Combine(Path.GetTempPath(), "NEXUS-Setup-" + Guid.NewGuid().ToString("N"));

            try
            {
                if (!File.Exists(payloadPath))
                {
                    payloadPath = Path.Combine(Path.GetTempPath(), "NEXUS-Payload-" + Guid.NewGuid().ToString("N") + ".zip");
                    downloadedPayload = true;
                    status.Text = "Descargando los archivos del juego...";

                    using (WebClient client = new WebClient())
                    {
                        client.DownloadProgressChanged += delegate(object sender, DownloadProgressChangedEventArgs args)
                        {
                            progress.Value = Math.Max(0, Math.Min(100, args.ProgressPercentage));
                            status.Text = "Descargando NEXUS... " + args.ProgressPercentage + "%";
                        };
                        await client.DownloadFileTaskAsync(new Uri(PayloadUrl), payloadPath);
                    }
                }
                else
                {
                    progress.Value = 15;
                    status.Text = "Preparando los archivos de NEXUS...";
                }

                FileInfo payloadInfo = new FileInfo(payloadPath);
                if (!payloadInfo.Exists || payloadInfo.Length < 1024 * 1024)
                    throw new InvalidDataException("El paquete de NEXUS está incompleto.");

                Directory.CreateDirectory(stagingPath);
                ZipFile.ExtractToDirectory(payloadPath, stagingPath);

                string installPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs",
                    "NEXUS");
                Directory.CreateDirectory(installPath);

                status.Text = "Instalando NEXUS...";
                progress.Value = 75;
                CopyDirectory(stagingPath, installPath);

                string gamePath = Path.Combine(installPath, "NEXUS.WinForms.exe");
                if (!File.Exists(gamePath))
                    throw new FileNotFoundException("No se encontró NEXUS.WinForms.exe dentro del paquete.");

                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                CreateShortcut(Path.Combine(desktop, "NEXUS.lnk"), gamePath, installPath);
                string startMenuFolder = Path.Combine(programs, "NEXUS");
                Directory.CreateDirectory(startMenuFolder);
                CreateShortcut(Path.Combine(startMenuFolder, "NEXUS.lnk"), gamePath, installPath);

                progress.Value = 100;
                status.Text = "NEXUS se instaló correctamente.";
                await Task.Delay(700);

                Process.Start(new ProcessStartInfo
                {
                    FileName = gamePath,
                    WorkingDirectory = installPath,
                    UseShellExecute = true
                });
                Close();
            }
            catch (Exception ex)
            {
                installButton.Enabled = true;
                status.Text = "No se pudo completar la instalación.";
                MessageBox.Show(
                    "No se pudo instalar NEXUS. Comprueba tu conexión a Internet e inténtalo de nuevo.\r\n\r\n" + ex.Message,
                    "Instalador de NEXUS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (Directory.Exists(stagingPath))
                    Directory.Delete(stagingPath, true);
                if (downloadedPayload && File.Exists(payloadPath))
                    File.Delete(payloadPath);
            }
        }

        private static void CopyDirectory(string source, string destination)
        {
            Directory.CreateDirectory(destination);

            foreach (string file in Directory.GetFiles(source))
            {
                string target = Path.Combine(destination, Path.GetFileName(file));
                File.Copy(file, target, true);
            }

            foreach (string directory in Directory.GetDirectories(source))
            {
                string target = Path.Combine(destination, Path.GetFileName(directory));
                CopyDirectory(directory, target);
            }
        }

        private static void CreateShortcut(string shortcutPath, string targetPath, string workingDirectory)
        {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null)
                throw new InvalidOperationException("Windows no pudo crear el acceso directo.");

            object shell = Activator.CreateInstance(shellType);
            object shortcut = null;

            try
            {
                shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { shortcutPath });

                Type shortcutType = shortcut.GetType();
                shortcutType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
                shortcutType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDirectory });
                shortcutType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath + ",0" });
                shortcutType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { "NEXUS - videojuego" });
                shortcutType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally
            {
                if (shortcut != null && Marshal.IsComObject(shortcut))
                    Marshal.FinalReleaseComObject(shortcut);
                if (shell != null && Marshal.IsComObject(shell))
                    Marshal.FinalReleaseComObject(shell);
            }
        }
    }
}
