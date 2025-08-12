using NUnit.Framework;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;
using System.Runtime.Serialization;

namespace SimpleRecursiveRenderer.Tests
{
    [TestFixture]
    public class MouseRayCast
    {
        [Test]
        public void FrontPlane()
        {
            // :::: Tests the user clicking the centre of the screen with a plane in front of the camera, checking basic ray casting ::::

            World world = new World(new Models.Object[] {
                new Models.Object(Mesh.Floor(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(float.Pi / 2, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "")
            }, new Camera(new Vector3(0, 0, 1), Quaternion.Identity), Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(2, 2);
            preview.world = world;

            preview.InitialiseData();

            Ray ray = preview.MouseRayCast(new Vector2(1, 1));

            Assert.That(ray.hit);
            Assert.That(ray.hit_position.X, Is.EqualTo(0).Within(0.01f));
            Assert.That(ray.hit_position.Y, Is.EqualTo(0).Within(0.01f));
            Assert.That(ray.hit_position.Z, Is.EqualTo(0).Within(0.01f));
            Assert.AreEqual(new Vector3(0, 0, 1), ray.hit_normal);
        }

        [Test]
        public void FrontCube()
        {
            // :::: Tests the user clicking the centre of the screen with a cube in front of the camera, checking ray casting with more complex meshes ::::

            World world = new World(new Models.Object[] {
                new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "")
            }, new Camera(new Vector3(0, 0, 2), Quaternion.Identity), Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(2, 2);
            preview.world = world;

            preview.InitialiseData();

            Ray ray = preview.MouseRayCast(new Vector2(1, 1));

            Assert.That(ray.hit);
            Assert.That(ray.hit_position.X, Is.EqualTo(0).Within(0.01f));
            Assert.That(ray.hit_position.Y, Is.EqualTo(0).Within(0.01f));
            Assert.That(ray.hit_position.Z, Is.EqualTo(1).Within(0.01f));
            Assert.AreEqual(new Vector3(0, 0, 1), ray.hit_normal);
        }

        [Test]
        public void RotCube()
        {
            // :::: Tests the user clicking the centre of the screen with a rotated cube in front of the camera, checking rotated surfaces ::::

            Models.Object cube = new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(float.Pi / 4, float.Pi / 4, 0), Vector3.One, Material.Diffuse(Color4.Black), "");

            World world = new World(new Models.Object[] { cube }, new Camera(new Vector3(0, 0, 3), Quaternion.Identity), Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(2, 2);
            preview.world = world;

            preview.InitialiseData();

            Ray ray = preview.MouseRayCast(new Vector2(1, 1));

            Assert.That(ray.hit);
            Assert.That(ray.hit_position.X, Is.EqualTo(0).Within(0.0001f));
            Assert.That(ray.hit_position.Y, Is.EqualTo(0).Within(0.0001f));
            Assert.That(ray.hit_position.Z, Is.EqualTo(1.41421342f).Within(0.0001f));
            Assert.That(ray.hit_normal.X, Is.EqualTo(0).Within(0.0001f));
            Assert.That(ray.hit_normal.Y, Is.EqualTo(-0.707106709f).Within(0.0001f));
            Assert.That(ray.hit_normal.Z, Is.EqualTo(-0.707106709f).Within(0.0001f));
        }

        [Test]
        public void MultipleCubes()
        {
            // :::: Tests the user clicking the centre and right of the screen with two cubes on the screen, checking multiple objects ::::

            Models.Object cube1 = new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "cube1");
            Models.Object cube2 = new Models.Object(Mesh.DefaultCube(), new Vector3(2, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "cube2");

            World world = new World(new Models.Object[] { cube1, cube2 }, 
                new Camera(new Vector3(10.075363f, 5.843392f, 13.253492f), new Quaternion(-0.18362364f, 0.31325823f, 0.061871555f, 0.92969376f)),
                Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(10, 10);
            preview.world = world;

            preview.InitialiseData();

            Ray ray1 = preview.MouseRayCast(new Vector2(5, 5));

            Assert.That(ray1.hit);
            Assert.AreSame(ray1.hit_obj, cube1);

            Ray ray2 = preview.MouseRayCast(new Vector2(7, 5));

            Assert.That(ray2.hit);
            Assert.AreSame(ray2.hit_obj, cube2);
        }

        [Test]
        public void Floor()
        {
            // :::: Tests the user clicking the centre and top of the screen with a horizontal floor with a zoomed out camera, checking a large scale ::::

            Models.Object floor = new Models.Object(Mesh.Floor(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "");

            World world = new World(new Models.Object[] { floor },
                new Camera(new Vector3(0, 200, 200), Quaternion.FromEulerAngles(-float.Pi / 4, 0, 0)), Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(10, 10);
            preview.world = world;

            preview.InitialiseData();

            Ray ray1 = preview.MouseRayCast(new Vector2(5, 5));

            Assert.That(ray1.hit);
            Assert.AreSame(ray1.hit_obj, floor);

            Ray ray2 = preview.MouseRayCast(new Vector2(5, 1));

            Assert.IsFalse(ray2.hit);
        }

        [Test]
        public void FloorClose()
        {
            // :::: Tests the user clicking the centre of the screen with two different zoomed levels, checking for a specific bug with meshes off screen ::::

            Models.Object floor = new Models.Object(Mesh.Floor(), new Vector3(0, -1, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "");

            World world1 = new World(new Models.Object[] { floor },
                new Camera(new Vector3(0, 49.204586f, 50.204575f), new Quaternion(-0.38268346f, 0, 0, 0.9238795f)),
                Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(2, 2);
            preview.world = world1;

            preview.InitialiseData();

            Ray ray1 = preview.MouseRayCast(new Vector2(1, 1));

            Assert.That(ray1.hit);

            World world2 = new World(new Models.Object[] { floor },
                new Camera(new Vector3(0, 48.49748f, 49.49747f), new Quaternion(-0.38268346f, 0, 0, 0.9238795f)),
                Material.Background(), new Vector2i(10, 10), 10, 1);

            preview.world = world2;

            Ray ray2 = preview.MouseRayCast(new Vector2(1, 1));

            Assert.That(ray2.hit);
        }

        [Test]
        public void FloorWithCube()
        {
            // :::: Tests the user clicking the centre and top of the screen with a floor and a cube, checking objects in front of others ::::

            Models.Object floor = new Models.Object(Mesh.Floor(), new Vector3(0, -1, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "");
            Models.Object cube = new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), Vector3.One, Material.Diffuse(Color4.Black), "");

            World world = new World(new Models.Object[] { floor, cube },
                new Camera(new Vector3(0.0f, 20.0f, 20.0f), Quaternion.FromEulerAngles(-float.Pi / 4, 0, 0)),
                Material.Background(), new Vector2i(10, 10), 10, 1);

            // Creates a blank preview object, then manually sets the data,
            // this is to avoid running any OpenGL code, which will not work in a test
            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(10, 10);
            preview.world = world;

            preview.InitialiseData();

            Ray ray1 = preview.MouseRayCast(new Vector2(5, 5));

            Assert.That(ray1.hit_obj, Is.EqualTo(cube));

            Ray ray2 = preview.MouseRayCast(new Vector2(5, 1));

            Assert.That(ray2.hit_obj, Is.EqualTo(floor));
        }
    }
}