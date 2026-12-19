using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

[BepInPlugin("butterystancakes.granny.grannybugfixes", "GrannyBugFixes", "1.0.0")]
[BepInProcess("Granny.exe")]
public class Plugin : BasePlugin
{
	private const string PLUGIN_GUID = "butterystancakes.granny.grannybugfixes";

	private const string PLUGIN_NAME = "GrannyBugFixes";

	private const string PLUGIN_VERSION = "1.0.0";

	internal static ManualLogSource Log;

	public override void Load()
	{
		Log = ((BasePlugin)this).Log;
		new Harmony("butterystancakes.granny.grannybugfixes").PatchAll();
		ManualLogSource log = Log;
		bool flag = default(bool);
		BepInExInfoLogInterpolatedStringHandler val = new BepInExInfoLogInterpolatedStringHandler(9, 2, ref flag);
		if (flag)
		{
			((BepInExLogInterpolatedStringHandler)val).AppendFormatted<string>("GrannyBugFixes");
			((BepInExLogInterpolatedStringHandler)val).AppendLiteral(" v");
			((BepInExLogInterpolatedStringHandler)val).AppendFormatted<string>("1.0.0");
			((BepInExLogInterpolatedStringHandler)val).AppendLiteral(" loaded");
		}
		log.LogInfo(val);
	}
}
