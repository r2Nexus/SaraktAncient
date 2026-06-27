shader_type canvas_item;
render_mode unshaded, blend_add;

uniform sampler2D layer_tex : source_color, repeat_enable, filter_linear;

uniform float tile_scale = 1.0;
uniform vec2 scroll_speed = vec2(0.0, 0.0);
uniform vec2 parallax_offset = vec2(0.0, 0.0);
uniform float parallax_strength = 1.0;

uniform float brightness = 1.0;
uniform float alpha = 1.0;

void fragment() {
    vec2 uv = UV * tile_scale;

    uv += TIME * scroll_speed;
    uv += parallax_offset * parallax_strength;

    vec4 c = texture(layer_tex, uv);

    COLOR = vec4(c.rgb * brightness, c.a * alpha);
}