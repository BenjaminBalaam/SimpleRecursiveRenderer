using OpenTK.Mathematics;
using static System.Net.Mime.MediaTypeNames;

namespace SimpleRecursiveRenderer.Models
{
    public class World
    {
        public Object[] objects;
        public Camera camera;
        public Material bgMaterial;
        public Vector2i resolution;
        public int samples;
        public int bounces;

        public Vector3 viewPos;
        public Quaternion viewRot;

        public World(Object[] objects, Camera camera, Material bgMaterial, Vector2i resolution, int samples, int bounces)
        {
            this.objects = objects;
            this.camera = camera;
            this.bgMaterial = bgMaterial;
            this.resolution = resolution;
            this.samples = samples;
            this.bounces = bounces;

            this.viewPos = camera.position;
            this.viewRot = camera.rotation;
        }

        public void AddObject(Models.Object obj)
        {
            List<Models.Object> obj_list = objects.ToList();
            obj_list.Add(obj);
            objects = obj_list.ToArray();
        }

        public void RemoveObject(Models.Object obj)
        {
            List<Models.Object> obj_list = objects.ToList();
            obj_list.Remove(obj);
            objects = obj_list.ToArray();
        }

        public string ToSave()
        {
            string objects_str = "";

            foreach (Object obj in objects)
            {
                objects_str += obj.ToSave() + "\n";
            }

            return "Objects\n" + objects_str + "Properties\n" + camera.ToSave() + "\n" + bgMaterial.ToSave() + "\n" + resolution.X + "," + resolution.Y + "\n" + samples + "\n" + bounces;
        }

        public static World FromLoad(string text)
        {
            List<string> lines = text.Split("\n").ToList();

            lines.RemoveAt(0);

            int i = 0;

            List<Object> new_objects = new List<Object>();

            for (i = 0; i < lines.Count; i++)
            {
                if (lines[i] == "Properties")
                {
                    break;
                }

                Object new_object = Object.FromLoad(lines[i]);

                new_objects.Add(new_object);
            }

            i++;

            Camera new_camera = Camera.FromLoad(lines[i]);

            i++;

            Material new_material = Material.FromLoad(lines[i]);

            i++;

            string[] res_str = lines[i].Split(",");
            Vector2i new_resolution = new Vector2i(int.Parse(res_str[0]), int.Parse(res_str[1]));

            i++;

            int new_samples = int.Parse(lines[i]);

            i++;

            int new_bounces = int.Parse(lines[i]);

            return new World(new_objects.ToArray(), new_camera, new_material, new_resolution, new_samples, new_bounces);
        }

    }
}
