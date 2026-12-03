#!/usr/bin/env bash
set -euo pipefail
cd "$(git rev-parse --show-toplevel)"
[[ "$(git branch --show-current)" == main ]] || { echo "Use a branch main."; exit 1; }
remote="$(git remote get-url origin)"
case "$remote" in
  https://github.com/wiltonkru2030/jogo-1.0|https://github.com/wiltonkru2030/jogo-1.0.git|git@github.com:wiltonkru2030/jogo-1.0.git) ;;
  *) echo "Origin não corresponde ao projeto."; exit 1;;
esac
git diff --cached --quiet || { echo "Existem alterações já no stage. Resolva antes."; exit 1; }
[[ -d ArtSource/Panda ]] || { echo "Extraia o ZIP na raiz."; exit 1; }
while IFS= read -r -d '' file; do
  if git ls-files --error-unmatch "$file" >/dev/null 2>&1; then
    git diff --quiet -- "$file" || { echo "Arquivo rastreado alterado: $file"; exit 1; }
    continue
  fi
  git add -- "$file"
  git commit -m "art: importar $(basename "$file")"
  git push origin main
done < <(find ArtSource/Panda -type f \( -name '*.png' -o -name '*.webp' -o -name '*.jpg' \) -print0 | sort -z)
git add -- docs/catalogo-panda.md docs/catalogo-panda.json
if ! git diff --cached --quiet; then
  git commit -m "docs: catalogar 66 imagens do Panda"
fi
git push origin main
