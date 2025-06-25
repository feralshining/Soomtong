using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Media3D;

namespace KioskBGRC.UI.Components
{
    /// <summary>
    /// 두 개의 이미지를 블렌딩하여 부드럽게 전환하는 패널 클래스입니다.
    /// </summary>
    public class BlendPanel : Panel
    {
        private Image image1;
        private Image image2;
        private float blendFactor;

        /// <summary>
        /// 첫 번째 이미지 (배경 역할)
        /// </summary>
        public Image Image1
        {
            get => image1;
            set { image1 = value; Invalidate(); }
        }

        /// <summary>
        /// 두 번째 이미지 (블렌딩 효과 적용 대상)
        /// </summary>
        public Image Image2
        {
            get => image2;
            set { image2 = value; Invalidate(); }
        }

        /// <summary>
        /// 블렌딩 강도 (0 = 첫 번째 이미지만 보임, 1 = 두 번째 이미지만 보임)
        /// </summary>
        public float Blend
        {
            get => blendFactor;
            set { blendFactor = Math.Max(0, Math.Min(1, value)); Invalidate(); }
        }

        /// <summary>
        /// 블렌딩 효과를 적용하는 패널 생성자 (더블 버퍼링 활성화)
        /// </summary>
        public BlendPanel()
        {
            DoubleBuffered = true;
        }

        /// <summary>
        /// 패널을 다시 그릴 때 블렌딩된 이미지를 적용합니다.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (image1 == null || image2 == null) return;

            using (ImageAttributes attributes = new ImageAttributes())
            {
                // 첫 번째 이미지(배경) 그리기
                e.Graphics.DrawImage(image1, new Rectangle(0, 0, Width, Height));

                // 두 번째 이미지(블렌딩 효과 적용)
                ColorMatrix cm = new ColorMatrix { Matrix33 = blendFactor }; // Alpha 블렌딩
                attributes.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                e.Graphics.DrawImage(image2, new Rectangle(0, 0, Width, Height),
                                     0, 0, image2.Width, image2.Height, GraphicsUnit.Pixel, attributes);
            }
        }
    }

    /// <summary>
    /// 여러 이미지를 슬라이드쇼 형태로 자동 전환하는 클래스입니다.
    /// </summary>
    public class ImageSlideShow
    {
        private int count = 0;
        private readonly Bitmap[] pictures;
        private readonly Timer timer;
        private readonly BlendPanel blendPanel;

        public event Action<int> OnImageChanged; // 현재 이미지 인덱스 변경 이벤트

        /// <summary>
        /// 이미지 슬라이드쇼를 초기화합니다.
        /// </summary>
        /// <param name="images">전환할 이미지 배열</param>
        /// <param name="panel">이미지를 표시할 BlendPanel</param>
        /// <param name="interval">이미지 전환 간격(ms)</param>
        public ImageSlideShow(Bitmap[] images, BlendPanel panel, int interval)
        {
            pictures = images;
            blendPanel = panel;

            timer = new Timer { Interval = interval };
            timer.Tick += UpdateImage;
        }

        /// <summary>
        /// 슬라이드쇼를 시작합니다.
        /// </summary>
        public void Start()
        {
            if (pictures.Length < 2) return;

            count = 0;
            blendPanel.Image1 = pictures[count];
            blendPanel.Image2 = pictures[++count];
            blendPanel.Blend = 1.0f;  // 즉시 변경
            timer.Start();
        }

        /// <summary>
        /// 이미지 전환을 수행하며 블렌딩 효과를 적용합니다.
        /// </summary>
        private void UpdateImage(object sender, EventArgs e)
        {
            count = (count + 1) % pictures.Length;
            blendPanel.Image1 = blendPanel.Image2;
            blendPanel.Image2 = pictures[count];
            blendPanel.Blend = 0.0f;

            // 🔹 현재 블렌딩된 이미지 인덱스 이벤트 호출
            OnImageChanged?.Invoke(count);

            // 블렌딩 효과를 부드럽게 적용하는 보조 타이머 실행
            Timer blendTimer = new Timer { Interval = 50 }; // 블렌딩 속도 조절
            blendTimer.Tick += (s, args) =>
            {
                if (blendPanel.Blend < 1.0f)
                {
                    blendPanel.Blend += 0.06f; // 블렌딩 증가율
                    blendPanel.Invalidate();
                }
                else
                {
                    blendTimer.Stop();
                    blendTimer.Dispose();
                }
            };
            blendPanel.BackgroundImage = blendPanel.Image2;
            blendTimer.Start();
        }

        /// <summary>
        /// 슬라이드쇼를 중지하고 리소스를 해제합니다.
        /// </summary>
        public void DisposeImage()
        {
            timer.Dispose();
            blendPanel.Dispose();
        }
    }
}
