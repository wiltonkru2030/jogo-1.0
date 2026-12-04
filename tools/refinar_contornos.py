"""Refinar os contornos sem alterar os arquivos de produção.
Gera candidatos e comparativos, nunca publica automaticamente."""
import argparse
from pathlib import Path
import numpy as np
from PIL import Image
from scipy import ndimage as ndi
from revisar_recortes import preview, ART


def robot(original, previous):
    rgba = np.array(original.convert("RGBA"))
    old = rgba[..., 3].copy()
    mask = np.array(previous.getchannel("A"))
    # A segmentação anterior errou o interior do rosto. Usar a silhueta
    # fechada como limite e recuperar a opacidade original no interior.
    solid = mask >= 128
    closed = ndi.binary_closing(solid, iterations=4)
    filled = ndi.binary_fill_holes(closed)
    # Não recriar pixels já transparentes na arte original (vãos reais).
    core = ndi.binary_erosion(filled, iterations=5)
    alpha = np.where(core, old, np.minimum(old, mask)).astype(np.uint8)
    labels, n = ndi.label(alpha >= 8)
    sizes = np.bincount(labels.ravel(), minlength=n+1)
    sizes[0] = 0
    if n == 0:
        raise ValueError("Robô sem silhueta")
    largest = labels == sizes.argmax()
    alpha = np.where(ndi.binary_dilation(largest, iterations=2), alpha, 0)
    rgba[..., 3] = alpha
    rgba[alpha == 0, :3] = 0
    if np.count_nonzero(alpha >= 128) < .85 * np.count_nonzero(old >= 128):
        raise ValueError("Perda excessiva de área opaca no robô")
    return Image.fromarray(rgba, "RGBA")


def panda(original):
    rgba = np.array(original.convert("RGBA"))
    a = rgba[..., 3]
    rgb = rgba[..., :3].astype(np.int16)
    r, g, b = np.moveaxis(rgb, -1, 0)
    # Somente na faixa externa de 3 pixels: eliminar excesso verde,
    # não alterar alpha, turquesa, olhos, roupa ou pelagem interior.
    near = ndi.distance_transform_edt(a > 0) <= 3
    excess = g - np.maximum(r, b)
    edge = near & (a > 0) & (excess > 12) & (g > 1.15 * np.maximum(np.maximum(r, b), 1))
    rgba[..., 1] = np.where(edge, np.minimum(g, np.maximum(r,b)+8), g).astype(np.uint8)
    return Image.fromarray(rgba, "RGBA")


def main():
    p = argparse.ArgumentParser()
    p.add_argument("--previous", type=Path, required=True)
    p.add_argument("--output", type=Path, required=True)
    args = p.parse_args()
    out = args.output.resolve()
    if out == ART or ART in out.parents:
        raise ValueError("Não gravar na arte de produção")
    rel = Path("Toys/robo.png")
    with Image.open(ART / rel) as im, Image.open(args.previous / "candidatos" / rel) as previous:
        before = im.convert("RGBA")
        after = robot(before, previous.convert("RGBA"))
    dst = out / "candidatos" / rel
    dst.parent.mkdir(parents=True, exist_ok=True)
    after.save(dst)
    preview(before, after, rel.as_posix(), out / "comparativos" / rel)
    count = 0
    for path in sorted((ART / "Panda").rglob("*.png")):
        rel = path.relative_to(ART)
        with Image.open(path) as im:
            before = im.convert("RGBA")
        after = panda(before)
        if np.array_equal(np.array(before), np.array(after)):
            continue
        dst = out / "candidatos" / rel
        dst.parent.mkdir(parents=True, exist_ok=True)
        after.save(dst)
        preview(before, after, rel.as_posix(), out / "comparativos" / rel)
        count += 1
        print("Candidato:", rel, flush=True)
    print("Robô: 1; Panda:", count, "| nenhum arquivo de produção modificado")


if __name__ == "__main__":
    main()
