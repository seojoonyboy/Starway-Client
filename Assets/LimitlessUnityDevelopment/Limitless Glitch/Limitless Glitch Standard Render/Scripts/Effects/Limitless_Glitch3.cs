using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(Limitless_GlitchGlitch3Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch3", false)]
public sealed class Limitless_Glitch3 : PostProcessEffectSettings
{
    [Range(0f, 50f), Tooltip("Effect speed.")]
    public FloatParameter speed = new FloatParameter { value = 1f };
    [ Range(0f, 505f),Tooltip("block size (higher value = smaller blocks).")]
    public FloatParameter blockSize = new FloatParameter { value = 1f };

    [Range(0f, 25f),Tooltip("maximum color shift on X axis.")]
    public FloatParameter maxOffsetX = new FloatParameter { value = 1f };
        [Range(0f, 25f),Tooltip("maximum color shift on Y axis.")]
    public FloatParameter maxOffsetY = new FloatParameter { value = 1f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class Limitless_GlitchGlitch3Renderer : PostProcessEffectRenderer<Limitless_Glitch3>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch_3"));

        sheet.properties.SetFloat("speed", settings.speed);
        sheet.properties.SetFloat("blockSize", settings.blockSize);
        sheet.properties.SetFloat("maxOffsetX", settings.maxOffsetX);
        sheet.properties.SetFloat("maxOffsetY", settings.maxOffsetY);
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