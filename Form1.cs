
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Net;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using DiscordRPC;

using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft;
using CmlLib.Core.ProcessBuilder;
using CmlLib.Core.Installer.Forge;

namespace Kiwi
{
    public partial class Form1 : Form
    {
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (WindowState == FormWindowState.Maximized)
                WindowState = FormWindowState.Normal;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Normal;
            MaximizeBox = false;
            MinimizeBox = false;
        }

        private MinecraftLauncher launcher;
        private ForgeInstaller forgeInstaller;
        private JELoginHandler loginHandler;
        private MSession session;

        private MinecraftPath gamePath;
        private string modsDirectory;
        private string forgeVersion;
        private string minecraftDirectory;
        private string forgeVersionFile;

        private ModManagerForm modManager;

        private bool isBusy = false;
        private bool forgeInstalled = false;

        private Process currentProcess;
        private Process minecraftProcess;
        private DiscordRpcClient discordClient;
        private Timer discordTimer;
        private string currentDiscordPresence = "";

        private const string DiscordApplicationId = "1587647292633252106";

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
        private TimeSpan lastCpuTime;
        private Stopwatch cpuStopwatch;
        private Timer usageTimer;

        private const string TexturePackUrl =
            "https://github.com/Kiwi-Launcher/KiwiFPS/releases/download/pack/KiwiFPS.zip";

        private const string OptiFineUrl =
            "https://github.com/SynArchive/OptiFine-Archive/raw/refs/heads/main/1.8.9/OptiFine_1.8.9_HD_U_M5.jar";

        private const string FpsOptimizerUrl =
            "https://mediafilez.forgecdn.net/files/2271/480/BetterFps-1.2.0.jar";

        private const string SmeariomUrl =
            "https://mediafilez.forgecdn.net/files/4856/293/foamfix-0.6.3a-anarchy-1.8.x.jar";

        private const string MemoryLeakFixUrl =
            "https://mediafilez.forgecdn.net/files/10522/273/memoryleakfix-1.8.9-forge-1.0.0.jar";

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            Text = "Kiwi Minecraft Launcher";
            StartPosition = FormStartPosition.CenterScreen;

            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12;

            txtUsername.ReadOnly = true;

            cmbVersion.Items.Clear();
            cmbVersion.Items.Add("1.8.9");
            cmbVersion.SelectedIndex = 0;
            cmbVersion.DropDownStyle = ComboBoxStyle.DropDownList;

            numRAM.Minimum = 2;
            numRAM.Maximum = 16;
            numRAM.Value = 4;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            btnLogin.Enabled = false;
            btnLaunch.Enabled = false;
            btnInstallForge.Text = "KiwiForged";

            usage.Text = "CPU: 0% | Memory: 0 MB";

            StartUsageMonitor();
            StartDiscordRPC();

            lblStatus.Text = "Initializing Kiwi...";

            try
            {
                minecraftDirectory = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Minecraft"
                );

                Directory.CreateDirectory(minecraftDirectory);

                gamePath = new MinecraftPath(minecraftDirectory);

                launcher = new MinecraftLauncher(gamePath);

                forgeInstaller = new ForgeInstaller(launcher);

                loginHandler = JELoginHandlerBuilder.BuildDefault();

                modsDirectory = Path.Combine(
                    minecraftDirectory,
                    "mods"
                );

                Directory.CreateDirectory(modsDirectory);

                forgeVersionFile = Path.Combine(
                    minecraftDirectory,
                    "kiwi-forge-version.txt"
                );

                LoadForgeInstallation();

                await InstallKiwiTexturePack();

                await InstallPerformanceMods();

                SetStatus("Automatically logging into Microsoft...");

                await LoginMicrosoft();

                if (session != null)
                    SetStatus("Kiwi is ready! Logged in as " + session.Username);
                else
                    SetStatus("Kiwi is ready! Please login manually.");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Initialization failed.";

