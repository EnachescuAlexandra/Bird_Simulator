"""Regenerate Week 10 SVG figures from committed Unity YAML; Python 3 + Git only.

Run from any directory: python docs/figures/generate.py --revision 4f92810
No Unity invocation, third-party packages, asset writes or gameplay measurements.
Only unweighted finite AnimationCurve tangents are supported; reject other curves.
"""
import argparse
import html
from pathlib import Path
import re
import subprocess

ROOT = Path(__file__).resolve().parents[2]
ASSETS = "BirdLifeSimulator/Assets/"


def committed(revision, path):
    return subprocess.check_output(
        ["git", "-C", str(ROOT), "show", f"{revision}:{path}"]
    ).decode("utf-8-sig")


def component(scene, name):
    marker = f"Assembly-CSharp::BirdLife.Gameplay.{name}\n"
    return scene.split(marker, 1)[1].split("\n--- !u!", 1)[0]


def scalar(block, name):
    return float(re.search(rf"^  {name}: ([-\d.eE+]+)$", block, re.M)[1])


def curve(block, name):
    body = block.split(f"  {name}:\n", 1)[1]
    body = re.split(r"^  \w", body, maxsplit=1, flags=re.M)[0]
    keys = []
    for key in body.split("    - serializedVersion: 3\n")[1:]:
        def field(n):
            return float(re.search(rf"^      {n}: ([-\d.eE+]+)$", key, re.M)[1])
        assert field("weightedMode") == 0, "Weighted curves need a different evaluator"
        keys.append(tuple(field(n) for n in ("time", "value", "inSlope", "outSlope")))
    assert len(keys) >= 2
    return keys


def evaluate(keys, x):
    if x <= keys[0][0]:
        return keys[0][1]
    for a, b in zip(keys, keys[1:]):
        if x <= b[0]:
            # Unity unweighted AnimationCurve: cubic Hermite with slopes per X unit.
            dt = b[0] - a[0]
            u = (x - a[0]) / dt
            return ((2*u**3 - 3*u**2 + 1)*a[1]
                    + (u**3 - 2*u**2 + u)*dt*a[3]
                    + (-2*u**3 + 3*u**2)*b[1]
                    + (u**3 - u**2)*dt*b[2])
    return keys[-1][1]


class SVG:
    def __init__(self, title, subtitle, height=470, footer="Configured/theoretical gameplay values; not measured results or biological data."):
        self.parts = [f'<svg xmlns="http://www.w3.org/2000/svg" width="920" height="{height}" viewBox="0 0 920 {height}" role="img">',
                      f'<title>{html.escape(title)}</title>',
                      f'<desc>{html.escape(subtitle)}</desc>',
                      f'<rect width="920" height="{height}" fill="#fff"/>',
                      '<g font-family="Arial, sans-serif" fill="#19352e">']
        self.text(30, 32, title, 23)
        self.text(30, 57, subtitle, 14)
        self.text(30, height-20, footer, 13)

    def text(self, x, y, value, size=15, color="#19352e", anchor="start"):
        self.parts.append(f'<text x="{x}" y="{y}" font-size="{size}" fill="{color}" text-anchor="{anchor}">{html.escape(str(value))}</text>')

    def line(self, x1, y1, x2, y2, color="#d8e2df", width=1):
        self.parts.append(f'<path d="M{x1},{y1} L{x2},{y2}" fill="none" stroke="{color}" stroke-width="{width}"/>')

    def rect(self, x, y, w, h, color):
        self.parts.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="5" fill="{color}"/>')

    def save(self, path):
        path.write_text("\n".join(self.parts + ["</g></svg>\n"]), encoding="utf-8")


def line_chart(path, title, series, max_y, xlabel):
    svg = SVG(title, "Serialized keyframes and cubic Hermite interpolation; penalties before combination/floors.")
    left, top, width, height = 75, 120, 795, 255
    for y in range(0, max_y + 1, 10):
        py = top + height*(1-y/max_y)
        svg.line(left, py, left+width, py)
        svg.text(left-12, py+5, f"{y}%", 14, anchor="end")
    for x in range(0, 101, 10):
        px = left + width*x/100
        svg.line(px, top, px, top+height)
        svg.text(px, top+height+23, x, 14, anchor="middle")
    svg.text(left, 101, "Penalty (%)", 15)
    svg.text(470, 422, xlabel, 15, anchor="middle")
    for i, (label, keys, color, penalty) in enumerate(series):
        svg.line(280+i*300, 90, 310+i*300, 90, color, 3)
        svg.text(318+i*300, 95, label, 14)
        def point(x, y):
            return left+width*x/100, top+height*(1-penalty(y)/max_y)
        coords = [point(x/4, evaluate(keys, x/4)) for x in range(401)]
        svg.parts.append('<polyline fill="none" stroke="'+color+'" stroke-width="3" points="'+' '.join(f'{x:.2f},{y:.2f}' for x,y in coords)+'"/>')
        for x,y,_,_ in keys:
            px,py=point(x,y)
            svg.parts.append(f'<circle cx="{px:.2f}" cy="{py:.2f}" r="4" fill="{color}"/>')
    svg.save(path)


