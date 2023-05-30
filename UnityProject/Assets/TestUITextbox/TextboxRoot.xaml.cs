using System.Windows.Input;
using Noesis;
using UnityEngine;
using Utils;

namespace TestUITextbox {
    public class TextboxRoot : UserControl {
        private TextBox MyTextbox;
        public ICommand CommandPrintText { get; private set; }

        public TextboxRoot() {
            NoesisUnity.LoadComponent(this);
            DataContext = this;

            MyTextbox = (TextBox)FindName("MyTextbox");
            CommandPrintText = new UIDelegateCommand(PrintText);
        }
        
        private void PrintText(object sender) {
            Debug.Log("Text: " + MyTextbox.Text);
        }
    }
}