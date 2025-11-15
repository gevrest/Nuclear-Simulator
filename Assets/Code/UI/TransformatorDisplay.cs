using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public sealed class TransformatorDisplay : MonoBehaviour
    {
        [SerializeField] private TransformatorController _transformatorController;
        [SerializeField] private ReactorController _reactorController;
        [Space(10f)]
        [SerializeField] private Image _progressBar;
        [SerializeField] private TMP_Text _progressValue;
        [SerializeField] private TMP_Text _timeValue;
        [SerializeField] private TMP_Text _rewardValue;
        [SerializeField] private TMP_Text _status;
        [Header("Values")]
        [SerializeField] private float _timer;
        [SerializeField] private float _waitingTime;
        [SerializeField] private float _quotaSpread;
        [SerializeField] private float _reward;

        private float _time;
        private float _quota;
        private float _progress;

        private void Start()
        {
            _time = _timer;
            StartCoroutine(QuotaTimer());
        }

        private void Update()
        {
            _timeValue.text = $"Time remaining: {(int)_time}";
            _rewardValue.text = $"Promised reward: {(int)_reward}$";
            _progressValue.text = $"{(int)_progress}/{(int)_quota}";
            _progressBar.fillAmount = Mathf.Min(1, _progress / _quota);
        }

        private IEnumerator QuotaTimer()
        {
            while (true)
            {
                CalculateQuota();
                _status.text = $"Status: in progress";
                while (_time > 0)
                {
                    _progress += _transformatorController.Power;
                    _time -= 1f;
                    yield return new WaitForSeconds(1f);
                }
                if (_progress >= _quota)
                {
                    _status.text = $"Status: completed";
                    _transformatorController.TransferMoney(_reward);
                }
                else
                {
                    _status.text = $"Status: failed";
                }
                yield return new WaitForSeconds(_waitingTime);
                _progress = 0f;
                _time = _timer;
            }
        }

        private void CalculateQuota()
        {
            float turbineTemperature = _reactorController.GetTurbineTemperature() - 10f;
            _quota = Random.Range(((turbineTemperature - _quotaSpread) * 5 - 100f) * _timer, (turbineTemperature * 5 - 100f) * _timer);
        }
    }
}