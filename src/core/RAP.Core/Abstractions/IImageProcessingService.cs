using ImageMagick;
using RAP.Core.Enums;

namespace RAP.Core.Abstractions;

public interface IImageProcessingService
{
    IUpscaleStep CreatePipeline(MagickImage sourceImage);
}

public interface IUpscaleStep
{
    ISmoothingStep ApplyUpscale(bool activate);
}

public interface ISmoothingStep
{
    IOutlineCleanupStep ApplySmoothing(bool activate);
}

public interface IOutlineCleanupStep
{
    INormalMapStep ApplyOutlineCleanup(bool activate);
}

public interface INormalMapStep
{
    IPipelineFinalizer ApplyNormalMap(NormalMapType type);
}

public interface IPipelineFinalizer
{
    MagickImage Build();
}