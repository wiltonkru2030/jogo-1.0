"""Audita os 72 usos de arte do puzzle sem modificar os PNGs originais."""
import argparse
import csv
import re
from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / "Assets/PandinhaX/Art"
CAT = ART / "Puzzle/Icons/catalogo.csv"

def audit(out):
    out.mkdir(parents=True, exist_ok=True)
    with CAT.open(encoding="utf-8", newline="") as f:
        rows = list(csv.DictReader(f))
    if len(rows) != 72 or len({r["id"] for r in rows}) != 72:
        raise ValueError("Catálogo deve ter 72 IDs únicos.")
    report = []
    thumbs = []
    for r in rows:
        p = (ROOT / r["caminho"]).resolve()
        issues = []
        width = height = clear = edge_clear = ""
        try:
            if not p.is_relative_to(ART) or not p.is_file():
                raise ValueError("Caminho inválido ou arquivo ausente")
            with Image.open(p) as im:
                if im.format != "PNG":
                    issues.append("nao_png")
                if "A" not in im.getbands() and "transparency" not in im.info:
                    issues.append("sem_canal_alpha")
                rgba = im.convert("RGBA")
            width, height = rgba.size
            alpha = rgba.getchannel("A")
            hist = alpha.histogram()
            clear = round(100 * hist[0] / (width * height), 2)
            border = list(alpha.crop((0, 0, width, 1)).getdata()) + list(alpha.crop((0, height-1, width, height)).getdata())
            if height > 2:
                border += list(alpha.crop((0, 1, 1, height-1)).getdata()) + list(alpha.crop((width-1, 1, width, height-1)).getdata())
            edge_clear = round(100 * border.count(0) / len(border), 2)
            if width != height: issues.append("nao_quadrado")
            if r["origem"] == "exclusivo" and (width, height) != (256, 256):
                issues.append("dimensao_exclusivo")
            if hist[0] == width*height: issues.append("invisivel")
            elif clear < .5: issues.append("fundo_opaco")
            if edge_clear < 98: issues.append("borda_ocupada")
            if not re.fullmatch(r"[a-z0-9_]+\.png", p.name): issues.append("nome")
            if r["id"] == "nivel_atual": issues.append("remover_numero_fixo")
            rgba.thumbnail((124, 124), Image.Resampling.LANCZOS)
            thumbs.append((r["id"], rgba))
        except Exception as exc:
            issues.append("erro_leitura:" + str(exc))
            thumbs.append((r["id"], None))
        report.append(dict(r, largura=width, altura=height, transparencia_pct=clear,
                           borda_transparente_pct=edge_clear, auditoria=";".join(issues) or "sem_alerta_automatico"))
    with (out / "auditoria.csv").open("w", encoding="utf-8", newline="") as f:
        writer = csv.DictWriter(f, fieldnames=list(report[0]))
        writer.writeheader()
        writer.writerows(report)
    for name, bg, fg in [("claro", "#f4ebe8", "#353035"), ("escuro", "#353035", "#ffffff")]:
        for page in range(0, len(thumbs), 24):
            batch = thumbs[page:page+24]
            sheet = Image.new("RGBA", (6*176, 4*164), bg)
            d = ImageDraw.Draw(sheet)
            for i, (label, im) in enumerate(batch):
                x, y = i%6*176, i//6*164
                if im:
                    sheet.alpha_composite(im, (x+(176-im.width)//2, y+(130-im.height)//2))
                d.text((x+5, y+135), label, fill=fg)
            sheet.convert("RGB").save(out / f"{name}_{page//24+1}.png")
    alerts = sum(r["auditoria"] != "sem_alerta_automatico" for r in report)
    print(f"{len(report)} usos auditados; {alerts} com alertas. Revisão visual obrigatória.")
    return int(any(r["auditoria"].startswith("erro_leitura:") for r in report))

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    out = args.output.resolve()
    if out == ART or ART in out.parents:
        parser.error("Salvar relatórios fora da arte de produção.")
    raise SystemExit(audit(out))
