using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Libwebp.Net;
using Libwebp.Standard;
using PhotoSauce.MagicScaler;
using PhotoSauce.NativeCodecs.Libwebp;
using System.IO;
using MagickFormat = ImageMagick.MagickFormat;
using MagickImage = ImageMagick.MagickImage;

public class ImageConversionBenchmark
{
    private readonly byte[] inputJpegBytes;

    public ImageConversionBenchmark()
    {
        // Загружаем тестовое изображение в память
        inputJpegBytes = File.ReadAllBytes("C:\\Users\\administrator\\source\\repos\\ImageCompressionBenchmark\\bin\\Release\\net9.0\\photorealistic-view-owl-bird-night.jpg");
    }


    //[GlobalSetup]
    //public void GlobalSetup()
    //{
    //    // Выполнится в процессе-воркере перед измерениями
    //    CodecManager.Configure(codecs =>
    //    {
    //        // codecs.UseLibjpeg();
    //        codecs.UseLibwebp();
    //    });
    //}

    //[Benchmark]
    //public byte[] ConvertWithMagickNet()
    //{
    //    using (var image = new MagickImage(inputJpegBytes))
    //    {
    //        image.Format = MagickFormat.WebP;
    //        image.Quality = 75;
    //        return image.ToByteArray();
    //    }
    //}

    [Benchmark]
    public byte[] ConvertWithMagicScaler()
    {
        using (var inputStream = new MemoryStream(inputJpegBytes))
        using (var outputStream = new MemoryStream())
        {
            var settings = new ProcessImageSettings();
          
             settings.EncoderOptions = new JpegEncoderOptions
             {
                 Quality = 75,
             };
            settings.TrySetEncoderFormat(ImageMimeTypes.Webp);
            
            MagicImageProcessor.ProcessImage(inputStream, outputStream, settings);
            return outputStream.ToArray();
        }
    }

    [Benchmark]
    public byte[] ConvertToWebpOptimized()
    {
        using var inputStream = new MemoryStream(inputJpegBytes);

        var config = new WebpConfigurationBuilder()
                        .Output("dummy.webp")
                        .QualityFactor(75) // Приведено к тому же качеству что и MagicScaler
                        .Build();

        var encoder = new WebpEncoder(config);

        // Используем синхронную версию если доступна, или правильный асинхронный вызов
        using var webpStream = encoder.EncodeAsync(inputStream, "test.webp").Result;

        // Простое и эффективное чтение
        webpStream.Position = 0;
        return StreamToArray(webpStream); // Если ToArray() доступен
    }

    // Альтернатива если ToArray() недоступен
    private static byte[] StreamToArray(Stream stream)
    {
        if (stream is MemoryStream ms)
            return ms.ToArray();

        using var memoryStream = new MemoryStream();
        stream.CopyTo(memoryStream);
        return memoryStream.ToArray();
    }


}

class Program
{
    static void Main(string[] args)
    {
       // CodecManager.Configure(c => c.UseLibwebp());
        var summary = BenchmarkRunner.Run<ImageConversionBenchmark>();
    }
}