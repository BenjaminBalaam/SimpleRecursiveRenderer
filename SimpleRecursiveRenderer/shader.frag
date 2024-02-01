#version 330 core

// Input vertex colour (unique to each vertex)
in vec4 vertColour;

// Output fragment colour (unique to each fragment)
out vec4 FragColour;

void main()
{
    // Set the fragment colour to the vertex colour
    FragColour = vertColour;
}