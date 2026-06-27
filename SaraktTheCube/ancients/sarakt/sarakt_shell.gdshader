shader_type canvas_item;

uniform sampler2D space_tex;
uniform float key_threshold = 0.55;
uniform float key_softness = 0.08;
uniform float space_scale = 1.0;

// radians per second-ish
uniform float spin_speed = 0.03;

vec2 rotate_uv(vec2 uv, float angle) {
    float s = sin(angle);
    float c = cos(angle);

    // rotate around center
    uv -= vec2(0.5);
    uv = mat2(vec2(c, -s), vec2(s, c)) * uv;
    uv += vec2(0.5);

    return uv;
}

void fragment() {
    vec4 src = texture(TEXTURE, UV);

    float green_strength = src.g - max(src.r, src.b);
    float green_mask = smoothstep(
        key_threshold,
        key_threshold + key_softness,
        green_strength
    );

    vec2 space_uv = UV;
    space_uv = rotate_uv(space_uv, TIME * spin_speed);
    space_uv = (space_uv - vec2(0.5)) * space_scale + vec2(0.5);

    vec3 space = texture(space_tex, space_uv).rgb;

    vec3 final_rgb = mix(src.rgb, space, green_mask);

    COLOR = vec4(final_rgb, src.a);
}
