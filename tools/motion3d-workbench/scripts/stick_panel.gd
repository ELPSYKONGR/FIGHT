extends Control

var m_frame: Dictionary = {}
var m_kind = "Greatsword"

func setFrame(frame: Dictionary, kind: String):
    m_frame = frame
    m_kind = kind
    queue_redraw()

func point(key: String) -> Vector2:
    return Vector2(m_frame[key][0], m_frame[key][1])

func _draw():
    draw_rect(Rect2(Vector2.ZERO, size), Color("#101b29"))
    if m_frame.is_empty():
        return
    var factor = minf(size.x / 400, (size.y - 60) / 400)
    var offset = Vector2(size.x * 0.5, size.y * 0.81)
    draw_line(Vector2(16, offset.y), Vector2(size.x - 16, offset.y), Color("#466176"), 1)
    draw_set_transform(offset, 0, Vector2.ONE * factor)
    var red = Color("#f5223e")
    for chain in [["neck", "chest", "spine", "hip"], ["chest", "shoulder_l", "elbow_l", "hand_l"], ["chest", "shoulder_r", "elbow_r", "hand_r"], ["hip", "knee_l", "ankle_l", "heel_l", "toe_l"], ["hip", "knee_r", "ankle_r", "heel_r", "toe_r"]]:
        for i in range(chain.size() - 1):
            draw_line(point(chain[i]), point(chain[i + 1]), red, 9, true)
            draw_circle(point(chain[i + 1]), 4.5, red)
    for side in ["l", "r"]:
        var hasSupport: bool = m_frame.support.left if side == "l" else m_frame.support.right
        if hasSupport:
            draw_circle(point("sole_" + side) + Vector2(0, 7), 3, Color("#63e1b5"))
    draw_circle(point("head"), 57.2 * 0.5, red)
    var grip = point("grip")
    var axis = point("axis").normalized()
    var normal = Vector2(-axis.y, axis.x)
    var bladeStart = grip + axis * 20
    var tip = bladeStart + axis * (138 if m_kind == "Greatsword" else 100)
    draw_line(grip - axis * 12, bladeStart, Color("#403b45"), 7, true)
    if m_kind == "Lightsaber":
        draw_line(bladeStart, tip, Color("#37caff", 0.20), 20, true)
        draw_line(bladeStart, tip, Color("#50cfff", 0.5), 12, true)
        draw_line(bladeStart, tip, Color("#eafaff"), 5, true)
    else:
        draw_colored_polygon(PackedVector2Array([bladeStart - normal * 6, tip - axis * 13 - normal * 4, tip, tip - axis * 13 + normal * 4, bladeStart + normal * 6]), Color("#c5ccd3"))
        draw_line(bladeStart - normal * 16, bladeStart + normal * 16, Color("#777f89"), 5, true)
    draw_set_transform(Vector2.ZERO)
