using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch15Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch15", false)]
public sealed class LimitlessGlitch15 : PostProcessEffectSettings
{
    [Range(0f, 2f), Tooltip("Dropout Intensity.")]
    public FloatParameter dropoutIntensity = new FloatParameter { value = 0.0021f };
    [Range(0f, 2f), Tooltip("Interlace Intesnsity.")]
    public FloatParameter interlaceIntesnsity = new FloatParameter { value = 0.0021f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch15Renderer : PostProcessEffectRenderer<LimitlessGlitch15>
{

    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch15"));
        sheet.properties.SetFloat("interlaceIntesnsity", settings.interlaceIntesnsity.value);
        sheet.properties.SetFloat("dropoutIntensity", settings.dropoutIntensity.value);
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