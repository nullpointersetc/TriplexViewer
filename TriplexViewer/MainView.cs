#region "MainView.cs"

namespace NullPointersEtc.TriplexViewer;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

using PerspectiveCamera_t = System.Windows.Media.Media3D.PerspectiveCamera;
using AxisAngleRotation3D_t = System.Windows.Media.Media3D.AxisAngleRotation3D;
using Transform3DGroup_t = System.Windows.Media.Media3D.Transform3DGroup;
using Transform3DCollection_t = System.Windows.Media.Media3D.Transform3DCollection;
using RotateTransform3D_t = System.Windows.Media.Media3D.RotateTransform3D;
using Model3DGroup_t = System.Windows.Media.Media3D.Model3DGroup;
using ModelVisual3D_t = System.Windows.Media.Media3D.ModelVisual3D;
using Camera_t = System.Windows.Media.Media3D.Camera;
using GeometryModel3D_t = System.Windows.Media.Media3D.GeometryModel3D;
using MaterialGroup_t = System.Windows.Media.Media3D.MaterialGroup;
using DiffuseMaterial_t = System.Windows.Media.Media3D.DiffuseMaterial;
using SpecularMaterial_t = System.Windows.Media.Media3D.SpecularMaterial;
using SolidColorBrush_t = System.Windows.Media.SolidColorBrush;
using Color_t = System.Windows.Media.Color;
using Button_t = System.Windows.Controls.Button;
using RoutedEventArgs_t = System.Windows.RoutedEventArgs;
using RoutedEventHandler_t = System.Windows.RoutedEventHandler;

using ToolBar_t = System.Windows.Controls.ToolBar;
using VerticalAlignment_t = System.Windows.VerticalAlignment;
using HorizontalAlignment_t = System.Windows.HorizontalAlignment;

using Point3D_t = System.Windows.Media.Media3D.Point3D;
using Vector3D_t = System.Windows.Media.Media3D.Vector3D;
using MeshGeometry3D_t = System.Windows.Media.Media3D.MeshGeometry3D;

public class MainView : System.Windows.Application
{
    [System.@STAThreadAttribute]
    public static void Main()
    {
        var app = new MainView();
        app.Run(new MainWindow());
    }
}



public class MainWindow : System.Windows.Window
{
    private readonly Viewport3D _viewport;
    private readonly PerspectiveCamera_t _camera;

    private readonly AxisAngleRotation3D_t _yawRotation
        = new(new Vector3D_t(x: 0, y: 1, z: 0), angle: -20);
    private readonly AxisAngleRotation3D_t _pitchRotation
        = new(new Vector3D_t(x: 1, y: 0, z: 0), angle: -12);

    private Point _lastMousePos;
    private bool _isDragging;
    private double _cameraDistance;
    private Vector3D _cameraDirection;
    private readonly Point3D _lookAt = new(0, 2, 0);

