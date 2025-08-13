using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UnrealBatchAssetDumper.Pages
{
    /// <summary>
    /// Interaction logic for ConsoleOutputControl.xaml
    /// </summary>
    public partial class ConsoleOutputControl : UserControl
    {
        public string Output = "";
        public ConsoleOutputControl()
        {
            InitializeComponent();
        }

        public void AppendOutput(string text)
        {
            //text = text.Replace("\\r\\n", Environment.NewLine);
            //OutputTextBox.AppendText(text + Environment.NewLine);
            //OutputTextBox.ScrollToEnd();
        }
    }
}
