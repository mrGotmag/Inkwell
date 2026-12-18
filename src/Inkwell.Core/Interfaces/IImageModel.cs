namespace Inkwell.Core.Interfaces;

public sealed record ImageInput(byte[] Content, int Width, int Height);
public sealed record ImageMask(byte[] Pixels, int Width, int Height);

public interface IImageModel
{
    Task<ImageMask> CreateMaskAsync(ImageInput input, CancellationToken cancellationToken = default);
    Task<byte[]> RemoveObjectsAsync(ImageInput input, ImageMask mask, CancellationToken cancellationToken = default);
}
