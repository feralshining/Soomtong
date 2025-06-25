using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;

namespace KioskBGRC.Utils
{
    public class FontHelper
    {
        private readonly List<PrivateFontCollection> fonts = new List<PrivateFontCollection>
        {
            new PrivateFontCollection(),
            new PrivateFontCollection(),
            new PrivateFontCollection(),
            new PrivateFontCollection(),
            new PrivateFontCollection(),
            new PrivateFontCollection()
        };
        public Font SetFont(int fontIndex, int size, FontStyle style)
        {
            string fontName = "";
            try
            {
                switch (fontIndex)
                {
                    case 0:
                        fontName = "Jalnan2TTF.ttf"; break; //여기어때 잘난체
                    case 1:
                        fontName = "PretendardVariable.ttf"; break; //PretendardVariable
                    case 2:
                        fontName = "RondalBold.otf"; break; //RondalBold
                    case 3:
                        fontName = "ONE Mobile Title.ttf"; break; //원스토어 모바일 제목
                    case 4:
                        fontName = "ONE Mobile Regular.ttf"; break; //원스토어 모바일 본문
                    case 5:
                        fontName = "Hakgyoansim Chulseokbu TTF L.ttf"; break; //학교안심 출석부
                }
                fonts[fontIndex].AddFontFile($"{ResourceContext.ResourcePath}\\{fontName}");
                return new Font(fonts[fontIndex].Families[0], size, style);
            }
            catch
            {
                throw new FileNotFoundException($"{fontName} 폰트 파일을 찾을 수 없습니다.");
            }
        }
    }
}
