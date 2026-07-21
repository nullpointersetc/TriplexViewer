#region class MainViewer
#pragma warning disable IDE0130
using Description = System.ComponentModel.DescriptionAttribute;
using STAThreadAttrib = System.STAThreadAttribute;

namespace NullPointersEtc.TriplexView;

public class MainViewer : System.Windows.Forms.Form
{
    [Description("The main entry point for the application"),
    STAThreadAttrib]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainViewer());
    }


    public MainViewer()
    {
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Name = "MainViewer";
        Text = "Triplex Viewer Test Program";
        ResumeLayout(performLayout: true);
    }
}
#endregion class MainViewer
