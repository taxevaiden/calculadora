#version 330

// Input vertex attributes (from vertex shader)
in vec2 fragTexCoord;
in vec4 fragColor;

// Input uniform values
uniform sampler2D texture0;
uniform vec4 colDiffuse;

// Output fragment color
out vec4 finalColor;

void main()
{
    vec2 mapped_uv = fragTexCoord * 2.0 - 1.0; // Map from [0,1] to [-1,1]
    float n = 4.0; // Exponent for squircle shape

    if (pow(abs(mapped_uv.x), n) + pow(abs(mapped_uv.y), n) <= 1.0)
    {
        // Inside the squircle, draw the final color as is
        finalColor = fragColor * colDiffuse * texture(texture0, fragTexCoord);
    }
    else
    {
        // Outside the squircle, draw transparent
        finalColor = vec4(0.0, 0.0, 0.0, 0.0);
    }
}
