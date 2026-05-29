using ImageMagick;
using RAP.Core.Abstractions;
using RAP.Core.Enums;

namespace RAP.Core.Services;

public class ImageProcessingService : IImageProcessingService
{
    public IUpscaleStep CreatePipeline(MagickImage sourceImage)
    {
        return new ImageProcessingPipeline(sourceImage);
    }

    private class ImageProcessingPipeline :
        IUpscaleStep, ISmoothingStep, IOutlineCleanupStep, INormalMapStep, IPipelineFinalizer
    {
        private readonly MagickImage _workingImage;
        public ImageProcessingPipeline(MagickImage sourceImage)
        {
            // Clona a imagem para garantir isolamento do arquivo original
            _workingImage = (MagickImage)sourceImage.Clone();
        }

        /// <summary>
        /// Samper Upscale (4x mantendo a pixel art "crisp")
        /// </summary>
        /// <param name="activate"></param>
        /// <returns></returns>
        public ISmoothingStep ApplyUpscale(bool activate)
        {
            if (activate)
            {
                uint newWidth = _workingImage.Width * 4;
                uint newHeight = _workingImage.Height * 4;

                // O filtro "Point" impede a interpolação/borrão, mantendo os pixels brutos (Nearest Neighbor)
                _workingImage.FilterType = FilterType.Point;
                _workingImage.Resize(newWidth, newHeight);
            }
            return this;
        }

        /// <summary>
        /// Smoothing (Suavização seletiva anti-aliasing)
        /// </summary>
        /// <param name="activate"></param>
        /// <returns></returns>
        public IOutlineCleanupStep ApplySmoothing(bool activate)
        {
            if (activate)
            {
                // Desfoque gaussiano muito leve combinado com ajuste de contraste para suavizar quinas
                _workingImage.Blur(0, 0.75);
            }
            return this;
        }

        // 3. Outline Cleanup (Realce e nitidez dos contornos pretos)
        public INormalMapStep ApplyOutlineCleanup(bool activate)
        {
            if (activate)
            {
                // Aplica uma máscara de nitidez para "limpar" artefatos de borda
                _workingImage.Sharpen(0, 1.5);
            }
            return this;
        }

        public IPipelineFinalizer ApplyNormalMap(NormalMapType type)
        {
            if (type == NormalMapType.None) return this;

            switch (type)
            {
                case NormalMapType.SobelEdge:
                    // Converte para escala de cinza e aplica o detector de bordas clássico do ImageMagick
                    _workingImage.ColorSpace = ColorSpace.Gray;
                    _workingImage.Edge(1);
                    break;

                case NormalMapType.BevelEmboss:
                    // Aplica um efeito de sombreamento 3D simulando relevo chanfrado (perfeito para botões de pixel art)
                    _workingImage.Shade(135, 45, Channels.All);
                    break;

                case NormalMapType.PixelArtHeightMap:
                    // Transforma em mapa de elevação com base em canais de cor
                    _workingImage.ColorSpace = ColorSpace.XYZ;
                    break;
            }

            return this;
        }
        public MagickImage Build()
        {
            return _workingImage;
        }
    }
}