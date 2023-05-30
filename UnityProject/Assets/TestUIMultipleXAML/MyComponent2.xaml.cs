#define NOESIS
using Noesis;

namespace TestUIMultipleXAML {
    public partial class MyComponent2 : Noesis.UserControl {
        public MyComponent2() {
            InitializeComponent();
        }

#if NOESIS
        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
        }
#endif
    }
}