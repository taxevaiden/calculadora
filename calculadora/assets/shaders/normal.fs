#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform vec2 size;

out vec4 finalColor;

vec3 squircleNormal(vec2 p, float n, vec2 ratio)
{
    vec2 g;

    g.x = sign(p.x) * pow(abs(p.x), n*ratio.x - 1.0);
    g.y = sign(p.y) * pow(abs(p.y), n*ratio.y - 1.0);

    float len2 = dot(g, g);

    float z = sqrt(max(0.0, 1.0 - len2));

    return normalize(vec3(g, z));
}

void main()
{
    vec2 uv = fragTexCoord * 2.0 - 1.0;

    vec2 ratio = size / min(size.x, size.y);

    float n = 3.0;

    vec3 normal = squircleNormal(uv, n, ratio);

    finalColor = vec4(
        normal.x * 0.5 + 0.5,
        normal.y * 0.5 + 0.5,
        normal.z * 0.5 + 0.5,
        1.0
    );
}