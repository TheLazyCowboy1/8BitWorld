using System;
using System.Security;
using System.Security.Permissions;
using UnityEngine;
using BepInEx;
using Graphics = UnityEngine.Graphics;

#pragma warning disable CS0618

[module: UnverifiableCode]
[assembly: SecurityPermission(System.Security.Permissions.SecurityAction.RequestMinimum, SkipVerification = true)]

namespace LowBitWorld;

[BepInPlugin(MOD_ID, MOD_NAME, MOD_VERSION)]
public partial class Plugin : BaseUnityPlugin
{
    public const string MOD_ID = "LazyCowboy.8BitWorld",
        MOD_NAME = "8-Bit World",
        MOD_VERSION = "0.0.1";


    public static ConfigOptions Options;

    public Plugin()
    {
        try
        {
            Options = new ConfigOptions();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
            throw;
        }
    }
    private void OnEnable()
    {
        On.RainWorld.OnModsInit += RainWorldOnOnModsInit;
    }
    private void OnDisable()
    {
        On.RainWorld.OnModsInit -= RainWorldOnOnModsInit;
        if (IsInit)
        {

            IsInit = false;
        }
    }

    public static Shader EffectShader;
    public static Material EffectMaterial;

    public static int ShaderBitMaskRef;
    public static int ShaderBrightnessRef;

    private static Texture2D noiseTex;

    private bool IsInit;
    private void RainWorldOnOnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        try
        {
            if (IsInit) return;

            //load shader
            try
            {
                //AssetBundle assetBundle = AssetBundle.LoadFromFile(AssetManager.ResolveFilePath("AssetBundles\\LazyCowboy\\8BitWorld.assets"));
                AssetBundle assetBundle = AssetBundle.LoadFromFile(AssetManager.ResolveFilePath("AssetBundles\\LazyCowboy\\MVM.assets"));

                //EffectShader = assetBundle.LoadAsset<Shader>("8BitEffect.shader");
                EffectShader = assetBundle.LoadAsset<Shader>("WarpNoiseTex.shader");
                if (EffectShader == null)
                    Logger.LogError("Could not find shader WarpNoiseTex.shader");
                EffectMaterial = new(EffectShader);

                //ShaderBitMaskRef = Shader.PropertyToID("TheLazyCowboy1_BitMask");
                //ShaderBrightnessRef = Shader.PropertyToID("TheLazyCowboy1_Brightness");

                Futile.instance.camera.gameObject.AddComponent<LowBitEffect>();

                //load colored noise
                noiseTex = assetBundle.LoadAsset<Texture2D>("ColoredFractalNoise.png"); //is color better than grey?
                Shader.SetGlobalTexture("TheLazyCowboy1_ColoredNoiseTex", noiseTex);
            }
            catch (Exception ex) { Logger.LogError(ex); }
            
            MachineConnector.SetRegisteredOI(MOD_ID, Options);
            IsInit = true;

            Logger.LogDebug("Applied shaders");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
            throw;
        }
    }

    public class LowBitEffect : MonoBehaviour
    {
        private void Update()
        {
            //Shader.SetGlobalInt(ShaderBitMaskRef, 4095 << (8 - Options.Bits.Value));
            //Shader.SetGlobalFloat(ShaderBrightnessRef, Options.Brightness.Value);
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            Graphics.Blit(src, dest, EffectMaterial);
        }
    }

}
