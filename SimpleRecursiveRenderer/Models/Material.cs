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

        public void MaterialGui(ImGuiWindowFlags windowFlags, ImFontPtr font, float uiDragSpeed)
        {
            ImGui.Begin("Material Editor", windowFlags);

            ImGui.PushFont(font);

            System.Numerics.Vector4 v_colour = new System.Numerics.Vector4(colour.R, colour.G, colour.B, colour.A);
            System.Numerics.Vector4 v_specular_colour = new System.Numerics.Vector4(specular_colour.R, specular_colour.G, specular_colour.B, specular_colour.A);
            System.Numerics.Vector4 v_light_colour = new System.Numerics.Vector4(light_colour.R, light_colour.G, light_colour.B, light_colour.A);

            ImGui.Text("Material");

            ImGui.ColorEdit4("Base Colour", ref v_colour);
            ImGui.DragFloat("Smoothness", ref smoothness, uiDragSpeed);
            ImGui.ColorEdit4("Specular Colour", ref v_specular_colour);
            ImGui.DragFloat("Specular Probability", ref specular_p, uiDragSpeed);
            ImGui.ColorEdit4("Light Colour", ref v_light_colour);
            ImGui.DragFloat("Light Strength", ref light_strength, uiDragSpeed);

            colour = new Color4(v_colour.X, v_colour.Y, v_colour.Z, v_colour.W);
            specular_colour = new Color4(v_specular_colour.X, v_specular_colour.Y, v_specular_colour.Z, v_specular_colour.W);
            light_colour = new Color4(v_light_colour.X, v_light_colour.Y, v_light_colour.Z, v_light_colour.W);

            ImGui.PopFont();

            ImGui.End();
        }

        public string ToSave()
        {
            return colour.R + "," + colour.G + "," + colour.B + "," + colour.A + " " + smoothness + " "
                 + specular_colour.R + "," + specular_colour.G + "," + specular_colour.B + "," + specular_colour.A + " " + specular_p + " "
                 + light_colour.R + "," + light_colour.G + "," + light_colour.B + "," + light_colour.A + " " + light_strength;
        }

        public static Material Background()
        {
            return new Material(Color4.Black, 0, Color4.Black, 0, Color4.White, 0.1f);
        }

        public static Material Diffuse(Color4 colour)
        {
            return new Material(colour, 0, Color4.Black, 0, Color4.Black, 0);
        }
    }
}
