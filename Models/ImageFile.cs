using System.IO;

namespace HeicConverter.Models;

public class ImageFile
{
    public ImageFile(string imageFilePath)
    {
        ImageFilePath = imageFilePath;
    }

    public string ImageFilePath { get; }
    public string Name => Path.GetFileName(ImageFilePath);
}