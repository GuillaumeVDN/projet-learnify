#define NOESIS
using Noesis;

namespace TestUIMultipleXAMLPages {
    public partial class MyPage2 : Noesis.UserControl {
        public MyPage2() {
            InitializeComponent();
        }

#if NOESIS
        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
        }
#endif
    }
}