using Microsoft.ML.OnnxRuntime;

namespace Inkwell.AI.Onnx;

public sealed class OnnxSessionFactory
{
    public InferenceSession Create(string modelPath)
    {
        if (!File.Exists(modelPath))
        {
            throw new FileNotFoundException("ONNX model was not found.", modelPath);
        }

        return new InferenceSession(modelPath);
    }
}
