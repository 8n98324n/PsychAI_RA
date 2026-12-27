# Copyright (c) 2026 Ivan Liu.
# Licensed under the GNU Affero General Public License v3.0 (AGPL-3.0).
"""PsychAI RA — Independent Research Assistant Workbench powered by `psychai.workbench`.

Zero code duplication and zero dependency on `PsychAI Scientist`:
  - Imports `PsychAIWorkbenchApp` & `WorkbenchConfig` directly from `psychai.workbench`
  - Serves its own tailored UI shell (`ui/index.html` + `ui/psychai_ra.css`)
  - Mounts shared modular stage components (`experiment_design` as Step 1,
    `data_collection` as Step 2) via `profile.json`.
"""

from __future__ import annotations

import os
import sys
from pathlib import Path
from typing import Optional


def _ensure_psychai_importable(app_root: Path) -> None:
    """Allow seamless local development when `psychai` is cloned alongside `psychai_ra`."""
    candidates = [
        app_root.parent / "psychai" / "src",
        app_root / ".runtime" / "psychai" / "src",
    ]
    env_psychai = os.environ.get("PSYCHAI_SRC_DIR", "").strip().strip('"').strip("'")
    if env_psychai:
        candidates.insert(0, Path(env_psychai).expanduser())
    for cand in candidates:
        if cand.is_dir() and str(cand) not in sys.path:
            sys.path.insert(0, str(cand))


class PsychAIRAApplication:
    """Standalone OOP entrypoint for PsychAI RA."""

    DEFAULT_HOST = "127.0.0.1"
    DEFAULT_PORT = 8769

    def __init__(self, app_root: Optional[Path] = None) -> None:
        self.app_root = (app_root or Path(__file__).resolve().parent).resolve()
        _ensure_psychai_importable(self.app_root)

    def run(self, open_browser: bool = True) -> None:
        try:
            from psychai.workbench import PsychAIWorkbenchApp, WorkbenchConfig
        except ImportError as exc:
            raise RuntimeError(
                "Cannot import `psychai.workbench`. Please install `psychai` "
                "(`pip install -e ../psychai` or `pip install git+https://github.com/8n98324n/psychai.git`)."
            ) from exc

        host = os.environ.get("PSYCHAI_HOST", self.DEFAULT_HOST)
        port = int(os.environ.get("PSYCHAI_PORT", str(self.DEFAULT_PORT)))
        data_dir_env = os.environ.get("PSYCHAI_DATA_DIR", "").strip()
        data_dir = Path(data_dir_env).expanduser() if data_dir_env else self.app_root

        cfg = WorkbenchConfig(
            app_name="PsychAI RA",
            profile_id="psychai_ra",
            profile_file=self.app_root / "profile.json",
            app_root=self.app_root,
            app_ui_dir=self.app_root / "ui",
            data_dir=data_dir,
            host=host,
            port=port,
        )
        app = PsychAIWorkbenchApp(cfg)
        app.run(open_browser=open_browser, url_query="?profile=psychai_ra")


def main() -> None:
    no_browser = "--no-browser" in sys.argv
    PsychAIRAApplication().run(open_browser=not no_browser)


if __name__ == "__main__":
    main()
