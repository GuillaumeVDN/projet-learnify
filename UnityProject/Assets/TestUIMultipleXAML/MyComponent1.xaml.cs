#define NOESIS
using Noesis;

namespace TestUIMultipleXAML {
    public partial class MyComponent1 : Noesis.UserControl {
        public MyComponent1() {
            InitializeComponent();
        }

#if NOESIS
        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
        }
#endif
    }
}