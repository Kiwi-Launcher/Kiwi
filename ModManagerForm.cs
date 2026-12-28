
using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

namespace Kiwi
{
    public partial class ModManagerForm : Form
    {
        private readonly string modsDirectory;

        public ModManagerForm(string directory)
        {
            InitializeComponent();

            modsDirectory = directory;

            Text = "KiwiForged";
            StartPosition = FormStartPosition.CenterParent;

            Directory.CreateDirectory(modsDirectory);

            RefreshMods();
        }

        private void ModManagerForm_Load(object sender, EventArgs e)
        {
            RefreshMods();
        }

        private void RefreshMods()
        {
            try
            {
                Directory.CreateDirectory(modsDirectory);

                lstMods.Items.Clear();

                string[] mods = Directory.GetFiles(
                    modsDirectory,
                    "*.jar",
                    SearchOption.TopDirectoryOnly
                );

                foreach (string mod in mods)
                {
                    lstMods.Items.Add(Path.GetFileName(mod));
                }

                lblModCount.Text = "Installed Mods: " + mods.Length;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "KiwiForge Error");
            }
        }

        private void btnAddMod_Click(object sender, EventArgs e)
        {
            AddMods();
        }

        private void btnAddMod_Click_1(object sender, EventArgs e)
        {
            AddMods();
        }

        private void AddMods()
        {
            try
            {
                Directory.CreateDirectory(modsDirectory);

                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Select Minecraft 1.8.9 Forge Mods";
                    dialog.Filter = "Minecraft Mods (*.jar)|*.jar";
                    dialog.Multiselect = true;

                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;

                    int added = 0;

                    foreach (string file in dialog.FileNames)
                    {
                        string destination = Path.Combine(
                            modsDirectory,
                            Path.GetFileName(file)
                        );

                        File.Copy(file, destination, true);
                        added++;
                    }

                    RefreshMods();

                    MessageBox.Show(
                        added + " mod(s) added successfully!",
                        "KiwiForge"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Add Mod Error");
            }
        }

        private void btnRemoveMod_Click(object sender, EventArgs e)
        {
            RemoveMod();
        }

        private void btnRemoveMod_Click_1(object sender, EventArgs e)
        {
            RemoveMod();
        }

        private void btnRemoveMod_Click_2(object sender, EventArgs e)
        {
            RemoveMod();
        }

        private void RemoveMod()
        {
            try
            {
                if (lstMods.SelectedItem == null)
                {
                    MessageBox.Show("Select a mod first.");
                    return;
                }

                string name = lstMods.SelectedItem.ToString();

                string path = Path.Combine(modsDirectory, name);

                if (!File.Exists(path))
                {
                    MessageBox.Show("Mod file not found.");
                    RefreshMods();
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove " + name + "?",
                    "KiwiForge",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                File.Delete(path);

                RefreshMods();

                MessageBox.Show("Mod removed successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Remove Mod Error");
            }
        }

        private void btnOpenMods_Click(object sender, EventArgs e)
        {
            OpenModsFolder();
        }

        private void btnOpenMods_Click_1(object sender, EventArgs e)
        {
            OpenModsFolder();
        }

        private void btnOpenMods_Click_2(object sender, EventArgs e)
        {
            OpenModsFolder();
        }

        private void OpenModsFolder()
        {
            try
            {
                Directory.CreateDirectory(modsDirectory);

                Process.Start(new ProcessStartInfo
                {
                    FileName = modsDirectory,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not open mods folder:\n\n" +
                    modsDirectory + "\n\n" +
                    ex.ToString(),
                    "KiwiForge Error"
                );
            }
        }
    }
}
