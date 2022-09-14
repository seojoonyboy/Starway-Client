using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch19Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch19", false)]
public sealed class LimitlessGlitch19 : PostProcessEffectSettings
{
    public TextureParameter NoiseTexture = new TextureParameter();
    [Tooltip("Stops effect without disabling it. Use it in your effect manipulation script")]
    public BoolParameter stop = new BoolParameter();
    [Range(0f, 1f), Tooltip("Effect fade")]
    public FloatParameter fade = new FloatParameter { value = 1f };
    [Range(0f, 1f), Tooltip("Effect amplitude")]
    public FloatParameter amplitude = new FloatParameter { value = 0.1f };
    [Range(0f, 1f), Tooltip("Effect speed")]
    public FloatParameter speed = new FloatParameter { value = 0.11f };
    [Range(6f, 16f), Tooltip("Effect Shift Seed value")]
    public FloatParameter ShiftSeed = new FloatParameter { value = 16f };
    [Range(0f, 1f), Tooltip("Random effect activation for short period of time. 0  = never activate effect, 1 = endless effect")]
    public FloatParameter randomActivateAmount = new FloatParameter { value = 0.9f };
}

public sealed class LimitlessGlitch_Glitch19Renderer : PostProcessEffectRenderer<LimitlessGlitch19>
{
    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch19"));
        sheet.properties.SetFloat("Fade", settings.fade.value);
        sheet.properties.SetFloat("ShiftSeed", settings.ShiftSeed.value);
        if (settings.NoiseTexture.value != null)
            sheet.properties.SetTexture("_NoiseTex", settings.NoiseTexture.value);
        else
            Debug.Log("Limitless Glitch 19 effect; Please insert Noise texture for proper work!");
        sheet.properties.SetFloat("SPEED", settings.speed.value);
        sheet.properties.SetFloat("AMPLITUDE", settings.amplitude.value);
        sheet.properties.SetFloat("fade", settings.fade.value);
        sheet.properties.SetInt("stop", settings.stop.value ? 1 : 0);
        sheet.properties.SetFloat("randAmount", 1 - settings.randomActivateAmount.value);

        context.command.BlitFullscreenTriangle(context.source, context.destination, sheet, 0);
    }
}