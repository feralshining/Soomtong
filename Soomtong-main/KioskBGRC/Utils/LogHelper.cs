using System;
using System.IO;

namespace KioskBGRC.Utils
{
    public class LogHelper
    {
        private static readonly string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ResourceContext.APP_FOLDER_NAME);
        
        /// <summary>
        /// 로그 파일을 생성합니다. 파일이 이미 존재한다면 줄을 추가합니다.
        /// </summary>
        public void CreateLog(string log)
        {
            if (!Directory.Exists(logDir)) Directory.CreateDirectory(logDir);

            try
            {
                string savepath = $"{logDir}\\Error_log_{DateTime.Now.ToString("d")}.txt";
                File.AppendAllText(savepath, log);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 현재 시간을 반환합니다.
        /// </summary>
        public string GetCurrentTime() => DateTime.Now.ToString("G");

    }
}
