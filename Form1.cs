using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Extras;
using NAudio.Dsp;
using NAudio.Wave.SampleProviders;
using System.Collections.Generic;
using System.Threading.Tasks;
using NAudio.Lame;

namespace AudioEditor
{
    public partial class AudioEditor : Form
    {
        public AudioFileReader audioFile;
        public WaveOutEvent outputDevice;
        private bool isPlaying = false;
        private string currentFilePath;
        public Timer playbackTimer;
        public WaveformPainter waveformPainter;

        // Для отображения времени
        private Label lblCurrentTime;
        private Label lblTotalTime;

        public VolumeForm volumeForm;

        private float waveformVolume = 1.0f; // 0.0-2.0 для waveform
        private float audioVolume = 1.0f;    // 0.0-1.0 для NAudio
        private string tempProcessedFilePath;

        private float[] originalWaveformData;
        // Свойство Volume

        private WaveInEvent waveIn = null;
        private WaveFileWriter writer = null;
        private bool isRecording = false;
        private string tempRecordingPath;

        // Для скорости воспроизведения
        private float playbackSpeed = 1.0f;

        // Свойство для доступа к скорости из формы
        public float PlaybackSpeed => playbackSpeed;

        private List<string> tempFiles = new List<string>();

        private string originalFilePath;
        public float Volume
        {
            get { return waveformVolume; }
            set
            {
                waveformVolume = Math.Max(0.0f, Math.Min(2.0f, value));
                audioVolume = Math.Min(1.0f, waveformVolume);

                if (outputDevice != null)
                {
                    outputDevice.Volume = audioVolume;
                }

                if (audioFile != null && originalWaveformData != null)
                {
                    ApplyVolumeToWaveform();
                }
            }
        }

        public float AudioVolume => audioVolume; // Только для чтения

        public AudioEditor()
        {
            InitializeComponent();
            CreateAndSetupWaveformPainter();
            CreateTimeLabels();
            InitializeAudioComponents();
            this.FormClosing += AudioEditor_FormClosing;
        }

        private void CreateTimeLabels()
        {
            lblCurrentTime = new Label();
            lblCurrentTime.Text = "00:00";
            lblCurrentTime.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblCurrentTime.ForeColor = Color.White;
            lblCurrentTime.BackColor = Color.FromArgb(45, 45, 45);
            lblCurrentTime.TextAlign = ContentAlignment.MiddleCenter;
            lblCurrentTime.Size = new Size(80, 30);
            lblCurrentTime.Location = new Point(10, 140); // Над waveform
            this.Controls.Add(lblCurrentTime);

            Label lblSeparator = new Label();
            lblSeparator.Text = "/";
            lblSeparator.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSeparator.ForeColor = Color.White;
            lblSeparator.BackColor = Color.FromArgb(45, 45, 45);
            lblSeparator.TextAlign = ContentAlignment.MiddleCenter;
            lblSeparator.Size = new Size(20, 30);
            lblSeparator.Location = new Point(95, 140);
            this.Controls.Add(lblSeparator);

            lblTotalTime = new Label();
            lblTotalTime.Text = "00:00";
            lblTotalTime.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTotalTime.ForeColor = Color.White;
            lblTotalTime.BackColor = Color.FromArgb(45, 45, 45);
            lblTotalTime.TextAlign = ContentAlignment.MiddleCenter;
            lblTotalTime.Size = new Size(80, 30);
            lblTotalTime.Location = new Point(120, 140);
            this.Controls.Add(lblTotalTime);
        }

        public float[] GenerateWaveformData()
        {
            if (audioFile == null) return null;

            try
            {
                long originalPosition = audioFile.Position;
                audioFile.Position = 0;

                int width = waveformPainter.Width > 100 ? waveformPainter.Width : 800;
                float[] samples = new float[width];

                int sampleRate = audioFile.WaveFormat.SampleRate;
                int channels = audioFile.WaveFormat.Channels;
                int bufferSize = sampleRate / 10 * channels;

                if (bufferSize > 44100) bufferSize = 44100;

                float[] buffer = new float[bufferSize];

                long totalSamples = audioFile.Length / 4;
                int step = Math.Max(1, (int)(totalSamples / width));

                for (int i = 0; i < width; i++)
                {
                    long targetPos = i * step;
                    if (targetPos * 4 >= audioFile.Length) break;

                    audioFile.Position = targetPos * 4;

                    int samplesToRead = Math.Min(buffer.Length,
                        (int)((audioFile.Length - audioFile.Position) / 4));

                    if (samplesToRead <= 0) break;

                    int read = audioFile.Read(buffer, 0, samplesToRead);

                    if (read > 0)
                    {
                        float sum = 0;
                        int count = 0;

                        for (int j = 0; j < read; j += channels)
                        {
                            if (j < read)
                            {
                                sum += Math.Abs(buffer[j]);
                                count++;
                            }
                        }

                        samples[i] = count > 0 ? sum / count : 0;
                    }
                }

                NormalizeToFullAmplitude(samples);

                audioFile.Position = originalPosition;
                return samples;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public void NormalizeToFullAmplitude(float[] samples)
        {
            if (samples == null || samples.Length == 0) return;

            float max = 0;
            foreach (float sample in samples)
            {
                if (sample > max) max = sample;
            }

            if (max <= 0) return;

            float scale = 1.0f / max;
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] *= scale;
            }
        }


        public void ApplyVolumeChange(float volume)
        {
            if (audioFile == null) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                Volume = volume;

                if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
                {
                    outputDevice.Init(audioFile);
                }

                MessageBox.Show($"Громкость изменена на {(volume * 100):0}%",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения громкости: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // МЕТОД ДЛЯ ПРИМЕНЕНИЯ ГРОМКОСТИ К WAVEFORM
        private void ApplyVolumeToWaveform()
        {
            if (originalWaveformData == null) return;

            float[] displayData = (float[])originalWaveformData.Clone();

            if (waveformVolume < 1.0f)
            {
                // УМЕНЬШЕНИЕ ГРОМКОСТИ
                for (int i = 0; i < displayData.Length; i++)
                {
                    displayData[i] *= waveformVolume;
                }
            }
            else if (waveformVolume > 1.0f)
            {
                // УВЕЛИЧЕНИЕ ГРОМКОСТИ
                for (int i = 0; i < displayData.Length; i++)
                {
                    displayData[i] = Math.Min(1.0f, displayData[i] * waveformVolume);
                }
            }
            waveformPainter.SetData(displayData);
        }

        private void NormalizeSamples(float[] samples)
        {
            if (samples == null || samples.Length == 0) return;

            float max = 0;
            foreach (float sample in samples)
            {
                if (sample > max) max = sample;
            }

            if (max <= 0.1f) return;

            float scale = Math.Min(1.0f, 0.9f / max);

            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] *= scale;
            }
        }

