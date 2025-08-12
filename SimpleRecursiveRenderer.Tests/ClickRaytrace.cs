using NUnit.Framework;
using OpenTK.Mathematics;
using SimpleRecursiveRenderer.Models;
using System.Runtime.Serialization;

namespace SimpleRecursiveRenderer.Tests
{
    [TestFixture]
    public class ClickRaytrace
    {
        [Test]
        public void FrontPlane()
        {
            World world = new World(Color4.Black, new Models.Object[] {
                new Models.Object(Mesh.Floor(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(float.Pi / 2, 0, 0), new Color4(0, 0, 0, 1), "")
            }, new Camera(new Vector3(0, 0, 1), Quaternion.Identity));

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
            World world = new World(Color4.Black, new Models.Object[] {
                new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "")
            }, new Camera(new Vector3(0, 0, 2), Quaternion.Identity));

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
            Models.Object cube = new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(float.Pi / 4, float.Pi / 4, 0), new Color4(0, 0, 0, 1), "");

            World world = new World(Color4.Black, new Models.Object[] { cube }, new Camera(new Vector3(0, 0, 3), Quaternion.Identity));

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
            Assert.That(ray.hit_normal.Y, Is.EqualTo(0.00144287501f).Within(0.0001f));
            Assert.That(ray.hit_normal.Z, Is.EqualTo(1.0f).Within(0.0001f));
        }

        [Test]
        public void MultipleCubes()
        {
            Models.Object cube1 = new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "cube1");
            Models.Object cube2 = new Models.Object(Mesh.DefaultCube(), new Vector3(2, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "cube2");

            World world = new World(Color4.Black, new Models.Object[] { cube1, cube2 }, 
                new Camera(new Vector3(10.075363f, 5.843392f, 13.253492f), new Quaternion(-0.18362364f, 0.31325823f, 0.061871555f, 0.92969376f)));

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
            Models.Object floor = new Models.Object(Mesh.Floor(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "");

            World world = new World(Color4.Black, new Models.Object[] { floor },
                new Camera(new Vector3(0, 200, 200), Quaternion.FromEulerAngles(-float.Pi / 4, 0, 0)));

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
            Models.Object floor = new Models.Object(Mesh.Floor(), new Vector3(0, -1, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "");

            World world1 = new World(Color4.Black, new Models.Object[] { floor },
                new Camera(new Vector3(0, 49.204586f, 50.204575f), new Quaternion(-0.38268346f, 0, 0, 0.9238795f)));

            Preview preview = (Preview)FormatterServices.GetUninitializedObject(typeof(Preview));
            preview.window_size = new Vector2i(10, 10);
            preview.world = world1;

            preview.InitialiseData();

            Ray ray1 = preview.MouseRayCast(new Vector2(5, 5));

            Assert.That(ray1.hit);

            World world2 = new World(Color4.Black, new Models.Object[] { floor },
                new Camera(new Vector3(0, 48.49748f, 49.49747f), new Quaternion(-0.38268346f, 0, 0, 0.9238795f)));

            Ray ray2 = preview.MouseRayCast(new Vector2(5, 5));

            Assert.That(ray2.hit);
        }

        [Test]
        public void FloorWithCube()
        {
            Models.Object floor = new Models.Object(Mesh.Floor(), new Vector3(0, -1, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "");
            Models.Object cube = new Models.Object(Mesh.DefaultCube(), new Vector3(0, 0, 0), Quaternion.FromEulerAngles(0, 0, 0), new Color4(0, 0, 0, 1), "");

            World world = new World(Color4.Black, new Models.Object[] { floor, cube },
                new Camera(new Vector3(0.0f, 20.0f, 20.0f), Quaternion.FromEulerAngles(-float.Pi / 4, 0, 0)));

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