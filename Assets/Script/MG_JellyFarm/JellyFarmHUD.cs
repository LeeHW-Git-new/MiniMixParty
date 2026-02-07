using TMPro;
using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    public sealed class JellyFarmHUD : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private CurrencyBank _currencyBank;
        [SerializeField] private JellyFarmGameMode _gameMode;

        [Header("UI")]
        [SerializeField] private TMP_Text _currencyText;
        [SerializeField] private TMP_Text _timeText;
        [SerializeField] private TMP_Text _stageText;
        [SerializeField] private TMP_Text _targetText;

        [Header("Stage Clear Panel")]
        [SerializeField] private GameObject _stageClearPanel;
        [SerializeField] private TMP_Text _stageClearText;
        [SerializeField] private string _stageClearFormat = "STAGE {0} CLEAR!";

        [Header("Result Panel")]
        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private TMP_Text _resultTitleText;
        [SerializeField] private TMP_Text _resultDetailText;

        [Header("Format")]
        [SerializeField] private string _currencyFormat = "₩ {0:n0}";
        [SerializeField] private string _timeFormat = "{0:00}:{1:00}";
        [SerializeField] private string _stageFormat = "Stage {0}/{1}";
        [SerializeField] private string _targetFormat = "Target: {0:n0}";

        [SerializeField] private string _winTitle = "SUCCESS!";
        [SerializeField] private string _loseTitle = "FAIL!";
        [SerializeField] private string _detailFormat = "Score: {0:n0}\nTarget: {1:n0}";

        private void OnEnable()
        {
            if (_currencyBank != null)
                _currencyBank.OnChanged += HandleCurrencyChanged;

            if (_gameMode != null)
            {
                _gameMode.OnTimeChanged += HandleTimeChanged;
                _gameMode.OnGameEnded += HandleGameEnded;
                _gameMode.OnGameStarted += HandleGameStarted;
                _gameMode.OnStageChanged += HandleStageChanged;
                _gameMode.OnStageClearStarted += HandleStageClearStarted;
            }

            RefreshAll();
        }

        private void OnDisable()
        {
            if (_currencyBank != null)
                _currencyBank.OnChanged -= HandleCurrencyChanged;

            if (_gameMode != null)
            {
                _gameMode.OnTimeChanged -= HandleTimeChanged;
                _gameMode.OnGameEnded -= HandleGameEnded;
                _gameMode.OnGameStarted -= HandleGameStarted;
                _gameMode.OnStageChanged -= HandleStageChanged;
                _gameMode.OnStageClearStarted -= HandleStageClearStarted;
            }
        }

        private void RefreshAll()
        {
            if (_currencyBank != null && _currencyText != null)
                _currencyText.text = string.Format(_currencyFormat, _currencyBank.Current);

            if (_gameMode != null)
            {
                HandleTimeChanged(_gameMode.RemainingSeconds);
                HandleStageChanged(_gameMode.CurrentStageIndex + 1, _gameMode.StageCount, _gameMode.TargetScore, _gameMode.RemainingSeconds);
            }

            if (_stageClearPanel != null)
                _stageClearPanel.SetActive(false);

            if (_resultPanel != null)
                _resultPanel.SetActive(false);
        }

        private void HandleCurrencyChanged(int current, int delta)
        {
            if (_currencyText == null) return;
            _currencyText.text = string.Format(_currencyFormat, current);
        }

        private void HandleTimeChanged(float remainingSeconds)
        {
            if (_timeText == null) return;

            int sec = Mathf.Max(0, Mathf.CeilToInt(remainingSeconds));
            int m = sec / 60;
            int s = sec % 60;

            _timeText.text = string.Format(_timeFormat, m, s);
        }

        private void HandleStageChanged(int stage1Based, int stageCount, int targetScore, float roundSeconds)
        {
            // 새 스테이지 시작 시 StageClear 패널은 꺼주기
            if (_stageClearPanel != null)
                _stageClearPanel.SetActive(false);

            if (_stageText != null)
                _stageText.text = string.Format(_stageFormat, stage1Based, stageCount);

            if (_targetText != null)
                _targetText.text = string.Format(_targetFormat, targetScore);
        }

        private void HandleStageClearStarted(int stage1Based, int stageCount, bool isFinalStage)
        {
            if (_stageClearPanel != null)
                _stageClearPanel.SetActive(true);

            if (_stageClearText != null)
                _stageClearText.text = string.Format(_stageClearFormat, stage1Based);
        }

        private void HandleGameStarted()
        {
            if (_stageClearPanel != null)
                _stageClearPanel.SetActive(false);

            if (_resultPanel != null)
                _resultPanel.SetActive(false);
        }

        private void HandleGameEnded(bool isWin, int finalScore, int targetScore)
        {
            if (_stageClearPanel != null)
                _stageClearPanel.SetActive(false);

            if (_resultPanel != null)
                _resultPanel.SetActive(true);

            if (_resultTitleText != null)
                _resultTitleText.text = isWin ? _winTitle : _loseTitle;

            if (_resultDetailText != null)
                _resultDetailText.text = string.Format(_detailFormat, finalScore, targetScore);
        }
    }
}
