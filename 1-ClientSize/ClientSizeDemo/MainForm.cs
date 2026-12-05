using System;

namespace ClientSizeDemo
{
    public partial class MainForm : ClientSizeForm
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Shows the inner size, the outer size and the space left on the right of the text box.
        private void ShowSizes()
        {
            int rightMargin = ClientSize.Width - (nameTextBox.Left + nameTextBox.Width);
            sizeLabel.Text = "ClientSize: " + ClientSize.Width + " x " + ClientSize.Height + Environment.NewLine
                           + "Size: " + Size.Width + " x " + Size.Height + Environment.NewLine
                           + "Right margin: " + rightMargin + " px";
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowSizes();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            ShowSizes();
        }
    }
}
