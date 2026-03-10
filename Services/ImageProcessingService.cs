using System.Drawing;

namespace MachineVision.Services
{

    public class ImageProcessingService
    {
        public int CalculateBrightness(Bitmap image)
        {
            int total = 0;
            int pixels = 0;

            for (int x = 0; x < image.Width; x++)
            {
                for (int y = 0; y < image.Height; y++)
                {
                    var color = image.GetPixel(x, y);

                    int gray = (color.R + color.G + color.B) / 3;

                    total += gray;
                    pixels++;
                }
            }

            return total / pixels;
        }

        public string Inspect(Bitmap image)
        {
            int brightness = CalculateBrightness(image);

            if (brightness > 100)
                return "PASS";

            return "FAIL";
        }
    }
}
