using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Game.Presentation.Rendering
{
    public class OutlineFeature : ScriptableRendererFeature
    {
        [SerializeField] OutlineFeatureSettings settings = new OutlineFeatureSettings();

        // Use this class to pass around settings from the feature to the pass
        [Serializable]
        public class OutlineFeatureSettings
        {
            public LayerMask layerMask;
            public Material outlineMaterial;
            public Material silhouetteMaterial;
        }

        private class RenderSilhouettePass  : ScriptableRenderPass
        {
            private readonly Material _silhouetteMaterial;
            private readonly FilteringSettings _filteringSettings;
            private static readonly int SilhouetteTextureID = Shader.PropertyToID("_OutlineRenderTexture");
            
            public RenderSilhouettePass(LayerMask layerMask, Material silhouetteMaterial)
            {
                _silhouetteMaterial = silhouetteMaterial;
                _filteringSettings = new FilteringSettings(RenderQueueRange.opaque, layerMask);
            }

            // This class stores the data needed by the RenderGraph pass.
            // It is passed as a parameter to the delegate function that executes the RenderGraph pass.
            private class PassData
            {
                public RendererListHandle RendererListHandle;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (_silhouetteMaterial == null) return;

                UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
                UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
                UniversalLightData lightData = frameData.Get<UniversalLightData>();

                TextureDesc textureDesc = new TextureDesc(cameraData.cameraTargetDescriptor.width,
                    cameraData.cameraTargetDescriptor.height)
                {
                    colorFormat = GraphicsFormat.R8G8B8A8_UNorm,
                    clearBuffer = true,
                    clearColor = Color.clear,
                    name = "_OutlineRenderTexture"
                };
                var silhouetteTextureHandle = renderGraph.CreateTexture(textureDesc);
                
                // This adds a raster render pass to the graph, specifying the name and the data type that will be passed to the ExecutePass function.
                using var builder = renderGraph.AddRasterRenderPass<PassData>("Render Silhouette", out var passData);
                var sortingCriteria = cameraData.defaultOpaqueSortFlags;
                var drawingSettings = CreateDrawingSettings(
                    new ShaderTagId("UniversalForward"), 
                    renderingData, 
                    cameraData,
                    lightData,
                    sortingCriteria);
                drawingSettings.overrideMaterial = _silhouetteMaterial;

                var rendererListParams =
                    new RendererListParams(renderingData.cullResults, drawingSettings, _filteringSettings);
                passData.RendererListHandle = renderGraph.CreateRendererList(rendererListParams);
                builder.UseRendererList(passData.RendererListHandle);
                    
                builder.SetRenderAttachment(silhouetteTextureHandle, 0);
                builder.AllowPassCulling(false);
                    
                builder.SetGlobalTextureAfterPass(silhouetteTextureHandle, SilhouetteTextureID);
                    
                builder.SetRenderFunc((PassData data, RasterGraphContext context) =>
                {
                    context.cmd.DrawRendererList(data.RendererListHandle);
                });
            }
        }

        private class DrawOutlinePass : ScriptableRenderPass
        {
            private readonly Material _outlineMaterial;

            public DrawOutlinePass(Material outlineMaterial)
            {
                _outlineMaterial = outlineMaterial;
                requiresIntermediateTexture = true;
            }
            
            private class PassData
            {
                public Material Material;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (_outlineMaterial == null) return;
                
                var resourceData = frameData.Get<UniversalResourceData>();
                var activeColorTexture = resourceData.activeColorTexture;

                using var builder = renderGraph.AddRasterRenderPass<PassData>("Draw Outline", out var passData);
                passData.Material = _outlineMaterial;
                    
                builder.SetRenderAttachment(activeColorTexture, 0);
                builder.AllowPassCulling(false);
                    
                builder.SetRenderFunc((PassData data, RasterGraphContext context) =>
                {
                    Blitter.BlitTexture(context.cmd, new Vector2(1, 1), data.Material, 0);
                });
            }
        }
        
        private RenderSilhouettePass _renderSilhouettePass;
        private DrawOutlinePass _drawOutlinePass;

        public override void Create()
        {
            _renderSilhouettePass = new RenderSilhouettePass(settings.layerMask, settings.silhouetteMaterial)
            {
                renderPassEvent = RenderPassEvent.AfterRenderingOpaques
            };

            _drawOutlinePass = new DrawOutlinePass(settings.outlineMaterial)
            {
                renderPassEvent = RenderPassEvent.AfterRenderingSkybox
            };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (settings.silhouetteMaterial != null && settings.outlineMaterial != null)
            {
                renderer.EnqueuePass(_renderSilhouettePass);
                renderer.EnqueuePass(_drawOutlinePass);
            }
        }
    }
}
