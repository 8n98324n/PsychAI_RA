<div align="right"><sub>版本：v0.2.1 · 最後更新：2026-12-29</sub></div>

<div align="center">

# PsychAI Research Assistant（PsychAI RA）

模組化數據收集與數據分析工作台（直接組合自 `psychai.workbench`）

[English](./README.md) | 繁體中文 | [简体中文](./README.zh-CN.md)

</div>

---

PsychAI RA 是一套獨立運作、專注於「數據收集」與「數據分析」的兩步驟科研助理工作台，直接透過 `import` 載入共用核心與前端元件庫 [`psychai.workbench`](https://github.com/8n98324n/psychai)，達成零程式碼複製且無須安裝 `PsychAI Scientist`。本專案由北京師範大學灣區應用心理學院人工智能與積極心理課題組劉世群老師（[個人網頁](https://basaps.bnu.edu.cn/szdw/zrjs/fg/ae50d47a263f4df38ab9fb3bac33f336.htm)）製作。主要提供：

| PsychAI RA 步驟 | 共用模組鍵名 | 對應共用元件（`psychai.workbench`） |
| :--- | :--- | :--- |
| 步驟 1 — 數據收集 | `data_collection` | 數據收集模組（`renderStage3` + `/api/stage3/*`） |
| 步驟 2 — 數據分析與可視化 | `data_analysis` | 數據分析模組（`renderStage4` + `/api/stage4/*`） |

`PsychAI RA` 與 `PsychAI Scientist` 為完全平級的兩個獨立應用，共同 `import PsychAIWorkbenchApp` 與共用 UI 元件庫，但各自擁有專屬介面外殼（`ui/index.html`、`ui/psychai_ra.css`）與 `profile.json`。

## 快速啟動

```bash
# 僅需安裝共用核心 `psychai`（不必安裝 PsychAI Scientist）
pip install -e ../psychai
python run_psychai_ra.py
# 自動開啟 http://127.0.0.1:8769/?profile=psychai_ra
```

在 Windows 上可直接雙擊 `PsychAI_RA.exe`（原生桌面啟動器，以獨立應用程式視窗開啟）或 `Start_PsychAI_RA.bat`。

## 實戰教學範例與三語線上書（GitHub Book）

想一步步學習如何使用 **PsychAI Research Assistant** 完整復現一篇多模態大語言模型心理學實證論文（涵蓋心理測量、傳統統計、效度防線、機器學習與大模型共 18 項分析，以及 6 張跨 CSV 300-DPI 論文出版級組合圖）？

- **三語線上電子書（GitHub Pages）**：
  - **繁體中文**：[第四篇 · 教學範例 2（安裝匯入與 18 項核心分析）](https://8n98324n.github.io/tutorials/zh-TW/t2_overview/) · [論文實證圖表復現（Paper Fig 6–9 與 Supp S1/S3）](https://8n98324n.github.io/tutorials/zh-TW/t2_figures/)
  - **简体中文**：[第四篇 · 教学范例 2（安装导入与 18 项核心分析）](https://8n98324n.github.io/tutorials/zh/t2_overview/) · [论文实证图表复现](https://8n98324n.github.io/tutorials/zh/t2_figures/)
  - **English**：[Part IV · Tutorial 2 Overview & 18 Analyses](https://8n98324n.github.io/tutorials/t2_overview/) · [Publication Figures (Paper Fig 6–9 & Supp S1/S3)](https://8n98324n.github.io/tutorials/t2_figures/)
- **脫敏資料包與一鍵匯入腳本**：[8n98324n/tutorials · `tutorial_2/`](https://github.com/8n98324n/tutorials/tree/main/tutorial_2)
  - 下載 `tutorial_2/` 後，執行 `import_into_psychai.bat`（Windows）或 `python import_into_psychai.py`（macOS / Linux / WSL），即可將完整專案（`tutorial_2_psych_ssl`，含 32 個 CSV、18 張分析卡片與 6 張論文實證圖）一鍵匯入本機 PsychAI Research Assistant。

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

## 第三方開源授權與版權宣告

本專案整合、封裝或改寫參考了多項開源科研專案與工具函式庫，包含 **ASReview**（Apache-2.0）、**OpenScientist**（Apache-2.0）、**BabelDOC**（AGPL-3.0）、**PaperPush**（GPL-3.0）、**IS2AI 紅外熱成像地標**（MIT）、**MediaPipe**（Apache-2.0）、**PyMuPDF**（AGPL-3.0）、**openSMILE**（Python 封裝為 MIT，惟底層引擎限**非商業學術研究免費使用**，商業用途需另向 audEERING GmbH 取得授權），以及公開教學資料集（**CREMA-D** ODbL v1.0、**BIDMC** ODC-By v1.0、**NeuroKit2** MIT、**GoEmotions** Apache-2.0、**KTH／UCI EEG** 學術研究授權）。

- 所有改寫或整合自 Apache-2.0、MIT、BSD、GPL-3.0 與 AGPL-3.0 專案之模組均與本倉庫授權條款完全相容，並依法保留原作者版權聲明與修改說明（不代表原作者或機構之背書）。
- 公開資料集一律保留其原始授權條款，**不適用**本倉庫的程式碼開源協議，僅供學術研究與教學示範。
- 完整第三方開源軟體、預訓練模型與資料集授權清冊請見 [`THIRD_PARTY_NOTICES.md`](./THIRD_PARTY_NOTICES.md)。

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

## AI 輔助開發與作者貢獻說明

本專案秉持開放科學與學術透明原則，明確揭露人類作者與人工智慧（AI）在研發與運行中的分工：

- 人類作者核心主導（劉世群 / Ivan Liu）：提出全部研究構想、心理學與心理測量方法學規範、函式庫優先（Library-First） 解耦架構、五階段實證與 PRISMA 系統性綜述流程設計、防資料洩漏與隱私氣隙治理機制、全部互動需求與功能驗收，並對所有運算結果、統計報表與學術表述承擔最終責任。
- AI 程式助手的角色（開發期）：在人類作者的架構指令與逐項審查下，AI 程式代理（如 Antigravity/Gemini、Claude Code、Codex 等）參與了程式碼骨架實作、前端介面元件編寫、三語（英／繁／簡）在地化翻譯、自動化驗證腳本與文件草擬；所有由 AI 生成的程式碼皆經人工審閱、本機確定性腳本驗證與反覆實測除錯後方才合入倉庫。
- AI 在系統運行期的嚴格邊界：所有統計檢定、心理測量、多模態特徵萃取、機器學習與圖表面板皆由底層確定性 Python 函式庫（`psychai`）實算產出，嚴禁大語言模型編造任何數據或統計量；大語言模型僅在使用者明確授權的步驟中擔任受控的文獻輔助、工具箱白名單調度、文本潤飾或可選獨立對照評委角色（人機協同，Human-in-the-Loop）。
