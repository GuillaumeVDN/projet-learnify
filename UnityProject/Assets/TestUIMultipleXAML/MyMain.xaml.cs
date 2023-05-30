#define NOESIS
using Noesis;

namespace TestUIMultipleXAML {
    public partial class MyMain : Noesis.Grid {
        public MyMain() {
            InitializeComponent();
        }

#if NOESIS
        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
        }
#endif
    }
}