def rate_chart(path, condition):
    svg=SVG("Energy consumption and recovery", "Exclusive activity categories; signed percentage points per active second. Food is a separate +5-point event.")
    entries=[("Active flight / accepted-wingbeat window", -scalar(condition,"wingbeatEnergyPerSecond")),
             ("Airborne gliding", -scalar(condition,"glideEnergyPerSecond")),
             ("Ground movement", -scalar(condition,"groundEnergyPerSecond")),
             ("Stationary grounded rest", scalar(condition,"restEnergyPerSecond")),
             ("Stationary rest near refuge", scalar(condition,"refugeEnergyPerSecond"))]
    def xpos(rate): return 515+rate*210
    for tick in [-.5,0,.5,1,1.5]:
        px=xpos(tick);svg.line(px,103,px,375,"#a8bdb5" if tick==0 else "#e4ece8")
        svg.text(px,400,f"{tick:+g}" if tick else "0",14,anchor="middle")
    for i,(label,rate) in enumerate(entries):
        y=115+i*50;zero=xpos(0);end=xpos(rate)
        svg.text(30,y+22,label,14)
        svg.rect(min(zero,end),y,abs(end-zero),30,"#b8613d" if rate<0 else "#24785c")
        svg.text(end+(8 if rate>=0 else -8),y+22,f"{rate:+.2f}",14,anchor="start" if rate>=0 else "end")
    svg.text(550,426,"Energy change (percentage points / second)",15,anchor="middle")
    svg.save(path)


def architecture(path):
    svg=SVG("Week 10 system architecture", "Selected call, event and data-flow directions; other lifecycle calls and presentation omitted.",
            height=670, footer="Solid arrows: calls/events. Dashed arrows: observed data. Clock has no condition dependency.")
    svg.parts.append('<defs><marker id="arrow" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 Z" fill="#647970"/></marker></defs>')
    boxes={"input":(30,100,260,65,["Keyboard / Touch / Quest adapters","Submit shared FlightCommand"]),
           "motor":(330,100,260,65,["BirdMotor → FlightDynamics","Movement authority; actual motion"]),
           "haptic":(630,100,260,65,["GameplayHapticFeedback","Motor / food events → XRI players"]),
           "food":(30,230,260,65,["FoodCollectible","Placement: FoodDistribution / respawn"]),
           "condition":(330,230,260,65,["SurvivalCondition + pure math","State, activity and flight modifiers"]),
           "session":(630,230,260,65,["GameplaySession","Begins/stops services; ends session"]),
           "clock":(30,420,240,70,["SessionClock","Independent active-play time"]),
           "critical":(360,380,250,70,["CriticalHunger","Reads SurvivalCondition.Hunger"]),
           "stats":(360,500,250,70,["SurvivalStatistics","Reads condition / activity; result data"]),
           "day":(660,500,230,70,["DayCycleController + profile","Reads clock progress; light / sky"])}
    def arrow(points, dashed=False):
        dash=' stroke-dasharray="5 4"' if dashed else ''
        commands='M'+' L'.join(f'{x},{y}' for x,y in points)
        svg.parts.append(f'<path d="{commands}" fill="none" stroke="#647970" stroke-width="2"{dash} marker-end="url(#arrow)"/>')
    arrow([(290,132),(330,132)])
    arrow([(590,132),(630,132)])
    svg.text(600,91,"events",12)
    arrow([(420,165),(420,230)],dashed=True)
    svg.text(410,202,"motion / beats",12,anchor="end")
    arrow([(500,230),(500,165)])
    svg.text(510,202,"modifiers",12)
    arrow([(290,262),(330,262)])
    svg.text(275,222,"Collected",12)
    arrow([(630,262),(590,262)])
    svg.text(605,222,"begin / stop",12)
    svg.text(30,340,"Clock consumers (separate components; condition reads are named inside each observer)",15)
    arrow([(270,455),(310,455),(310,415),(360,415)])
    arrow([(270,455),(310,455),(310,535),(360,535)])
    svg.text(165,407,"Advanced (dt)",12)
    arrow([(150,490),(150,610),(775,610),(775,570)])
    svg.text(430,601,"Advanced",12)
    arrow([(610,415),(910,415),(910,262),(890,262)])
    svg.text(740,404,"Expired → EndSurvival",12)
    for x,y,w,h,labels in boxes.values():
        svg.rect(x,y,w,h,"#e9f2ee");svg.text(x+w/2,y+26,labels[0],14,anchor="middle");svg.text(x+w/2,y+50,labels[1],12,anchor="middle")
    svg.save(path)


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--revision",default="4f92810")
    args=parser.parse_args()
    scene=committed(args.revision,ASSETS+"Scenes/FlightPrototype.unity")
    condition=component(scene,"SurvivalCondition")
    out=Path(__file__).resolve().parent
    line_chart(out/"hunger-penalties.svg","Hunger-based flight penalties",
               [("Speed and wingbeat",curve(condition,"hungerSpeed"),"#24785c",lambda y:100*(1-y)),
                ("Climbing",curve(condition,"hungerClimb"),"#b8613d",lambda y:100*(1-y))],60,"Hunger (%)")
    assert curve(condition,"hungerSpeed")==curve(condition,"hungerWing")
    cap=scalar(condition,"maximumEnergyPenalty")
    line_chart(out/"energy-penalties.svg","Energy-based flight penalty",
               [("Common penalty (speed / wingbeat / climb)",curve(condition,"energyPenalty"),"#24785c",lambda y:100*max(0,min(cap,y)))],40,"Energy (%)")
    rate_chart(out/"energy-rates.svg",condition)
    architecture(out/"system-architecture.svg")
    print(f"Generated four SVG figures from {args.revision}; no Unity or runtime tests.")


if __name__ == "__main__":
    main()
