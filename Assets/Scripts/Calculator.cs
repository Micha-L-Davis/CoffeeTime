using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace eMeLDi.CoffeeTime
{
    public class Calculator : MonoBehaviour
    {
        [Header("Input Fields")]
        //[SerializeField]
        //TMP_InputField _ratioInputA;
        [SerializeField]
        Slider _strengthSlider;
        [SerializeField]
        List<Toggle> _cupsSelectors = new();
        [SerializeField]
        Toggle _currentSelection;
        [SerializeField]
        TMP_InputField _coffeeGramsInput;
        [SerializeField]
        TMP_InputField _waterGramsInput;

        [Header("Alert Text")]
        [SerializeField]
        TMP_Text _bloomText;
        [SerializeField]
        TMP_Text _firstPourText;
        [SerializeField]
        TMP_Text _secondPourText;

        [Header("Raw Data")]
        //[SerializeField]
        //float _ratioQuantityA;
        [SerializeField]
        int _strength;
        int _numCups;
        [SerializeField]
        int _coffeeGrams;
        [SerializeField]
        int _waterGrams;
        [SerializeField, Space, Tooltip("Represents volume in ml. Default is 356ml (12oz).")]
        int _cupVolume = 356;

        private void Start()
        {
            ReadValues();
            Calculate();
        }

        private void ReadValues()
        {
            //_ratioQuantityA = float.Parse(_ratioInputA.text);
            _strength = Mathf.RoundToInt(_strengthSlider.value);
            _numCups = _cupsSelectors
                    .Where(selector => selector.isOn)
                    .Select(item => int.Parse(item.GetComponentInChildren<TMP_Text>().text))
                    .First();
            _coffeeGrams = int.Parse(_coffeeGramsInput.text);
            _waterGrams = int.Parse(_waterGramsInput.text);
        }

        private void Calculate()
        {
            // disable listeners
            _waterGramsInput.onValueChanged.RemoveAllListeners();
            _coffeeGramsInput.onValueChanged.RemoveAllListeners();

            float ratio = 1 / (float)_strength;
            _waterGrams = _numCups * _cupVolume;
            float coffee = ratio * _waterGrams;
            _coffeeGrams = Mathf.RoundToInt(coffee);

            Debug.Log($"{coffee} = {_waterGrams} * {ratio} ");

            _coffeeGramsInput.text = _coffeeGrams.ToString();
            int bloomPortion = Mathf.RoundToInt(_coffeeGrams * 2.5f);
            _bloomText.text = $"Bloom (to ~{bloomPortion})";

            _waterGramsInput.text = _waterGrams.ToString();
            int firstPortion = Mathf.RoundToInt(_waterGrams * 0.6f);
            _firstPourText.text = $"First Pour (to {firstPortion})";
            _secondPourText.text = $"Second Pour (to {_waterGrams})";

            // enable listeners
            _waterGramsInput.onValueChanged.AddListener(OnWaterChange);
            _coffeeGramsInput.onValueChanged.AddListener(OnGroundsChange);
        }

        public void UpdateStrength()
        {
            Debug.Log("Changing strength of coffee");
            ReadValues();
            Calculate();
        }

        public void OnCupsChange(Toggle triggeredToggle)
        {
            Debug.Log("Changing number of cups.");
            ReadValues();
            Calculate();
        }

        public void OnWaterChange(string _)
        {
            _coffeeGramsInput.onValueChanged.RemoveAllListeners();

            Debug.Log("Water changed. Updating Coffee Amount.");
            ReadValues();
            float ratio = 1 / (float)_strength;
            float coffee = ratio * _waterGrams;
            _coffeeGrams = Mathf.RoundToInt(coffee);
            _coffeeGramsInput.text = Mathf.RoundToInt(_coffeeGrams).ToString();
            int bloomPortion = Mathf.RoundToInt(_coffeeGrams * 2.5f);
            _bloomText.text = $"Bloom (to {bloomPortion})";

            _coffeeGramsInput.onValueChanged.AddListener(OnGroundsChange);
        }

        public void OnGroundsChange(string _)
        {
            _waterGramsInput.onValueChanged.RemoveAllListeners();

            Debug.Log("Grounds changed. Updating Water Amount.");
            ReadValues();
            _waterGrams = _coffeeGrams * _strength;
            _waterGramsInput.text = _waterGrams.ToString();
            int firstPortion = Mathf.RoundToInt(_waterGrams * 0.6f);
            _firstPourText.text = $"First Pour (to {firstPortion})";
            _secondPourText.text = $"Second Pour (to {_waterGrams})";
            int bloomPortion = Mathf.RoundToInt(_coffeeGrams * 2.5f);
            _bloomText.text = $"Bloom (to {bloomPortion})";

            _waterGramsInput.onValueChanged.AddListener(OnWaterChange);
        }
    }
}
