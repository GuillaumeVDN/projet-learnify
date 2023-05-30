#define NOESIS
using Noesis;

namespace TestUIMultipleXAMLPages {
    public partial class MyPage1 : Noesis.UserControl {
        public MyPage1() {
            InitializeComponent();
        }

#if NOESIS
        private void InitializeComponent() {
            NoesisUnity.LoadComponent(this);
        }
#endif
    }
}