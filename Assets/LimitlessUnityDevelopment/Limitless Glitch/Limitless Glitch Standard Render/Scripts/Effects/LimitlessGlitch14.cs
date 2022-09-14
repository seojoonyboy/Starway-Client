using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch14Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch14", false)]
public sealed class LimitlessGlitch14 : PostProcessEffectSettings
{
    [Range(0f, 2f), Tooltip("Effect amount.")]
    public FloatParameter amount = new FloatParameter { value = 0.0021f };
    [Range(0f, 50f), Tooltip("Effect speed.")]
    public FloatParameter speed = new FloatParameter { value = 0.0021f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch14Renderer : PostProcessEffectRenderer<LimitlessGlitch14>
{

    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch14"));
        sheet.properties.SetFloat("amount", settings.amount.value);
        sheet.properties.SetFloat("speed", settings.speed.value);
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