                MessageBox.Show(
                    ex.ToString(),
                    "Kiwi Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                btnLogin.Enabled = true;
            }
        }

        private void LoadForgeInstallation()
        {
            try
            {
                if (!File.Exists(forgeVersionFile))
                    return;

                string savedVersion = File.ReadAllText(
                    forgeVersionFile
                ).Trim();

                if (!string.IsNullOrEmpty(savedVersion))
                {
                    forgeVersion = savedVersion;
                    forgeInstalled = true;

                    SetStatus("Existing Forge installation detected!");
                }
            }
            catch (Exception ex)
            {
                forgeInstalled = false;
                forgeVersion = null;

                MessageBox.Show(
                    "Could not load saved Forge installation:\n\n" +
                    ex.Message,
                    "Kiwi Forge"
                );
            }
        }

        private void SaveForgeInstallation()
        {
            if (string.IsNullOrEmpty(forgeVersion))
                return;

            File.WriteAllText(
                forgeVersionFile,
                forgeVersion
            );

            forgeInstalled = true;
        }

        private async Task InstallKiwiTexturePack()
        {
            string resourcePacks = Path.Combine(
                minecraftDirectory,
                "resourcepacks"
            );

            string zipPath = Path.Combine(
                resourcePacks,
                "KiwiFPS.zip"
            );

            try
            {
                Directory.CreateDirectory(resourcePacks);

                if (File.Exists(zipPath))
                {
                    lblStatus.Text = "KiwiFPS already installed!";
                    return;
                }

                lblStatus.Text = "Downloading KiwiFPS...";

                using (WebClient client = new WebClient())
                {
                    await client.DownloadFileTaskAsync(
                        new Uri(TexturePackUrl),
                        zipPath
                    );
                }

                if (new FileInfo(zipPath).Length == 0)
                {
                    File.Delete(zipPath);
                    throw new Exception("Downloaded texture pack is empty.");
                }

                lblStatus.Text = "KiwiFPS installed!";
            }
            catch (Exception ex)
            {
                if (File.Exists(zipPath))
                    File.Delete(zipPath);

                lblStatus.Text = "KiwiFPS download failed.";

                MessageBox.Show(
                    "Could not install KiwiFPS:\n\n" + ex.Message,
                    "KiwiFPS Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private async Task InstallPerformanceMods()
        {
            SetStatus("Installing performance mods...");

            await DownloadPerformanceMod(
                OptiFineUrl,
                "OptiFine_1.8.9_HD_U_M5.jar"
            );

            await DownloadPerformanceMod(
                FpsOptimizerUrl,
                "fpsoptimizer-v1.jar"
            );

            await DownloadPerformanceMod(
                SmeariomUrl,
                "smeariom-1.0.9-forge-1.8.9.jar"
            );

            await DownloadPerformanceMod(
                MemoryLeakFixUrl,
                "memoryleakfix-1.8.9-forge-1.0.0.jar"
            );

            SetStatus("Performance mods installed!");
        }

        private async Task DownloadPerformanceMod(
            string url,
            string fileName)
        {
            string filePath = Path.Combine(
                modsDirectory,
                fileName
            );

            try
            {
                if (File.Exists(filePath))
                {
                    if (new FileInfo(filePath).Length > 0)
                    {
                        SetStatus(fileName + " already installed!");
                        return;
                    }

                    File.Delete(filePath);
                }

                SetStatus("Downloading " + fileName + "...");

                using (WebClient client = new WebClient())
                {
                    await client.DownloadFileTaskAsync(
                        new Uri(url),
                        filePath
                    );
                }

                if (!File.Exists(filePath) ||
                    new FileInfo(filePath).Length == 0)
                {
                    throw new Exception("Downloaded file is empty.");
                }

                SetStatus(fileName + " installed!");
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                SetStatus("Failed to download " + fileName);

                MessageBox.Show(
                    "Could not install " + fileName +
                    ":\n\n" + ex.Message,
                    "Kiwi Mod Installer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void StartUsageMonitor()
        {
            currentProcess = Process.GetCurrentProcess();

            lastCpuTime = currentProcess.TotalProcessorTime;

            cpuStopwatch = Stopwatch.StartNew();

            usageTimer = new Timer();
            usageTimer.Interval = 1000;
            usageTimer.Tick += UsageTimer_Tick;
            usageTimer.Start();
        }


        private void StartDiscordRPC()
        {
            try
            {
                discordClient = new DiscordRpcClient(DiscordApplicationId);
                discordClient.Initialize();

                discordTimer = new Timer();
                discordTimer.Interval = 1000;
                discordTimer.Tick += DiscordTimer_Tick;
                discordTimer.Start();
            }
            catch
            {
                if (discordTimer != null)
                {
                    discordTimer.Stop();
                    discordTimer.Dispose();
                    discordTimer = null;
                }

                if (discordClient != null)
                {
                    discordClient.Dispose();
                    discordClient = null;
                }
            }
        }

        private void DiscordTimer_Tick(object sender, EventArgs e)
        {
            if (discordClient == null)
                return;

            try
            {
                IntPtr foregroundWindow = GetForegroundWindow();
                uint foregroundProcessId;
                GetWindowThreadProcessId(foregroundWindow, out foregroundProcessId);

                if (foregroundWindow == Handle)
                {
                    SetDiscordPresence(
                        "launcher",
                        "Kiwi Launcher",
                        "Getting ready to launch"
                    );
                    return;
                }

                if (minecraftProcess != null && !minecraftProcess.HasExited &&
                    foregroundProcessId == (uint)minecraftProcess.Id)
                {
                    SetDiscordPresence(
                        "minecraft",
                        "Playing Minecraft 1.8.9",
                        "Optimized with Kiwi"
                    );
                    return;
                }

                if (currentDiscordPresence != "")
                {
                    discordClient.ClearPresence();
                    currentDiscordPresence = "";
                }
            }
            catch
            {
            }
        }

        private void SetDiscordPresence(string key, string details, string state)
        {
            if (currentDiscordPresence == key || discordClient == null)
                return;

            discordClient.SetPresence(new RichPresence
            {
                Details = details,
                State = state
            });

            currentDiscordPresence = key;
        }

        private void UsageTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                currentProcess.Refresh();

                TimeSpan currentCpuTime =
                    currentProcess.TotalProcessorTime;

                TimeSpan cpuDifference =
                    currentCpuTime - lastCpuTime;

                double elapsed =
                    cpuStopwatch.Elapsed.TotalMilliseconds;

                double cpuUsage = 0;

                if (elapsed > 0)
                {
                    cpuUsage =
                        cpuDifference.TotalMilliseconds /
                        elapsed * 100.0 /
                        Environment.ProcessorCount;
                }

                double memoryUsage =
                    currentProcess.WorkingSet64 /
                    1024.0 / 1024.0;

                usage.Text =
                    "CPU: " + Math.Max(0, cpuUsage).ToString("0.0") +
                    "% | Memory: " + memoryUsage.ToString("0") +
                    " MB";

                lastCpuTime = currentCpuTime;
                cpuStopwatch.Restart();
            }
            catch
            {
                usage.Text = "Usage unavailable";
            }
        }

        private void SetStatus(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    lblStatus.Text = message;
                }));
            }
            else
            {
                lblStatus.Text = message;
            }
        }

        private void SetProgress(int value)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            value = Math.Max(0, Math.Min(100, value));

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    progressBar1.Value = value;
                }));
            }
            else
            {
                progressBar1.Value = value;
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await LoginMicrosoft();
        }

        private async void btnLogin_Click_1(object sender, EventArgs e)
        {
            await LoginMicrosoft();
        }

        private static bool IsCancelled(Exception ex)
        {
            if (ex is OperationCanceledException)
                return true;

            var aggregate = ex as AggregateException;
            return aggregate != null &&
                   aggregate.Flatten().InnerExceptions.Any(e => e is OperationCanceledException);
        }

        private async Task LoginMicrosoft()
        {
            if (isBusy)
                return;

            if (loginHandler == null)
            {
                MessageBox.Show("Kiwi is not initialized.");
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLaunch.Enabled = false;

                SetStatus("Waiting for Microsoft login...");

                session = await loginHandler.Authenticate();

                if (session == null)
                    throw new Exception("Authentication failed.");

                txtUsername.Text = session.Username;

                SetStatus("Logged in as " + session.Username);

                btnLaunch.Enabled = true;
            }
            catch (Exception ex) when (IsCancelled(ex))
            {
                session = null;
                txtUsername.Text = "";
                SetStatus("Login cancelled.");
            }
            catch (Exception ex)
            {
                session = null;
                txtUsername.Text = "";

                SetStatus("Login failed.");

                MessageBox.Show(ex.ToString(), "Login Error");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLaunch.Enabled = session != null;
            }
        }

        private async void btnInstallForge_Click(object sender, EventArgs e)
        {
            if (isBusy)
                return;

            if (forgeInstalled)
            {
                OpenKiwiForge();
                return;
            }

            await InstallForge();
        }

        private async void btnInstallForge_Click_1(object sender, EventArgs e)
        {
            btnInstallForge_Click(sender, e);
        }

        private async Task InstallForge()
        {
            if (launcher == null || forgeInstaller == null)
            {
                MessageBox.Show("Kiwi is not initialized.");
                return;
            }

            try
            {
                isBusy = true;

                btnLogin.Enabled = false;
                btnLaunch.Enabled = false;
                btnInstallForge.Enabled = false;

                SetProgress(0);
                SetStatus("Installing Forge 1.8.9...");

                forgeVersion = await forgeInstaller.Install(
                    "1.8.9",
                    new ForgeInstallOptions
                    {
                        SkipIfAlreadyInstalled = true
                    }
                );

                await launcher.InstallAsync(forgeVersion);

                SaveForgeInstallation();

                SetProgress(100);
                SetStatus("Forge installed! KiwiForge is ready.");

                MessageBox.Show(
                    "Forge 1.8.9 installed successfully!\n\n" +
                    "Click KiwiForged again to open the mod manager.",
                    "Kiwi Launcher"
                );
            }
            catch (Exception ex)
            {
                SetStatus("Forge installation failed.");

                MessageBox.Show(ex.ToString(), "Forge Error");
            }
            finally
            {
                isBusy = false;

                btnLogin.Enabled = true;
                btnLaunch.Enabled = session != null;
                btnInstallForge.Enabled = true;
            }
        }

        private void OpenKiwiForge()
        {
            try
            {
                Directory.CreateDirectory(modsDirectory);

                if (modManager == null || modManager.IsDisposed)
                {
                    modManager = new ModManagerForm(modsDirectory);
                }

                if (!modManager.Visible)
                    modManager.Show(this);

                modManager.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "KiwiForge Error");
            }
        }

        private async void btnLaunch_Click(object sender, EventArgs e)
        {
            await LaunchMinecraft();
        }

        private async void btnLaunch_Click_1(object sender, EventArgs e)
        {
            await LaunchMinecraft();
        }

        private async Task LaunchMinecraft()
        {
            if (isBusy)
                return;

            if (session == null)
            {
                MessageBox.Show("Please login with Microsoft first.");
                return;
            }

            try
            {
                isBusy = true;

                btnLogin.Enabled = false;
                btnLaunch.Enabled = false;
                btnInstallForge.Enabled = false;

                SetProgress(0);
                SetStatus("Preparing Forge 1.8.9...");

                if (!forgeInstalled || string.IsNullOrEmpty(forgeVersion))
                {
                    SetStatus("Installing Forge 1.8.9...");

                    forgeVersion = await forgeInstaller.Install(
                        "1.8.9",
                        new ForgeInstallOptions
                        {
                            SkipIfAlreadyInstalled = true
                        }
                    );

                    await launcher.InstallAsync(forgeVersion);

                    SaveForgeInstallation();
                }
                else
                {
                    SetStatus("Using existing Forge installation...");
                }

                MLaunchOption options = new MLaunchOption
                {
                    Session = session,
                    MaximumRamMb = (int)numRAM.Value * 1024
                };

                SetStatus("Building Minecraft...");

                Process process = await launcher.BuildProcessAsync(
                    forgeVersion,
                    options
                );

                SetStatus("Starting Minecraft...");

                process.Start();
                minecraftProcess = process;

                SetProgress(100);
                SetStatus("Minecraft 1.8.9 launched!");
            }
            catch (Exception ex)
            {
                SetStatus("Launch failed.");

                MessageBox.Show(ex.ToString(), "Kiwi Launch Error");
            }
            finally
            {
                isBusy = false;

                btnLogin.Enabled = true;
                btnLaunch.Enabled = session != null;
                btnInstallForge.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (usageTimer != null)
            {
                usageTimer.Stop();
                usageTimer.Dispose();
            }

            if (discordTimer != null)
            {
                discordTimer.Stop();
                discordTimer.Dispose();
            }

            if (discordClient != null)
            {
                discordClient.Dispose();
                discordClient = null;
            }

            if (minecraftProcess != null)
            {
                minecraftProcess.Dispose();
                minecraftProcess = null;
            }

            if (cpuStopwatch != null)
                cpuStopwatch.Stop();

            if (currentProcess != null)
                currentProcess.Dispose();

            base.OnFormClosed(e);
        }
    }
}
