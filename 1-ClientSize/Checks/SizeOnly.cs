// SizeOnly.cs - a form whose outer Size is set to 224 x 135, the only size the Properties window of a
// plain Form lets you type. The label shows the inner width and the right edge of the text box.
// Measure it with:  .\RuntimeCheck.ps1 -Exe SizeOnly.exe
//
// Build:  csc /target:winexe /r:System.Windows.Forms.dll /r:System.Drawing.dll SizeOnly.cs
using System;
using System.Drawing;
using System.Windows.Forms;

class SizeOnly : Form
{
    TextBox box = new TextBox();
    Label info = new Label();

    // The window appears without taking the focus.
    protected override bool ShowWithoutActivation { get { return true; } }

    SizeOnly()
    {
        box.Location = new Point(12, 12);
        box.Size = new Size(200, 20);
        info.Location = new Point(12, 44);
        info.Size = new Size(200, 40);
        Controls.Add(box);
        Controls.Add(info);
        Size = new Size(224, 135);
        Text = "Size only";
        Load += delegate { info.Text = "Client " + ClientSize.Width + "x" + ClientSize.Height + " box right " + box.Right; };
    }

    [STAThread]
    static void Main()
    {
        Application.Run(new SizeOnly());
    }
}
