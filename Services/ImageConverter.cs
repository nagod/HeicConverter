using System;
using System.Threading;
using System.Threading.Tasks;
using HeicConverter.Models;
using ImageMagick;

namespace HeicConverter.Services;

public class ImageConverter : IImageConverter
{
    public async Task<ConversionResult> ConvertAsync(
        string inputPath,
        string outputPath,
        ImageOutputFormat format,
        int quality = 90,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                using MagickImage image = new(inputPath);

                switch (format)
                {
                    case ImageOutputFormat.Jpeg:
                        image.Format = MagickFormat.Jpeg;
                        image.Quality = (uint)Math.Clamp(quality, 1, 100);
                        break;

                    case ImageOutputFormat.Png:
                        image.Format = MagickFormat.Png;
                        break;

                    default:
                        throw new NotSupportedException(
                            "Unsupported output format.");
                }

                cancellationToken.ThrowIfCancellationRequested();

                image.Write(outputPath);

                return new ConversionResult
                {
                    Success = true,
                    OutputPath = outputPath
                };
            }, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new ConversionResult
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }
}