    public MainWindow()
    {
        Title = "3D House in Sunlight";
        Width = 1000;
        Height = 700;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        // Root grid
        var root = new Grid();
        Content = root;

        // Background gradient
        root.Background = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1),
            GradientStops =
                {
                    new GradientStop((Color)ColorConverter.ConvertFromString("#FF3E8FD4"), 0),
                    new GradientStop((Color)ColorConverter.ConvertFromString("#FFBFE3F7"), 0.55),
                    new GradientStop((Color)ColorConverter.ConvertFromString("#FFF6E3AE"), 1)
                }
        };

        // Decorative sun canvas
        var canvas = new Canvas { IsHitTestVisible = false };
        root.Children.Add(canvas);

        var glow = new Ellipse
        {
            Width = 260,
            Height = 260,
            Opacity = 0.55,
            Fill = new RadialGradientBrush
            {
                GradientStops =
                    {
                        new GradientStop((Color)ColorConverter.ConvertFromString("#FFFFF6C8"), 0),
                        new GradientStop((Color)ColorConverter.ConvertFromString("#00FFF6C8"), 1)
                    }
            }
        };
        Canvas.SetLeft(glow, 680);
        Canvas.SetTop(glow, 10);
        canvas.Children.Add(glow);

        var sun = new Ellipse
        {
            Width = 72,
            Height = 72,
            Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFF6C0")),
            Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = (Color)ColorConverter.ConvertFromString("#FFFFE9A0"),
                BlurRadius = 40,
                ShadowDepth = 0,
                Opacity = 0.9
            }
        };
        Canvas.SetLeft(sun, 784);
        Canvas.SetTop(sun, 114);
        canvas.Children.Add(sun);

        myCharacter = new FictionalCharacter();

        _camera = NewPerspectiveCamera();

        _viewport = NewViewport(_camera,
            pitch: _pitchRotation, yaw: _yawRotation);

        root.Children.Add(_viewport);

        // Camera orbit setup
        var camPos = _camera.Position;
        _cameraDirection = _lookAt - camPos;
        _cameraDistance = _cameraDirection.Length;
        _cameraDirection.Normalize();

        root.Children.Add(NewCameraControlBar());
    }


    private static PerspectiveCamera_t NewPerspectiveCamera()
        => new()
        {
            Position = new Point3D_t(x: 0.0, y: 20.0, z: 30.0),
            LookDirection = new Vector3D_t(x: 0.0, y: -20.0, z: -30.0),
            UpDirection = new Vector3D_t(x: 0.0, y: 1.0, z: 0.0),
            FieldOfView = 45
        };

    private Viewport3D NewViewport(Camera_t camera,
        AxisAngleRotation3D_t pitch,
        AxisAngleRotation3D_t yaw)
    {
        Viewport3D viewport = new()
        {
            Camera = camera
        };

        viewport.MouseLeftButtonDown += Viewport_MouseLeftButtonDown;
        viewport.MouseLeftButtonUp += Viewport_MouseLeftButtonUp;
        viewport.MouseMove += Viewport_MouseMove;
        viewport.MouseWheel += Viewport_MouseWheel;

        viewport.Children.Add(new ModelVisual3D_t
        {
            Content = BuildScene(myCharacter),
            Transform = NewTransform3DGroup(pitch: pitch, yaw: yaw)
        });

        return viewport;
    }

    private static Transform3DGroup_t NewTransform3DGroup(
        AxisAngleRotation3D_t pitch,
        AxisAngleRotation3D_t yaw)
        => new Transform3DGroup_t()
        {
            Children = new Transform3DCollection_t
            {
                new RotateTransform3D_t(pitch),
                new RotateTransform3D_t(yaw)
            }
        };

    private static Model3DGroup_t BuildScene(
        FictionalCharacter fchar)
    {
        Model3DGroup_t _sceneGroup = new();

        // --- Lighting: warm directional "sun" plus cool ambient/fill light ---
        _sceneGroup.Children.Add(new AmbientLight(Color.FromRgb(70, 80, 100)));
        _sceneGroup.Children.Add(new DirectionalLight(
            Color.FromRgb(255, 244, 214), new Vector3D(-0.55, -0.85, -0.4)));
        _sceneGroup.Children.Add(new DirectionalLight(
            Color.FromRgb(70, 85, 120), new Vector3D(0.6, 0.3, 0.7)));

        // --- Ground ---
        var groundMesh = new MeshGeometry3D();
        AddQuad(groundMesh,
            new Point3D(-20, -0.01, -20), new Point3D(-20, -0.01, 20),
            new Point3D(20, -0.01, 20), new Point3D(20, -0.01, -20));
        _sceneGroup.Children.Add(new GeometryModel3D(
            groundMesh, new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(94, 145, 73)))));

        _sceneGroup.Children.Add(fchar.Model3D);

        // --- Walls (main house box) ---
        var wallMesh = new MeshGeometry3D();
        AddBox(wallMesh, -3, 3, 0, 3, -2, 2);
        var wallMaterial = new MaterialGroup();
        wallMaterial.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(230, 214, 178))));
        wallMaterial.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromRgb(35, 35, 35)), 8));
        _sceneGroup.Children.Add(new GeometryModel3D(wallMesh, wallMaterial));

        // --- Gable roof ---
        var roofMesh = new MeshGeometry3D();
        var ridgeLeft = new Point3D(-3.3, 5, 0);
        var ridgeRight = new Point3D(3.3, 5, 0);
        var eaveLeftFront = new Point3D(-3.3, 3, 2.3);
        var eaveRightFront = new Point3D(3.3, 3, 2.3);
        var eaveLeftBack = new Point3D(-3.3, 3, -2.3);
        var eaveRightBack = new Point3D(3.3, 3, -2.3);

        AddQuad(roofMesh, ridgeLeft, eaveLeftFront, eaveRightFront, ridgeRight);   // sun-facing slope
        AddQuad(roofMesh, ridgeRight, eaveRightBack, eaveLeftBack, ridgeLeft);      // back slope

        #region "Left gable"
        AddTriangle(roofMesh,
            firstCCW: new Point3D_t(x: -3, y: 3, z: -2),
            secondCCW: new Point3D_t(x: -3, y: 3, z: 2),
            thirdCCW: new Point3D_t(x: -3, y: 5, z: 0));
        #endregion

        #region "Right gable"
        AddTriangle(roofMesh,
            firstCCW: new Point3D_t(x: 3, y: 3, z: 2),
            secondCCW: new Point3D_t(x: 3, y: 3, z: -2),
            thirdCCW: new Point3D_t(x: 3, y: 5, z: 0));
        #endregion

        _sceneGroup.Children.Add(new GeometryModel3D(
            roofMesh, new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(139, 58, 45)))));

        // --- Chimney ---
        var chimneyMesh = new MeshGeometry3D();
        AddBox(chimneyMesh, 1.0, 1.5, 3.6, 6.2, 0.2, 0.7);
        _sceneGroup.Children.Add(new GeometryModel3D(
            chimneyMesh, new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(120, 80, 70)))));

        // --- Door (front, sun-facing wall) ---
        var doorMesh = new MeshGeometry3D();
        AddQuad(doorMesh,
            new Point3D(-0.5, 0, 2.02), new Point3D(0.5, 0, 2.02),
            new Point3D(0.5, 1.7, 2.02), new Point3D(-0.5, 1.7, 2.02));
        _sceneGroup.Children.Add(new GeometryModel3D(
            doorMesh, new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(90, 55, 35)))));

        // --- Windows ---
        var windowMaterial = new MaterialGroup();
        windowMaterial.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(170, 215, 235))));
        windowMaterial.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(70, 65, 30))));

        var window1 = new MeshGeometry3D();
        AddQuad(window1,
            new Point3D(-2.2, 1.2, 2.02), new Point3D(-1.3, 1.2, 2.02),
            new Point3D(-1.3, 2.1, 2.02), new Point3D(-2.2, 2.1, 2.02));
        _sceneGroup.Children.Add(new GeometryModel3D(window1, windowMaterial));

        var window2 = new MeshGeometry3D();
        AddQuad(window2,
            new Point3D(1.3, 1.2, 2.02), new Point3D(2.2, 1.2, 2.02),
            new Point3D(2.2, 2.1, 2.02), new Point3D(1.3, 2.1, 2.02));
        _sceneGroup.Children.Add(new GeometryModel3D(window2, windowMaterial));

        var sideWindow = new MeshGeometry3D();
        AddQuad(sideWindow,
            firstCCW: new Point3D_t(3.01, 2.1, -0.6),
            secondCCW: new Point3D_t(3.01, 2.1, 0.4),
            thirdCCW: new Point3D_t(3.01, 1.3, 0.4),
            fourthCCW: new Point3D_t(3.01, 1.3, -0.6));
        _sceneGroup.Children.Add(new GeometryModel3D(sideWindow, windowMaterial));

        return _sceneGroup;
    }

    // --- Mesh-building helpers -------------------------------------------------

    private static void AddQuad(
        MeshGeometry3D_t mesh,
        Point3D_t firstCCW, Point3D_t secondCCW,
        Point3D_t thirdCCW, Point3D_t fourthCCW)
    {
        Vector3D_t normal = Normal(firstCCW, secondCCW, thirdCCW);

        int firstIndex = mesh.Positions.Count;
        mesh.Positions.Add(firstCCW);
        mesh.Normals.Add(normal);

        int secondIndex = firstIndex + 1;
        mesh.Positions.Add(secondCCW);
        mesh.Normals.Add(normal);

        int thirdIndex = firstIndex + 2;
        mesh.Positions.Add(thirdCCW);
        mesh.Normals.Add(normal);

        int fourthIndex = firstIndex + 3;
        mesh.Positions.Add(fourthCCW);
        mesh.Normals.Add(normal);

        mesh.TriangleIndices.Add(firstIndex);
        mesh.TriangleIndices.Add(secondIndex);
        mesh.TriangleIndices.Add(thirdIndex);

        mesh.TriangleIndices.Add(firstIndex);
        mesh.TriangleIndices.Add(thirdIndex);
        mesh.TriangleIndices.Add(fourthIndex);
    }

    private static void AddTriangle(
        MeshGeometry3D_t mesh, Point3D_t firstCCW,
        Point3D_t secondCCW, Point3D_t thirdCCW)
    {
        Vector3D_t normal = Normal(firstCCW, secondCCW, thirdCCW);

        int firstIndex = mesh.Positions.Count;
        mesh.Positions.Add(firstCCW);
        mesh.Normals.Add(normal);

        int secondIndex = firstIndex + 1;
        mesh.Positions.Add(secondCCW);
        mesh.Normals.Add(normal);

        int thirdIndex = firstIndex + 2;
        mesh.Positions.Add(thirdCCW);
        mesh.Normals.Add(normal);

        mesh.TriangleIndices.Add(firstIndex);
        mesh.TriangleIndices.Add(secondIndex);
        mesh.TriangleIndices.Add(thirdIndex);
    }

    private static Vector3D_t Normal(
        Point3D_t firstCCW,
        Point3D_t secondCCW, Point3D_t thirdCCW)
    {
        Vector3D_t v1 = secondCCW - firstCCW;
        Vector3D_t v2 = thirdCCW - firstCCW;
        Vector3D_t n = Vector3D_t.CrossProduct(v1, v2);
        n.Normalize();
        return n;
    }

    // Axis-aligned box, all faces outward-facing except the (hidden) bottom.
    private static void AddBox(MeshGeometry3D mesh, double xMin, double xMax, double yMin, double yMax, double zMin, double zMax)
    {
        var a = new Point3D(xMin, yMin, zMin);
        var b = new Point3D(xMax, yMin, zMin);
        var c = new Point3D(xMax, yMin, zMax);
        var d = new Point3D(xMin, yMin, zMax);
        var e = new Point3D(xMin, yMax, zMin);
        var f = new Point3D(xMax, yMax, zMin);
        var g = new Point3D(xMax, yMax, zMax);
        var h = new Point3D(xMin, yMax, zMax);

        AddQuad(mesh, d, c, g, h); // front  (+z)
        AddQuad(mesh, b, a, e, f); // back   (-z)
        AddQuad(mesh, c, b, f, g); // right  (+x)
        AddQuad(mesh, a, d, h, e); // left   (-x)
        AddQuad(mesh, e, h, g, f); // top    (+y)
    }

    // Mouse handlers (copied exactly from your code-behind)
    private void Viewport_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _isDragging = true;
        _lastMousePos = e.GetPosition(_viewport);
        _viewport.CaptureMouse();
    }

    private void Viewport_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _isDragging = false;
        _viewport.ReleaseMouseCapture();
    }

    private void Viewport_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isDragging) return;

        var pos = e.GetPosition(_viewport);
        var delta = pos - _lastMousePos;
        _lastMousePos = pos;

        _yawRotation.Angle -= delta.X * 0.4;
        _pitchRotation.Angle = Math.Max(-80, Math.Min(80, _pitchRotation.Angle - delta.Y * 0.4));
    }

    private void Viewport_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        _cameraDistance = Math.Max(5, Math.Min(35, _cameraDistance - e.Delta * 0.01));
        _camera.Position = _lookAt - _cameraDirection * _cameraDistance;
    }


    private ToolBar_t NewCameraControlBar()
    {
        ToolBar_t bar = new()
        {
            VerticalAlignment = VerticalAlignment_t.Bottom,
            HorizontalAlignment = HorizontalAlignment_t.Center
        };

        bar.Items.Add(NewLeftYawButton());
        bar.Items.Add(NewRightYawButton());
        bar.Items.Add(NewPitchUpButton());
        bar.Items.Add(NewPitchDownButton());
        bar.Items.Add(NewCloseUpButton());
        bar.Items.Add(NewPullOutButton());
        return bar;
    }

    private Button_t NewLeftYawButton()
    {
        Button_t button = new() { Content = "Yaw left" };
        button.Click += new RoutedEventHandler_t(OnLeftYawButtonClicked);
        return button;
    }


    private void OnLeftYawButtonClicked(
        object? s, RoutedEventArgs_t e)
    {
        _yawRotation.Angle += 60.0;
    }


    private Button_t NewRightYawButton()
    {
        Button_t button = new() { Content = "Yaw right" };
        button.Click += new RoutedEventHandler_t(OnRightYawButtonClicked);
        return button;
    }


    private void OnRightYawButtonClicked(
        object? s, RoutedEventArgs_t e)
    {
        _yawRotation.Angle -= 60.0;
    }


    private Button_t NewPitchUpButton()
    {
        Button_t button = new() { Content = "Pitch up" };
        button.Click += new RoutedEventHandler_t(OnPitchUpButtonClicked);
        return button;
    }


    private void OnPitchUpButtonClicked(
        object? s, RoutedEventArgs_t e)
    {
        _pitchRotation.Angle += 22.5;
    }


    private Button_t NewPitchDownButton()
    {
        Button button = new() { Content = "Pitch down" };
        button.Click += new RoutedEventHandler_t(OnPitchDownButtonClicked);
        return button;
    }


    private void OnPitchDownButtonClicked(
        object? s, RoutedEventArgs_t e)
    {
        _pitchRotation.Angle -= 22.5;
    }


    private Button_t NewCloseUpButton()
    {
        Button_t button = new() { Content = "Close in" };
        button.Click += new RoutedEventHandler_t(OnCloseUpButtonClicked);
        return button;
    }


    private void OnCloseUpButtonClicked(
        object? s, RoutedEventArgs_t e)
    {
        _cameraDistance = Math.Max(5.0, _cameraDistance - 5.0);
        _camera.Position = _lookAt - _cameraDirection * _cameraDistance;
    }


    private Button_t NewPullOutButton()
    {
        Button_t button=new () { Content="Pull out"};
        button.Click += new RoutedEventHandler_t(OnPullOutButtonClicked);
        return button;
    }


    private void OnPullOutButtonClicked(
        object? s, RoutedEventArgs_t e)
    {
        _cameraDistance = Math.Min(50.0, _cameraDistance + 5.0);
        _camera.Position = _lookAt - _cameraDirection * _cameraDistance;
    }

    private readonly FictionalCharacter myCharacter;
}
#endregion "MainView.cs"
