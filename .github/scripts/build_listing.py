"""Build the VPM listing (index.json) from every GitHub release of this repository.

Each release must carry `package.json` and `<package id>-<version>.zip` assets.
Usage: python3 build_listing.py <output dir>   (needs GH_TOKEN and the gh CLI)
"""
import hashlib
import json
import os
import pathlib
import subprocess
import sys
import tempfile
import urllib.parse

REPO = os.environ.get("GITHUB_REPOSITORY", "MonakaLabo/lilToonExMain")
OWNER, NAME = REPO.split("/")
PKG_ID = os.environ.get("PKG_ID", "com.monakalabo.liltoon-exmain")
LISTING_URL = f"https://{OWNER.lower()}.github.io/{NAME}/index.json"


def gh(*args: str) -> str:
    return subprocess.run(["gh", *args], check=True, capture_output=True, text=True).stdout


def main(out_dir: str) -> None:
    releases = json.loads(gh("release", "list", "--repo", REPO, "--limit", "200", "--json", "tagName,isDraft,isPrerelease"))
    versions = {}
    for rel in releases:
        if rel["isDraft"]:
            continue
        tag = rel["tagName"]
        with tempfile.TemporaryDirectory() as tmp:
            try:
                gh("release", "download", tag, "--repo", REPO, "--dir", tmp, "--pattern", "package.json", "--pattern", "*.zip")
            except subprocess.CalledProcessError as e:
                print(f"skip {tag}: {e.stderr.strip()}")
                continue
            manifest_path = pathlib.Path(tmp) / "package.json"
            zips = list(pathlib.Path(tmp).glob("*.zip"))
            if not manifest_path.exists() or not zips:
                print(f"skip {tag}: assets missing")
                continue
            manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
            zip_path = zips[0]
            manifest["url"] = f"https://github.com/{REPO}/releases/download/{tag}/{zip_path.name}"
            manifest["zipSHA256"] = hashlib.sha256(zip_path.read_bytes()).hexdigest()
            versions[manifest["version"]] = manifest
            print(f"added {manifest['version']}")

    listing = {
        "name": "MonakaLabo",
        "id": "com.monakalabo.vpm",
        "url": LISTING_URL,
        "author": OWNER,
        "packages": {PKG_ID: {"versions": versions}},
    }
    out = pathlib.Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    (out / "index.json").write_text(json.dumps(listing, indent=2, ensure_ascii=False), encoding="utf-8")
    (out / "index.html").write_text(
        "<!doctype html><html lang=ja><meta charset=utf-8>"
        "<meta name=viewport content=\"width=device-width, initial-scale=1\">"
        "<title>lilToonExMain - VPM</title>"
        "<style>body{font-family:system-ui,sans-serif;max-width:40rem;margin:3rem auto;padding:0 1rem;line-height:1.7}"
        "a.btn{display:inline-block;padding:.7rem 1.4rem;border-radius:.5rem;background:#3b6fd8;color:#fff;text-decoration:none;font-weight:600}"
        "code{background:#eee;padding:.1rem .3rem;border-radius:.25rem}</style>"
        "<h1>lilToonExMain</h1>"
        f"<p><a class=btn href=\"vcc://vpm/addRepo?url={urllib.parse.quote(LISTING_URL, safe='')}\">VCC/ALCOMに追加</a></p>"
        f"<p>開かない場合は、VCC/ALCOMの <b>Packages &rarr; Add Repository</b> に次のURLを入力してください。<br><code>{LISTING_URL}</code></p>"
        f"<p><a href=\"https://github.com/{REPO}\">GitHub</a></p>",
        encoding="utf-8",
    )


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "site")
