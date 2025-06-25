using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace KioskBGRC.UI.Components
{
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 20;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = this.ClientRectangle;
            using (GraphicsPath path = RoundedRect(rect, CornerRadius))
            {
                this.Region = new Region(path);
                if (this.BackgroundImage != null)
                {
                    using (Image processedImage = CreateNonIndexedImageFromBitmap(this.BackgroundImage as Bitmap))
                    {
                        using (TextureBrush brush = new TextureBrush(processedImage))
                        {
                            g.FillPath(brush, path);
                        }
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillPath(brush, path);
                    }
                }
            }
        }

        private Image CreateNonIndexedImageFromBitmap(Bitmap bitmap)
        {
            if (bitmap == null)
                return null;

            Bitmap nonIndexedImage = new Bitmap(this.Width, this.Height, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(nonIndexedImage))
            {
                g.DrawImage(bitmap, 0, 0, this.Width, this.Height);
            }

            return nonIndexedImage;
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            float r = radius;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, r, r, 180, 90);
            path.AddArc(bounds.Right - r, bounds.Top, r, r, 270, 90);
            path.AddArc(bounds.Right - r, bounds.Bottom - r, r, r, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - r, r, r, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
    public class RoundedTopPanel : Panel
    {
        public int CornerRadius { get; set; } = 20;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = this.ClientRectangle;
            using (GraphicsPath path = RoundedRectTop(rect, CornerRadius))
            {
                this.Region = new Region(path);

                // Clip to the rounded path
                g.SetClip(path);

                // Draw the background image
                if (this.BackgroundImage != null)
                {
                    DrawImageStretched(g, this.BackgroundImage, rect);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillPath(brush, path);
                    }
                }

                // Reset clipping
                g.ResetClip();
            }
        }

        private void DrawImageStretched(Graphics g, Image image, Rectangle bounds)
        {
            // Calculate the aspect ratio of the image
            float aspectRatio = (float)image.Width / image.Height;

            // Calculate the bounds to maintain aspect ratio and fit within the panel
            int width = bounds.Width;
            int height = (int)(width / aspectRatio);

            if (height > bounds.Height)
            {
                height = bounds.Height;
                width = (int)(height * aspectRatio);
            }

            int x = (bounds.Width - width) / 2;
            int y = (bounds.Height - height) / 2;

            g.DrawImage(image, new Rectangle(x, y, width, height));
        }

        private GraphicsPath RoundedRectTop(Rectangle bounds, int radius)
        {
            float r = radius;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, r, r, 180, 90); // 좌측 상단
            path.AddArc(bounds.Right - r, bounds.Top, r, r, 270, 90); // 우측 상단
            path.AddLine(bounds.Right, bounds.Top + r, bounds.Right, bounds.Bottom); // 우측 세로
            path.AddLine(bounds.Right, bounds.Bottom, bounds.Left, bounds.Bottom); // 하단 직선
            path.AddLine(bounds.Left, bounds.Bottom, bounds.Left, bounds.Top + r); // 좌측 세로
            path.CloseFigure();
            return path;
        }
    }
    public class RoundedBottomPanel : Panel
    {
        public int CornerRadius { get; set; } = 20;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = this.ClientRectangle;
            using (GraphicsPath path = RoundedRectBottom(rect, CornerRadius))
            {
                this.Region = new Region(path);
                if (this.BackgroundImage != null)
                {
                    using (Image processedImage = CreateNonIndexedImageFromBitmap(this.BackgroundImage as Bitmap))
                    {
                        using (TextureBrush brush = new TextureBrush(processedImage))
                        {
                            g.FillPath(brush, path);
                        }
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(this.BackColor))
                    {
                        g.FillPath(brush, path);
                    }
                }
            }
        }

        private Image CreateNonIndexedImageFromBitmap(Bitmap bitmap)
        {
            if (bitmap == null)
                return null;

            Bitmap nonIndexedImage = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(nonIndexedImage))
            {
                g.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
            }

            return nonIndexedImage;
        }
        private GraphicsPath RoundedRectBottom(Rectangle bounds, int radius)
        {
            float r = radius;
            GraphicsPath path = new GraphicsPath();
            path.AddLine(bounds.Left, bounds.Top, bounds.Right, bounds.Top); // 상단 직선
            path.AddLine(bounds.Right, bounds.Top, bounds.Right, bounds.Bottom - r); // 우측 세로
            path.AddArc(bounds.Right - r, bounds.Bottom - r, r, r, 0, 90); // 우측 하단
            path.AddArc(bounds.Left, bounds.Bottom - r, r, r, 90, 90); // 좌측 하단
            path.CloseFigure();
            return path;
        }
    }
}
