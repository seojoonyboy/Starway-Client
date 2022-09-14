using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch11Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch11", false)]
public sealed class LimitlessGlitch11 : PostProcessEffectSettings
{

    [Range(0f, 0.02f), Tooltip("Effect amount.")]
    public FloatParameter amount = new FloatParameter { value = 0.0021f };
    [Range(0f,10f), Tooltip("Floating Lines Amount.")]
    public FloatParameter linesAmount = new FloatParameter { value = 1f };
    [Range(0f, 10f), Tooltip("Lines speed.")]
    public FloatParameter speed = new FloatParameter { value = 1f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch11Renderer : PostProcessEffectRenderer<LimitlessGlitch11>
{

    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch11"));
        sheet.properties.SetFloat("linesAmount", settings.linesAmount.value);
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