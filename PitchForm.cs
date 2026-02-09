using System;
using System.Drawing;
using System.Windows.Forms;

namespace AudioEditor
{
    public partial class PitchForm : Form
    {
        private AudioEditor mainForm;
        private TrackBar pitchTrackBar;
        private Label pitchLabel;
        private Label infoLabel;

        public PitchForm(AudioEditor mainForm)
        {
            this.mainForm = mainForm;
            float currentPitch = mainForm?.PlaybackSpeed ?? 1.0f;
            InitializeForm(currentPitch);
        }

        private void InitializeForm(float currentPitch)
        {
            this.Text = "Изменение тона";
            this.Size = new Size(350, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            pitchTrackBar = new TrackBar();
            pitchTrackBar.Minimum = 50;   // 0.5x
            pitchTrackBar.Maximum = 200;  // 2.0x
            pitchTrackBar.Value = (int)(currentPitch * 100);
            pitchTrackBar.Location = new Point(30, 20);
            pitchTrackBar.Size = new Size(280, 45);
            pitchTrackBar.TickFrequency = 25;
            pitchTrackBar.SmallChange = 1;
            pitchTrackBar.LargeChange = 10;

            pitchLabel = new Label();
            pitchLabel.Text = $"{pitchTrackBar.Value}% ({currentPitch:F2}x)";
            pitchLabel.Location = new Point(120, 60);
            pitchLabel.Size = new Size(100, 20);
            pitchLabel.TextAlign = ContentAlignment.MiddleCenter;
            pitchLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            infoLabel = new Label();
            infoLabel.Text = "Будет создан новый файл с измененным тоном";
            infoLabel.Location = new Point(30, 85);
            infoLabel.Size = new Size(280, 15);
            infoLabel.TextAlign = ContentAlignment.MiddleCenter;
            infoLabel.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            infoLabel.ForeColor = Color.Gray;

            Button btnApply = new Button();
            btnApply.Text = "Применить";
            btnApply.Location = new Point(60, 110);
            btnApply.Size = new Size(100, 30);
            btnApply.Click += BtnApply_Click;

            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(180, 110);
            btnCancel.Size = new Size(100, 30);
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            pitchTrackBar.Scroll += (s, e) =>
            {
                float pitchValue = pitchTrackBar.Value / 100f;
                pitchLabel.Text = $"{pitchTrackBar.Value}% ({pitchValue:F2}x)";
            };

            this.Controls.Add(pitchTrackBar);
            this.Controls.Add(pitchLabel);
            this.Controls.Add(infoLabel);
            this.Controls.Add(btnApply);
            this.Controls.Add(btnCancel);
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (mainForm != null)
            {
                float pitch = pitchTrackBar.Value / 100f;

                if (pitch < 0.8f || pitch > 1.2f)
                {
                    var result = MessageBox.Show(
                        $"Сильное изменение тона ({pitch:F2}x) может вызвать искажения.\n" +
                        $"Рекомендуется 0.8-1.2 (80%-120%).\n\n" +
                        $"Продолжить?",
                        "Предупреждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                        return;
                }

                mainForm.ApplyPitchChange(pitch);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}