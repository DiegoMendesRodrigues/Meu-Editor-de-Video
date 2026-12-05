#!/usr/bin/env bash
# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
# Roda testar-pacote.sh num contêiner limpo da imagem $IMAGEM, a partir da raiz do repositório.
# Uso no CI: TIPO=rpm IMAGEM=fedora:latest scripts/ci/testar-pacote-conteiner.sh
#            TIPO=arch IMAGEM=archlinux:latest scripts/ci/testar-pacote-conteiner.sh
set -euo pipefail

: "${IMAGEM:?defina IMAGEM com a imagem do contêiner}"
: "${TIPO:?defina TIPO (rpm ou arch)}"
case "$TIPO" in
    rpm) padrao='*.rpm' ;;
    arch) padrao='*.pkg.tar.zst' ;;
    *) echo "::error::TIPO deve ser rpm ou arch"; exit 1 ;;
esac
pacotes=(artifacts/linux/$padrao)
if [ "${#pacotes[@]}" -ne 1 ] || [ ! -f "${pacotes[0]}" ]; then
    echo "::error::esperado um único $padrao em artifacts/linux"
    exit 1
fi
pacote="$(basename "${pacotes[0]}")"

echo "===== $IMAGEM ($TIPO)"
docker run --rm --init -v "$PWD:/repo:ro" -v "$PWD/InstallerResults:/saida" "$IMAGEM" \
    bash /repo/scripts/ci/testar-pacote.sh "$TIPO" "/repo/artifacts/linux/$pacote" /repo/tests/instaladores/projeto.med "/saida/${TIPO}-${IMAGEM//:/-}" \
    || { echo "::error::o pacote $TIPO falhou em $IMAGEM"; exit 1; }
