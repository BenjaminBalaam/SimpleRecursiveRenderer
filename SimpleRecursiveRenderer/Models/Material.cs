using OpenTK.Mathematics;
using ImGuiNET;

namespace SimpleRecursiveRenderer.Models
{
    public class Material
    {
        public Color4 colour;
        public float smoothness;
        public Color4 specular_colour;
        public float specular_p;
        public Color4 light_colour;
        public float light_strength;

        public Material(Color4 colour, float smoothness, Color4 specular_colour, float specular_p, Color4 light_colour, float light_strength)
        {
            this.colour = colour;
            this.smoothness = smoothness;
            this.specular_colour = specular_colour;
            this.specular_p = specular_p;
            this.light_colour = light_colour;
            this.light_strength = light_strength;
        }

        public void MaterialGui(ref bool is_open,  ImFontPtr font, float uiDragSpeed)
        {
            ImGui.Begin("Material Editor", ref is_open, ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse);

            ImGui.SetWindowSize(new System.Numerics.Vector2(250, 320));

            ImGui.PushFont(font);

            System.Numerics.Vector4 v_colour = new System.Numerics.Vector4(colour.R, colour.G, colour.B, colour.A);
            System.Numerics.Vector4 v_specular_colour = new System.Numerics.Vector4(specular_colour.R, specular_colour.G, specular_colour.B, specular_colour.A);
            System.Numerics.Vector4 v_light_colour = new System.Numerics.Vector4(light_colour.R, light_colour.G, light_colour.B, light_colour.A);

            ImGui.Text("Material");

            ImGui.Separator();

            ImGui.PushItemWidth(235);

            ImGui.Text("Base Colour");
            ImGui.ColorEdit4("##basecolour", ref v_colour);

            ImGui.Text("Smoothness");
            ImGui.DragFloat("##smoothness", ref smoothness, uiDragSpeed / 10, 0, 1);

            ImGui.Text("Specular Colour");
            ImGui.ColorEdit4("##specularcolour", ref v_specular_colour);

            ImGui.Text("Specular Probability");
            ImGui.DragFloat("##specularprobability", ref specular_p, uiDragSpeed / 10, 0, 1);

            ImGui.Text("Light Colour");
            ImGui.ColorEdit4("##lightcolour", ref v_light_colour);

            ImGui.Text("Light Strength");
            ImGui.DragFloat("##lightstrength", ref light_strength, uiDragSpeed, 0, float.MaxValue);

            ImGui.PopItemWidth();

            ImGui.PopFont();

            ImGui.End();

            colour = new Color4(v_colour.X, v_colour.Y, v_colour.Z, v_colour.W);
            specular_colour = new Color4(v_specular_colour.X, v_specular_colour.Y, v_specular_colour.Z, v_specular_colour.W);
            light_colour = new Color4(v_light_colour.X, v_light_colour.Y, v_light_colour.Z, v_light_colour.W);
        }

        public void MaterialTutorialGui(ref bool is_open, ImFontPtr font, float uiDragSpeed)
        {
            ImGui.Begin("Colour Editor", ref is_open, ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoCollapse);

            ImGui.SetWindowSize(new System.Numerics.Vector2(250, 320));

            ImGui.PushFont(font);

            specular_colour = colour;
            light_colour = colour;

            System.Numerics.Vector4 v_colour = new System.Numerics.Vector4(colour.R, colour.G, colour.B, colour.A);

            bool reflective = smoothness == 1;
            bool light = light_strength != 0;

            ImGui.Text("Material");

            ImGui.Separator();

            ImGui.PushItemWidth(235);

            ImGui.Text("Colour");
            ImGui.ColorEdit4("##basecolour", ref v_colour);

            ImGui.Checkbox("Reflective", ref reflective);

            ImGui.Checkbox("Light", ref light);

            ImGui.PopItemWidth();

            ImGui.PopFont();

            ImGui.End();

            colour = new Color4(v_colour.X, v_colour.Y, v_colour.Z, v_colour.W);

            smoothness = reflective ? 1 : 0;
            specular_p = reflective ? 1 : 0;

            light_strength = light ? 10 : 0;
        }

        public string ToSave()
        {
            return colour.R + "," + colour.G + "," + colour.B + "," + colour.A + " " + smoothness + " "
                 + specular_colour.R + "," + specular_colour.G + "," + specular_colour.B + "," + specular_colour.A + " " + specular_p + " "
                 + light_colour.R + "," + light_colour.G + "," + light_colour.B + "," + light_colour.A + " " + light_strength;
        }

        public static Material FromLoad(string text)
        {
            string[] parts = text.Split(" ");

            int i = 0;

            string[] b1 = parts[i].Split(",");
            Color4 new_colour = new Color4(float.Parse(b1[0]), float.Parse(b1[1]), float.Parse(b1[2]), float.Parse(b1[3]));

            i++;

            float new_smoothness = float.Parse(parts[i]);

            i++;

            string[] b2 = parts[i].Split(",");
            Color4 new_specular_colour = new Color4(float.Parse(b2[0]), float.Parse(b2[1]), float.Parse(b2[2]), float.Parse(b2[3]));

            i++;

            float new_specular_p = float.Parse(parts[i]);

            i++;

            string[] b3 = parts[i].Split(",");
            Color4 new_light_colour = new Color4(float.Parse(b3[0]), float.Parse(b3[1]), float.Parse(b3[2]), float.Parse(b3[3]));

            i++;

            float new_light_strength = float.Parse(parts[i]);

            return new Material(new_colour, new_smoothness, new_specular_colour, new_specular_p, new_light_colour, new_light_strength);
        }

        public static Material Background()
        {
            return new Material(Color4.Black, 0, Color4.Black, 0, Color4.White, 0.1f);
        }

        public static Material Diffuse(Color4 colour)
        {
            return new Material(colour, 0, Color4.Black, 0, Color4.Black, 0);
        }

        public static Material Light(Color4 colour)
        {
            return new Material(colour, 0, Color4.Black, 0, colour, 10.0f);
        }
    }
}
