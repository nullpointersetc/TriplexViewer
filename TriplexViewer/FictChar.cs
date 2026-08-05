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
using Model3D_t = System.Windows.Media.Media3D.Model3D;
using ModelVisual3D_t = System.Windows.Media.Media3D.ModelVisual3D;
using Camera_t = System.Windows.Media.Media3D.Camera;
using GeometryModel3D_t = System.Windows.Media.Media3D.GeometryModel3D;
using MaterialGroup_t = System.Windows.Media.Media3D.MaterialGroup;
using DiffuseMaterial_t = System.Windows.Media.Media3D.DiffuseMaterial;
using SpecularMaterial_t = System.Windows.Media.Media3D.SpecularMaterial;
using SolidColorBrush_t = System.Windows.Media.SolidColorBrush;
using Color_t = System.Windows.Media.Color;

using Point3D_t = System.Windows.Media.Media3D.Point3D;
using Vector3D_t = System.Windows.Media.Media3D.Vector3D;
using MeshGeometry3D_t = System.Windows.Media.Media3D.MeshGeometry3D;

#if false
#endif

#if false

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

}
#endif

public sealed class FictionalCharacter
{
    public FictionalCharacter()
    {
        myDiffuseColor = Color_t.FromArgb(a: 0xff, r: 0xe6, g: 0xd6, b: 0x92);
        myDiffuseBrush = new SolidColorBrush_t(myDiffuseColor);
        myDiffuseMaterial = new DiffuseMaterial_t(myDiffuseBrush);

        Point3D_t firstCCW1 = new(x: West(25.0), y: Up(10.0), z: North(5.0));
        Point3D_t secondCCW1 = new(x: East(25.0), y: Up(8.0), z: North(5.0));
        Point3D_t thirdCCW1 = new(x: East(25.0), y: Up(8.0), z: South(17.0));

        Point3D_t fourthCCW1 = new(x: East(25.0), y: Up(20.0), z: North(5.0));
        Point3D_t fifthCCW1 = secondCCW1;
        Point3D_t sixthCCW1 = firstCCW1;

        myMeshGeometry = new MeshGeometry3D_t
        {
            Positions = [firstCCW1, secondCCW1, thirdCCW1,
                fourthCCW1, fifthCCW1, sixthCCW1],
        };

        GeometryModel3D_t myModel1 = new(myMeshGeometry, myDiffuseMaterial);

        myModelGroup = new Model3DGroup_t
        {
            Children = [myModel1]
        };
    }

    private static double East(double x) => x;
    private static double West(double x) => -x;
    private static double South(double z) => z;
    private static double North(double z) => -z;
    private static double Up(double y) => y;
    #if false
    private static double Down(double y) => -y;
    #endif

    public Model3D_t Model3D { get => myModelGroup; }


    public MeshGeometry3D_t MeshGeometry3D { get => myMeshGeometry; }
    public DiffuseMaterial_t DiffuseMaterial { get => myDiffuseMaterial; }
    public SolidColorBrush_t DiffuseBrush { get => myDiffuseBrush; }
    public Color_t DiffuseColor { get => myDiffuseColor; }

    private readonly Color_t myDiffuseColor;
    private readonly SolidColorBrush_t myDiffuseBrush;
    private readonly DiffuseMaterial_t myDiffuseMaterial;
    private readonly MeshGeometry3D_t myMeshGeometry;
    private readonly Model3DGroup_t myModelGroup;
}
#endregion "MainView.cs"
