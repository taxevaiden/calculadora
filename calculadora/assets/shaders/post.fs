#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0; // diffuse
uniform sampler2D texture1; // normal
uniform sampler2D texture2; // bg

uniform vec4 colDiffuse;
uniform vec2 lightPos;

out vec4 finalColor;

void main()
{
    vec4 diffuse = texture(texture0, fragTexCoord);

    vec4 normalSample = texture(texture1, fragTexCoord);
    vec3 normal = normalize(normalSample.xyz * 2.0 - 1.0);

    vec2 dist = vec2(lightPos.x - fragTexCoord.x, -(lightPos.y - fragTexCoord.y));
    float distLen = length(dist);

    vec3 lightDir = normalize(vec3(
        dist,
        0.125
    ));

    vec3 viewDir = vec3(0.0, 0.0, -1.0);
    float diff = max(dot(normal, lightDir), 0.0);

    float shine = 32.0;
    float strength = 0.25;
    float specular = pow(max(dot(reflect(-lightDir, normal), viewDir), 0.0), shine) * strength * max(1.0 - distLen * 0.25, 0.0);

    float ambience = 0.65;
    float lighting = ambience + diff * (1.0 - ambience) * max(1.0 - distLen * 0.25, 0.0);

    vec4 bg = texture(texture2, fragTexCoord);

    finalColor = diffuse.a == 0.0 ? vec4(diffuse.rgb, diffuse.a) + bg : vec4(diffuse.rgb * (lighting + vec3(specular)) * normalSample.a, diffuse.a) + bg;
}