// DesignerCheck.cs - checks, without Visual Studio, what the Properties window does with ClientSize.
//
// It loads a form in a real Windows Forms design surface (the same designer classes Visual Studio uses
// for .NET Framework projects), then:
//   1. lists the properties the Properties window would show (Browsable = true, designer filters applied);
//   2. writes a new ClientSize through that same property descriptor, as the Properties window does;
//   3. asks the designer serializer for the code it would write in InitializeComponent.
// It does this for a plain Form and for ClientSizeForm (from ClientSizeDemo.exe).
//
// Build:  csc /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Design.dll
//             /r:..\ClientSizeDemo\bin\Debug\ClientSizeDemo.exe DesignerCheck.cs
// Run:    DesignerCheck.exe            (copy ClientSizeDemo.exe next to it first)
using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.CSharp;

static class DesignerCheck
{
    [STAThread]
    static void Main()
    {
        Check(typeof(Form));
        Check(typeof(ClientSizeDemo.ClientSizeForm));
    }

    static void Check(Type rootType)
    {
        Console.WriteLine("=== Root component: " + rootType.FullName);
        using (DesignSurface surface = new DesignSurface())
        {
            surface.BeginLoad(rootType);
            IDesignerHost host = (IDesignerHost)surface.GetService(typeof(IDesignerHost));
            Form root = (Form)host.RootComponent;

            // 1. What the Properties window shows.
            PropertyDescriptorCollection visible = TypeDescriptor.GetProperties(root, new Attribute[] { BrowsableAttribute.Yes });
            PropertyDescriptor clientSize = visible["ClientSize"];
            Console.WriteLine("ClientSize in the Properties window: " + (clientSize != null ? "yes, category " + clientSize.Category : "no"));
            Console.WriteLine("Before: ClientSize " + root.ClientSize + ", Size " + root.Size);
            if (clientSize == null)
            {
                return;
            }

            // 2. Write a new value the way the Properties window does.
            clientSize.SetValue(root, new Size(224, 96));
            Console.WriteLine("After writing 224; 96 in the Properties window: ClientSize " + root.ClientSize + ", Size " + root.Size);

            // 3. The code the designer would write in InitializeComponent.
            DesignerSerializationManager manager = new DesignerSerializationManager(surface);
            using (manager.CreateSession())
            {
                TypeCodeDomSerializer serializer = (TypeCodeDomSerializer)manager.GetSerializer(rootType, typeof(TypeCodeDomSerializer));
                if (serializer == null)
                {
                    serializer = new TypeCodeDomSerializer();
                }
                CodeTypeDeclaration type = serializer.Serialize(manager, root, host.Container.Components);
                StringWriter code = new StringWriter();
                new CSharpCodeProvider().GenerateCodeFromType(type, code, new CodeGeneratorOptions());
                foreach (string line in code.ToString().Split('\n'))
                {
                    if (line.Contains("Size"))
                    {
                        Console.WriteLine("Generated code: " + line.Trim());
                    }
                }
            }
        }
    }
}
