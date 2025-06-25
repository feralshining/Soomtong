using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;

namespace KioskBGRC.Utils
{
    public class ImageHelper
    {
        // 캐시를 위한 딕셔너리 선언 (경로 -> 이미지)
        private static readonly Dictionary<string, Image> imageCache = new Dictionary<string, Image>();

        /// <summary>
        /// 경로에 존재하는 이미지 파일을 읽어서 exif 정보를 확인 후, <br />
        /// 회전 정보가 존재한다면 정방향으로 되돌린 image 객체로 반환합니다.
        /// </summary>
        /// <param name="path">Stream으로 읽을 이미지 파일의 경로</param>
        /// <returns></returns>
        public Image AutoOrientation(string path)
        {
            const int EXIF_ORIENTATION = 0x0112; // 274
            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image img = Image.FromStream(stream, true, false)) // EXIF 데이터 유지
                {
                    // EXIF Orientation 정보 확인
                    if (img.PropertyIdList.Contains(EXIF_ORIENTATION))
                    {
                        var orientationProperty = img.GetPropertyItem(EXIF_ORIENTATION);
                        int orientation = orientationProperty.Value[0];

                        // Orientation에 따라 이미지 회전
                        switch (orientation)
                        {
                            case 2: img.RotateFlip(RotateFlipType.RotateNoneFlipX); break;
                            case 3: img.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                            case 4: img.RotateFlip(RotateFlipType.Rotate180FlipX); break;
                            case 5: img.RotateFlip(RotateFlipType.Rotate90FlipX); break;
                            case 6: img.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                            case 7: img.RotateFlip(RotateFlipType.Rotate270FlipX); break;
                            case 8: img.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
                        }
                    }

                    // 회전 적용된 이미지를 새 Bitmap으로 변환하여 반환
                    return new Bitmap(img);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// 경로에 맞는 이미지를 반환합니다. <br />
        /// 캐싱된 이미지가 있을 경우, 캐싱된 이미지를 반환합니다.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public Image FastLoadIMG(string path)
        {
            if (imageCache.TryGetValue(path, out Image cachedImage))
            {
                return cachedImage;
            }

            Image image = AutoOrientation(path); // EXIF 회전 적용된 이미지 반환

            imageCache[path] = image;  // 새로운 이미지 캐싱
            return image;
        }

        /// <summary>
        /// 지정된 크기에 맞게 이미지를 자동으로 리사이징해서 반환합니다. (보간 모드 => 고품질로 설정)
        /// </summary>
        /// <param name="image">원본 이미지</param>
        /// <param name="width">리사이징할 너비</param>
        /// <param name="height">리사이징할 높이</param>
        /// <param name="keepAspectRatio">비율 유지 여부</param>
        /// <returns>리사이징된 이미지</returns>
        public Image ResizeImage(Image image, int width, int height, bool keepAspectRatio = true)
        {
            if (image == null || image.Width == 0 || image.Height == 0)
                throw new ArgumentException("잘못된 이미지 입력");

            int targetWidth = width;
            int targetHeight = height;

            if (keepAspectRatio)
            {
                double ratio = Math.Min((double)width / image.Width, (double)height / image.Height);
                targetWidth = (int)(image.Width * ratio);
                targetHeight = (int)(image.Height * ratio);
            }

            // 비트맵으로 크기 조정
            Bitmap resizedImage = new Bitmap(targetWidth, targetHeight);

            using (Graphics g = Graphics.FromImage(resizedImage))
            {
                g.CompositingQuality = CompositingQuality.HighSpeed;
                g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic; // 이미지 크기 조정 시 부드럽게 보정
                //g.CompositingQuality = CompositingQuality.HighQuality; // 이미지 합성 품질을 높여 계단 현상 줄이기
                g.SmoothingMode = SmoothingMode.AntiAlias; // 곡선 및 경계선을 부드럽게 처리
                g.DrawImage(image, 0, 0, targetWidth, targetHeight);
            }

            return resizedImage;
        }
    }
}
