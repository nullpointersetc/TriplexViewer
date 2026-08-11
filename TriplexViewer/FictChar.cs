#region "MainView.cs"
#pragma warning disable IDE0130

namespace NullPointersEtc.TriplexViewer;

using Model3DGroup_t = System.Windows.Media.Media3D.Model3DGroup;
using Model3D_t = System.Windows.Media.Media3D.Model3D;
using GeometryModel3D_t = System.Windows.Media.Media3D.GeometryModel3D;
using DiffuseMaterial_t = System.Windows.Media.Media3D.DiffuseMaterial;
using SolidColorBrush_t = System.Windows.Media.SolidColorBrush;
using Color_t = System.Windows.Media.Color;
using Colors_t = System.Windows.Media.Colors;

using Point3D_t = System.Windows.Media.Media3D.Point3D;
using Point3DCollection_t = System.Windows.Media.Media3D.Point3DCollection;
using MeshGeometry3D_t = System.Windows.Media.Media3D.MeshGeometry3D;
using System.Security.AccessControl;
using System.Windows.Media.Animation;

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

        SolidColorBrush_t myInnerBrush=new(Colors_t.AliceBlue);
        DiffuseMaterial_t myInnerMaterial=new(myInnerBrush);

        SolidColorBrush_t myOuterBrush=new(Colors_t.BlanchedAlmond);
        DiffuseMaterial_t myOuterMaterial=new(myOuterBrush);

        double XA = West(25.0), XB = West(15.0);
        double YC = Up(8.0), YD = Up(12.0);
        double ZE = South(15.0), ZF = South(5.0), ZG = North(5.0);

        pointACE = new Point3D_t(x: XA, y: YC, z: ZE);
        pointACF = new Point3D_t(x: XA, y: YC, z: ZF);
        pointACG = new Point3D_t(x: XA, y: YC, z: ZG);

        pointADE = new Point3D_t(x: XA, y: YD, z: ZE);
        pointADF = new Point3D_t(x: XA, y: YD, z: ZF);
        pointADG = new Point3D_t(x: XA, y: YD, z: ZG);

        pointBCE = new Point3D_t(x: XB, y: YC, z: ZE);
        pointBCF = new Point3D_t(x: XB, y: YC, z: ZF);
        pointBCG = new Point3D_t(x: XB, y: YC, z: ZG);

        pointBDE = new Point3D_t(x: XB, y: YD, z: ZE);
        pointBDF = new Point3D_t(x: XB, y: YD, z: ZF);
        pointBDG = new Point3D_t(x: XB, y: YD, z: ZG);

        Point3DCollection_t outside=new();
        outside.Add(pointACE);
        outside.Add(pointBDE);
        outside.Add(pointADE);

        outside.Add(pointACE);
        outside.Add(pointBCE);
        outside.Add(pointBDE);

        outside.Add(pointBCE);
        outside.Add(pointBDF);
        outside.Add(pointBDE);

        outside.Add(pointBCE);
        outside.Add(pointBCF);
        outside.Add(pointBDF);

        outside.Add(pointBCF);
        outside.Add(pointBDG);
        outside.Add(pointBDF);

        outside.Add(pointBCF);
        outside.Add(pointBCG);
        outside.Add(pointBDG);

        outside.Add(pointBCG);
        outside.Add(pointADG);
        outside.Add(pointBDG);

        outside.Add(pointBCG);
        outside.Add(pointACG);
        outside.Add(pointADG);

        outside.Add(pointACG);
        outside.Add(pointADF);
        outside.Add(pointADG);

        outside.Add(pointACG);
        outside.Add(pointACF);
        outside.Add(pointADF);

        outside.Add(pointACF);
        outside.Add(pointADE);
        outside.Add(pointADF);

        outside.Add(pointACF);
        outside.Add(pointACE);
        outside.Add(pointADE);

        outside.Add(pointACE);
        outside.Add(pointACG);
        outside.Add(pointBCG);

        outside.Add(pointACE);
        outside.Add(pointBCG);
        outside.Add(pointBCE);

        outside.Add(pointADE);
        outside.Add(pointBDF);
        outside.Add(pointADF);

        outside.Add(pointADE);
        outside.Add(pointBDE);
        outside.Add(pointBDF);

        myMeshGeometry = new MeshGeometry3D_t
        {
            Positions = outside
        };

        GeometryModel3D_t myModel1 = new(myMeshGeometry, myOuterMaterial);

        Point3DCollection_t inside=new();
        inside.Add(pointACE);
        
        inside.Add(pointADE);
inside.Add(pointBDE);

        inside.Add(pointACE);
        
        inside.Add(pointBDE);
inside.Add(pointBCE);

        inside.Add(pointBCE);
        
        inside.Add(pointBDE);
inside.Add(pointBDF);

        inside.Add(pointBCE);
        
        inside.Add(pointBDF);
inside.Add(pointBCF);

        inside.Add(pointBCF);
        
        inside.Add(pointBDF);
inside.Add(pointBDG);

        inside.Add(pointBCF);
        
        inside.Add(pointBDG);
inside.Add(pointBCG);

        inside.Add(pointBCG);
        
        inside.Add(pointBDG);
inside.Add(pointADG);

        inside.Add(pointBCG);
        
        inside.Add(pointADG);
inside.Add(pointACG);

        inside.Add(pointACG);
        
        inside.Add(pointADG);
inside.Add(pointADF);

        inside.Add(pointACG);
        
        inside.Add(pointADF);
inside.Add(pointACF);

        inside.Add(pointACF);
        
        inside.Add(pointADF);
inside.Add(pointADE);

        inside.Add(pointACF);
        
        inside.Add(pointADE);
inside.Add(pointACE);

        inside.Add(pointACE);
        
        inside.Add(pointBCG);
inside.Add(pointACG);

        inside.Add(pointACE);
        
        inside.Add(pointBCE);
inside.Add(pointBCG);

        inside.Add(pointADE);
        
        inside.Add(pointADF);
inside.Add(pointBDF);

        inside.Add(pointADE);
        
        inside.Add(pointBDF);
inside.Add(pointBDE);

        myMeshGeometry = new MeshGeometry3D_t
        {
            Positions = inside
        };

        GeometryModel3D_t myModel2 = new(myMeshGeometry, myInnerMaterial);


        myModelGroup = new Model3DGroup_t
        {
            Children = [myModel1, myModel2]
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

    /*             ADG_______________BDG
    **              /|             /|
    **             / |            / |
    **            /  |           /  |
    **        ADF/___|__________/BDF|
    **          /|   |         /|   |
    **         / |ACG|________/_|___|BCG
    **        /  |  /        /  |  /
    **    ADE/___|_/________/BDE| /
    **       |   |/         |   |/
    **       |ACF/__________|___/BCF
    **       |  /           |  /
    **       | /            | /
    **       |/             |/
    **    ACE/______________/BCE
    */

    private Point3D_t pointACE, pointACF, pointACG;
    private Point3D_t pointADE, pointADF, pointADG;
    private Point3D_t pointBCE, pointBCF, pointBCG;
    private Point3D_t pointBDE, pointBDF, pointBDG;
}
#endregion "MainView.cs"
