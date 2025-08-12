using OpenTK.Mathematics;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
