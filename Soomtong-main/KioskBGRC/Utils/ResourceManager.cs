using System;
using System.IO;

namespace KioskBGRC.Utils
{
    public static class ResourceManager
    {
        /// <summary>
        /// 인자값으로 받은 특정 폴더의 경로에서 해당 폴더를 제거합니다.
        /// </summary>
        public static void DeleteDirectory(string filePath)
        {
            if (!Directory.Exists(filePath)) return;
            DirectoryInfo dir = new DirectoryInfo(filePath) { Attributes = FileAttributes.Normal };
            dir.Delete(true);
        }

        /// <summary>
        /// 리소스 폴더의 경로를 로컬 경로로 복사 후 사용합니다.
        /// </summary>
        public static void LoadResource(string sourcePath) => ResourceContext.ResourcePath = InternalCopy(sourcePath);
        /// <summary>
        /// 프로그램 홍보 관련 폴더를 로컬 경로로 복사하여 복사된 폴더를 사용합니다.
        /// </summary>
        public static void LoadProgram(string sourcePath) => ResourceContext.ProgramPath = InternalCopy(sourcePath);

        /// <summary>
        /// 로컬 경로로 폴더를 복사 후 대상 경로를 반환합니다.
        /// </summary>
        public static string InternalCopy(string sourcePath)
        {
            string destPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ResourceContext.APP_FOLDER_NAME, sourcePath);

            DeleteDirectory(destPath);
            CopyDirectory(sourcePath, destPath);

            return destPath;
        }

        /// <summary>
        /// 로컬 경로로 복사한 프로그램 홍보 관련 폴더를 제거합니다.
        /// </summary>
        public static void UnloadProgram(string filePath) => DeleteDirectory(filePath);

        /// <summary>
        /// 폴더를 복사하는 메소드입니다.
        /// </summary>
        public static void CopyDirectory(string sourceFolder, string destFolder)
        {
            if (!Directory.Exists(destFolder))
                Directory.CreateDirectory(destFolder);

            string[] files = Directory.GetFiles(sourceFolder);
            string[] folders = Directory.GetDirectories(sourceFolder);

            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                string dest = Path.Combine(destFolder, name);
                File.Copy(file, dest);
            }

            foreach (string folder in folders)
            {
                string name = Path.GetFileName(folder);
                string dest = Path.Combine(destFolder, name);
                CopyDirectory(folder, dest);
            }
        }

    }
}
