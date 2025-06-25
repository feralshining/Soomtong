using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KioskBGRC.UI.Components
{
    /// <summary>
    /// 패널이 화면 아래에서 위로 올라오거나, 위에서 아래로 내려가는 애니메이션을 적용하는 클래스입니다.
    /// PPT의 "올라오기" 효과처럼 처음에는 빠르게 올라오고 점점 감속합니다.
    /// </summary>
    public class PanelSlide
    {
        private Panel panel;
        private Timer slideTimer;
        private int targetY;
        private int speed;
        private float easingFactor = 0.2f; // 감속 비율 (값이 낮을수록 더 부드럽게 멈춤)
        private int startY;
        private bool isSlidingUp, isVisible;

        /// <summary>
        /// PanelSlide 인스턴스를 생성합니다.
        /// </summary>
        /// <param name="panel">애니메이션을 적용할 패널</param>
        /// <param name="startY">애니메이션 시작 Y좌표</param>
        /// <param name="targetY">애니메이션 종료 Y좌표</param>
        /// <param name="isSlidingUp">위로 슬라이드(true) 또는 아래로 슬라이드(false) 여부</param>
        /// <param name="isVisible">슬라이드 완료 후 표시할 패널의 visible 값</param>
        public PanelSlide(Panel panel, int startY, int targetY, bool isSlidingUp, bool isVisible)
        {
            this.panel = panel;
            this.startY = startY;
            this.targetY = targetY;
            this.isSlidingUp = isSlidingUp;
            this.isVisible = isVisible;
            if (isSlidingUp)
                this.speed = Math.Abs(startY - targetY) / 10; // 초기 속도 설정
            else
                this.speed = Math.Abs(startY - targetY) / 10; // 초기 속도 설정

            panel.Location = new Point(panel.Left, startY); // 패널을 시작 위치에 배치

            slideTimer = new Timer { Interval = 10 };
            slideTimer.Tick += Slide;
        }

        /// <summary>
        /// 애니메이션을 시작합니다.
        /// </summary>
        public void Start()
        {
            slideTimer.Start();
        }

        /// <summary>
        /// 패널이 점점 감속하면서 올라오거나 내려가는 애니메이션 효과를 적용합니다.
        /// </summary>
        private void Slide(object sender, EventArgs e)
        {
            int distance = 0;
            if (isSlidingUp)
            {
                distance = panel.Top - targetY; // 남은 거리 계산
                if (Math.Abs(distance) <= 2)
                {
                    panel.Top = targetY;
                    slideTimer.Stop();
                    panel.Visible = isVisible;
                    return;
                }
            }
            else
            {
                distance = panel.Top;
                if (Math.Abs(distance) >= targetY)
                {
                    panel.Top = targetY;
                    slideTimer.Stop();
                    panel.Visible = isVisible;
                    return;
                }
            }
            // 남은 거리 비율에 따라 속도 조절
            if (isSlidingUp) speed = (int)(Math.Abs(distance) * easingFactor);
            else speed = (int)(Math.Abs(distance) * easingFactor * 4);
            speed = Math.Max(speed, 1); // 최소 이동 값 보장

            if (isSlidingUp) panel.Top -= speed; // 위로 슬라이드
            else panel.Top += speed; // 아래로 슬라이드          
        }
    }
}
