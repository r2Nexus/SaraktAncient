shader_type spatial;
render_mode unshaded, cull_back;

void fragment() {
    ALBEDO = vec3(0.0, 1.0, 0.0);
    EMISSION = vec3(0.0, 1.0, 0.0);
}
