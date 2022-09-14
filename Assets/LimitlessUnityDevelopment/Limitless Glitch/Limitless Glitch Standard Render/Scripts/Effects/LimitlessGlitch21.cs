using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[Serializable]
[PostProcess(typeof(LimitlessGlitch_Glitch21Renderer), PostProcessEvent.BeforeStack, "Limitless Glitch/Glitch21", false)]
public sealed class LimitlessGlitch21 : PostProcessEffectSettings
{
    [Range(0f, 1f), Tooltip("Effect fade")]
    public FloatParameter range = new FloatParameter { value = 0.05f };
    [Tooltip("Effect fade")]

    public FloatParameter noiseQuality = new FloatParameter { value = 250f };
    [Range(0f, 1), Tooltip("Effect fade")]

    public FloatParameter noiseIntensity = new FloatParameter { value = 0.0088f };
    [Range(0f, 1), Tooltip("Effect fade")]

    public FloatParameter offsetIntensity = new FloatParameter { value = 0.02f };
    [Range(0f, 10), Tooltip("Effect fade")]

    public FloatParameter colorOffsetIntensity = new FloatParameter { value = 1.3f };

}

public sealed class LimitlessGlitch_Glitch21Renderer : PostProcessEffectRenderer<LimitlessGlitch21>
{
    static readonly int range = Shader.PropertyToID("range");
    static readonly int noiseQuality = Shader.PropertyToID("noiseQuality");
    static readonly int noiseIntensity = Shader.PropertyToID("noiseIntensity");
    static readonly int offsetIntensity = Shader.PropertyToID("offsetIntensity");
    static readonly int colorOffsetIntensity = Shader.PropertyToID("colorOffsetIntensity");

    public override void Render(PostProcessRenderContext context)
    {
        var sheet = context.propertySheets.Get(Shader.Find("LimitlessGlitch/Glitch21"));
        sheet.properties.SetFloat(range, settings.range.value);
        sheet.properties.SetFloat(noiseQuality, settings.noiseQuality.value);
        sheet.properties.SetFloat(noiseIntensity, settings.noiseIntensity.value);
        sheet.properties.SetFloat(offsetIntensity, settings.offsetIntensity.value);
        sheet.properties.SetFloat(colorOffsetIntensity, settings.colorOffsetIntensity.value);


        context.command.BlitFullscreenTriangle(context.source, context.destination, sheet, 0);
    }
}