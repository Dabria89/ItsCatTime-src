# -*- coding: utf-8 -*-
"""It's CAT Time — A4 portrait flow. Connectors stop at box edges."""
from __future__ import annotations

import os

from reportlab.lib import colors
from reportlab.lib.pagesizes import A4
from reportlab.lib.units import mm
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas

OUT_DIR = os.path.dirname(os.path.abspath(__file__))
OUT_PDF = os.path.join(OUT_DIR, "ItsCatTime-GameDiagram.pdf")

PAGE_W, PAGE_H = A4
MX = PAGE_W / 2

FONT = "Tahoma"
FONT_BOLD = "Tahoma-Bold"
for path, name in [
    (r"C:\Windows\Fonts\tahoma.ttf", FONT),
    (r"C:\Windows\Fonts\tahomabd.ttf", FONT_BOLD),
]:
    if os.path.isfile(path):
        pdfmetrics.registerFont(TTFont(name, path))

C = {
    "ink": colors.HexColor("#1A1D35"),
    "panel": colors.HexColor("#2F335C"),
    "accent": colors.HexColor("#FF9F43"),
    "mint": colors.HexColor("#3EE0A6"),
    "violet": colors.HexColor("#8E7CFF"),
    "gold": colors.HexColor("#FFD166"),
    "rose": colors.HexColor("#FF6B81"),
    "line": colors.HexColor("#3E4268"),
    "paper": colors.HexColor("#F3F4FA"),
}

# Columns stay clear of each other and of the side rails.
CL = 168
CR = 428
LEFT_RAIL = 48
RIGHT_RAIL = PAGE_W - 42


def box(c, cx, cy, w, h, text, fill, tc=colors.white, bold=False):
    c.setFillColor(fill)
    c.setStrokeColor(C["line"])
    c.setLineWidth(0.9)
    c.roundRect(cx - w / 2, cy - h / 2, w, h, 7, fill=1, stroke=1)
    c.setFillColor(tc)
    c.setFont(FONT_BOLD if bold else FONT, 9)
    c.drawCentredString(cx, cy - 3.2, text)


def diamond(c, cx, cy, w, h, text):
    p = c.beginPath()
    p.moveTo(cx, cy + h / 2)
    p.lineTo(cx + w / 2, cy)
    p.lineTo(cx, cy - h / 2)
    p.lineTo(cx - w / 2, cy)
    p.close()
    c.setFillColor(C["gold"])
    c.setStrokeColor(C["line"])
    c.setLineWidth(0.9)
    c.drawPath(p, fill=1, stroke=1)
    c.setFillColor(C["ink"])
    c.setFont(FONT, 8)
    c.drawCentredString(cx, cy - 3, text)


def ink(c):
    c.setStrokeColor(C["line"])
    c.setFillColor(C["line"])
    c.setLineWidth(1.15)
    c.setDash()


def head(c, x, y, direction):
    """Arrow head. direction: down, left, right, up."""
    c.setFillColor(C["line"])
    p = c.beginPath()
    if direction == "down":
        p.moveTo(x, y)
        p.lineTo(x - 4.2, y + 7)
        p.lineTo(x + 4.2, y + 7)
    elif direction == "up":
        p.moveTo(x, y)
        p.lineTo(x - 4.2, y - 7)
        p.lineTo(x + 4.2, y - 7)
    elif direction == "right":
        p.moveTo(x, y)
        p.lineTo(x - 7, y - 4.2)
        p.lineTo(x - 7, y + 4.2)
    else:
        p.moveTo(x, y)
        p.lineTo(x + 7, y - 4.2)
        p.lineTo(x + 7, y + 4.2)
    p.close()
    c.drawPath(p, fill=1, stroke=0)


def vline(c, x, y1, y2, dashed=False):
    ink(c)
    if dashed:
        c.setDash(3, 3)
    c.line(x, y1, x, y2)
    c.setDash()


def hline(c, x1, x2, y, dashed=False):
    ink(c)
    if dashed:
        c.setDash(3, 3)
    c.line(x1, y, x2, y)
    c.setDash()


def down(c, x, y_from, y_to):
    """Line + head pointing down. y_from > y_to. Head sits just above y_to."""
    vline(c, x, y_from, y_to + 7)
    head(c, x, y_to, "down")


def right(c, x_from, x_to, y):
    hline(c, x_from, x_to - 7, y)
    head(c, x_to, y, "right")


def left(c, x_from, x_to, y):
    hline(c, x_from, x_to + 7, y)
    head(c, x_to, y, "left")


def note(c, x, y, text, align="left"):
    c.setFillColor(C["ink"])
    c.setFont(FONT, 8)
    if align == "center":
        c.drawCentredString(x, y, text)
    elif align == "right":
        c.drawRightString(x, y, text)
    else:
        c.drawString(x, y, text)


