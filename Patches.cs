using GrannyBugFixes;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch]
internal class Patches
{
	[HarmonyPatch(typeof(EnemyAIGranny), "Start")]
	[HarmonyPostfix]
	private static void EnemyAIGranny_Post_Start(EnemyAIGranny __instance)
	{
		if (PlayerPrefs.GetInt("DiffData") != 4)
		{
			__instance.animationHolder.GetComponent<Animation>().cullingType = (AnimationCullingType)0;
			Plugin.Log.LogDebug((object)"Granny AlwaysAnimate");
			((Renderer)((Component)__instance).GetComponentInChildren<SkinnedMeshRenderer>()).sharedMaterial.DisableKeyword("_GLOSSYREFLECTIONS_OFF");
			Plugin.Log.LogDebug((object)"Granny Reflections");
		}
	}

	[HarmonyPatch(typeof(MomSpiderHead), "Start")]
	[HarmonyPostfix]
	private static void MomSpiderHead_Post_Start(MomSpiderHead __instance)
	{
		__instance.animations.GetComponent<Animation>().cullingType = (AnimationCullingType)0;
		Plugin.Log.LogDebug((object)"MomSpider AlwaysAnimate");
	}

	[HarmonyPatch(typeof(graphicsSettings), "Start")]
	[HarmonyPatch(typeof(graphicsSettings), "SetQuality")]
	[HarmonyPostfix]
	private static void graphicsSettings_Post()
	{
		switch (QualitySettings.GetQualityLevel())
		{
		default:
			QualitySettings.anisotropicFiltering = (AnisotropicFiltering)0;
			break;
		case 1:
			QualitySettings.anisotropicFiltering = (AnisotropicFiltering)1;
			break;
		case 2:
			QualitySettings.anisotropicFiltering = (AnisotropicFiltering)2;
			break;
		}
		Plugin.Log.LogDebug((object)"Aniso");
	}
}
