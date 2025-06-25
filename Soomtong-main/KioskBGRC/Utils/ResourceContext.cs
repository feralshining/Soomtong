namespace KioskBGRC.Utils
{
    /// <summary>
    /// 애플리케이션 전역 리소스 및 프로그램 경로를 관리하는 클래스입니다. <br />
    /// 이미지, 사운드, 폰트 등 리소스 폴더와, 프로그램 홍보 관련 폴더 경로를 중앙 집중형으로 제공합니다.
    /// </summary>
    public static class ResourceContext
    {
        public const string APP_FOLDER_NAME = "KioskBGRC";

        private static string resourcePath = "";
        public static string ResourcePath
        {
            get => resourcePath;
            set => resourcePath = value;
        }

        private static string programPath = "";
        public static string ProgramPath
        {
            get => programPath;
            set => programPath = value;
        } 
    }
}