def build_pdf():
    c = canvas.Canvas(OUT_PDF, pagesize=A4)
    c.setTitle("It's CAT Time — Flow")
    c.setFillColor(C["paper"])
    c.rect(0, 0, PAGE_W, PAGE_H, fill=1, stroke=0)

    c.setFillColor(C["ink"])
    c.setFont(FONT_BOLD, 16)
    c.drawCentredString(MX, PAGE_H - 16 * mm, "It's CAT Time")
    c.setFillColor(C["line"])
    c.setFont(FONT, 9)
    c.drawCentredString(MX, PAGE_H - 22 * mm, "ลำดับการทำงานของเกม")

    H = 26
    # Centers, top to bottom. Each connector stops at a box edge.
    y_menu = 728
    y_play = 674
    y_send = 620
    y_spawn = 566
    y_fork = 522
    y_act = 482
    y_res = 420
    y_join = 378
    y_wave = 328
    y_bonus = 262
    y_w20 = 196
    y_endbar = 148
    y_end = 104

    bw_c = 118
    bw_wide = 132
    bw_side = 96
    bw_small = 88
    dw, dh = 92, 40

    box(c, MX, y_menu, 100, H, "Main Menu", C["panel"])
    down(c, MX, y_menu - H / 2, y_play + H / 2)

    box(c, MX, y_play, bw_c, H, "Playing", C["mint"], C["ink"], bold=True)
    box(c, CR, y_play, 78, H, "Paused", C["violet"])
    right(c, MX + bw_c / 2, CR - 39, y_play)
    note(c, (MX + bw_c / 2 + CR - 39) / 2, y_play + 16, "Pause", "center")

    down(c, MX, y_play - H / 2, y_send + H / 2)
    box(c, MX, y_send, bw_c, H, "Send Wave", C["accent"], C["ink"])

    down(c, MX, y_send - H / 2, y_spawn + H / 2)
    box(c, MX, y_spawn, bw_wide, H, "Spawn → Path", C["panel"])

    # Split: stop above the action boxes, then drop into their tops.
    down_stem_end = y_fork
    vline(c, MX, y_spawn - H / 2, down_stem_end)
    hline(c, CL, CR, y_fork)
    down(c, CL, y_fork, y_act + H / 2)
    down(c, CR, y_fork, y_act + H / 2)
    box(c, CL, y_act, bw_side, H, "วางแมว", C["violet"])
    box(c, CR, y_act, bw_side, H, "แมวโจมตี", C["mint"], C["ink"])

    down(c, CL, y_act - H / 2, y_res + H / 2)
    down(c, CR, y_act - H / 2, y_res + H / 2)
    box(c, CL, y_res, bw_small, H, "+ Points", C["gold"], C["ink"])
    box(c, CR, y_res, bw_small, H, "- Lives", C["rose"])

    # Merge into the center spine. Bar sits below both boxes.
    vline(c, CL, y_res - H / 2, y_join)
    vline(c, CR, y_res - H / 2, y_join)
    hline(c, CL, CR, y_join)
    down(c, MX, y_join, y_wave + dh / 2)
    diamond(c, MX, y_wave, dw, dh, "Wave จบ?")

    down(c, MX, y_wave - dh / 2, y_bonus + H / 2)
    box(c, MX, y_bonus, bw_c, H, "โบนัส Points", C["gold"], C["ink"])

    down(c, MX, y_bonus - H / 2, y_w20 + dh / 2)
    diamond(c, MX, y_w20, dw, dh, "Wave 20?")

    # Yes → split to ชนะ / แพ้. The drop stops on a bar, then arrows enter the tops.
    vline(c, MX, y_w20 - dh / 2, y_endbar)
    hline(c, CL, CR, y_endbar)
    down(c, CL, y_endbar, y_end + H / 2)
    down(c, CR, y_endbar, y_end + H / 2)
    note(c, MX + 14, y_w20 - dh / 2 - 14, "ใช่")
    box(c, CL, y_end, 80, H, "ชนะ", C["gold"], C["ink"], bold=True)
    box(c, CR, y_end, 80, H, "แพ้", C["rose"], bold=True)

    # Not finished → left rail back to Send Wave. Rail stays left of every box.
    send_left = MX - bw_c / 2
    hline(c, MX - dw / 2, LEFT_RAIL, y_wave, dashed=True)
    vline(c, LEFT_RAIL, y_w20, y_send, dashed=True)
    hline(c, MX - dw / 2, LEFT_RAIL, y_w20, dashed=True)
    left(c, LEFT_RAIL, send_left, y_send)
    note(c, LEFT_RAIL + 8, (y_send + y_wave) / 2 + 6, "ยังไม่จบ")

    # Lives hit 0 → right rail into the right side of แพ้.
    # Rail sits right of the right-column boxes and does not cross the left loop.
    lives_right = CR + bw_small / 2
    lose_right = CR + 40
    c.setStrokeColor(C["rose"])
    c.setFillColor(C["rose"])
    c.setLineWidth(1.15)
    c.setDash()
    c.line(lives_right, y_res, RIGHT_RAIL, y_res)
    c.line(RIGHT_RAIL, y_res, RIGHT_RAIL, y_end)
    c.line(RIGHT_RAIL, y_end, lose_right + 7, y_end)
    # rose arrow head
    p = c.beginPath()
    p.moveTo(lose_right, y_end)
    p.lineTo(lose_right + 7, y_end - 4.2)
    p.lineTo(lose_right + 7, y_end + 4.2)
    p.close()
    c.setFillColor(C["rose"])
    c.drawPath(p, fill=1, stroke=0)
    note(c, RIGHT_RAIL - 4, y_res + 8, "Lives = 0", "right")

    c.showPage()
    c.save()
    print("Wrote:", OUT_PDF)


if __name__ == "__main__":
    build_pdf()
