using Noesis;
using VRSimulation.Parameter;

namespace UI {
    public class ParamFloatWPF {

        public ParamFloat Param { get; }
        public RoutedEventHandler RegisteredListener = null;
        
        public ParamFloatWPF(ParamFloat param) {
            Param = param;
        }

    }
}
