#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform vec2 size;

out vec4 finalColor;

float squircle(vec2 p, float n, vec2 ratio)
{
    return pow(abs(p.x), n*ratio.x) + pow(abs(p.y), n*ratio.y);
}

void main()
{
    vec2 uv = fragTexCoord * 2.0 - 1.0;

    vec2 ratio = size / min(size.x, size.y);

    float n = 3.0;

    float d = squircle(uv, n, ratio);

    float aa = fwidth(d);

    float alpha = 1.0 - smoothstep(1.0 - aa, 1.0 + aa, d);

    vec4 col = fragColor * colDiffuse * texture(texture0, fragTexCoord);
    col.a *= alpha;

    finalColor = col;
}