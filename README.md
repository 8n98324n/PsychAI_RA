<div align="center">

# PsychAI RA

**Modular Experiment Design & Data Collection Workbench (Composed from PsychAI Scientist)**

**English** | [繁體中文](./README.zh-TW.md) | [简体中文](./README.zh-CN.md)

</div>

---

**PsychAI RA** is a focused two-step research assistant tool that composes the **Experiment Design** and **Data Collection** modules directly from [`PsychAI Scientist`](../psychai_scientist) with **zero code duplication**:

| PsychAI RA Step | Shared Module Key | Underlying PsychAI Scientist Module |
| :--- | :--- | :--- |
| **Step 1 — Experiment Design** | `experiment_design` | Stage 2 (`renderStage2` + `/api/stage2/*`) |
| **Step 2 — Data Collection** | `data_collection` | Stage 3 (`renderStage3` + `/api/stage3/*`) |

Because both steps are mounted through `PsychAIStageRegistry` and `profile.json`, every feature, model connection, and future update in `PsychAI Scientist`'s Experiment Design and Data Collection modules automatically applies to `PsychAI RA` with relabeled **Step 1 / Step 2** UI chrome.

## Quick Start

```bash
# Ensure sibling `psychai_scientist` and `psychai` repositories are present
python run_psychai_ra.py
# Opens http://127.0.0.1:8769/?profile=psychai_ra
```

On Windows, simply double-click **`PsychAI_RA.exe`** (native desktop launcher, opens in app-window mode) or `Start_PsychAI_RA.bat`.

## Customizing or Composing Other Tools

Edit [`profile.json`](./profile.json) to compose any subset of `PsychAI Scientist`'s registered stage modules (`literature_hypotheses`, `experiment_design`, `data_collection`, `data_analysis`, `manuscript_writing`) in any order with custom step numbers and labels.

## License & Citation

This project is licensed under the **GNU Affero General Public License v3.0 (AGPL-3.0)** — see [`LICENSE`](./LICENSE) and [`CITATION.cff`](./CITATION.cff).
