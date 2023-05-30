#define NOESIS
using Noesis;

namespace TestUIMultipleXAMLPages {
    public partial class MyPage3 : Noesis.UserControl {
        public MyPage3() {
            InitializeComponent();
        }

#if NOESIS
        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
        }
#endif
    }
}