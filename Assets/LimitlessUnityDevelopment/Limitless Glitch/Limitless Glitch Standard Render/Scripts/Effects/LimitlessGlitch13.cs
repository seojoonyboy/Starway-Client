using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch13Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch13", false)]
public sealed class LimitlessGlitch13 : PostProcessEffectSettings
{
    [Tooltip("Stops effect without disabling it. Use it in your effect manipulation script")]
    public BoolParameter stop = new BoolParameter();
    [Range(0f, 1f), Tooltip("Effect fade")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Range(0f, 2f), Tooltip("Glitch Lines width.")]
    public FloatParameter linesWidth = new FloatParameter { value = 0.0021f };
    [Range(0f, 2f), Tooltip("Glitch Lines amount.")]
    public FloatParameter LinesAmount = new FloatParameter { value = 0.0021f };
    [Range(0f, 2f), Tooltip("Glitch offset.")]
    public FloatParameter offset = new FloatParameter { value = 0.0021f };
    [Range(0f, 1f), Tooltip("Random effect activation for short period of time. 0  = never activate effect, 1 = endless effect")]
    public FloatParameter randomActivateAmount = new FloatParameter { value = 0.9f };
    [Range(0f, 20f), Tooltip("Effect speed.")]
    public FloatParameter speed = new FloatParameter { value = 1f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch13Renderer : PostProcessEffectRenderer<LimitlessGlitch13>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch13"));
        sheet.properties.SetFloat("val1", settings.linesWidth.value);
        sheet.properties.SetFloat("val2", settings.LinesAmount.value);
        sheet.properties.SetFloat("val3", settings.offset.value);
        sheet.properties.SetFloat("SPEED", settings.speed.value);
        sheet.properties.SetFloat("fade", settings.fade.value);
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