using Inkwell.Core.Interfaces;

namespace Inkwell.AI.Onnx;

public sealed class OnnxInferenceService : IImageModel
{
    public Task<ImageMask> CreateMaskAsync(ImageInput input, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("The ONNX model must be registered and loaded before inference.");
    }

    public Task<byte[]> RemoveObjectsAsync(ImageInput input, ImageMask mask, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("The ONNX model must be registered and loaded before inference.");
    }
}
