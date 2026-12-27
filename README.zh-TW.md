<div align="right"><sub>版本：<b>v0.2.0</b> · 最後更新：<b>2026-12-27</b></sub></div>

<div align="center">

# PsychAI RA

模組化實驗設計與數據收集工作台（直接組合自 PsychAI Scientist）

[English](./README.md) | 繁體中文 | [简体中文](./README.zh-CN.md)

</div>

---

PsychAI RA 是一套獨立運作、專注於「實驗設計」與「數據收集」的兩步驟科研助理工作台，直接透過 `import` 載入共用核心與前端元件庫 [`psychai.workbench`](https://github.com/8n98324n/psychai)，達成零程式碼複製且無須安裝 `PsychAI Scientist`。本專案由北京師範大學灣區應用心理學院人工智能與積極心理課題組劉世群老師（[個人網頁](https://basaps.bnu.edu.cn/szdw/zrjs/fg/ae50d47a263f4df38ab9fb3bac33f336.htm)）製作。主要提供：

| PsychAI RA 步驟 | 共用模組鍵名 | 對應共用元件（`psychai.workbench`） |
| :--- | :--- | :--- |
| 步驟 1 — 實驗設計 | `experiment_design` | 實驗設計模組（`renderStage2` + `/api/stage2/*`） |
| 步驟 2 — 數據收集 | `data_collection` | 數據收集模組（`renderStage3` + `/api/stage3/*`） |

`PsychAI RA` 與 `PsychAI Scientist` 為完全平級的兩個獨立應用，共同 `import PsychAIWorkbenchApp` 與共用 UI 元件庫，但各自擁有專屬介面外殼（`ui/index.html`、`ui/psychai_ra.css`）與 `profile.json`。

## 快速啟動

```bash
# 僅需安裝共用核心 `psychai`（不必安裝 PsychAI Scientist）
pip install -e ../psychai
python run_psychai_ra.py
# 自動開啟 http://127.0.0.1:8769/?profile=psychai_ra
```

在 Windows 上可直接雙擊 `PsychAI_RA.exe`（原生桌面啟動器，以獨立應用程式視窗開啟）或 `Start_PsychAI_RA.bat`。

## 大語言模型（LLM / MLLM）安裝與連線設定

啟動後點擊右上角 `⚙ 設定` → `1. 模型連線池` 新增任一大模型，再於 `2. 任務角色指派` 指定任務模型即可使用：

1. 本機免費離線模型 Ollama（IRB 隱私與零費用首選）：
   - 前往 https://ollama.com/download 下載並安裝 Ollama（支援 Windows / macOS / Linux）。
   - 於終端機依硬體規格下載模型：
     ```bash
     ollama pull qwen2.5:7b      # 8 GB 顯存 / 16 GB 記憶體
     ollama pull qwen2.5:14b     # 12–16 GB 顯存
     ollama pull qwen2.5vl:7b    # 多模態視覺語言模型
     ```
   - 在 `⚙ 設定` → `1. 模型連線池` 啟用本機 Ollama（`http://127.0.0.1:11434/v1`）並點擊「測試連線」。
2. 雲端 API Key：
   - 內建支援 OpenAI、Google Gemini、Anthropic Claude、DeepSeek、阿里雲百煉（Qwen）、Kimi、智譜 GLM、豆包、硅基流動、MiniMax、魔搭及任何 OpenAI 相容 API。
   - 於 `⚙ 設定` → `1. 模型連線池` 填入 API Key，金鑰僅存於本機 `config/secrets.env`。
3. 訂閱制 CLI 代理與遠端實驗室 GPU（SSH / vLLM）：
   - 支援 Claude Code（`claude`）、Codex CLI（`codex`）、Antigravity CLI（`agy`）、Qwen Code（`qwen`）、Kimi CLI（`kimi`），或以 SSH 隧道連線實驗室伺服器（`ssh -N -L 11434:127.0.0.1:11434 user@gpu-server`）。

## 自由組合其他工具

只需修改 [`profile.json`](./profile.json)，即可任意挑選並重新編號 `PsychAI Scientist` 的五大獨立階段模組（`literature_hypotheses`、`experiment_design`、`data_collection`、`data_analysis`、`manuscript_writing`），快速組裝成其他專屬工具。

## 授權條款與引用方式

本專案採用 GNU Affero General Public License v3.0（AGPL-3.0） 開源授權，完整條款請參閱 [`LICENSE`](./LICENSE)。

若您在研究、軟體或學術論文中使用 PsychAI RA，請引用以下文獻（亦可點擊 GitHub 右側的 「Cite this repository」 或參考 [`CITATION.cff`](./CITATION.cff)）：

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
