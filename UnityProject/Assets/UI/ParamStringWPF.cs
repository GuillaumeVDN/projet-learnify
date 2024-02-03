using Noesis;
using VRSimulation.Parameter;

namespace UI {
    public class ParamStringWPF {

        public ParamString Param { get; }
        public RoutedEventHandler RegisteredListener = null;
        
        public ParamStringWPF(ParamString param) {
            Param = param;
        }

    }
}
