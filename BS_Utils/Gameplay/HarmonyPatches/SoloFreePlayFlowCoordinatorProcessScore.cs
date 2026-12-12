using System.Linq;
using HarmonyLib;
using IPA.Utilities;

namespace BS_Utils.Gameplay.HarmonyPatches
{
    [HarmonyPatch(typeof(LevelCompletionResultsHelper))]
    [HarmonyPatch(nameof(LevelCompletionResultsHelper.ProcessScore), MethodType.Normal)]
    class SoloFreePlayFlowCoordinatorProcessScore
    {
        static bool Prefix()
        {
            return !ScoreSubmission.WasDisabled && !ScoreSubmission.disabled && !ScoreSubmission.prolongedDisable;
        }
    }

    [HarmonyPatch(typeof(PrepareLevelCompletionResults))]
    [HarmonyPatch(nameof(PrepareLevelCompletionResults.FillLevelCompletionResults), MethodType.Normal)]
    class ScoreSubmissionInsurance1
    {
        private static readonly FieldAccessor<GameplayCoreSceneSetupData, PracticeSettings>.Accessor PracticeSettingsAccessor = FieldAccessor<GameplayCoreSceneSetupData, PracticeSettings>.GetAccessor("practiceSettings");
        private static readonly FieldAccessor<LevelCompletionResultsBase, LevelScore>.Accessor LevelScoreAccessor = FieldAccessor<LevelCompletionResultsBase, LevelScore>.GetAccessor("score");
        static void Postfix(ref LevelCompletionResults __result, LevelCompletionResultsBase.LevelEndStateType levelEndStateType)
        {
            if ((ScoreSubmission.WasDisabled || ScoreSubmission.disabled || ScoreSubmission.prolongedDisable) && levelEndStateType == LevelCompletionResultsBase.LevelEndStateType.Cleared && Plugin.scenesTransitionSetupData != null)
            {
                var gameplayCoreSceneSetupData = Plugin.scenesTransitionSetupData._sceneSetupDataArray.OfType<GameplayCoreSceneSetupData>().FirstOrDefault();
                if (gameplayCoreSceneSetupData != null)
                {
                    PracticeSettingsAccessor(ref gameplayCoreSceneSetupData) = new PracticeSettings();
                }

                Plugin.scenesTransitionSetupData = null;

                var levelCompletionResultsBase = (LevelCompletionResultsBase)__result;
                LevelScoreAccessor(ref levelCompletionResultsBase) = new LevelScore(-__result.score.multiplied, __result.score.modified, __result.score.maxMultiplied, __result.score.maxModified);
            }
        }
    }

}
