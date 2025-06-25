using System;
using System.Media;
using System.Threading;
using System.Threading.Tasks;

namespace KioskBGRC.Utils
{
    public static class SoundHelper
    {
        /// <summary>
        /// 경고음을 호출하는 메소드입니다.
        /// </summary>
        public static async void PlayWarningSound(int count)
        {
            try
            {
                await Task.Run(() =>
                {
                    for (int i = 0; i < count; i++)
                    {
                        SoundPlayer player = new SoundPlayer(ResourceContext.ResourcePath + "\\" + "warning.wav");
                        player.Play();
                        Thread.Sleep(1000);
                        player.Stop();
                        player.Dispose();
                    }
                });
            }
            catch (Exception ex)
            {
                // Do Nothing 
            }
        }

    }
}
