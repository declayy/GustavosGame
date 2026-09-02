"""Same-scale presentation; original RGBA exports remain untouched."""
import html
from pathlib import Path

def write(output, report, verification):
    groups=[[],[]]
    for a in (report or {}).get('assets',[]):
        if not isinstance(a,dict): continue
        name=html.escape(str(a.get('name',a['type'])))
        source=html.escape(str(a['file']),quote=True)
        footprint=' × '.join(str(v) for v in a['footprint'])
        number='HQ' if a['type']=='Headquarters' else '01'
        card=f'''<article class="{'hq' if number=='HQ' else ''}">
          <a class="stage" href="{source}" target="_blank" aria-label="{name} in voller Auflösung">
            <img src="{source}" alt="{name}, Optikstufe 6"><span class="tag">{number}</span>
          </a><div class="label"><h3>{name}</h3><span>{footprint}</span></div></article>'''
        groups[int(a['type'].startswith('Wall_'))].append(card)
    passed=verification.get('status')=='checks-passed'
    state='Technische Dateiprüfung bestanden' if passed else 'Technische Prüfung noch offen'
    css=(Path(__file__).parent/'gallery.css').read_text(encoding='utf-8')
    page=f'''<!doctype html><html lang="de"><head><meta charset="utf-8">
      <meta name="viewport" content="width=device-width,initial-scale=1">
      <title>GustavosGame · Gebäudereihe 06</title><style>{css}</style></head>
      <body><main><header><div><p class="eyebrow">GUSTAVOSGAME / ART WORKSHOP</p>
      <h1>Die sechste Gebäudereihe.</h1><p class="intro">Alle Gebäude auf Optikstufe 6 · Spiellevel 16–18.<br>
      Feste Kamera und gleicher Maßstab für den direkten Größenvergleich.</p></div>
      <div class="status"><b>ERSTE 3D-ENTWÜRFE</b><p>Noch nicht im Spiel.<br>Gestalterische Abnahme steht aus.</p></div></header>
      <div class="facts"><span><b>13</b> Gebäudetypen</span><span><b>4</b> Mauermodule</span>
      <span><b>30° / −45°</b> Kamera</span><span><b>112</b> Pixel / Welteinheit</span>
      <span class="check">{state}</span></div>
      <section><h2>Gebäude <small>HQ mit der größten Grundfläche und Höhe</small></h2>
      <div class="grid">{''.join(groups[0])}</div></section>
      <section><h2>Außenmauer <small>Separate Module · gleicher Maßstab</small></h2>
      <div class="grid walls">{''.join(groups[1])}</div></section>
      <footer><b>So wird verglichen:</b> Alle Karten zeigen denselben Ausschnitt der 1024 × 1024 Exporte.
      Kein Gebäude wird einzeln vergrößert. Klick auf ein Bild öffnet die unveränderte RGBA-Datei.<br>
      Die Toröffnung ist 5 Welteinheiten breit. Mauermaße beschreiben die realen Module, nicht den logischen 1 × 1 Bauanker.
      <br>Stufe 6 beginnt erst nach Prüfung dieser vollständigen Reihe.</footer></main></body></html>'''
    (output/'comparison.html').write_text(page,encoding='utf-8')
