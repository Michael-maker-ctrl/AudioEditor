using System;
using System.Drawing;
using System.Windows.Forms;

namespace AudioEditor
{
    public partial class WaveformPainter : Control
    {
        private float[] audioData;
        private float currentPosition;
        private Pen waveformPen;
        private Pen positionPen;
        private Brush selectionBrush;

        
        private bool isSelecting = false;
        private float selectionStart = -1;
        private float selectionEnd = -1;
        private Point mouseDownPoint;

        public Color WaveformColor { get; set; } = Color.DarkBlue;
        public Color PositionColor { get; set; } = Color.Red;
        public Color SelectionColor { get; set; } = Color.FromArgb(80, 255, 255, 0);

        
        private float zoom = 1.0f;
        public float Zoom
        {
            get { return zoom; }
            set
            {
                zoom = Math.Max(0.1f, Math.Min(10f, value));
                Invalidate();
            }
        }

        public event Action<float, float> OnSelectionChanged;

        public  WaveformPainter()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint, true);
            DoubleBuffered = true;

            waveformPen = new Pen(WaveformColor, 1);
            positionPen = new Pen(PositionColor, 2);
            selectionBrush = new SolidBrush(SelectionColor);

            this.MouseWheel += WaveformPainter_MouseWheel;
            this.MouseDown += WaveformPainter_MouseDown;
            this.MouseMove += WaveformPainter_MouseMove;
            this.MouseUp += WaveformPainter_MouseUp;
            this.DoubleClick += WaveformPainter_DoubleClick;
        }

        private void WaveformPainter_MouseWheel(object sender, MouseEventArgs e)
        {
            if (audioData != null && audioData.Length > 0)
            {
                if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
                {
                    float zoomFactor = (e.Delta > 0) ? 1.2f : 0.8f;
                    Zoom *= zoomFactor;
                }
            }
        }

        private void WaveformPainter_MouseDown(object sender, MouseEventArgs e)
        {
            if (audioData == null || audioData.Length == 0) return;

            if (e.Button == MouseButtons.Left)
            {
                isSelecting = true;
                mouseDownPoint = e.Location;

                float visibleFraction = 1.0f / Zoom;
                float screenPos = (float)e.X / Width;
                selectionStart = screenPos * visibleFraction;
                selectionEnd = selectionStart;

                Invalidate();
            }
        }

        private void WaveformPainter_MouseMove(object sender, MouseEventArgs e)
        {
            if (audioData == null || audioData.Length == 0) return;

            if (isSelecting && e.Button == MouseButtons.Left)
            {
                float visibleFraction = 1.0f / Zoom;
                float screenPos = (float)e.X / Width;
                selectionEnd = screenPos * visibleFraction;

                Invalidate();
            }
        }

        private void WaveformPainter_MouseUp(object sender, MouseEventArgs e)
        {
            if (audioData == null || audioData.Length == 0) return;

            if (e.Button == MouseButtons.Left && isSelecting)
            {
                isSelecting = false;

                if (selectionStart > selectionEnd)
                {
                    float temp = selectionStart;
                    selectionStart = selectionEnd;
                    selectionEnd = temp;
                }

                selectionStart = Math.Max(0, Math.Min(1, selectionStart));
                selectionEnd = Math.Max(0, Math.Min(1, selectionEnd));

                Invalidate();

                OnSelectionChanged?.Invoke(selectionStart, selectionEnd);
            }
        }

        private void WaveformPainter_DoubleClick(object sender, EventArgs e)
        {
            ClearSelection();
        }

        public void SetSelection(float start, float end)
        {
            if (audioData == null) return;

            selectionStart = Math.Max(0, Math.Min(1, start));
            selectionEnd = Math.Max(0, Math.Min(1, end));

            if (selectionStart > selectionEnd)
            {
                float temp = selectionStart;
                selectionStart = selectionEnd;
                selectionEnd = temp;
            }

            Invalidate();
            OnSelectionChanged?.Invoke(selectionStart, selectionEnd);
        }

        public void ClearSelection()
        {
            selectionStart = -1;
            selectionEnd = -1;
            Invalidate();
            OnSelectionChanged?.Invoke(-1, -1);
        }

        public (float start, float end) GetSelection()
        {
            return (selectionStart, selectionEnd);
        }

        public void SetData(float[] data)
        {
            audioData = data;
            currentPosition = 0;
            ClearSelection();
            Invalidate();
        }

        public void SetPosition(float position)
        {
            if (position < 0) position = 0;
            if (position > 1) position = 1;

            currentPosition = position;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.Clear(BackColor);

            if (audioData == null || audioData.Length == 0)
            {
                using (Font font = new Font("Arial", 12))
                using (Brush brush = new SolidBrush(Color.Gray))
                {
                    string text = "Загрузите аудиофайл";
                    SizeF size = g.MeasureString(text, font);
                    g.DrawString(text, font, brush,
                        (Width - size.Width) / 2,
                        (Height - size.Height) / 2);
                }
                return;
            }

            DrawSelection(g);
            DrawWaveform(g);
            DrawPositionLine(g);
        }

        private void DrawSelection(Graphics g)
        {
            if (selectionStart < 0 || selectionEnd < 0 ||
                Math.Abs(selectionStart - selectionEnd) < 0.001f)
                return;

            float visibleFraction = 1.0f / Zoom;

            if (selectionEnd <= 0 || selectionStart >= visibleFraction)
                return;

            float visibleStart = Math.Max(0, selectionStart);
            float visibleEnd = Math.Min(visibleFraction, selectionEnd);

            float screenStart = (visibleStart / visibleFraction) * Width;
            float screenEnd = (visibleEnd / visibleFraction) * Width;

            if (screenEnd > screenStart)
            {
                g.FillRectangle(selectionBrush,
                    screenStart, 0,
                    screenEnd - screenStart, Height);
            }
        }

        private void DrawWaveform(Graphics g)
        {
            int width = Width;
            int height = Height;
            int centerY = height / 2;

            g.DrawLine(Pens.LightGray, 0, centerY, width, centerY);

            float visibleFraction = 1.0f / Zoom;
            int step = Math.Max(1, (int)(audioData.Length / width));

            for (int x = 0; x < width; x++)
            {
                float xFraction = (float)x / width;
                float dataFraction = xFraction * visibleFraction;

                if (dataFraction > 1) break;

                int dataIndex = (int)(dataFraction * (audioData.Length - 1));
                dataIndex = Math.Min(dataIndex, audioData.Length - 1);

                float amplitude = audioData[dataIndex];
                int lineHeight = (int)(Math.Abs(amplitude) * centerY);

                if (lineHeight > centerY - 2)
                    lineHeight = centerY - 2;

                if (lineHeight > 0)
                {
                    int top = centerY - lineHeight;
                    int bottom = centerY + lineHeight;
                    g.DrawLine(waveformPen, x, top, x, bottom);
                }
            }
        }

        private void DrawPositionLine(Graphics g)
        {
            if (currentPosition > 0 && audioData != null)
            {
                float visibleFraction = 1.0f / Zoom;

                if (currentPosition <= visibleFraction)
                {
                    float screenPosition = currentPosition / visibleFraction;
                    int x = (int)(screenPosition * Width);

                    x = Math.Max(0, Math.Min(Width - 1, x));
                    g.DrawLine(positionPen, x, 0, x, Height);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (waveformPen != null) {
                    waveformPen.Dispose(); 
                    waveformPen = null; 
                }

                if (positionPen != null) {
                    positionPen.Dispose(); 
                    positionPen = null; 
                }

                if (selectionBrush != null) {
                    selectionBrush.Dispose(); 
                    selectionBrush = null; 
                }
            }
            base.Dispose(disposing);
        }

        public new void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }


    }
}