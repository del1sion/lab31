using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace lab31
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadProcesses();
        }

        private void LoadProcesses()
        {
            listBoxProcesses.Items.Clear();

            foreach (Process p in Process.GetProcesses())
            {
                listBoxProcesses.Items.Add($"{p.Id} | {p.ProcessName}");
            }
        }

        private Process GetSelectedProcess()
        {
            if (listBoxProcesses.SelectedItem == null)
            {
                MessageBox.Show("Вибери процес!");
                return null;
            }

            string text = listBoxProcesses.SelectedItem.ToString();
            int id = int.Parse(text.Split('|')[0]);

            return Process.GetProcessById(id);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("processes.txt"))
            {
                foreach (var item in listBoxProcesses.Items)
                {
                    sw.WriteLine(item.ToString());
                }
            }

            MessageBox.Show("Збережено!");
        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProcess();
            if (p == null) return;

            MessageBox.Show(
                $"ID: {p.Id}\nName: {p.ProcessName}\nMemory: {p.WorkingSet64}",
                "Інфо"
            );
        }

        private void killToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProcess();
            if (p == null) return;

            try
            {
                p.Kill();
                LoadProcesses();
            }
            catch
            {
                MessageBox.Show("Не можна завершити процес");
            }
        }

        private void threadsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProcess();
            if (p == null) return;

            string result = "";

            foreach (ProcessThread t in p.Threads)
            {
                result += $"Thread ID: {t.Id}\n";
            }

            MessageBox.Show(result, "Потоки");
        }

        private void modulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var p = GetSelectedProcess();
            if (p == null) return;

            string result = "";

            foreach (ProcessModule m in p.Modules)
            {
                result += $"{m.ModuleName}\n";
            }

            MessageBox.Show(result, "Модулі");
        }
    }
}