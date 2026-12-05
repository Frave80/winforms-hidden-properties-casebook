using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ClientSizeDemo
{
    /// <summary>
    /// A form that shows ClientSize in the Visual Studio Properties window.
    /// Form.ClientSize is hidden there ([Browsable(false)]), although the designer
    /// still writes it in InitializeComponent. This class declares it again,
    /// browsable, and passes every read and write to the original property.
    /// </summary>
    public class ClientSizeForm : Form
    {
        // The designer shows the properties of the class the designed form derives from:
        // a form derived from ClientSizeForm gets ClientSize back in the Properties window.
        [Browsable(true)]
        [Category("Layout")]
        [Description("The size of the area inside the borders and the title bar.")]
        public new Size ClientSize
        {
            get { return base.ClientSize; }
            set { base.ClientSize = value; }
        }
    }
}
