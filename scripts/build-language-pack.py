# -*- coding: utf-8 -*-
# Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
"""
Gera o pacote de um idioma instalável pelo programa (Configurações › Instalar um novo idioma).

Uso:
    python scripts/build-language-pack.py it-IT              # um idioma de resources/languages/<código>/
    python scripts/build-language-pack.py --all             # todos
    python scripts/build-language-pack.py it-IT --out pasta # destino (padrão: artifacts/languages)

Cada idioma tem uma pasta em resources/languages/<código>/ com:
    language.json            {"code", "name" (no próprio idioma), "englishName", "version"}
    strings.tsv              id<TAB>tradução (mesmo formato de resources/i18n/<idioma>.tsv; id = 8 primeiros hexadecimais do SHA-256 do texto pt-BR)
    MANUAL_DO_USUARIO.md     manual do usuário traduzido (imagens como imagens/en/arquivo.jpg, da pasta ajuda do programa)
    imagens/                 (opcional) capturas de tela do idioma, que vão para manual/imagens/ do pacote

Saída em --out: meu-editor-de-videos-idioma-<código>-<versão>.zip e o index.json do site (as entradas dos outros idiomas
são mantidas). Envie os dois para https://meueditordevideos.aplicativoia.online/languages/. Formato: documentation/PACOTES_DE_IDIOMA.md.
"""
import argparse
import hashlib
import json
import re
import sys
import zipfile
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
FORMATO = 1
DATA_FIXA = (2026, 1, 1, 0, 0, 0)  # zips reproduzíveis: o mesmo conteúdo gera o mesmo SHA-256


def sha256(dados: bytes) -> str:
    return hashlib.sha256(dados).hexdigest()


def versao_do_programa() -> str:
    props = (RAIZ / "Directory.Build.props").read_text(encoding="utf-8")
    m = re.search(r"<Version>([^<]+)</Version>", props)
    return m.group(1).strip() if m else "1.0.0"


def cobertura(strings: bytes) -> int:
    """Porcentagem dos textos de origem que o pacote traduz."""
    origem = json.loads((RAIZ / "resources" / "i18n" / "origem.json").read_text(encoding="utf-8-sig"))
    ids = {hashlib.sha256(s.encode("utf-8")).hexdigest()[:8] for s in origem}
    traduzidos = {linha.split("\t", 1)[0] for linha in strings.decode("utf-8").splitlines() if "\t" in linha}
    return round(100 * len(ids & traduzidos) / max(1, len(ids)))


def gerar(codigo: str, destino: Path) -> dict:
    pasta = RAIZ / "resources" / "languages" / codigo
    info = json.loads((pasta / "language.json").read_text(encoding="utf-8-sig"))
    if info["code"] != codigo:
        raise SystemExit(f"language.json de {codigo} traz o código {info['code']}.")
    arquivos: dict[str, bytes] = {"strings.tsv": (pasta / "strings.tsv").read_bytes()}
    manual = pasta / "MANUAL_DO_USUARIO.md"
    if manual.exists():
        arquivos["manual/MANUAL_DO_USUARIO.md"] = manual.read_bytes()
    imagens = pasta / "imagens"
    if imagens.is_dir():
        for img in sorted(imagens.rglob("*")):
            if img.is_file():
                arquivos["manual/imagens/" + img.relative_to(imagens).as_posix()] = img.read_bytes()

    cob = cobertura(arquivos["strings.tsv"])
    manifesto = {
        "format": FORMATO,
        "code": codigo,
        "name": info["name"],
        "englishName": info["englishName"],
        "version": info["version"],
        "appVersion": versao_do_programa(),
        "coverage": cob,
        "files": {nome: sha256(dados) for nome, dados in sorted(arquivos.items())},
    }
    arquivos["manifest.json"] = (json.dumps(manifesto, ensure_ascii=False, indent=2) + "\n").encode("utf-8")

    destino.mkdir(parents=True, exist_ok=True)
    nome_zip = f"meu-editor-de-videos-idioma-{codigo}-{info['version']}.zip"
    caminho = destino / nome_zip
    with zipfile.ZipFile(caminho, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as z:
        for nome in ["manifest.json"] + sorted(n for n in arquivos if n != "manifest.json"):
            zi = zipfile.ZipInfo(nome, DATA_FIXA)
            zi.compress_type = zipfile.ZIP_DEFLATED
            zi.external_attr = 0o644 << 16
            z.writestr(zi, arquivos[nome])
    dados = caminho.read_bytes()
    print(f"{nome_zip}: {len(dados) / 1_048_576:.2f} MB, cobertura {cob}%")
    return {
        "code": codigo,
        "name": info["name"],
        "englishName": info["englishName"],
        "version": info["version"],
        "appVersion": manifesto["appVersion"],
        "file": nome_zip,
        "size": len(dados),
        "sha256": sha256(dados),
        "coverage": cob,
    }


def atualizar_indice(destino: Path, entradas: list[dict]) -> None:
    caminho = destino / "index.json"
    pacotes: dict[str, dict] = {}
    if caminho.exists():
        for p in json.loads(caminho.read_text(encoding="utf-8")).get("packs", []):
            pacotes[p["code"]] = p
    for e in entradas:
        pacotes[e["code"]] = e
    indice = {"format": FORMATO, "packs": sorted(pacotes.values(), key=lambda p: p["englishName"].lower())}
    caminho.write_text(json.dumps(indice, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"{caminho}: {len(indice['packs'])} pacote(s)")


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("codigos", nargs="*", help="códigos dos idiomas (pastas de resources/languages)")
    ap.add_argument("--all", action="store_true", help="todos os idiomas de resources/languages")
    ap.add_argument("--out", default=str(RAIZ / "artifacts" / "languages"), help="pasta de saída")
    args = ap.parse_args()
    base = RAIZ / "resources" / "languages"
    codigos = sorted(p.name for p in base.iterdir() if p.is_dir()) if args.all else args.codigos
    if not codigos:
        ap.error("informe um código (ex.: it-IT) ou --all")
    destino = Path(args.out)
    atualizar_indice(destino, [gerar(c, destino) for c in codigos])


if __name__ == "__main__":
    sys.exit(main())
