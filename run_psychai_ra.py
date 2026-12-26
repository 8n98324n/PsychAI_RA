# Copyright (c) 2026 Ivan Liu.
# Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0).
"""PsychAI RA — Thin Modular Launcher composing PsychAI Scientist's Stage 2 & Stage 3.

Zero code duplication: mounts the shared modular stage engine from
`psychai_scientist` with `profile.json` so that:
  - Step 1 (步驟 1) = `experiment_design` (canonical Stage 2)
  - Step 2 (步驟 2) = `data_collection`   (canonical Stage 3)
"""

from __future__ import annotations

import os
import subprocess
import sys
import threading
import time
import webbrowser
from pathlib import Path
from typing import Optional


class PsychAIRALauncher:
    """Object-oriented launcher that boots PsychAI Scientist with the PsychAI RA profile."""

    DEFAULT_HOST = "127.0.0.1"
    DEFAULT_PORT = "8769"

    def __init__(self, app_root: Optional[Path] = None) -> None:
        self.app_root = (app_root or Path(__file__).resolve().parent).resolve()
        self.profile_path = self.app_root / "profile.json"
        self.scientist_root = self._locate_scientist_root()

    def _locate_scientist_root(self) -> Path:
        env_dir = os.environ.get("PSYCHAI_SCIENTIST_DIR", "").strip().strip('"').strip("'")
        candidates = []
        if env_dir:
            candidates.append(Path(env_dir).expanduser())
        candidates.append(self.app_root.parent / "psychai_scientist")
        for cand in candidates:
            if (cand / "backend" / "server.py").is_file():
                return cand.resolve()
        raise FileNotFoundError(
            "Cannot locate sibling `psychai_scientist/backend/server.py`. "
            "Clone https://github.com/8n98324n/psychai_scientist alongside `psychai_ra` "
            "or set PSYCHAI_SCIENTIST_DIR."
        )

    def build_env(self) -> dict:
        env = os.environ.copy()
        env.setdefault("PSYCHAI_HOST", self.DEFAULT_HOST)
        env.setdefault("PSYCHAI_PORT", self.DEFAULT_PORT)
        env["PSYCHAI_APP_PROFILE"] = "psychai_ra"
        env["PSYCHAI_PROFILE_FILE"] = str(self.profile_path)
        env.setdefault("PSYCHAI_DATA_DIR", str(self.scientist_root))
        return env

    def run(self, open_browser: bool = True) -> int:
        env = self.build_env()
        host = env["PSYCHAI_HOST"]
        port = env["PSYCHAI_PORT"]
        url = f"http://{host}:{port}/?profile=psychai_ra"
        server_py = self.scientist_root / "backend" / "server.py"

        print("============================================================")
        print("  PsychAI RA (Modular Composition of PsychAI Scientist)")
        print("  Step 1: Experiment Design  |  Step 2: Data Collection")
        print(f"  Profile : {self.profile_path}")
        print(f"  Engine  : {server_py}")
        print(f"  URL     : {url}")
        print("============================================================", flush=True)

        if open_browser:
            def _open() -> None:
                time.sleep(1.5)
                webbrowser.open(url)

            threading.Thread(target=_open, daemon=True).start()

        proc = subprocess.run([sys.executable, str(server_py)], env=env)
        return proc.returncode


def main() -> None:
    no_browser = "--no-browser" in sys.argv
    launcher = PsychAIRALauncher()
    raise SystemExit(launcher.run(open_browser=not no_browser))


if __name__ == "__main__":
    main()
