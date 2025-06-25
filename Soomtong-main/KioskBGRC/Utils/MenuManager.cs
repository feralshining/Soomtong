using System.Threading;
using System.Windows.Forms;

namespace KioskBGRC.Utils
{
    /// <summary>
    /// 특수 목적의 창 실행을 제어하는 관리자 역할을 수행합니다. <br />
    /// 이미 열려 있는 창을 중복 실행하지 않으며,
    /// 필요한 경우 새 인스턴스를 생성 후 최상단으로 표시합니다. <br />
    /// 세부 화면 구성은 UIHelper 등 별도 모듈에서 담당합니다.
    /// </summary>

    public static class MenuManager
    {
        /// <summary>
        /// 설정 창을 여는 메소드입니다.
        /// </summary>
        public static void OpenSettingMenu()
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is SettingMenu)
                {
                    if (openForm.InvokeRequired)
                    {
                        openForm.Invoke(new MethodInvoker(() =>
                        {
                            openForm.Show();
                            openForm.BringToFront();
                        }));
                    }
                    else
                    {
                        openForm.Show();
                        openForm.BringToFront();
                    }
                    return;
                }
            }
            SettingMenu form_setting = new SettingMenu();
            try
            {
                UIHelper.ConfigureSettingMenu(form_setting);
                Thread th = new Thread((ThreadStart)delegate { UIHelper.FormShow(form_setting); Application.Run(); });
                th.SetApartmentState(ApartmentState.STA);
                th.Start();
            }
            catch
            {
                //폰트 못 찾아서 예외 발생하면 그냥 실행시키셈.
                form_setting.Update();

                Thread th = new Thread((ThreadStart)delegate { UIHelper.FormShow(form_setting); Application.Run(); });
                th.SetApartmentState(ApartmentState.STA);
                th.Start();
            }
        }
    }
}
