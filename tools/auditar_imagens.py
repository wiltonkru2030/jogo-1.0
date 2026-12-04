"""Auditoria não destrutiva da arte do Pandinha X. Requer Pillow e numpy."""
import argparse
import csv
from collections import Counter
from pathlib import Path
import re

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / "Assets/PandinhaX/Art"
SOURCE = ROOT / "ArtSource/Panda"
EXTENSIONS = {".png", ".jpg", ".jpeg", ".webp"}
NAME = re.compile(r"[a-z0-9_]+\.[a-z0-9]+$")


def images(root):
    return sorted(p for p in root.rglob("*") if p.is_file() and p.suffix.lower() in EXTENSIONS)


def inspect(path):
    rel = path.relative_to(ROOT)
    category = path.relative_to(ART).parts[0]
    issues = []
    if not NAME.fullmatch(path.name):
        issues.append("nome_fora_do_padrao")
    with Image.open(path) as im:
        im.load()
        width, height = im.size
        fmt = im.format
        rgba = np.asarray(im.convert("RGBA"))
    a = rgba[..., 3]
    transparent = float(np.mean(a == 0))
    partial = float(np.mean((a > 0) & (a < 255)))
    border = np.concatenate((a[0], a[-1], a[1:-1, 0], a[1:-1, -1]))
    border_clear = float(np.mean(border == 0))
    border_visible = float(np.mean(border >= 32))
    border_opaque = float(np.mean(border >= 224))
    ys, xs = np.where(a >= 32)
    margins = (int(xs.min()), int(ys.min()), int(width - 1 - xs.max()), int(height - 1 - ys.max())) if xs.size else ("", "", "", "")
    if category != "Environments":
        if fmt != "PNG":
            issues.append("sprite_nao_png")
        if not np.any(a):
            issues.append("sprite_invisivel")
        elif transparent == 0:
            issues.append("sem_pixels_totalmente_transparentes")
        elif transparent < 0.005:
            issues.append("transparencia_muito_pequena")
        if border_clear < 0.98:
            if category == "VFX":
                issues.append("efeito_na_borda_revisar" if border_visible >= .02 else "efeito_alpha_suave_na_borda")
            else:
                issues.append("borda_visivel_revisar" if border_visible >= .02 else "borda_alpha_suave_revisar")
        if category == "Panda":
            rgb = rgba[..., :3].astype(np.int16)
            green = rgb[..., 1] - np.maximum(rgb[..., 0], rgb[..., 2])
            edge = (a > 0) & (a < 255)
            if np.count_nonzero(edge & (green > 20)) > 20:
                issues.append("possivel_contorno_verde_revisar")
    return {
        "arquivo": rel.as_posix(), "categoria": category, "formato": fmt,
        "largura": width, "altura": height,
        "alpha_zero_pct": round(100 * transparent, 3),
        "alpha_parcial_pct": round(100 * partial, 3),
        "borda_transparente_pct": round(100 * border_clear, 3),
        "borda_visivel_pct": round(100 * border_visible, 3),
        "borda_opaca_pct": round(100 * border_opaque, 3),
        "margem_esquerda_px": margins[0], "margem_superior_px": margins[1],
        "margem_direita_px": margins[2], "margem_inferior_px": margins[3],
        "status": ";".join(issues) or "sem_alerta_automatico",
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--csv", type=Path, help="Salvar relatório CSV fora da arte")
    parser.add_argument("--strict", action="store_true", help="Falhar em problemas inequívocos")
    args = parser.parse_args()
    files = images(ART)
    if not files:
        raise RuntimeError("Nenhuma arte encontrada")
    rows = []
    for path in files:
        try:
            row = inspect(path)
        except Exception as exc:
            row = {"arquivo": path.relative_to(ROOT).as_posix(), "categoria": path.relative_to(ART).parts[0], "status": "erro_leitura"}
            print(f"ERRO {path.name}: {exc}")
        rows.append(row)
        print(f"{row['status']}: {row['arquivo']}")
    originals = images(SOURCE)
    missing = [p.relative_to(SOURCE).as_posix() for p in originals if not (ART / "Panda" / p.relative_to(SOURCE).with_suffix(".png")).is_file()]
    print("Categorias:", dict(Counter(r["categoria"] for r in rows)))
    print("Fontes preservadas:", len(originals), "| Sprites sem correspondente:", len(missing))
    for item in missing:
        print("FALTA SPRITE:", item)
    print("Alertas:", sum(r["status"] != "sem_alerta_automatico" for r in rows))
    print("Problemas inequívocos:", sum(any(i in r["status"].split(";") for i in ("erro_leitura", "nome_fora_do_padrao", "sprite_nao_png", "sprite_invisivel", "sem_pixels_totalmente_transparentes")) for r in rows))
    print("A ausência de alertas não substitui revisão visual sobre fundos claro e escuro.")
    if args.csv:
        args.csv.parent.mkdir(parents=True, exist_ok=True)
        with args.csv.open("w", encoding="utf-8", newline="") as out:
            writer = csv.DictWriter(out, fieldnames=["arquivo", "categoria", "formato", "largura", "altura", "alpha_zero_pct", "alpha_parcial_pct", "borda_transparente_pct", "borda_visivel_pct", "borda_opaca_pct", "margem_esquerda_px", "margem_superior_px", "margem_direita_px", "margem_inferior_px", "status"])
            writer.writeheader()
            writer.writerows(rows)
    hard = {"erro_leitura", "nome_fora_do_padrao", "sprite_nao_png", "sprite_invisivel", "sem_pixels_totalmente_transparentes"}
    return int(args.strict and (bool(missing) or any(hard.intersection(r["status"].split(";")) for r in rows)))


if __name__ == "__main__":
    raise SystemExit(main())
