#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0; // diffuse
uniform sampler2D texture1; // normal

uniform vec4 colDiffuse;
uniform vec2 lightPos;

out vec4 finalColor;

void main()
{
    vec4 diffuse = texture(texture0, fragTexCoord);

    vec3 normal = texture(texture1, fragTexCoord).xyz;
    normal = normalize(normal * 2.0 - 1.0);

    vec3 lightDir = normalize(vec3(lightPos.x - fragTexCoord.x, -(lightPos.y - fragTexCoord.y), 0.25));

    float diff = max(dot(normal, lightDir), 0.0);

    float ambient = 0.75;

    float lighting = ambient + diff * 0.25;

    finalColor = vec4(diffuse.rgb * lighting, diffuse.a);
}
