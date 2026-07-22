#region class MainViewer
#pragma warning disable IDE0130
using System.Drawing.Text;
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
        System.Windows.Forms.RadioButton radio1 = new()
        {
            Text = "Scene 1"
        };

        System.Windows.Forms.RadioButton radio2 = new()
        {
            Text = "Scene 2"
        };

        System.Windows.Forms.RadioButton radio3 = new()
        {
            Text = "Scene 3"
        };

        System.Windows.Forms.RadioButton radio4 = new()
        {
            Text = "Scene 4"
        };

        System.Windows.Forms.RadioButton radio5 = new()
        {
            Text = "Scene 5"
        };

        System.Windows.Forms.RadioButton radio6 = new()
        {
            Text = "Scene 6"
        };

        System.Windows.Forms.RadioButton radio7 = new()
        {
            Text = "Scene 7"
        };

        System.Windows.Forms.RadioButton radio8 = new()
        {
            Text = "Scene 8"
        };

        imagePanel = new System.Windows.Forms.FlowLayoutPanel
        {
            Size = new Size(width: 150, height: 100),
            MinimumSize = new Size(width: 100, height: 1),
            MaximumSize = new Size(width: short.MaxValue, height: short.MaxValue),
            Dock = DockStyle.Fill,
            AutoScroll = true,
            AutoSize = false,
            FlowDirection = FlowDirection.TopDown
        };

        imagePanel.Controls.Add(radio1);
        imagePanel.Controls.Add(radio2);
        imagePanel.Controls.Add(radio3);
        imagePanel.Controls.Add(radio4);
        imagePanel.Controls.Add(radio5);
        imagePanel.Controls.Add(radio6);
        imagePanel.Controls.Add(radio7);
        imagePanel.Controls.Add(radio8);

        imageGroup = new System.Windows.Forms.GroupBox
        {
            Size = new Size(width: 150, height: 150),
            MinimumSize = new Size(width: 150, height: 1),
            MaximumSize = new Size(width: short.MaxValue, height: short.MaxValue),
            Text = "Scenes",
            Dock = DockStyle.Top,
            AutoSize = false
        };

        imageGroup.Controls.Add(imagePanel);

        parametersPanel = new System.Windows.Forms.FlowLayoutPanel
        {
            Size = new Size(width: 100, height: 300),
            MinimumSize = new Size(width: 100, height: 1),
            MaximumSize = new Size(width: short.MaxValue, height: short.MaxValue),
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = false
        };

        System.Windows.Forms.Label label0 = new() { Width = 100, Text = "Point 0:" };
        System.Windows.Forms.Label label1 = new() { Width = 20, Text = "X=" };
        System.Windows.Forms.TextBox textBox1 = new() { Width = 20 };
        System.Windows.Forms.Label label2 = new() { Width = 20, Text = "Y=" };
        System.Windows.Forms.TextBox textBox2 = new() { Width = 20 };
        System.Windows.Forms.Label label3 = new() { Width = 20, Text = "Z=" };
        System.Windows.Forms.TextBox textBox3 = new() { Width = 20 };

        parametersPanel.Controls.Add(label0);
        parametersPanel.Controls.Add(label1);
        parametersPanel.Controls.Add(textBox1);
        parametersPanel.Controls.Add(label2);
        parametersPanel.Controls.Add(textBox2);
        parametersPanel.Controls.Add(label3);
        parametersPanel.Controls.Add(textBox3);

        parametersGroup = new System.Windows.Forms.GroupBox
        {
            Size = new Size(width: 100, height: 300),
            MinimumSize = new Size(width: 100, height: 100),
            MaximumSize = new Size(width: short.MaxValue, height: short.MaxValue),
            AutoSize = false,
            Text = "Parameters",
            Dock = DockStyle.Bottom
        };

        parametersGroup.Controls.Add(parametersPanel);

        controlPanel = new System.Windows.Forms.Panel
        {
            Size = new Size(width: 300, height: 300),
            MinimumSize = new Size(width: 300, height: 1),
            MaximumSize = new Size(width: 300, height: short.MaxValue),
            AutoSize = false,
            Dock = DockStyle.Right,
        };

        controlPanel.Controls.Add(imageGroup);
        controlPanel.Controls.Add(parametersGroup);

        AutoScaleDimensions = new SizeF(width: 8F, height: 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(width: 800, height: 450);
        Controls.Add(controlPanel);
        Name = "MainViewer";
        Text = "Triplex Viewer Test Program";
        ResumeLayout(performLayout: true);
    }

    private readonly System.Windows.Forms.Panel controlPanel;
    private readonly System.Windows.Forms.GroupBox imageGroup;
    private readonly System.Windows.Forms.FlowLayoutPanel imagePanel;
    private readonly System.Windows.Forms.GroupBox parametersGroup;
    private readonly System.Windows.Forms.FlowLayoutPanel parametersPanel;
}
#endregion class MainViewer
