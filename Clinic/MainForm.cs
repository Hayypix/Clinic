using System;
using System.Data;
using System.Windows.Forms;

namespace Clinic
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                Database.Create();
                LoadVisits();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть базу. " + ex.Message);
                Close();
            }
        }

        private void LoadVisits()
        {
            grid.DataSource = Database.GetVisits();
            grid.Columns["Id"].Visible = false;
            grid.Columns["Пациент"].FillWeight = 175;
            grid.Columns["Врач"].FillWeight = 175;
            grid.Columns["Время"].FillWeight = 75;
            deleteButton.Enabled = excelButton.Enabled = grid.Rows.Count > 0;
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (patient.Text.Trim() == "" || doctor.Text.Trim() == "")
            {
                MessageBox.Show("Введите фамилии пациента и врача.");
                return;
            }
            try
            {
                Database.Add(patient.Text.Trim(), doctor.Text.Trim(),
                    date.Value.ToString("yyyy-MM-dd"), time.Value.ToString("HH:mm"));
                LoadVisits();
                patient.Clear();
                doctor.Clear();
                patient.Focus();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            var cells = grid.CurrentRow.Cells;
            string question = "Удалить запись? " + cells["Пациент"].Value + ", " + cells["Дата"].Value + " в " + cells["Время"].Value;
            if (MessageBox.Show(question, "Удаление", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                Database.Delete(Convert.ToInt32(cells["Id"].Value));
                LoadVisits();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Excel_Click(object sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "Записи.xlsx" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try { ExcelService.Save(grid, dialog.FileName); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }
}
