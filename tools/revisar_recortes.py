"""Produz candidatos de recorte e comparativos sem alterar os assets do Unity."""
import argparse
import csv
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as ndi
from rembg import new_session, remove

ROOT = Path(__file__).resolve().parents[1]
ART = ROOT / "Assets/PandinhaX/Art"
SOLID = {"Food", "Drinks", "Hygiene", "Toys", "Icons", "Logo"}
SOFT = {"VFX", "Panda"}


def flagged(path):
    with Image.open(path) as im:
        a = np.asarray(im.convert("RGBA"))[..., 3]
    border = np.concatenate([a[0], a[-1], a[1:-1, 0], a[1:-1, -1]])
    return np.mean(border == 0) < .98 or np.mean(a == 0) < .005


def candidate(im, session):
    original = np.array(im.convert("RGBA"))
    # Composite transparent pixels over a neutral background for inference.
    backdrop = Image.new("RGBA", im.size, (128, 128, 128, 255))
    backdrop.alpha_composite(im.convert("RGBA"))
    mask = np.array(remove(backdrop.convert("RGB"), session=session, only_mask=True).convert("L"))
    if mask.shape != original.shape[:2]:
        raise ValueError("Dimensoes da mascara invalidas")
    a = np.minimum(original[..., 3], mask)
    a[a < 5] = 0
    # Remove only small disconnected islands; never erode the main contour.
    labels, count = ndi.label(a > 0)
    sizes = np.bincount(labels.ravel(), minlength=count + 1)
    small = sizes < max(8, int(a.size * .00002))
    small[0] = False
    a[small[labels]] = 0
    if np.count_nonzero(a > 128) < .02 * a.size:
        raise ValueError("Mascara com area util insuficiente")
    original[..., 3] = a
    original[a == 0, :3] = 0
    return Image.fromarray(original, "RGBA")


def preview(before, after, name, dest):
    w = 384
    sheet = Image.new("RGB", (2 * w, 2 * w + 64), "white")
    draw = ImageDraw.Draw(sheet)
    draw.text((10, 8), name[:90], fill="black")
    draw.text((10, 30), "Original", fill="black")
    draw.text((w + 10, 30), "Candidato / revisao", fill="black")
    for row, bg in enumerate(((245, 245, 245), (25, 29, 36))):
        for col, im in enumerate((before, after)):
            tile = Image.new("RGBA", (w, w), (*bg, 255))
            thumb = im.copy()
            thumb.thumbnail((w - 12, w - 12), Image.Resampling.LANCZOS)
            tile.alpha_composite(thumb, ((w - thumb.width) // 2, (w - thumb.height) // 2))
            sheet.paste(tile.convert("RGB"), (col * w, 50 + row * w))
    dest.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(dest, "PNG")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    out = args.output.resolve()
    if out == ART or ART in out.parents:
        raise ValueError("A saida de revisao deve ficar fora dos assets de producao")
    out.mkdir(parents=True, exist_ok=True)
    paths = sorted(p for p in ART.rglob("*.png") if p.relative_to(ART).parts[0] in SOLID | SOFT and flagged(p))
    # Include the reference pose and one white-background example even without a warning.
    paths = sorted(set(paths + [ART / "Panda/base/frente_bracos_abertos.png", ART / "Food/brocolis.png"]))
    session = None
    results = []
    for p in paths:
        rel = p.relative_to(ART)
        category = rel.parts[0]
        with Image.open(p) as im:
            before = im.convert("RGBA")
        after = before
        status = "revisao_visual_sem_alterar"
        if category in SOLID:
            try:
                if session is None:
                    session = new_session("isnet-general-use")
                after = candidate(before, session)
                dst = out / "candidatos" / rel
                dst.parent.mkdir(parents=True, exist_ok=True)
                after.save(dst, "PNG")
                status = "candidato_nao_aprovado"
            except Exception as exc:
                status = "erro_candidato"
                print(f"ERRO {rel}: {exc}", flush=True)
        preview(before, after, rel.as_posix(), out / "comparativos" / rel)
        old = np.array(before.getchannel("A"))
        new = np.array(after.getchannel("A"))
        results.append([rel.as_posix(), status, round(100*np.mean(old==0), 2), round(100*np.mean(new==0), 2), round(100*np.mean(new<old), 2)])
        print(f"{status}: {rel}", flush=True)
    with (out / "relatorio.csv").open("w", encoding="utf-8", newline="") as f:
        writer = csv.writer(f)
        writer.writerow(["arquivo","status","alpha_zero_original_pct","alpha_zero_candidato_pct","pixels_alpha_reduzido_pct"])
        writer.writerows(results)
    print(f"Revisados: {len(results)}; candidatos: {sum(r[1]=='candidato_nao_aprovado' for r in results)}; erros: {sum(r[1]=='erro_candidato' for r in results)}")
    return int(any(r[1] == "erro_candidato" for r in results))


if __name__ == "__main__":
    raise SystemExit(main())
