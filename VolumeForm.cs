using System;
using System.Drawing;
using System.Windows.Forms;

namespace AudioEditor
{
    public partial class VolumeForm : Form
    {
        private AudioEditor mainForm;
        private TrackBar trackBar;
        private Label volumeLabel;

        public VolumeForm(AudioEditor mainForm)
        {
            this.mainForm = mainForm;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Громкость";
            this.Size = new Size(350, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            trackBar = new TrackBar();
            trackBar.Minimum = 0;
            trackBar.Maximum = 200;
            trackBar.Value = (int)(mainForm.Volume * 100);
            trackBar.Location = new Point(30, 20);
            trackBar.Size = new Size(280, 45);
            trackBar.TickFrequency = 25;

            volumeLabel = new Label();
            volumeLabel.Text = $"{trackBar.Value}%";
            volumeLabel.Location = new Point(150, 60);
            volumeLabel.Size = new Size(50, 20);
            volumeLabel.TextAlign = ContentAlignment.MiddleCenter;
            volumeLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            trackBar.Scroll += (s, e) =>
            {
                volumeLabel.Text = $"{trackBar.Value}%";
            };

            Button btnApply = new Button();
            btnApply.Text = "Применить";
            btnApply.Location = new Point(60, 100);
            btnApply.Size = new Size(100, 30);
            btnApply.Click += (s, e) =>
            {
                if (mainForm != null)
                {
                    mainForm.ApplyVolumeChange(trackBar.Value / 100f);
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(180, 100);
            btnCancel.Size = new Size(100, 30);
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.Add(trackBar);
            this.Controls.Add(volumeLabel);
            this.Controls.Add(btnApply);
            this.Controls.Add(btnCancel);
        }
    }
}