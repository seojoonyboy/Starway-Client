using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using Limitless.Enums;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch12Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch12", false)]
public sealed class LimitlessGlitch12 : PostProcessEffectSettings
{
    [Tooltip("Stops effect without disabling it. Use it in your effect manipulation script")]
    public BoolParameter stop = new BoolParameter();
    [Range(0f, 1f), Tooltip("Effect fade")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Range(0f, 1f), Tooltip("Random effect activation for short period of time. 0  = never activate effect, 1 = endless effect")]
    public FloatParameter randomActivateAmount = new FloatParameter { value = 0.9f };
    [Range(0f,1.5f), Tooltip("Effect amount.")]
    public FloatParameter amount = new FloatParameter { value = 1f };
    [Range(0f, 10f), Tooltip("UV distortion amount.")]
    public FloatParameter uvDistortion = new FloatParameter { value = 1f };
    [Range(0f, 24f), Tooltip("Cell size.")]
    public FloatParameter size = new FloatParameter { value = 16f };
    [Space]
    [Tooltip("Mask texture")]
    public TextureParameter mask = new TextureParameter();

}

public sealed class LimitlessGlitch_Glitch12Renderer : PostProcessEffectRenderer<LimitlessGlitch12>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch12"));
        sheet.properties.SetFloat("linesAmount", settings.uvDistortion.value);
        sheet.properties.SetFloat("amount", settings.amount.value);
        sheet.properties.SetFloat("speed", settings.size.value);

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