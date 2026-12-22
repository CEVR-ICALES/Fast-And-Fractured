using FastAndFractured.Customization;
using FastAndFractured.Progression;
using UnityEngine;
using UnityEngine.SceneManagement;  
using Utilities;  

namespace FastAndFractured
{
    public class GameEndHandler
    {
        private const string SINGLE_PLAYER_MATCH_KEY = "SP|";

        private readonly GameEndData _gameEndDataSO;

        public GameEndHandler(GameEndData gameEndDataSO)
        {
            _gameEndDataSO = gameEndDataSO;
        }

        public void ProcessGameEnd(bool hasPlayerWon, GameObject playerReference, string selectedPlayerKeyInPrefs)
        {
            GameplayEvents.RaiseMatchEnded(hasPlayerWon);
            if (playerReference == null)
            {
                Debug.LogError("Player reference is null, cannot process game end stats.");
                if (MainMenuManager.Instance != null) MainMenuManager.Instance.LoadScene(LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX); else SceneManager.LoadScene(LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX);
                return;
            }

            StatsController playerStats = playerReference.GetComponent<StatsController>();
            if (playerStats == null)
            {
                Debug.LogError("Player reference does not have a StatsController component.");
                 if (MainMenuManager.Instance != null) MainMenuManager.Instance.LoadScene(LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX); else SceneManager.LoadScene(LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX);
                return;
            }

            float distance = playerStats.totalDistanceDriven;
            string totalDistanceText;
            if (distance < LevelConstants.DISTANCE_TO_CHANGE_TO_KM)
            {
                distance = Mathf.Round(distance);
                totalDistanceText = distance.ToString() + LevelConstants.METERS_TEXT;
            }
            else
            {
                distance = Mathf.Round(distance / LevelConstants.DISTANCE_TO_CHANGE_TO_KM * 10) / 10; 
                totalDistanceText = distance.ToString() + LevelConstants.KILOMETERS_TEXT;
            }

            PlayerProgression.Award? xpAward = AwardSinglePlayerXp(hasPlayerWon, playerStats);

            string playerCharacterNameCode = PlayerPrefs.GetString(selectedPlayerKeyInPrefs, "Pepe_0");  
            GameObject finalAnimationPrefab = playerStats.GetFinalAnimation(CustomizationSprites.KeyFor(playerCharacterNameCode), hasPlayerWon);

            if (_gameEndDataSO != null)
            {
                _gameEndDataSO.xpAward = xpAward;
                _gameEndDataSO.isWin = hasPlayerWon;
                _gameEndDataSO.totalDamageDealt = playerStats.totalDamageDealt.ToString();
                _gameEndDataSO.totalDamageTaken = playerStats.totalDamageTaken.ToString();
                _gameEndDataSO.totalDistanceTraveled = totalDistanceText;
                _gameEndDataSO.finalAnimation = finalAnimationPrefab; 
                _gameEndDataSO.finalAnimationLoadout = PlayerCustomization.LoadoutOf(playerCharacterNameCode);
                _gameEndDataSO.sceneBuildIndex = SceneManager.GetActiveScene().buildIndex;
                _gameEndDataSO.killCount = playerStats.totalKills.ToString();
            }
            else
            {
                Debug.LogError("GameEndData ScriptableObject is not assigned.");
            }

            // Curtain transition into the win/lose screen; the menu loads once it is shut.
            SceneCurtain.Close(() =>
            {
                if (MainMenuManager.Instance != null)
                {
                    MainMenuManager.Instance.LoadScene(LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX);  
                }
                else
                {
                    Debug.LogWarning("MainMenuManager.Instance is null. Attempting direct scene load to index 0.");
                    SceneManager.LoadScene(LevelConstants.MAIN_MENU_SCENE_BUILD_INDEX); 
                }
            });
        }

        private static PlayerProgression.Award? AwardSinglePlayerXp(bool hasPlayerWon, StatsController playerStats)
        {
            int xp = ProgressionMath.SinglePlayerMatchXp(hasPlayerWon, playerStats.totalKills, Mathf.RoundToInt(playerStats.totalDamageDealt));
            try { return PlayerProgression.AwardMatch(SINGLE_PLAYER_MATCH_KEY + System.DateTime.UtcNow.Ticks, xp); }
            catch (System.Exception e) { Debug.LogException(e); return null; }
        }
    }
}
