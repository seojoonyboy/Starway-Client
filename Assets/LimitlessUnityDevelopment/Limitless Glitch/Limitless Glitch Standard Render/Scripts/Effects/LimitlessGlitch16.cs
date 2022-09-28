using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch16Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch16", false)]
public sealed class LimitlessGlitch16 : PostProcessEffectSettings
{
    [Tooltip("Stops effect without disabling it. Use it in your effect manipulation script")]
    public BoolParameter stop = new BoolParameter();
    [Range(0f, 1f), Tooltip("Effect fade")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Range(0f, 30f), Tooltip("Effect amount")]
    public FloatParameter amount = new FloatParameter { value = 1f };
    [Range(0f, 5f), Tooltip("Random activation speed")]
    public FloatParameter speed = new FloatParameter { value = 2f };
    [Range(0f, 1f), Tooltip("Random effect activation for short period of time. 0  = never activate effect, 1 = endless effect")]
    public FloatParameter randomActivateAmount = new FloatParameter { value = 0.9f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch16Renderer : PostProcessEffectRenderer<LimitlessGlitch16>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch16"));
        sheet.properties.SetFloat("maxiters", settings.amount);
        sheet.properties.SetFloat("fade", settings.fade.value);
        sheet.properties.SetFloat("speed", settings.speed.value);
        sheet.properties.SetInt("stop", settings.stop.value ? 1 : 0);
        sheet.properties.SetFloat("randAmount", 1 - settings.randomActivateAmount.value);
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