        private void CreateAndSetupWaveformPainter()
        {
            waveformPainter = new WaveformPainter();
            waveformPainter.BackColor = Color.Gray;
            waveformPainter.ForeColor = Color.DarkBlue;
            waveformPainter.WaveformColor = Color.DarkBlue;
            waveformPainter.Location = new Point(10, 180);
            waveformPainter.Size = new Size(1242, 400);

            waveformPainter.MouseClick += (sender, e) =>
            {
                if (audioFile != null && e.Button == MouseButtons.Left)
                {
                    float position = (float)e.X / waveformPainter.Width;
                    audioFile.CurrentTime = TimeSpan.FromSeconds(
                        position * audioFile.TotalTime.TotalSeconds);
                    waveformPainter.SetPosition(position);

                    UpdateCurrentTime();

                    if (isPlaying && outputDevice != null)
                    {
                        outputDevice.Stop();
                        outputDevice.Init(audioFile);
                        outputDevice.Play();
                    }
                }
            };

            this.Controls.Add(waveformPainter);
        }

        private void InitializeAudioComponents()
        {
            playButton.Enabled = false;
            pauseButton.Enabled = false;
            playButton.Visible = true;
            pauseButton.Visible = false;

            playbackTimer = new Timer();
            playbackTimer.Interval = 100;
            playbackTimer.Tick += PlaybackTimer_Tick;
        }

        private void downloadButton_Click_1(object sender, EventArgs e)
        {
            LoadAudioFile();
        }

        public void LoadAudioFile()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "WAV Files|*.wav|MP3 Files|*.mp3|All Files|*.*";
                openFileDialog.Title = "Выберите аудиофайл";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentFilePath = openFileDialog.FileName;
                        StopPlayback();

                        audioFile = LoadAudioFileByExtension(currentFilePath);

