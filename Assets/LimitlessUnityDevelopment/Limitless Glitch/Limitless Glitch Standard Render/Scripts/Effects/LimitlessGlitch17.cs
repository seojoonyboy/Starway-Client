using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch17Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch17", false)]
public sealed class LimitlessGlitch17 : PostProcessEffectSettings
{
    [Tooltip("Stops effect without disabling it. Use it in your effect manipulation script")]
    public BoolParameter stop = new BoolParameter();
    [Range(0f, 1f), Tooltip("Effect fade")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Range(0f, 0.5f), Tooltip("Effect strength")]
    public FloatParameter strength = new FloatParameter { value = 1f };
    [Range(0f, 100f), Tooltip("Effect speed")]
    public FloatParameter speed = new FloatParameter { value = 1f };
    [Range(0f, 10f), Tooltip("Effect size")]
    public FloatParameter size = new FloatParameter { value = 1f };
    [Range(0f, 2f), Tooltip("RGBSplit")]
    public FloatParameter RGBSplit = new FloatParameter { value = 1f };
    [Range(0f, 1f), Tooltip("Random effect activation for short period of time. 0  = never activate effect, 1 = endless effect")]
    public FloatParameter randomActivateAmount = new FloatParameter { value = 0.9f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch17Renderer : PostProcessEffectRenderer<LimitlessGlitch17>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch17"));
        sheet.properties.SetFloat("Fade", settings.fade.value);
        sheet.properties.SetFloat("Speed", settings.speed.value);
        sheet.properties.SetFloat("Strength", settings.strength.value);
        sheet.properties.SetFloat("Size1", settings.size.value);
        sheet.properties.SetInt("stop", settings.stop.value ? 1 : 0);
        sheet.properties.SetFloat("randAmount", 1 - settings.randomActivateAmount.value);
        sheet.properties.SetFloat("rgb_split", settings.RGBSplit.value);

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