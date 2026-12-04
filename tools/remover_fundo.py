"""Gera sprites RGBA a partir dos originais, sem modificar ArtSource."""
from pathlib import Path
import numpy as np
from PIL import Image
from scipy import ndimage as ndi

SOURCE = Path("ArtSource/Panda")
TARGET = Path("Assets/PandinhaX/Art/Panda")
EXTENSIONS = {".png", ".jpg", ".jpeg", ".webp"}

def remove_green(image):
    rgba = np.asarray(image.convert("RGBA"), dtype=np.float32)
    rgb = rgba[..., :3].copy()
    r, g, b = np.moveaxis(rgb, -1, 0)
    excess = g - np.maximum(r, b)
    # O turquesa do personagem tem azul próximo do verde e deve ser preservado.
    strong = (excess > 35) & (g > 1.30 * np.maximum(np.maximum(r, b), 1))
    labels, count = ndi.label(strong)
    sizes = np.bincount(labels.ravel(), minlength=count+1)
    borders = np.unique(np.concatenate((labels[0], labels[-1], labels[:,0], labels[:,-1])))
    keep = np.zeros(count+1, dtype=bool)
    keep[borders] = True
    # Inclui espaços verdes internos grandes, evitando pequenos detalhes de roupa.
    keep |= sizes >= max(64, int(strong.size * 0.0007))
    keep[0] = False
    background = keep[labels]
    if not background.any():
        raise ValueError("Fundo verde não identificado")
    near = ndi.binary_dilation(background, iterations=3)
    key = np.where(near, np.clip((excess - 8) / 52, 0, 1), 0)
    key[background] = 1
    alpha = rgba[...,3] * (1-key)
    # Descontamina somente as bordas, sem alterar o interior da pelagem.
    edge = near & (key > 0) & (key < 1)
    rgb[...,1] = np.where(edge, np.minimum(g, np.maximum(r,b)+8), g)
    rgba[...,:3] = rgb
    rgba[...,3] = alpha
    rgba[alpha <= 0, :3] = 0
    # Refinamento revisado: limitar a correção à faixa externa de 3 pixels.
    # O canal alpha e as cores do interior permanecem exatamente iguais.
    rgba8 = np.rint(rgba).clip(0,255).astype(np.uint8)
    a = rgba8[..., 3]
    r, g, b = np.moveaxis(rgba8[..., :3].astype(np.int16), -1, 0)
    near = ndi.distance_transform_edt(a > 0) <= 3
    excess = g - np.maximum(r, b)
    edge = near & (a > 0) & (excess > 12) & (g > 1.15 * np.maximum(np.maximum(r,b), 1))
    rgba8[...,1] = np.where(edge, np.minimum(g, np.maximum(r,b)+8), g).astype(np.uint8)
    return Image.fromarray(rgba8, "RGBA")

def main():
    files = sorted(p for p in SOURCE.rglob("*") if p.is_file() and p.suffix.lower() in EXTENSIONS)
    if not files:
        raise RuntimeError("Nenhuma imagem original encontrada")
    outputs = [TARGET / p.relative_to(SOURCE).with_suffix(".png") for p in files]
    if len(set(outputs)) != len(outputs):
        raise RuntimeError("Conflito de nomes de sprites")
    for i, (src, dst) in enumerate(zip(files, outputs), 1):
        with Image.open(src) as image:
            result = remove_green(image)
            if result.size != image.size:
                raise RuntimeError(f"Dimensões alteradas: {src}")
        lo, hi = result.getchannel("A").getextrema()
        if lo != 0 or hi == 0:
            raise RuntimeError(f"Transparência inválida: {src}")
        dst.parent.mkdir(parents=True, exist_ok=True)
        result.save(dst, format="PNG", compress_level=6)
        print(f"[{i}/{len(files)}] {dst}", flush=True)
    print(f"Concluído: {len(outputs)} sprites RGBA.")

if __name__ == "__main__":
    main()