                        if (audioFile == null)
                        {
                            MessageBox.Show("Не удалось загрузить файл. Попробуйте другой формат.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        playButton.Enabled = true;
                        pauseButton.Enabled = true;

                        this.Text = $"Audio Editor - {Path.GetFileName(currentFilePath)}";

                        UpdateTotalTime();

                        MessageBox.Show($"Файл загружен!\nДлительность: {audioFile.TotalTime:mm\\:ss}\n" +
                                      $"Формат: {audioFile.WaveFormat.SampleRate}Hz, Каналов: {audioFile.WaveFormat.Channels}",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        GenerateWaveformAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки: {ex.Message}\nПопробуйте WAV файл вместо MP3.",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ЗАГРУЗКА ФАЙЛА ПО РАСШИРЕНИЮ
        public AudioFileReader LoadAudioFileByExtension(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();

            try
            {
                if (extension == ".wav")
                {
                    return new AudioFileReader(filePath);
                }
                else if (extension == ".mp3")
                {
                    return new AudioFileReader(filePath);
                }
                else
                {
                    return new AudioFileReader(filePath);
                }
            }
            catch (Exception)
            {
                try
                {
                    if (extension == ".mp3")
                    {
                        return new AudioFileReader(filePath);
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        // АСИНХРОННАЯ ГЕНЕРАЦИЯ WAVEFORM
        public async void GenerateWaveformAsync()
        {
            try
            {
                waveformPainter.SetData(new float[0]);

                float[] samples = await System.Threading.Tasks.Task.Run(() => GenerateWaveformData());

                if (samples != null && samples.Length > 0)
                {
                    originalWaveformData = (float[])samples.Clone();

                    ApplyVolumeToWaveform();
                }
                else
                {
                    CreateTestWaveform();
                }
            }
            catch (Exception)
            {
                CreateTestWaveform();
            }
        }

        public void CreateTestWaveform()
        {
            float[] testData = new float[800];
            Random rand = new Random();

            for (int i = 0; i < testData.Length; i++)
            {
                double x = i / 100.0;
                float value = (float)(Math.Sin(x) * 0.6 +
                                     Math.Sin(x * 2.7) * 0.3 +
                                     Math.Sin(x * 5.3) * 0.1);

                value += (float)(rand.NextDouble() * 0.1 - 0.05);
                testData[i] = Math.Abs(value);
            }

            NormalizeToFullAmplitude(testData);

            originalWaveformData = (float[])testData.Clone();

            ApplyVolumeToWaveform();
        }

        // ОБНОВЛЕНИЕ ПОЛНОГО ВРЕМЕНИ ТРЕКА
        private void UpdateTotalTime()
        {
            if (audioFile != null && lblTotalTime != null)
            {
                lblTotalTime.Text = audioFile.TotalTime.ToString(@"mm\:ss");
            }
        }

        // ОБНОВЛЕНИЕ ТЕКУЩЕГО ВРЕМЕНИ
        private void UpdateCurrentTime()
        {
            if (audioFile != null && lblCurrentTime != null)
            {
                lblCurrentTime.Text = audioFile.CurrentTime.ToString(@"mm\:ss");
            }
        }

        // ВОСПРОИЗВЕДЕНИЕ
        private void playButton_Click_1(object sender, EventArgs e)
        {
            if (audioFile == null)
            {
                MessageBox.Show("Сначала загрузите аудиофайл!", "Ошибка");
                return;
            }

            if (!isPlaying)
            {
                PlayAudio();
            }
        }

        private void PlayAudio()
        {
            try
            {
                if (audioFile == null) return;

                if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
                    return;

                if (outputDevice == null || outputDevice.PlaybackState == PlaybackState.Stopped)
                {
                    outputDevice?.Dispose();

                    outputDevice = new WaveOutEvent();
                    outputDevice.PlaybackStopped += (s, args) =>
                    {
                        if (!this.IsDisposed && this.IsHandleCreated)
                        {
                            this.BeginInvoke(new Action(() =>
                            {
                                isPlaying = false;
                                playButton.Visible = true;
                                pauseButton.Visible = false;
                                waveformPainter.SetPosition(0);
                                UpdateCurrentTime();
                            }));
                        }
                    };

                    audioFile.Position = 0;
                    outputDevice.Init(audioFile);
                    outputDevice.Volume = audioVolume;
                }

                outputDevice.Play();
                isPlaying = true;
                pauseButton.Visible = true;
                playButton.Visible = false;
                playbackTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка воспроизведения: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ПАУЗА
        private void pauseButton_Click_1(object sender, EventArgs e)
        {
            if (isPlaying && outputDevice != null)
            {
                outputDevice.Pause();
                isPlaying = false;
                playButton.Visible = true;
                pauseButton.Visible = false;
                playbackTimer.Stop();
            }
        }

        // ТАЙМЕР ДЛЯ ОБНОВЛЕНИЯ ПОЗИЦИИ И ВРЕМЕНИ
        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            if (audioFile != null && outputDevice != null &&
                outputDevice.PlaybackState == PlaybackState.Playing)
            {
                float position = (float)audioFile.CurrentTime.TotalSeconds /
                                (float)audioFile.TotalTime.TotalSeconds;
                waveformPainter.SetPosition(position);
                UpdateCurrentTime();
            }
        }

        private void StopPlayback()
        {
            if (outputDevice != null)
            {
                outputDevice.Stop();
                isPlaying = false;
                playButton.Visible = true;
                pauseButton.Visible = false;
                playbackTimer.Stop();
            }

            if (audioFile != null)
            {
                audioFile.Position = 0;
                waveformPainter.SetPosition(0);
                UpdateCurrentTime();
            }
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (audioFile == null)
                {
                    MessageBox.Show("Нет загруженного аудиофайла",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                float currentVolume = outputDevice?.Volume ?? 1.0f;

                if (outputDevice != null)
                {
                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }

                audioFile.Position = 0;

                if (waveformPainter != null)
                {
                    waveformPainter.SetPosition(0);
                }

                isPlaying = false;
                playButton.Visible = true;
                pauseButton.Visible = false;
                playbackTimer.Stop();

                UpdateCurrentTime();

                if (outputDevice != null)
                {
                    outputDevice.Volume = currentVolume;
                }

                System.Media.SystemSounds.Beep.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при остановке: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void volumeButton_Click(object sender, EventArgs e)
        {
            if (audioFile == null)
            {
                MessageBox.Show("Сначала загрузите аудиофайл", "Ошибка");
                return;
            }

            using (var volumeForm = new VolumeForm(this))
            {
                if (volumeForm.ShowDialog() == DialogResult.OK)
                {

                    GenerateWaveformData();
                }
            }
        }

        private void StartRecording()
        {
            try
            {
                tempRecordingPath = Path.GetTempFileName() + ".wav";

                // Настройка параметров записи
                waveIn = new WaveInEvent();
                waveIn.WaveFormat = new WaveFormat(44100, 16, 1); // 44.1kHz, 16-bit, Mono

                // Обработчик получаемых данных
                waveIn.DataAvailable += (s, args) =>
                {
                    writer.Write(args.Buffer, 0, args.BytesRecorded);
                };

                // Обработчик окончания записи
                waveIn.RecordingStopped += (s, args) =>
                {
                    writer?.Dispose();
                    writer = null;
                    waveIn?.Dispose();
                    waveIn = null;

                    this.BeginInvoke(new Action(() =>
                    {
                        LoadRecordedFile(tempRecordingPath);
                        isRecording = false;
                    }));
                };

                writer = new WaveFileWriter(tempRecordingPath, waveIn.WaveFormat);

                waveIn.StartRecording();
                isRecording = true;

                recordingLabel.Text = "Идёт запись";
                recordingLabel.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка записи: {ex.Message}\nПроверьте микрофон.", "Ошибка");
                isRecording = false;
                
            }
        }

        private void StopRecording()
        {
            if (waveIn != null && isRecording)
            {
                recordingLabel.Visible = false;
                waveIn.StopRecording();
                
            }
        }

        private void LoadRecordedFile(string filePath)
        {
            try
            {
                StopPlayback();

                audioFile = new AudioFileReader(filePath);
                currentFilePath = filePath;

                playButton.Enabled = true;
                pauseButton.Enabled = true;
                this.Text = $"Audio Editor - Запись {DateTime.Now:HH-mm-ss}";

                UpdateTotalTime();

                GenerateWaveformAsync();

                MessageBox.Show($"Запись загружена!\nДлительность: {audioFile.TotalTime:mm\\:ss}",
                    "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записи: {ex.Message}", "Ошибка");
            }
        }

        private void recordButton_Click(object sender, EventArgs e)
        {
            if (!isRecording)
            {
                StartRecording();
            }
            else
            {
                StopRecording();
            }
        }

        private void speedButton_Click(object sender, EventArgs e)
        {
            if (audioFile == null)
            {
                MessageBox.Show("Сначала загрузите аудиофайл", "Ошибка");
                return;
            }

            using (var pitchForm = new PitchForm(this))
            {
                if (pitchForm.ShowDialog() == DialogResult.OK)
                {
                }
            }
        }
        public bool ApplyPitchChange(float pitch)
        {
            if (audioFile == null) return false;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                bool wasPlaying = false;
                TimeSpan currentPosition = TimeSpan.Zero;

                if (outputDevice != null)
                {
                    wasPlaying = outputDevice.PlaybackState == PlaybackState.Playing;
                    currentPosition = audioFile.CurrentTime;

                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }

                if (!tempFiles.Contains(currentFilePath) && !string.IsNullOrEmpty(currentFilePath))
                {
                    originalFilePath = currentFilePath;
                }

                using (var progressDialog = new Form())
                {
                    progressDialog.Text = "Изменение тона...";
                    progressDialog.Size = new Size(300, 100);
                    progressDialog.StartPosition = FormStartPosition.CenterParent;
                    progressDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                    progressDialog.ControlBox = false;

                    var label = new Label
                    {
                        Text = "Обработка аудио, подождите...",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    progressDialog.Controls.Add(label);

                    Task.Run(() => progressDialog.ShowDialog());

                    try
                    {
                        string tempPitchFile = CreatePitchAudioFile(pitch);

                        if (string.IsNullOrEmpty(tempPitchFile))
                        {
                            progressDialog.Invoke(new Action(() => progressDialog.Close()));
                            return false;
                        }

                        LoadPitchModifiedFile(tempPitchFile, currentPosition, pitch);

                        progressDialog.Invoke(new Action(() => progressDialog.Close()));

                        if (wasPlaying)
                        {
                            PlayAudio();
                        }

                        MessageBox.Show($"Тон изменен на {(pitch * 100):0}%\n" +
                                      $"Создан новый файл с измененным тоном",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        return true;
                    }
                    catch (Exception ex)
                    {
                        progressDialog.Invoke(new Action(() => progressDialog.Close()));
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения тона: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // Метод создания файла с измененным тоном
        private string CreatePitchAudioFile(float pitchFactor)
        {
            string outputPath = null;

            try
            {
                string tempDir = Path.GetTempPath();
                outputPath = Path.Combine(tempDir, $"pitch_{Guid.NewGuid():N}.wav");

                using (var reader = new AudioFileReader(currentFilePath))
                {
                    var sampleProvider = reader.ToSampleProvider();

                    try
                    {
                        var pitchShifter = new SmbPitchShiftingSampleProvider(sampleProvider);
                        pitchShifter.PitchFactor = pitchFactor;

                        WaveFileWriter.CreateWaveFile(outputPath, pitchShifter.ToWaveProvider16());
                    }
                    catch (Exception)
                    {
                        int newSampleRate = (int)(sampleProvider.WaveFormat.SampleRate / pitchFactor);
                        var resampler = new WdlResamplingSampleProvider(sampleProvider, newSampleRate);
                        WaveFileWriter.CreateWaveFile(outputPath, resampler.ToWaveProvider16());
                    }
                }

                return outputPath;
            }
            catch (Exception ex)
            {
                if (File.Exists(outputPath))
                {
                    try { File.Delete(outputPath); } catch { }
                }

                MessageBox.Show($"Ошибка создания файла: {ex.Message}\n" +
                              $"Попробуйте:\n" +
                              $"1. Использовать WAV файл вместо MP3\n" +
                              $"2. Использовать значение тона ближе к 1.0 (80%-120%)",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Метод загрузки файла с измененным тоном
        private void LoadPitchModifiedFile(string filePath, TimeSpan position, float pitch)
        {
            try
            {
                StopPlayback();

                audioFile?.Dispose();
                audioFile = null;

                audioFile = new AudioFileReader(filePath);
                currentFilePath = filePath;
                playbackSpeed = pitch; 

                if (position.TotalSeconds > 0)
                {
                    try
                    {
                        audioFile.CurrentTime = TimeSpan.FromSeconds(
                            Math.Min(position.TotalSeconds, audioFile.TotalTime.TotalSeconds));
                    }
                    catch
                    {
                        audioFile.CurrentTime = TimeSpan.Zero;
                    }
                }

                if (!tempFiles.Contains(filePath))
                {
                    tempFiles.Add(filePath);
                }

                playButton.Enabled = true;
                pauseButton.Enabled = true;
                this.Text = $"Audio Editor - {Path.GetFileName(filePath)} (тон: {pitch:F2}x)";

                UpdateTotalTime();
                UpdateCurrentTime();

                waveformPainter.SetPosition(0);

                originalWaveformData = null;

                GenerateWaveformSync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка");
                throw;
            }
        }

        private void GenerateWaveformSync()
        {
            try
            {
                waveformPainter.SetData(new float[0]);
                float[] samples = GenerateWaveformData();

                if (samples != null && samples.Length > 0)
                {
                    originalWaveformData = (float[])samples.Clone();
                    ApplyVolumeToWaveform();
                }
                else
                {
                    CreateTestWaveform();
                }
            }
            catch (Exception)
            {
                CreateTestWaveform();
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (audioFile == null)
            {
                MessageBox.Show("Сначала загрузите аудиофайл", "Ошибка");
                return;
            }

            // Получаем текущее выделение
            var (start, end) = waveformPainter.GetSelection();

            if (start < 0 || end < 0 || Math.Abs(end - start) < 0.001f)
            {
                MessageBox.Show("Сначала выделите участок на аудиодорожке\n" +
                               "(зажмите левую кнопку мыши и проведите по waveform)",
                               "Нет выделения",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
                return;
            }

            TimeSpan startTime = TimeSpan.FromSeconds(start * audioFile.TotalTime.TotalSeconds);
            TimeSpan endTime = TimeSpan.FromSeconds(end * audioFile.TotalTime.TotalSeconds);
            TimeSpan duration = endTime - startTime;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите обрезать аудио?\n\n" +
                $"Начало: {startTime:mm\\:ss}\n" +
                $"Конец: {endTime:mm\\:ss}\n" +
                $"Длительность: {duration:mm\\:ss}\n\n" +
                $"После обрезки будет создан новый файл.",
                "Подтверждение обрезки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ApplyTrim(startTime, endTime);
            }
        }

        public void ApplyTrim(TimeSpan start, TimeSpan end)
        {
            if (audioFile == null) return;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                // Сохраняем состояние воспроизведения
                bool wasPlaying = false;
                TimeSpan currentPosition = TimeSpan.Zero;

                if (outputDevice != null)
                {
                    wasPlaying = outputDevice.PlaybackState == PlaybackState.Playing;
                    currentPosition = audioFile.CurrentTime;
                }

                StopPlayback();

                // Создаем новый обрезанный файл
                string trimmedFilePath = CreateTrimmedAudioFile(start, end);

                if (!string.IsNullOrEmpty(trimmedFilePath))
                {
                    tempFiles.Add(trimmedFilePath);

                    LoadTrimmedFile(trimmedFilePath, currentPosition);

                    waveformPainter.ClearSelection();

                    if (wasPlaying)
                    {
                        PlayAudio();
                    }

                    MessageBox.Show($"Аудио успешно обрезано!\n" +
                                  $"Новый файл: {Path.GetFileName(trimmedFilePath)}\n" +
                                  $"Длительность: {audioFile.TotalTime:mm\\:ss}\n\n" +
                                  $"Файл будет удален при закрытии программы.",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обрезки: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private string CreateTrimmedAudioFile(TimeSpan start, TimeSpan end)
        {
            string originalName = Path.GetFileNameWithoutExtension(currentFilePath);
            string extension = Path.GetExtension(currentFilePath);
            string directory = Path.GetDirectoryName(currentFilePath);

            string tempDir = Path.GetTempPath();
            string outputPath = Path.Combine(tempDir, $"{originalName}_trimmed_{Guid.NewGuid():N}{extension}");

            using (var reader = new AudioFileReader(currentFilePath))
            {
                reader.CurrentTime = start;

                long startPosition = reader.Position;
                reader.CurrentTime = end;
                long endPosition = reader.Position;
                long bytesToRead = endPosition - startPosition;

                reader.Position = startPosition;

                using (var writer = new WaveFileWriter(outputPath, reader.WaveFormat))
                {
                    byte[] buffer = new byte[reader.WaveFormat.AverageBytesPerSecond];
                    long bytesRead = 0;

                    while (bytesRead < bytesToRead)
                    {
                        int bytesToCopy = (int)Math.Min(buffer.Length, bytesToRead - bytesRead);
                        int read = reader.Read(buffer, 0, bytesToCopy);

                        if (read == 0) break;

                        writer.Write(buffer, 0, read);
                        bytesRead += read;
                    }
                }
            }

            return outputPath;
        }

        private void LoadTrimmedFile(string filePath, TimeSpan? positionToRestore = null)
        {
            try
            {
                if (!tempFiles.Contains(currentFilePath) &&
                    !currentFilePath.Contains("_trimmed") &&
                    !string.IsNullOrEmpty(currentFilePath))
                {
                    originalFilePath = currentFilePath;
                }

                audioFile?.Dispose();

                audioFile = new AudioFileReader(filePath);
                currentFilePath = filePath;

                if (positionToRestore.HasValue)
                {
                    audioFile.CurrentTime = TimeSpan.FromSeconds(
                        Math.Min(positionToRestore.Value.TotalSeconds, audioFile.TotalTime.TotalSeconds));
                }

                playButton.Enabled = true;
                pauseButton.Enabled = true;
                this.Text = $"Audio Editor - {Path.GetFileName(filePath)} (временный)";

                UpdateTotalTime();
                UpdateCurrentTime();

                GenerateWaveformAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки обрезанного файла: {ex.Message}", "Ошибка");
                throw;
            }
        }

        private void AudioEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            playbackTimer?.Stop();
            playbackTimer?.Dispose();
            outputDevice?.Stop();
            outputDevice?.Dispose();
            audioFile?.Dispose();

            CleanupTempFiles();
        }

        private void CleanupTempFiles()
        {
            foreach (string tempFile in tempFiles)
            {
                try
                {
                    if (File.Exists(tempFile) &&
                        (tempFile.Contains("_pitch_") || tempFile.Contains("_trimmed_")))
                    {
                        File.Delete(tempFile);
                        Console.WriteLine($"Удален временный файл: {tempFile}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось удалить файл {tempFile}: {ex.Message}");
                }
            }
            tempFiles.Clear();

            if (!string.IsNullOrEmpty(tempProcessedFilePath) && File.Exists(tempProcessedFilePath))
            {
                try { File.Delete(tempProcessedFilePath); } catch { }
            }
        }

        private void effectsButton_Click(object sender, EventArgs e)
        {
            if (audioFile == null)
            {
                MessageBox.Show("Сначала загрузите аудиофайл", "Ошибка");
                return;
            }

            using (var noiseForm = new NoiseReductionForm(this))
            {
                if (noiseForm.ShowDialog() == DialogResult.OK)
                {
                }
            }
        }

        private void SaveSamplesToWav(string filePath, float[] samples, WaveFormat waveFormat)
        {
            try
            {
                using (var writer = new WaveFileWriter(filePath, waveFormat))
                {
                    byte[] byteBuffer = new byte[samples.Length * 4]; // 4 байта на float
                    Buffer.BlockCopy(samples, 0, byteBuffer, 0, byteBuffer.Length);
                    writer.Write(byteBuffer, 0, byteBuffer.Length);
                    writer.Flush();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения WAV файла: {ex.Message}");
            }
        }

        public void PreviewNoiseReduction(int noiseType, float intensity)
        {
            if (audioFile == null) return;

            try
            {
                // Сохраняем текущую позицию
                TimeSpan currentPosition = audioFile.CurrentTime;
                bool wasPlaying = outputDevice?.PlaybackState == PlaybackState.Playing;

                if (wasPlaying)
                {
                    outputDevice.Stop();
                }

                string previewFile = CreateNoiseReductionPreview(noiseType, intensity,
                    currentPosition, TimeSpan.FromSeconds(5));

                if (!string.IsNullOrEmpty(previewFile))
                {
                    using (var previewReader = new AudioFileReader(previewFile))
                    {
                        var previewDevice = new WaveOutEvent();
                        previewDevice.Init(previewReader);
                        previewDevice.Volume = audioVolume;
                        previewDevice.Play();

                        MessageBox.Show("Прослушивание обработанного фрагмента (5 секунд)...\n" +
                                      "После завершения нажмите OK",
                            "Предпросмотр", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        System.Threading.Thread.Sleep(5000);
                        previewDevice.Stop();
                        previewDevice.Dispose();
                    }

                    try { File.Delete(previewFile); } catch { }
                }

                audioFile.CurrentTime = currentPosition;

                if (wasPlaying)
                {
                    PlayAudio();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка предпросмотра: {ex.Message}", "Ошибка");
            }
        }

        public bool ApplyNoiseReduction(int noiseType, float intensity)
        {
            if (audioFile == null) return false;

            try
            {
                this.Cursor = Cursors.WaitCursor;

                bool wasPlaying = false;
                TimeSpan currentPosition = TimeSpan.Zero;

                if (outputDevice != null)
                {
                    wasPlaying = outputDevice.PlaybackState == PlaybackState.Playing;
                    currentPosition = audioFile.CurrentTime;

                    outputDevice.Stop();
                    outputDevice.Dispose();
                    outputDevice = null;
                }

                if (!tempFiles.Contains(currentFilePath) && !string.IsNullOrEmpty(currentFilePath))
                {
                    originalFilePath = currentFilePath;
                }

                string processedFile = CreateNoiseReducedAudioFile(noiseType, intensity);

                if (string.IsNullOrEmpty(processedFile))
                {
                    MessageBox.Show("Не удалось применить шумоподавление", "Ошибка");
                    return false;
                }

                LoadNoiseReducedFile(processedFile, currentPosition);

                
                if (wasPlaying)
                {
                    PlayAudio();
                }

                MessageBox.Show("Шумоподавление успешно применено!\n" +
                              $"Тип: {GetNoiseTypeName(noiseType)}\n" +
                              $"Интенсивность: {(int)(intensity * 100)}%",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка шумоподавления: {ex.Message}", "Ошибка");
                return false;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private string CreateNoiseReductionPreview(int noiseType, float intensity,
            TimeSpan startPosition, TimeSpan duration)
        {
            try
            {
                string tempDir = Path.GetTempPath();
                string outputPath = Path.Combine(tempDir, $"noise_preview_{Guid.NewGuid():N}.wav");

                using (var reader = new AudioFileReader(currentFilePath))
                {
                    reader.CurrentTime = startPosition;

                    int samplesToRead = (int)(reader.WaveFormat.SampleRate *
                        reader.WaveFormat.Channels * Math.Min(duration.TotalSeconds,
                        (reader.TotalTime - startPosition).TotalSeconds));

                    float[] samples = new float[samplesToRead];
                    int read = reader.Read(samples, 0, samples.Length);

                    if (read > 0)
                    {
                        float[] processed = ApplyNoiseReductionToSamples(
                            samples, noiseType, intensity, reader.WaveFormat);

                        SaveSamplesToWav(outputPath, processed, reader.WaveFormat);

                        return outputPath;
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        // Создание полного файла с шумоподавлением
        private string CreateNoiseReducedAudioFile(int noiseType, float intensity)
        {
            string outputPath = null;

            try
            {
                string tempDir = Path.GetTempPath();
                outputPath = Path.Combine(tempDir, $"noise_reduced_{Guid.NewGuid():N}.wav");

                using (var reader = new AudioFileReader(currentFilePath))
                {
                    var waveFormat = reader.WaveFormat;

                    List<float> allSamples = new List<float>();
                    float[] buffer = new float[waveFormat.SampleRate * waveFormat.Channels * 10];

                    int samplesRead;
                    while ((samplesRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        float[] processedPart = ApplyNoiseReductionToSamples(
                            buffer, noiseType, intensity, waveFormat, samplesRead);

                        allSamples.AddRange(processedPart);
                    }

                    SaveSamplesToWav(outputPath, allSamples.ToArray(), waveFormat);
                }

                return outputPath;
            }
            catch (Exception ex)
            {
                if (File.Exists(outputPath))
                {
                    try { File.Delete(outputPath); } catch { }
                }

                MessageBox.Show($"Ошибка обработки: {ex.Message}", "Ошибка");
                return null;
            }
        }

        private float[] ApplyNoiseReductionToSamples(float[] samples, int noiseType,
            float intensity, WaveFormat format, int actualLength = -1)
        {
            if (actualLength == -1) actualLength = samples.Length;

            float[] result = new float[actualLength];
            Array.Copy(samples, result, actualLength);

            int channels = format.Channels;
            int sampleRate = format.SampleRate;

            switch (noiseType)
            {
                case 0: // Легкий фоновый шум
                    ApplyLightNoiseReduction(result, intensity, channels, sampleRate);
                    break;

                case 1: // Сильный фоновый шум
                    ApplyStrongNoiseReduction(result, intensity, channels, sampleRate);
                    break;

                case 2: // Шипение (high-frequency noise)
                    ApplyHissReduction(result, intensity, channels, sampleRate);
                    break;

                case 3: // Гул 50/60 Гц
                    ApplyHumReduction(result, intensity, channels, sampleRate);
                    break;

                case 4: // Щелчки
                    ApplyClickRemoval(result, intensity, channels, sampleRate);
                    break;

                case 5: // Автоматическое
                    ApplyAutoNoiseReduction(result, intensity, channels, sampleRate);
                    break;
            }

            return result;
        }
        private void ApplyLightNoiseReduction(float[] samples, float intensity, int channels, int sampleRate)
        {
            int noiseSamples = Math.Min(sampleRate / 10, samples.Length / channels / 10);
            float noiseLevel = 0;

            for (int i = 0; i < noiseSamples * channels; i++)
            {
                noiseLevel += Math.Abs(samples[i]);
            }
            noiseLevel = noiseLevel / (noiseSamples * channels);

            float threshold = noiseLevel * (1.5f + intensity * 2);

            for (int i = 0; i < samples.Length; i++)
            {
                if (Math.Abs(samples[i]) < threshold)
                {
                    samples[i] *= (1 - intensity * 0.8f);
                }
            }
        }
        private void ApplyStrongNoiseReduction(float[] samples, float intensity, int channels, int sampleRate)
        {
            float threshold = 0.02f * intensity;
            float ratio = 4.0f;

            for (int i = 0; i < samples.Length; i++)
            {
                float absSample = Math.Abs(samples[i]);

                if (absSample < threshold)
                {
                    samples[i] *= (1 - intensity);
                }
                else
                {
                    float gain = threshold + (absSample - threshold) / ratio;
                    samples[i] = Math.Sign(samples[i]) * gain;
                }
            }
        }

        private void ApplyHissReduction(float[] samples, float intensity, int channels, int sampleRate)
        {
            float alpha = 0.95f - intensity * 0.3f;
            float prev = 0;

            for (int i = 0; i < samples.Length; i++)
            {
                float filtered = alpha * (prev + samples[i] - samples[i]);
                prev = samples[i];
                samples[i] = filtered;
            }

            ApplyLowPassFilter(samples, intensity, channels, sampleRate, 4000);
        }
        private void ApplyHumReduction(float[] samples, float intensity, int channels, int sampleRate)
        {
            float humFrequency = 50.0f;
            float q = 10.0f + intensity * 20;

            float w0 = 2 * (float)Math.PI * humFrequency / sampleRate;
            float alpha = (float)Math.Sin(w0) / (2 * q);

            float b0 = 1;
            float b1 = -2 * (float)Math.Cos(w0);
            float b2 = 1;
            float a0 = 1 + alpha;
            float a1 = -2 * (float)Math.Cos(w0);
            float a2 = 1 - alpha;

            float x1 = 0, x2 = 0, y1 = 0, y2 = 0;

            for (int i = 0; i < samples.Length; i++)
            {
                float x = samples[i];
                float y = (b0 / a0) * x + (b1 / a0) * x1 + (b2 / a0) * x2 - (a1 / a0) * y1 - (a2 / a0) * y2;

                x2 = x1;
                x1 = x;
                y2 = y1;
                y1 = y;

                samples[i] = y * (1 - intensity * 0.3f);
            }
        }
        private void ApplyClickRemoval(float[] samples, float intensity, int channels, int sampleRate)
        {
            float clickThreshold = 0.1f + intensity * 0.3f;

            for (int i = channels; i < samples.Length - channels; i++)
            {
                float diff = Math.Abs(samples[i] - samples[i - channels]);

                if (diff > clickThreshold)
                {
                    samples[i] = (samples[i - channels] + samples[i + channels]) / 2;
                }
            }
        }
        private void ApplyAutoNoiseReduction(float[] samples, float intensity, int channels, int sampleRate)
        {
            ApplyLightNoiseReduction(samples, intensity * 0.7f, channels, sampleRate);
            ApplyHissReduction(samples, intensity * 0.5f, channels, sampleRate);
            ApplyHumReduction(samples, intensity * 0.3f, channels, sampleRate);
        }
        private void ApplyLowPassFilter(float[] samples, float intensity, int channels, int sampleRate, float cutoffFreq)
        {
            float rc = 1.0f / (2 * (float)Math.PI * cutoffFreq);
            float dt = 1.0f / sampleRate;
            float alpha = dt / (rc + dt);

            float prev = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                prev = prev + alpha * (samples[i] - prev);
                samples[i] = prev;
            }
        }
        private void LoadNoiseReducedFile(string filePath, TimeSpan position)
        {
            try
            {
                StopPlayback();

                audioFile?.Dispose();
                audioFile = new AudioFileReader(filePath);
                currentFilePath = filePath;

                if (position.TotalSeconds > 0)
                {
                    audioFile.CurrentTime = TimeSpan.FromSeconds(
                        Math.Min(position.TotalSeconds, audioFile.TotalTime.TotalSeconds));
                }

                if (!tempFiles.Contains(filePath))
                {
                    tempFiles.Add(filePath);
                }

                playButton.Enabled = true;
                pauseButton.Enabled = true;
                this.Text = $"Audio Editor - {Path.GetFileName(filePath)} (шумоподавление)";

                UpdateTotalTime();
                UpdateCurrentTime();

                waveformPainter.SetPosition(0);
                originalWaveformData = null;
                GenerateWaveformSync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
                throw;
            }
        }
        private string GetNoiseTypeName(int noiseType)
        {
            string[] names =
            {
        "Фоновый шум (легкий)",
        "Фоновый шум (сильный)",
        "Шипение",
        "Гул 50/60 Гц",
        "Щелчки",
        "Автоматическое"
    };

            return noiseType >= 0 && noiseType < names.Length ? names[noiseType] : "Неизвестно";
        }

        private void uploadButton_Click(object sender, EventArgs e)
        {
            if (audioFile == null)
            {
                MessageBox.Show("Сначала загрузите аудиофайл", "Ошибка");
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "WAV файл (*.wav)|*.wav|MP3 файл (*.mp3)|*.mp3|FLAC файл (*.flac)|*.flac|Все файлы (*.*)|*.*";
                saveDialog.FilterIndex = 1;
                saveDialog.Title = "Сохранить аудиофайл";

                saveDialog.FileName = GenerateDefaultFileName();

                saveDialog.InitialDirectory = GetInitialDirectory();
                saveDialog.RestoreDirectory = true;

                saveDialog.OverwritePrompt = true;
                saveDialog.AddExtension = true;

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    SaveFileWithProgress(saveDialog.FileName);
                }
            }
        }
        private string GenerateDefaultFileName()
        {
            string baseName = "отредактированное_аудио";

            if (!string.IsNullOrEmpty(currentFilePath) && File.Exists(currentFilePath))
            {
                baseName = Path.GetFileNameWithoutExtension(currentFilePath);

                if (playbackSpeed != 1.0f)
                {
                    baseName += $"_{playbackSpeed:F1}x";
                }

                if (waveformVolume != 1.0f && waveformVolume != 0f)
                {
                    baseName += $"_громкость{waveformVolume:F1}";
                }
            }

            baseName += $"_{DateTime.Now:yyyy-MM-dd_HH-mm}";

            return baseName;
        }
        private string GetInitialDirectory()
        {

            string[] possiblePaths =
            {
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        Path.GetDirectoryName(currentFilePath),
        Application.StartupPath
    };

            foreach (string path in possiblePaths)
            {
                if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                {
                    return path;
                }
            }

            return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        private void SaveFileWithProgress(string savePath)
        {
            try
            {
                using (var progressForm = new Form())
                {
                    progressForm.Text = "Сохранение файла...";
                    progressForm.Size = new Size(400, 120);
                    progressForm.StartPosition = FormStartPosition.CenterParent;
                    progressForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    progressForm.ControlBox = false;
                    progressForm.MaximizeBox = false;
                    progressForm.MinimizeBox = false;

                    var infoLabel = new Label();
                    infoLabel.Text = $"Сохранение: {Path.GetFileName(savePath)}";
                    infoLabel.Location = new Point(20, 15);
                    infoLabel.Size = new Size(360, 20);
                    infoLabel.TextAlign = ContentAlignment.MiddleLeft;

                    var progressBar = new ProgressBar();
                    progressBar.Location = new Point(20, 45);
                    progressBar.Size = new Size(360, 20);
                    progressBar.Style = ProgressBarStyle.Marquee;

                    var cancelButton = new Button();
                    cancelButton.Text = "Отмена";
                    cancelButton.Location = new Point(160, 75);
                    cancelButton.Size = new Size(80, 25);

                    bool cancelled = false;
                    cancelButton.Click += (s, e) =>
                    {
                        cancelled = true;
                        progressForm.Close();
                    };

                    progressForm.Controls.Add(infoLabel);
                    progressForm.Controls.Add(progressBar);
                    progressForm.Controls.Add(cancelButton);

                    Task.Run(() =>
                    {
                        try
                        {
                            SaveAudioFile(savePath);

                            progressForm.Invoke(new Action(() =>
                            {
                                progressForm.DialogResult = DialogResult.OK;
                                progressForm.Close();
                            }));
                        }
                        catch (Exception ex)
                        {
                            progressForm.Invoke(new Action(() =>
                            {
                                progressForm.Close();
                                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
                            }));
                        }
                    });

                    progressForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }
        private void SaveAsWav(string savePath)
        {
            using (var reader = new AudioFileReader(currentFilePath))
            {
                WaveFileWriter.CreateWaveFile(savePath, reader);
            }
        }

        private void SaveAsMp3(string savePath, int bitrate = 192)
        {
            try
            {
                using (var reader = new AudioFileReader(currentFilePath))
                {
                    var waveFormat = reader.WaveFormat;

                    using (var writer = new LameMP3FileWriter(savePath, waveFormat, bitrate))
                    {
                        reader.CopyTo(writer);

                        writer.Flush();
                    }
                }

                if (File.Exists(savePath))
                {
                    long fileSize = new FileInfo(savePath).Length;
                    Console.WriteLine($"MP3 файл сохранен: {savePath}, размер: {fileSize} байт");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения MP3: {ex.Message}");
            }
        }

        private void SaveAudioFile(string savePath)
        {
            string extension = Path.GetExtension(savePath).ToLower();

            switch (extension)
            {
                case ".wav":
                    SaveAsWav(savePath);
                    break;

                case ".mp3":
                    int bitrate = ShowMp3QualityDialog();
                    if (bitrate > 0)
                    {
                        SaveAsMp3(savePath, bitrate);
                    }
                    break;

                default:
                    string wavPath = Path.ChangeExtension(savePath, ".wav");
                    SaveAsWav(wavPath);

                    MessageBox.Show($"Формат {extension} не поддерживается.\n" +
                                  $"Файл сохранен как {Path.GetFileName(wavPath)}",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private int ShowMp3QualityDialog()
        {
            Form qualityDialog = new Form();
            qualityDialog.Text = "Настройки MP3";
            qualityDialog.Size = new Size(350, 250);
            qualityDialog.StartPosition = FormStartPosition.CenterParent;
            qualityDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            qualityDialog.MaximizeBox = false;

            Label titleLabel = new Label();
            titleLabel.Text = "Выберите качество MP3:";
            titleLabel.Location = new Point(20, 20);
            titleLabel.Size = new Size(300, 20);
            titleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            RadioButton rbHigh = new RadioButton();
            rbHigh.Text = "Высокое качество (320 kbps)";
            rbHigh.Location = new Point(40, 50);
            rbHigh.Size = new Size(250, 20);
            rbHigh.Checked = true;

            RadioButton rbMedium = new RadioButton();
            rbMedium.Text = "Стандартное качество (192 kbps)";
            rbMedium.Location = new Point(40, 75);
            rbMedium.Size = new Size(250, 20);

            RadioButton rbLow = new RadioButton();
            rbLow.Text = "Экономное качество (128 kbps)";
            rbLow.Location = new Point(40, 100);
            rbLow.Size = new Size(250, 20);

            RadioButton rbCustom = new RadioButton();
            rbCustom.Text = "Пользовательское:";
            rbCustom.Location = new Point(40, 125);
            rbCustom.Size = new Size(120, 20);

            NumericUpDown customBitrate = new NumericUpDown();
            customBitrate.Minimum = 32;
            customBitrate.Maximum = 320;
            customBitrate.Value = 192;
            customBitrate.Increment = 32;
            customBitrate.Location = new Point(165, 125);
            customBitrate.Size = new Size(60, 20);
            customBitrate.Enabled = false;

            rbCustom.CheckedChanged += (s, e) =>
            {
                customBitrate.Enabled = rbCustom.Checked;
            };

            Button btnOk = new Button();
            btnOk.Text = "Сохранить";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(100, 160);
            btnOk.Size = new Size(80, 25);

            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(190, 160);
            btnCancel.Size = new Size(80, 25);

            qualityDialog.Controls.AddRange(new Control[]
            {
        titleLabel, rbHigh, rbMedium, rbLow, rbCustom, customBitrate, btnOk, btnCancel
            });

            qualityDialog.AcceptButton = btnOk;
            qualityDialog.CancelButton = btnCancel;

            if (qualityDialog.ShowDialog() == DialogResult.OK)
            {
                if (rbHigh.Checked) return 320;
                if (rbMedium.Checked) return 192;
                if (rbLow.Checked) return 128;
                if (rbCustom.Checked) return (int)customBitrate.Value;
                return 192;
            }

            return 0;
        }

        private void OfferMp3Alternative(string savePath)
        {
            var result = MessageBox.Show($"Библиотека для записи MP3 не найдена.\n\n" +
                                       $"Выберите действие:\n" +
                                       $"1. Сохранить как WAV (рекомендуется)\n" +
                                       $"2. Открыть папку с WAV файлом для ручной конвертации",
                "MP3 не поддерживается",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string wavPath = Path.ChangeExtension(savePath, ".wav");
                SaveAsWav(wavPath);
            }
            else
            {
                string tempDir = Path.GetTempPath();
                string tempWav = Path.Combine(tempDir, $"temp_export_{Guid.NewGuid():N}.wav");
                SaveAsWav(tempWav);

                System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{tempWav}\"");

                MessageBox.Show($"Временный WAV файл создан:\n{tempWav}\n\n" +
                              $"Вы можете конвертировать его в MP3 с помощью:\n" +
                              $"• Audacity (бесплатно)\n" +
                              $"• Online Convert (онлайн)\n" +
                              $"• Другого аудио редактора",
                    "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SaveAsFlac(string savePath)
        {
            MessageBox.Show($"Сохранение в FLAC формате пока не поддерживается.\n" +
                          $"Файл будет сохранен как WAV.\n\n" +
                          $"Для поддержки FLAC установите библиотеку NAudio.Flac",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

            string wavPath = Path.ChangeExtension(savePath, ".wav");
            SaveAsWav(wavPath);
        }

        private void quickSaveButton_Click(object sender, EventArgs e)
        {
            if (audioFile == null) return;

            string originalDir = Path.GetDirectoryName(currentFilePath);
            if (string.IsNullOrEmpty(originalDir) || !Directory.Exists(originalDir))
            {
                originalDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            string defaultName = GenerateDefaultFileName() + ".wav";
            string defaultPath = Path.Combine(originalDir, defaultName);

            int counter = 1;
            while (File.Exists(defaultPath))
            {
                defaultName = $"{Path.GetFileNameWithoutExtension(GenerateDefaultFileName())}_{counter}.wav";
                defaultPath = Path.Combine(originalDir, defaultName);
                counter++;
            }

            var result = MessageBox.Show($"Сохранить файл как:\n{defaultName}\n\n" +
                                       $"в папку:\n{originalDir}",
                "Быстрое сохранение",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveFileWithProgress(defaultPath);
            }
            else if (result == DialogResult.No)
            {
                uploadButton_Click(sender, e);
            }
        }
    }
  }
