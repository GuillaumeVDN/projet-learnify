using Simulation.Simulation;
using UnityEngine;
using UnityEngine.UI;
using VRSimulation.Parameter;

namespace VRUI {
    public class ParamFloatSlider {
        
        private ActiveSimulation _simulation;
        private ParamFloat _param;
        private Slider _slider;

        private Text _textValue;
        
        public ParamFloatSlider(ActiveSimulation simulation, ParamFloat param, Slider slider) {
            _simulation = simulation;
            _param = param;
            _slider = slider;
        }

        public void Setup() {
            _slider.transform.name = "Param_" + _param.Name;
            _slider.transform.Find("TextTitle").GetComponent<Text>().text = _param.Name;
            _textValue = _slider.transform.Find("TextValue").GetComponent<Text>();
            
            _slider.minValue = _param.MinValue;
            _slider.maxValue = _param.MaxValue;
            _slider.onValueChanged.AddListener(OnValueChanged);
            _slider.value = _param.CurrentValue.Value;
        }

        private void OnValueChanged(float value) {
            Debug.Log("Value changed to " + value + " for " + _param.Name);
                        
            _param.CurrentValue.Value = value;
            _textValue.text = value.ToString("F2");
                        
            // TODO : render elements that have this param
        }
    }
}
