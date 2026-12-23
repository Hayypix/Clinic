using System.Drawing;
using System.Windows.Forms;

namespace Clinic
{
    partial class MainForm
    {
        private TextBox patient = new TextBox();
        private TextBox doctor = new TextBox();
        private DateTimePicker date = new DateTimePicker();
        private DateTimePicker time = new DateTimePicker();
        private Button addButton = new Button();
        private Button deleteButton = new Button();
        private Button excelButton = new Button();
        private DataGridView grid = new DataGridView();

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Записи";
            ClientSize = new Size(640, 380);
            MinimumSize = new Size(660, 320);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9);

            Controls.Add(new Label { Text = "Пациент", Location = new Point(10, 10), AutoSize = true });
            Controls.Add(new Label { Text = "Врач", Location = new Point(202, 10), AutoSize = true });
            Controls.Add(new Label { Text = "Дата", Location = new Point(394, 10), AutoSize = true });
            Controls.Add(new Label { Text = "Время", Location = new Point(530, 10), AutoSize = true });
            patient.AccessibleName = "Пациент";
            doctor.AccessibleName = "Врач";
            patient.SetBounds(12, 30, 180, 24);
            doctor.SetBounds(204, 30, 180, 24);
            date.SetBounds(396, 30, 124, 24);
            date.Format = DateTimePickerFormat.Short;
            time.SetBounds(532, 30, 96, 24);
            time.Format = DateTimePickerFormat.Custom;
            time.CustomFormat = "HH:mm";
            time.ShowUpDown = true;
            time.Value = System.DateTime.Today.AddHours(9);

            addButton.Text = "Добавить";
            addButton.SetBounds(12, 64, 95, 29);
            addButton.Click += Add_Click;
            deleteButton.Text = "Удалить";
            deleteButton.SetBounds(114, 64, 95, 29);
            deleteButton.Click += Delete_Click;
            excelButton.Text = "В Excel";
            excelButton.SetBounds(216, 64, 95, 29);
            excelButton.Click += Excel_Click;

            grid.SetBounds(12, 104, 616, 264);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = Color.White;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.AddRange(new Control[] { patient, doctor, date, time, addButton, deleteButton, excelButton, grid });
            Load += MainForm_Load;
            ResumeLayout();
        }
    }
}
