using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RTRenderFeature : ScriptableRendererFeature
{
    
    [SerializeField] private RTSettings settings;
    [SerializeField] private Shader shader;
    private Material material;
    private RTRenderPass renderPass;
    public override void Create()
    {
        renderPass = new RTRenderPass(material, settings);
    }
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(renderPass);
    }
}
[Serializable]
public class RTSettings
{
    
}