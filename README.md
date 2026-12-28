<div align="right"><sub>Version: v0.2.0 · Last Updated: 2026-12-27</sub></div>

<div align="center">

# PsychAI RA

Modular Experiment Design & Data Collection Workbench (Composed from PsychAI Scientist)

English | [繁體中文](./README.zh-TW.md) | [简体中文](./README.zh-CN.md)

</div>

---

PsychAI RA is a standalone, focused two-step research assistant workbench powered by the shared [`psychai.workbench`](https://github.com/8n98324n/psychai) core & UI component library with zero code duplication and no dependency on `PsychAI Scientist`. This project is developed by Prof. Shiqun Liu (Ivan Liu), Artificial Intelligence and Positive Psychology Research Group, Bay Area School of Applied Psychology, Beijing Normal University ([Personal Webpage](https://basaps.bnu.edu.cn/szdw/zrjs/fg/ae50d47a263f4df38ab9fb3bac33f336.htm)).

| PsychAI RA Step | Shared Module Key | Underlying Shared Component (`psychai.workbench`) |
| :--- | :--- | :--- |
| Step 1 — Experiment Design | `experiment_design` | `ExperimentDesign` (`renderStage2` + `/api/stage2/*`) |
| Step 2 — Data Collection | `data_collection` | `DataCollection` (`renderStage3` + `/api/stage3/*`) |

Both `PsychAI RA` and `PsychAI Scientist` are peer applications that `import PsychAIWorkbenchApp` from `psychai.workbench`, while each maintains its own tailored UI shell (`ui/index.html`, `ui/psychai_ra.css`) and modular `profile.json`.

## Quick Start

```bash
# Install the shared `psychai` core library (no `PsychAI Scientist` required)
pip install -e ../psychai
python run_psychai_ra.py
# Opens http://127.0.0.1:8769/?profile=psychai_ra
```

On Windows, simply double-click `PsychAI_RA.exe` (native desktop launcher, opens in app-window mode) or `Start_PsychAI_RA.bat`.

## Large Language Model (LLM / MLLM) Installation & Setup

Open `⚙ Settings` → `1. Model Connection Pool` to configure one or more LLM backends, then assign roles in `2. Task Role Assignment`:

1. Local Free Offline Models via Ollama (Recommended for IRB / Privacy):
   - Download and install Ollama from https://ollama.com/download (Windows / macOS / Linux).
   - Pull a model for your hardware:
     ```bash
     ollama pull qwen2.5:7b      # 8 GB VRAM / 16 GB RAM
     ollama pull qwen2.5:14b     # 12–16 GB VRAM
     ollama pull qwen2.5vl:7b    # Multimodal vision-language model
     ```
   - Enable the local Ollama endpoint (`http://127.0.0.1:11434/v1`) in `⚙ Settings` → `1. Model Connection Pool` and click `Test Connection`.
2. Cloud API Keys:
   - Supports OpenAI, Google Gemini, Anthropic Claude, DeepSeek, Alibaba DashScope (Qwen), Moonshot Kimi, Zhipu GLM, Volcengine Doubao, SiliconFlow, MiniMax, ModelScope, and any OpenAI-compatible API.
   - Paste your key in `⚙ Settings` → `1. Model Connection Pool`. Keys are stored locally only in `config/secrets.env`.
3. Subscription CLI Agents & Remote Lab GPU (SSH / vLLM):
   - Supports Claude Code (`claude`), Codex CLI (`codex`), Antigravity CLI (`agy`), Qwen Code (`qwen`), Kimi CLI (`kimi`), or SSH-tunneled lab servers (`ssh -N -L 11434:127.0.0.1:11434 user@gpu-server`).

## Customizing or Composing Other Tools

Edit [`profile.json`](./profile.json) to compose any subset of `PsychAI Scientist`'s registered stage modules (`literature_hypotheses`, `experiment_design`, `data_collection`, `data_analysis`, `manuscript_writing`) in any order with custom step numbers and labels.

## Third-Party Licenses & Compliance Notice

This project integrates, wraps, or adapts workflows and libraries from the open-source research community—including **ASReview** (Apache-2.0), **OpenScientist** (Apache-2.0), **BabelDOC** (AGPL-3.0), **PaperPush** (GPL-3.0), **IS2AI Thermal Landmarks** (MIT), **MediaPipe** (Apache-2.0), **PyMuPDF** (AGPL-3.0), **openSMILE** (MIT wrapper; underlying binary is **non-commercial academic research only** unless separately licensed from audEERING GmbH), and public benchmark datasets (**CREMA-D** ODbL v1.0, **BIDMC** ODC-By v1.0, **NeuroKit2** MIT, **GoEmotions** Apache-2.0, **KTH / UCI EEG** Open Research).

- All adapted/modified Apache-2.0, MIT, BSD, GPL-3.0, and AGPL-3.0 components are FSF-compatible with this repository's license, retain their original upstream copyright notices, and clearly document our modifications.
- Public datasets retain their own original licenses and are **not** covered by this repository's software license.
- See [`THIRD_PARTY_NOTICES.md`](./THIRD_PARTY_NOTICES.md) for the complete license matrix, modification disclosures, and non-endorsement notice.

## License & Citation

This project is licensed under the GNU Affero General Public License v3.0 (AGPL-3.0) — see [`LICENSE`](./LICENSE) for full terms.

If you use PsychAI RA in your research, software, or publications, please cite the following papers (also available via GitHub's "Cite this repository" button / [`CITATION.cff`](./CITATION.cff)):

1. Liu, I. (2026). PsychAI: An open-source data science toolkit for psychology researchers. *PsyArXiv*. https://doi.org/10.31234/sftna
2. Liu, I., Zhong, Q., Lin, L., Qiu, T., Lu, B., Kao, M.-H., & Ni, S. (2026). Addressing the psychological small-sample problem with multimodal large language models: Evidence from moral emotion recognition studies. *PsyArXiv*. https://doi.org/10.31234/wzffu_v1

```bibtex
@article{liu2026psychai_toolkit,
  author  = {Liu, Ivan},
  title   = {PsychAI: An Open-Source Data Science Toolkit for Psychology Researchers},
  journal = {PsyArXiv},
  year    = {2026},
  doi     = {10.31234/sftna},
  url     = {https://doi.org/10.31234/sftna}
}

@article{liu2026psychai_mllm,
  author  = {Liu, Ivan and Zhong, Qi and Lin, Lufeng and Qiu, Tong and Lu, Bin and Kao, Ming-Hung and Ni, Shiguang},
  title   = {Addressing the Psychological Small-Sample Problem with Multimodal Large Language Models: Evidence from Moral Emotion Recognition Studies},
  journal = {PsyArXiv},
  year    = {2026},
  doi     = {10.31234/wzffu_v1},
  url     = {https://doi.org/10.31234/wzffu_v1}
}
```

## AI Assistance & Authorship Disclosure

In accordance with open-science transparency standards, we clearly disclose the respective roles of the human author and AI tools in developing and operating this repository:

- Human Author Leadership (Prof. Shiqun Liu / Ivan Liu): Conceived the research vision, psychological and psychometric methodology, Library-First decoupled architecture, 5-stage empirical and PRISMA systematic review workflows, methodological guardrails, and privacy governance design; directed all feature iterations, conducted domain-level scientific auditing, and assumes full responsibility for the software and all scientific claims.
- Role of AI Coding Assistants (Development Time): Under continuous human architectural direction and review, AI coding agents (e.g., Antigravity/Gemini, Claude Code, Codex) assisted with implementation scaffolding, frontend UI components, trilingual (EN / zh-TW / zh-CN) localization, automated verification scripts, and documentation drafting. Every AI-assisted contribution was audited, executed against deterministic tests, and iteratively corrected by the human author prior to inclusion.
- Strict Runtime Boundaries of AI: All statistical tests, psychometrics, multimodal feature extraction, machine learning models, and figures are computed deterministically by the underlying Python library (`psychai`); LLMs never fabricate empirical numbers or statistical outputs. At runtime, LLMs operate strictly under human-in-the-loop checkpoints for literature assistance, whitelisted toolbox orchestration, manuscript drafting support, or optional blinded comparison.
