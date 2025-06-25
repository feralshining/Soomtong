using System.Drawing;
using System.Windows.Forms;

namespace KioskBGRC.Utils
{
    public static class UIHelper
    {
        private static FontHelper _fontHelper = new FontHelper();

        /// <summary>
        /// 설정한 라벨 값을 반환합니다.
        /// </summary>
        public static Label SetMessage(int fontIndex, int size, FontStyle style, string text, int x, int y)
        {
            Label msg = new Label();
            msg.Font = _fontHelper.SetFont(fontIndex, size, style);
            msg.Text = text;
            msg.AutoSize = true;
            msg.Location = new Point(x, y);

            return msg;
        }

        /// <summary>
        /// 입력받은 Form을 업데이트하고 창 우선 순위에서 최상위로 설정해서 보여줍니다.
        /// </summary>
        public static void FormShow(Form form)
        {
            form.TopMost = true;
            form.WindowState = FormWindowState.Normal;
            form.Show();
            form.Update();
            form.BringToFront();
            form.Activate();
        }

        /// <summary>
        /// 설정 창 폼을 세팅하는 UI 메소드입니다.
        /// 각 폰트의 위치와 크기는 하드코딩 되어있습니다. <br />
        /// 정적인 상태이므로, 해상도 변경 시 동적 할당 또는 좌표 값 재설정이 필요합니다.
        /// </summary>
        public static void ConfigureSettingMenu(SettingMenu form)
        {
            form.label_title.Font = _fontHelper.SetFont(0, 22, FontStyle.Regular);
            #region "[     키오스크 설정     ]"
            form.groupBox7.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            //리소스 폴더 설정
            form.groupBox1.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.txt_resource_path.Font = _fontHelper.SetFont(0, 8, FontStyle.Regular);
            form.btn_resrc.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_resrc.IconSize = 30;

            //메인 배너 설정
            form.groupBox9.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.txt_bannerMain.Font = _fontHelper.SetFont(0, 8, FontStyle.Regular);
            form.btn_bannerMain.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_bannerMain.IconSize = 30;

            //프로그램 홍보 폴더 설정
            form.groupBox2.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.txt_programPath.Font = _fontHelper.SetFont(0, 8, FontStyle.Regular);
            form.btn_program.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_program.IconSize = 30;

            //시리얼 포트 설정
            form.groupBox8.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.label_qr_1.Font = _fontHelper.SetFont(0, 8, FontStyle.Regular);
            form.serialportCB.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            #endregion
            #region "[     무료급식사업 설정     ]"
            form.groupBox6.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            //명단 위치 설정
            form.groupBox4.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.txt_listfile_path.Font = _fontHelper.SetFont(0, 8, FontStyle.Regular);
            form.btn_file.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_file.IconSize = 30;

            //체크 시간 설정
            form.groupBox5.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.label_chk_1.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.label_chk_2.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.timePicker1.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.timePicker2.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);

            //일일 식사내역 저장 경로 설정
            form.groupBox3.Font = _fontHelper.SetFont(0, 9, FontStyle.Regular);
            form.txt_dailylogPath.Font = _fontHelper.SetFont(0, 8, FontStyle.Regular);
            form.btn_savedailydir.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_savedailydir.IconSize = 30;
            #endregion
            #region "[     기본 설정     ]"
            //에러 디버그 폴더 확인
            form.btn_debug.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_debug.IconSize = 30;

            //인터넷 연결 상태 확인
            form.btn_network.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_network.IconSize = 30;

            //프로그램 종료
            form.btn_exit.Font = _fontHelper.SetFont(0, 10, FontStyle.Regular);
            form.btn_exit.IconSize = 30;
            #endregion
            form.Update();
        }
    }
}
