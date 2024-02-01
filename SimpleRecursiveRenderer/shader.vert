#version 330 core

// Input colour, position and matrix (unique to each vertex)
layout (location = 0) in vec3 aPosition;
layout (location = 1) in vec4 aColour;
layout (location = 2) in mat4 aTransform;

// Output colour
out vec4 vertColour;

// Input matrices (the same for each vertex)
uniform mat4 view;
uniform mat4 projection;

void main()
{
    // Work out the position of the vertex on the screen
    gl_Position = vec4(aPosition, 1.0) * aTransform * view * projection;

    // Make the vertex colour the inputted colour
    vertColour = aColour;
}