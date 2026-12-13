
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ClipboardImageViewer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    // =====================================================
    // Main Form
    // =====================================================

    public class MainForm : Form
    {
        private ImageCanvas imageCanvas;

        private Label statusLabel;

        private CheckBox topMostCheckBox;

        private Button refreshButton;
        private Button clearButton;
        private Button fitButton;
        private Button actualButton;
        private Button saveButton;
        private Button fullScreenButton;

        private FlowLayoutPanel toolbar;
        private StatusStrip statusStrip;

        private Image currentImage;

        private bool isFullScreen = false;

        private FormBorderStyle savedBorderStyle;
        private FormWindowState savedWindowState;
        private Rectangle savedBounds;

        private const int WM_CLIPBOARDUPDATE = 0x031D;

        [DllImport("user32.dll")]
        private static extern bool AddClipboardFormatListener(
            IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool RemoveClipboardFormatListener(
            IntPtr hwnd);

        public MainForm()
        {
            InitializeUI();
        }

        // =================================================
        // UI Initialization
        // =================================================

        private void InitializeUI()
        {
            Text = "Clipboard Image Viewer - .NET 10";

            Width = 1100;
            Height = 750;

            MinimumSize = new Size(500, 350);

            StartPosition = FormStartPosition.CenterScreen;

            // 画像表示領域
            imageCanvas = new ImageCanvas
            {
                Dock = DockStyle.Fill
            };

            imageCanvas.ViewChanged += UpdateStatus;

            // ツールバー
            toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 45,
                Padding = new Padding(5),
                WrapContents = false,
                BackColor = Color.FromArgb(235, 235, 235)
            };

            refreshButton = CreateButton("更新");
            fitButton = CreateButton("フィット");
            actualButton = CreateButton("原寸表示");
            saveButton = CreateButton("画像保存");
            clearButton = CreateButton("クリア");
            fullScreenButton = CreateButton("全画面");

            refreshButton.Click += (s, e) => UpdateImage();
            fitButton.Click += (s, e) => imageCanvas.FitImage();
            actualButton.Click += (s, e) => imageCanvas.ActualSize();
            saveButton.Click += (s, e) => SaveImage();
            clearButton.Click += (s, e) => ClearImage();

            fullScreenButton.Click += (s, e) =>
            {
                ToggleFullScreen();
            };

            topMostCheckBox = new CheckBox
            {
                Text = "常に最前面",
                AutoSize = true,
                Margin = new Padding(12, 8, 5, 0)
            };

            topMostCheckBox.CheckedChanged += (s, e) =>
            {
                TopMost = topMostCheckBox.Checked;
            };

            toolbar.Controls.Add(refreshButton);
            toolbar.Controls.Add(fitButton);
            toolbar.Controls.Add(actualButton);
            toolbar.Controls.Add(saveButton);
            toolbar.Controls.Add(clearButton);
            toolbar.Controls.Add(fullScreenButton);
            toolbar.Controls.Add(topMostCheckBox);

            // ステータスバー
            statusStrip = new StatusStrip();

            statusLabel = new Label
            {
                Text = "画像をコピーしてください",
                AutoSize = true
            };

            ToolStripControlHost statusHost =
                new ToolStripControlHost(statusLabel);

            statusStrip.Items.Add(statusHost);

            // コントロール配置
            Controls.Add(imageCanvas);
            Controls.Add(toolbar);
            Controls.Add(statusStrip);

            UpdateButtons();

            FormClosed += (s, e) =>
            {
                RemoveClipboardFormatListener(Handle);
                ClearImage();
            };
        }

        private Button CreateButton(string text)
        {
            return new Button
            {
                Text = text,
                Width = 90,
                Height = 30,
                Margin = new Padding(3, 2, 3, 2)
            };
        }

        // =================================================
        // Clipboard Notification
        // =================================================

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            AddClipboardFormatListener(Handle);

            UpdateImage();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_CLIPBOARDUPDATE)
            {
                UpdateImage();
            }

            base.WndProc(ref m);
        }

        // =================================================
        // Clipboard Image
        // =================================================

        private void UpdateImage()
        {
            try
            {
                if (!Clipboard.ContainsImage())
                {
                    statusLabel.Text =
                        "クリップボードに画像がありません";

                    return;
                }

                using Image clipboardImage = Clipboard.GetImage();

                if (clipboardImage == null)
                    return;

                Bitmap newImage = new Bitmap(clipboardImage);

                Image oldImage = currentImage;

                currentImage = newImage;

                imageCanvas.Image = currentImage;

                imageCanvas.FitImage();

                oldImage?.Dispose();

                statusLabel.Text =
                    $"画像サイズ: {newImage.Width} x {newImage.Height}";

                UpdateButtons();
            }
            catch (ExternalException)
            {
                statusLabel.Text =
                    "クリップボードにアクセスできません";
            }
            catch (Exception ex)
            {
                statusLabel.Text = "エラー: " + ex.Message;
            }
        }

        // =================================================
        // Clear Image
        // =================================================

        private void ClearImage()
        {
            imageCanvas.Image = null;

            currentImage?.Dispose();

            currentImage = null;

            statusLabel.Text = "画像をクリアしました";

            UpdateButtons();
        }

        // =================================================
        // Save Image
        // =================================================

        private void SaveImage()
        {
            if (currentImage == null)
                return;

            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Title = "画像を保存";

            dialog.Filter =
                "PNG画像 (*.png)|*.png|" +
                "JPEG画像 (*.jpg)|*.jpg|" +
                "BMP画像 (*.bmp)|*.bmp";

            dialog.FileName = "ClipboardImage.png";

            dialog.FilterIndex = 1;

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                string ext =
                    Path.GetExtension(dialog.FileName)
                    .ToLowerInvariant();

                ImageFormat format = ext switch
                {
                    ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                    ".bmp" => ImageFormat.Bmp,
                    _ => ImageFormat.Png
                };

                if (format == ImageFormat.Jpeg)
                {
                    using Bitmap bitmap = new Bitmap(
                        currentImage.Width,
                        currentImage.Height,
                        PixelFormat.Format24bppRgb);

                    using (Graphics g = Graphics.FromImage(bitmap))
                    {
                        g.Clear(Color.White);

                        g.DrawImage(currentImage, 0, 0);
                    }

                    bitmap.Save(dialog.FileName, format);
                }
                else
                {
                    currentImage.Save(dialog.FileName, format);
                }

                statusLabel.Text =
                    "保存しました: " + dialog.FileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "画像保存エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =================================================
        // Button State
        // =================================================

        private void UpdateButtons()
        {
            bool hasImage = currentImage != null;

            fitButton.Enabled = hasImage;
            actualButton.Enabled = hasImage;
            saveButton.Enabled = hasImage;
            clearButton.Enabled = hasImage;
        }

        // =================================================
        // Status
        // =================================================

        private void UpdateStatus()
        {
            if (currentImage == null)
                return;

            statusLabel.Text =
                $"画像: {currentImage.Width} x {currentImage.Height}  " +
                $"ズーム: {imageCanvas.ZoomPercent:F1}%";
        }

        // =================================================
        // Full Screen
        // =================================================

        private void ToggleFullScreen()
        {
            if (isFullScreen)
            {
                ExitFullScreen();
            }
            else
            {
                EnterFullScreen();
            }
        }

        private void EnterFullScreen()
        {
            if (isFullScreen)
                return;

            savedBorderStyle = FormBorderStyle;

            savedWindowState = WindowState;

            savedBounds = Bounds;

            WindowState = FormWindowState.Normal;

            Screen screen = Screen.FromControl(this);

            FormBorderStyle = FormBorderStyle.None;

            Bounds = screen.Bounds;

            toolbar.Visible = false;

            statusStrip.Visible = false;

            isFullScreen = true;

            imageCanvas.Focus();

            imageCanvas.Invalidate();
        }

        private void ExitFullScreen()
        {
            if (!isFullScreen)
                return;

            WindowState = FormWindowState.Normal;

            FormBorderStyle = savedBorderStyle;

            Bounds = savedBounds;

            WindowState = savedWindowState;

            toolbar.Visible = true;

            statusStrip.Visible = true;

            isFullScreen = false;

            imageCanvas.Focus();

            imageCanvas.Invalidate();
        }

        // =================================================
        // Keyboard
        // =================================================

        protected override bool ProcessCmdKey(
            ref Message msg,
            Keys keyData)
        {
            if (keyData == Keys.F11)
            {
                ToggleFullScreen();

                return true;
            }

            if (keyData == Keys.Escape && isFullScreen)
            {
                ExitFullScreen();

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    // =====================================================
    // Image Canvas
    // =====================================================

    public class ImageCanvas : Control
    {
        private Image currentImage;

        private float zoomFactor = 1.0f;

        private float panX = 0;

        private float panY = 0;

        private bool autoFit = true;

        private bool dragging = false;

        private Point lastMousePosition;

        public event Action ViewChanged;

        public Image Image
        {
            get => currentImage;

            set
            {
                currentImage = value;

                zoomFactor = 1.0f;

                panX = 0;

                panY = 0;

                autoFit = true;

                Invalidate();

                ViewChanged?.Invoke();
            }
        }

        public float ZoomPercent
        {
            get
            {
                return GetScale() * 100.0f;
            }
        }

        public ImageCanvas()
        {
            DoubleBuffered = true;

            BackColor = Color.FromArgb(40, 40, 40);

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            TabStop = true;
        }

        // =================================================
        // Scale
        // =================================================

        private float GetFitScale()
        {
            if (currentImage == null)
                return 1.0f;

            if (ClientSize.Width <= 0 ||
                ClientSize.Height <= 0)
                return 1.0f;

            float scaleX =
                (float)ClientSize.Width / currentImage.Width;

            float scaleY =
                (float)ClientSize.Height / currentImage.Height;

            return Math.Min(scaleX, scaleY);
        }

        private float GetScale()
        {
            return GetFitScale() * zoomFactor;
        }

        // =================================================
        // Image Rectangle
        // =================================================

        private RectangleF GetImageRectangle()
        {
            if (currentImage == null)
                return RectangleF.Empty;

            float scale = GetScale();

            float width = currentImage.Width * scale;

            float height = currentImage.Height * scale;

            float x =
                (ClientSize.Width - width) / 2 + panX;

            float y =
                (ClientSize.Height - height) / 2 + panY;

            return new RectangleF(x, y, width, height);
        }

        // =================================================
        // Drawing
        // =================================================

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.Clear(BackColor);

            if (currentImage == null)
            {
                TextRenderer.DrawText(
                    g,
                    "クリップボードに画像をコピーしてください",
                    Font,
                    ClientRectangle,
                    Color.White,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter);

                return;
            }

            RectangleF rect = GetImageRectangle();

            GraphicsState state = g.Save();

            g.SetClip(ClientRectangle);

            g.InterpolationMode =
                InterpolationMode.HighQualityBicubic;

            g.PixelOffsetMode =
                PixelOffsetMode.HighQuality;

            g.CompositingQuality =
                CompositingQuality.HighQuality;

            g.DrawImage(currentImage, rect);

            g.Restore(state);
        }

        // =================================================
        // Zoom
        // =================================================

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            if (currentImage == null)
                return;

            float oldScale = GetScale();

            float factor =
                e.Delta > 0 ? 1.2f : 1.0f / 1.2f;

            float newZoom = Math.Clamp(
                zoomFactor * factor,
                0.01f,
                100.0f);

            if (newZoom == zoomFactor)
                return;

            RectangleF oldRect = GetImageRectangle();

            float imageX = (e.X - oldRect.X) / oldScale;

            float imageY = (e.Y - oldRect.Y) / oldScale;

            autoFit = false;

            zoomFactor = newZoom;

            float newScale = GetScale();

            float newWidth = currentImage.Width * newScale;

            float newHeight = currentImage.Height * newScale;

            float centerX =
                (ClientSize.Width - newWidth) / 2;

            float centerY =
                (ClientSize.Height - newHeight) / 2;

            panX = e.X - imageX * newScale - centerX;

            panY = e.Y - imageY * newScale - centerY;

            Invalidate();

            ViewChanged?.Invoke();
        }

        // =================================================
        // Pan Start
        // =================================================

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (currentImage == null)
                return;

            if (e.Button == MouseButtons.Left)
            {
                dragging = true;

                lastMousePosition = e.Location;

                Capture = true;

                Cursor = Cursors.Hand;
            }
        }

        // =================================================
        // Pan Move
        // =================================================

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (!dragging)
                return;

            int dx = e.X - lastMousePosition.X;

            int dy = e.Y - lastMousePosition.Y;

            panX += dx;

            panY += dy;

            lastMousePosition = e.Location;

            autoFit = false;

            Invalidate();

            ViewChanged?.Invoke();
        }

        // =================================================
        // Pan End
        // =================================================

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                dragging = false;

                Capture = false;

                Cursor = Cursors.Default;
            }
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);

            if (!Capture)
            {
                dragging = false;

                Cursor = Cursors.Default;
            }
        }

        // =================================================
        // Actual Size
        // =================================================

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);

            ActualSize();
        }

        public void ActualSize()
        {
            if (currentImage == null)
                return;

            float fitScale = GetFitScale();

            if (fitScale <= 0)
                return;

            zoomFactor = 1.0f / fitScale;

            panX = 0;

            panY = 0;

            autoFit = false;

            Invalidate();

            ViewChanged?.Invoke();
        }

        // =================================================
        // Fit
        // =================================================

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (autoFit)
            {
                Invalidate();

                ViewChanged?.Invoke();
            }
        }

        public void FitImage()
        {
            if (currentImage == null)
                return;

            zoomFactor = 1.0f;

            panX = 0;

            panY = 0;

            autoFit = true;

            Invalidate();

            ViewChanged?.Invoke();
        }
    }
}
