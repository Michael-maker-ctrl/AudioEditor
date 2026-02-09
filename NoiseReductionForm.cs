using System;
using System.Drawing;
using System.Windows.Forms;

namespace AudioEditor
{
    public partial class NoiseReductionForm : Form
    {
        private AudioEditor mainForm;
        private ComboBox noiseTypeComboBox;
        private TrackBar intensityTrackBar;
        private Label intensityLabel;
        private Label infoLabel;
        private Button btnPreview;
        private Button btnApply;
        private Button btnCancel;

        public NoiseReductionForm(AudioEditor mainForm)
        {
            this.mainForm = mainForm;
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Шумоподавление";
            this.Size = new Size(400, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label typeLabel = new Label();
            typeLabel.Text = "Тип шумоподавления:";
            typeLabel.Location = new Point(20, 20);
            typeLabel.Size = new Size(150, 20);
            typeLabel.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            noiseTypeComboBox = new ComboBox();
            noiseTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            noiseTypeComboBox.Items.AddRange(new object[]
            {
                "Фоновый шум (легкий)",
                "Фоновый шум (сильный)",
                "Шипение (hiss)",
                "Гул (hum)",
                "Щелчки (clicks)",
                "Автоматическое определение"
            });
            noiseTypeComboBox.SelectedIndex = 0;
            noiseTypeComboBox.Location = new Point(180, 20);
            noiseTypeComboBox.Size = new Size(190, 25);

            Label intensityTextLabel = new Label();
            intensityTextLabel.Text = "Интенсивность:";
            intensityTextLabel.Location = new Point(20, 60);
            intensityTextLabel.Size = new Size(150, 20);
            intensityTextLabel.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            intensityTrackBar = new TrackBar();
            intensityTrackBar.Minimum = 10;
            intensityTrackBar.Maximum = 100;
            intensityTrackBar.Value = 50;
            intensityTrackBar.Location = new Point(180, 55);
            intensityTrackBar.Size = new Size(190, 45);
            intensityTrackBar.TickFrequency = 10;

            intensityLabel = new Label();
            intensityLabel.Text = "50%";
            intensityLabel.Location = new Point(180, 85);
            intensityLabel.Size = new Size(190, 20);
            intensityLabel.TextAlign = ContentAlignment.MiddleCenter;
            intensityLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            infoLabel = new Label();
            infoLabel.Text = "Рекомендуется сначала сделать предпрослушивание";
            infoLabel.Location = new Point(20, 120);
            infoLabel.Size = new Size(350, 40);
            infoLabel.TextAlign = ContentAlignment.MiddleCenter;
            infoLabel.Font = new Font("Segoe UI", 8, FontStyle.Italic);
            infoLabel.ForeColor = Color.DarkGray;

            btnPreview = new Button();
            btnPreview.Text = "Предпрослушать";
            btnPreview.Location = new Point(20, 170);
            btnPreview.Size = new Size(110, 30);
            btnPreview.Click += BtnPreview_Click;

            btnApply = new Button();
            btnApply.Text = "Применить";
            btnApply.Location = new Point(140, 170);
            btnApply.Size = new Size(110, 30);
            btnApply.Click += BtnApply_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(260, 170);
            btnCancel.Size = new Size(110, 30);
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            intensityTrackBar.Scroll += (s, e) =>
            {
                intensityLabel.Text = $"{intensityTrackBar.Value}%";
            };

            noiseTypeComboBox.SelectedIndexChanged += (s, e) =>
            {
                UpdateInfoText();
            };

            this.Controls.Add(typeLabel);
            this.Controls.Add(noiseTypeComboBox);
            this.Controls.Add(intensityTextLabel);
            this.Controls.Add(intensityTrackBar);
            this.Controls.Add(intensityLabel);
            this.Controls.Add(infoLabel);
            this.Controls.Add(btnPreview);
            this.Controls.Add(btnApply);
            this.Controls.Add(btnCancel);

            UpdateInfoText();
        }

        private void UpdateInfoText()
        {
            switch (noiseTypeComboBox.SelectedIndex)
            {
                case 0:
                    infoLabel.Text = "Удаление легкого фонового шума\n(подходит для большинства записей)";
                    break;
                case 1:
                    infoLabel.Text = "Сильное подавление фонового шума\n(может повлиять на качество голоса)";
                    break;
                case 2:
                    infoLabel.Text = "Подавление шипения и высокочастотного шума\n(типично для аналоговых записей)";
                    break;
                case 3:
                    infoLabel.Text = "Удаление гула 50/60 Гц\n(электрические помехи)";
                    break;
                case 4:
                    infoLabel.Text = "Удаление щелчков и треска\n(для старых записей)";
                    break;
                case 5:
                    infoLabel.Text = "Автоматическое определение и удаление шума\n(экспериментальный режим)";
                    break;
            }
        }

        private void BtnPreview_Click(object sender, EventArgs e)
        {
            if (mainForm != null)
            {
                mainForm.PreviewNoiseReduction(
                    noiseTypeComboBox.SelectedIndex,
                    intensityTrackBar.Value / 100f);
            }
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (mainForm != null)
            {
                bool success = mainForm.ApplyNoiseReduction(
                    noiseTypeComboBox.SelectedIndex,
                    intensityTrackBar.Value / 100f);

                if (success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}