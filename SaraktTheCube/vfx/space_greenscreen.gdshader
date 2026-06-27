shader_type canvas_item;
render_mode unshaded;

uniform sampler2D space_tex : source_color, repeat_enable, filter_linear;

uniform float key_threshold = 0.55;
uniform float key_softness = 0.08;

uniform float space_scale = 1.0;
uniform vec2 space_scroll = vec2(0.0, 0.0);
uniform vec2 space_offset = vec2(0.0, 0.0);

// false = each sprite/particle has its own local space
// true = all sprites reveal the same screen-space background
uniform bool screen_space = false;

void fragment() {
    vec4 src = texture(TEXTURE, UV);

    float green_strength = src.g - max(src.r, src.b);

    float green_mask = smoothstep(
        key_threshold,
        key_threshold + key_softness,
        green_strength
    );

    vec2 base_uv = screen_space ? SCREEN_UV : UV;

    vec2 space_uv = base_uv * space_scale;
    space_uv += TIME * space_scroll;
    space_uv += space_offset;

    vec3 space = texture(space_tex, space_uv).rgb;

    vec3 final_rgb = mix(src.rgb, space, green_mask);

    COLOR = vec4(final_rgb, src.a);
}