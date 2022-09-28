using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch10Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch10", false)]
public sealed class LimitlessGlitch10 : PostProcessEffectSettings
{
    [Range(0f, 0.5f), Tooltip("Outline width.")]
    public FloatParameter width = new FloatParameter { value = 0.0021f };
    [Range(0f, 1f), Tooltip("Effect fade.")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch10Renderer : PostProcessEffectRenderer<LimitlessGlitch10>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch10"));
        sheet.properties.SetFloat("fade", settings.fade.value);
        sheet.properties.SetFloat("width", .4f - settings.width.value);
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