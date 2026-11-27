shader_type canvas_item;
render_mode unshaded;

uniform vec2 cyan_grip;
uniform vec2 cyan_tip;
uniform vec2 red_grip;
uniform vec2 red_tip;
uniform vec2 impact;
uniform float impact_light;
uniform float palette_phase;
uniform float rise_light;
varying vec2 stage_pixel;

void vertex()
{
    stage_pixel = VERTEX - vec2(16.0);
}

float BladeLight(vec2 p, vec2 grip, vec2 tip)
{
    vec2 line = tip - grip;
    vec2 delta = p - grip - line * clamp(dot(p - grip, line) / max(dot(line, line), 1.0), 0.0, 1.0);
    float dist2 = dot(delta, delta);
    return 0.60 * exp(-dist2 / 47.0) + 0.48 * exp(-dist2 / 185.0)
        + 0.20 * exp(-dist2 / 760.0) + 0.055 * exp(-dist2 / 5500.0);
}

void fragment()
{
    vec2 p = stage_pixel;
    vec2 d = (p - vec2(650.0, 458.0)) / vec2(620.0, 380.0);
    float wash = exp(-dot(d, d) * 1.3);
    vec3 horizon = mix(vec3(0.20, 0.145, 0.062), vec3(0.19, 0.078, 0.20), palette_phase);
    horizon += vec3(0.16, 0.034, 0.019) * rise_light;
    vec3 color = mix(vec3(0.036, 0.038, 0.055), vec3(0.062, 0.043, 0.078), palette_phase) + wash * horizon;
    float floor_mix = smoothstep(590.0, 714.0, p.y);
    color *= 1.0 - 0.55 * floor_mix;
    color += vec3(0.12, 0.88, 0.98) * BladeLight(p, cyan_grip, cyan_tip);
    color += vec3(1.00, 0.14, 0.23) * BladeLight(p, red_grip, red_tip);
    float dist = length(p - impact);
    color += vec3(1.0, 0.73, 0.51) * impact_light * (1.12 * exp(-dist / 46.0) + 0.30 * exp(-dist / 198.0));
    // A static one-code-value dither prevents visible steps in the stage wash after encoding.
    color += (fract(sin(dot(floor(p), vec2(12.9898, 78.233))) * 43758.5453) - 0.5) / 255.0;
    COLOR = vec4(color, 1.0);
}
