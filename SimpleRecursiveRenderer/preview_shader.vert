#version 330 core

layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec4 aColour;
layout (location = 2) in mat4 aTransform;

out vec4 vertColour;

uniform mat4 view;
uniform mat4 projection;

void main()
{
    gl_Position = vec4(aPosition, 1.0) * aTransform * view * projection;
    vertColour = aColour;
}