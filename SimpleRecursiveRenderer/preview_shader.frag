#version 330 core

in vec4 vertColour;

out vec4 FragColour;

void main()
{
    FragColour = vertColour;
}