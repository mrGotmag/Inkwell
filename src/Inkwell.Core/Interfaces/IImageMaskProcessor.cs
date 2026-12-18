namespace Inkwell.Core.Interfaces;

public interface IImageMaskProcessor
{
    byte[] Apply(ImageInput input, ImageMask mask);
}
