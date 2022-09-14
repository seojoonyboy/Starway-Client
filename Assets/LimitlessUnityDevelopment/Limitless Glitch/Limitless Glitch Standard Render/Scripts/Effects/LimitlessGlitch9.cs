using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch9Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch9", false)]
public sealed class LimitlessGlitch9 : PostProcessEffectSettings
{
    [Range(0f, 1f), Tooltip("Fade value.")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Range(0f, 1f), Tooltip("Fade value.")]
    public FloatParameter randAmount = new FloatParameter { value = 0.9f };
    [Range(0f, 10f), Tooltip("Fade value.")]
    public FloatParameter size = new FloatParameter { value = 0.1f };
    public BoolParameter light = new BoolParameter { value = false };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch9Renderer : PostProcessEffectRenderer<LimitlessGlitch9>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch9"));
        sheet.properties.SetFloat("randAmount", 1 - settings.randAmount.value);
        sheet.properties.SetFloat("fade", settings.fade.value);
        sheet.properties.SetFloat("size", settings.size.value);
        sheet.properties.SetFloat("light", settings.light.value ? 1 : 0);
        if (settings.mask.value != null)
        {
            sheet.properties.SetTexture("_Mask", settings.mask.value);
            sheet.properties.SetFloat("_FadeMultiplier", 1);
        }
        else
        {
            sheet.properties.SetFloat("_FadeMultiplier", 0);
        }
        context.command.BlitFullscreenTriangle(context.source, context.destination, sheet, 0);
    }
}