#version 330

// Input vertex attributes (from vertex shader)
in vec2 fragTexCoord;
in vec4 fragColor;

// Input uniform values
uniform sampler2D texture0;
uniform vec4 colDiffuse;

// Output fragment color
out vec4 finalColor;

vec3 squircleNormal(vec2 p, float n)
{
    vec2 g;

    g.x = sign(p.x) * pow(abs(p.x), n - 1.0);
    g.y = sign(p.y) * pow(abs(p.y), n - 1.0);

    float len2 = dot(g, g);

    // Higher in center, lower near edges
    float z = sqrt(max(0.0, 1.0 - len2));

    return normalize(vec3(g, z));
}

void main()
{
    vec2 mapped_uv = fragTexCoord * 2.0 - 1.0; // Map from [0,1] to [-1,1]
    float n = 4.0; // Exponent for squircle shape

    if (pow(abs(mapped_uv.x), n) + pow(abs(mapped_uv.y), n) <= 1.0)
    {
        // Inside the squircle, draw the normal
        vec3 normal = squircleNormal(mapped_uv, n);
        finalColor = vec4(normal.x * 0.5 + 0.5, normal.y * 0.5 + 0.5, normal.z * 0.5 + 0.5, 1.0);
    }
    else
    {
        // Outside the squircle, draw transparent
        finalColor = vec4(0.0, 0.0, 0.0, 0.0);
    }
}
