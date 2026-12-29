using System.Threading;
using System.Threading.Tasks;
using HeicConverter.Models;

namespace HeicConverter.Services;

public interface IImageConverter
{
    Task<ConversionResult> ConvertAsync(string imagePath,
        string outputPath,
        ImageOutputFormat foramt,
        int quality = 90,
        CancellationToken cancellationToken = default);
}

public enum ImageOutputFormat
{
    Jpeg,
    Png
}