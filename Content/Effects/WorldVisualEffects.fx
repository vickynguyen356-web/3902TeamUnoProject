#if OPENGL
#define SV_POSITION POSITION
#define VS_SHADERMODEL vs_3_0
#define PS_SHADERMODEL ps_3_0
#else
#define VS_SHADERMODEL vs_4_0
#define PS_SHADERMODEL ps_4_0
#endif

texture Texture;
float4x4 MatrixTransform;
float Intensity;
float3 TintColor;
float BlockEffect;
float TimeSeconds;

sampler TextureSampler = sampler_state
{
    Texture = <Texture>;
    MinFilter = Point;
    MagFilter = Point;
    MipFilter = Point;
    AddressU = Clamp;
    AddressV = Clamp;
};

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
    float2 TextureCoordinate : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float4 Color : COLOR0;
    float2 TextureCoordinate : TEXCOORD0;
    float2 ScreenPosition : TEXCOORD1;
};

struct PixelShaderInput
{
    float4 Color : COLOR0;
    float2 TextureCoordinate : TEXCOORD0;
    float2 ScreenPosition : TEXCOORD1;
};

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    output.Position = mul(input.Position, MatrixTransform);
    output.Color = input.Color;
    output.TextureCoordinate = input.TextureCoordinate;
    output.ScreenPosition = output.Position.xy;
    return output;
}

float4 PixelShaderFunction(PixelShaderInput input) : COLOR0
{
    float effectStrength = pow(saturate(Intensity), 0.7);
    float blockAmount = saturate(BlockEffect);
    float2 textureCoordinate = input.TextureCoordinate;
    float2 textureDerivative = max(
        abs(ddx(textureCoordinate)),
        abs(ddy(textureCoordinate)));
    float pixelSize = 1.0 + blockAmount * 11.0;
    float2 pixelStep = max(
        textureDerivative * pixelSize,
        float2(0.000001, 0.000001));
    textureCoordinate.x += sin(input.ScreenPosition.y * 45.0 + TimeSeconds * 2.8)
        * 0.0015 * blockAmount;
    float2 pixelatedCoordinate =
        (floor(textureCoordinate / pixelStep) + 0.5) * pixelStep;
    textureCoordinate = lerp(textureCoordinate, pixelatedCoordinate, blockAmount);
    float4 sourceColor = tex2D(TextureSampler, textureCoordinate);
    float luminance = dot(sourceColor.rgb, float3(0.299, 0.587, 0.114));
    float saturation = 1.0 + effectStrength * 0.65;
    float3 saturatedColor = lerp(luminance.xxx, sourceColor.rgb, saturation);
    float3 tintedColor = lerp(
        saturatedColor,
        saturatedColor * TintColor,
        effectStrength * 0.82);
    return float4(tintedColor * input.Color.rgb, sourceColor.a * input.Color.a);
}

technique WorldVisualEffects
{
    pass Pass0
    {
        VertexShader = compile VS_SHADERMODEL VertexShaderFunction();
        PixelShader = compile PS_SHADERMODEL PixelShaderFunction();
    }
}
