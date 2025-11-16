using System.Collections;
using TMPro;
using UnityEngine;
using static Game.TransformatorData;

namespace Game
{
    public sealed class TransformatorController : MonoBehaviour
    {
        [SerializeField] ReactorController _reactorController;
        [SerializeField] TMP_Text _powerValue;
        [Header("Values")]
        [SerializeField] private float _startMoney = 1000f;

        private float _generationRate;

        public float Power { get; private set; }
        public float Money { get; private set; }

        private void Awake()
        {
            Money = _startMoney;
        }

        private void Start()
        {
            StartCoroutine(TransformatorProcess());
        }

        private void Update()
        {
            _powerValue.text = $"{(int)Power}MW";
        }

        private IEnumerator TransformatorProcess()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.05f);
                Power = (_reactorController.TurbineTemperature * 5 - 100f) * _generationRate;
                Money += Power / 500;
            }
        }

        public bool TryDebitMoney(float money)
        {
            if (money <= Money)
            {
                Money -= money;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void TransferMoney(float money)
        {
            Money += money;
        }

        public void SetTransformatorData(TransformatorUpgradeData transformatorUpgradeData)
        {
            _generationRate = transformatorUpgradeData.GenerationRate;
        }
    }
}