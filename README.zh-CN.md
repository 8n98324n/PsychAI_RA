<div align="right"><sub>版本：v0.2.1 · 最后更新：2026-12-29</sub></div>

<div align="center">

# PsychAI Research Assistant（PsychAI RA）

模块化数据收集与数据分析工作台（直接组合自 `psychai.workbench`）

[English](./README.md) | [繁體中文](./README.zh-TW.md) | 简体中文

</div>

---

PsychAI RA 是一套独立运行、专注于“数据收集”与“数据分析”的两步骤科研助理工作台，直接通过 `import` 引入共用核心与前端组件库 [`psychai.workbench`](https://github.com/8n98324n/psychai)，实现零代码复制且无须安装 `PsychAI Scientist`。本项目由北京师范大学湾区应用心理学院人工智能与积极心理课题组刘世群老师（[个人网页](https://basaps.bnu.edu.cn/szdw/zrjs/fg/ae50d47a263f4df38ab9fb3bac33f336.htm)）制作。主要提供：

| PsychAI RA 步骤 | 共用模块键名 | 对应共用组件（`psychai.workbench`） |
| :--- | :--- | :--- |
| 步骤 1 — 数据收集 | `data_collection` | 数据收集模块（`renderStage3` + `/api/stage3/*`） |
| 步骤 2 — 数据分析与可视化 | `data_analysis` | 数据分析模块（`renderStage4` + `/api/stage4/*`） |

`PsychAI RA` 与 `PsychAI Scientist` 为完全平级的两个独立应用，共同 `import PsychAIWorkbenchApp` 与共用 UI 组件库，但各自拥有专属界面外壳（`ui/index.html`、`ui/psychai_ra.css`）与 `profile.json`。

## 快速启动

```bash
# 仅需安装共用核心 `psychai`（不必安装 PsychAI Scientist）
pip install -e ../psychai
python run_psychai_ra.py
# 自动打开 http://127.0.0.1:8769/?profile=psychai_ra
```

在 Windows 上可直接双击 `PsychAI_RA.exe`（原生桌面启动器，以独立应用窗口打开）或 `Start_PsychAI_RA.bat`。

## 实战教学范例与三语在线书（GitHub Book）

想一步步学习如何使用 **PsychAI Research Assistant** 完整复现一篇多模态大语言模型心理学实证论文（涵盖心理测量、传统统计、效度防线、机器学习与大模型共 18 项分析，以及 6 张跨 CSV 300-DPI 论文出版级组合图）？

- **三语在线电子书（GitHub Pages）**：
  - **简体中文**：[第四篇 · 教学范例 2（安装导入与 18 项核心分析）](https://8n98324n.github.io/tutorials/zh/t2_overview/) · [论文实证图表复现（Paper Fig 6–9 与 Supp S1/S3）](https://8n98324n.github.io/tutorials/zh/t2_figures/)
  - **繁體中文**：[第四篇 · 教學範例 2（安裝匯入與 18 項核心分析）](https://8n98324n.github.io/tutorials/zh-TW/t2_overview/) · [論文實證圖表復現](https://8n98324n.github.io/tutorials/zh-TW/t2_figures/)
  - **English**：[Part IV · Tutorial 2 Overview & 18 Analyses](https://8n98324n.github.io/tutorials/t2_overview/) · [Publication Figures (Paper Fig 6–9 & Supp S1/S3)](https://8n98324n.github.io/tutorials/t2_figures/)
- **脱敏数据包与一键导入脚本**：[8n98324n/tutorials · `tutorial_2/`](https://github.com/8n98324n/tutorials/tree/main/tutorial_2)
  - 下载 `tutorial_2/` 后，运行 `import_into_psychai.bat`（Windows）或 `python import_into_psychai.py`（macOS / Linux / WSL），即可将完整项目（`tutorial_2_psych_ssl`，含 32 个 CSV、18 张分析卡片与 6 张论文实证图）一键导入本地 PsychAI Research Assistant。

## 大语言模型（LLM / MLLM）安装与连接配置

启动后点击右上角 `⚙ 设置` → `1. 模型连接池` 添加任一大模型，再在 `2. 任务角色指派` 指定任务模型即可使用：

1. 本地免费离线模型 Ollama（IRB 隐私与零费用首选）：
   - 前往 https://ollama.com/download 下载并安装 Ollama（支持 Windows / macOS / Linux）。
   - 在终端按硬件配置拉取模型：
     ```bash
     ollama pull qwen2.5:7b      # 8 GB 显存 / 16 GB 内存
     ollama pull qwen2.5:14b     # 12–16 GB 显存
     ollama pull qwen2.5vl:7b    # 多模态视觉语言模型
     ```
   - 在 `⚙ 设置` → `1. 模型连接池` 启用本地 Ollama（`http://127.0.0.1:11434/v1`）并点击“测试连接”。
2. 云端 API Key：
   - 内置支持 DeepSeek、阿里云百炼（Qwen）、Kimi、智谱 GLM、豆包、硅基流动、MiniMax、魔搭、OpenAI、Google Gemini、Anthropic Claude 及任何 OpenAI 兼容 API。
   - 在 `⚙ 设置` → `1. 模型连接池` 填入 API Key，密钥仅存于本地 `config/secrets.env`。
3. 订阅制 CLI 代理与远程实验室 GPU（SSH / vLLM）：
   - 支持 Claude Code（`claude`）、Codex CLI（`codex`）、Antigravity CLI（`agy`）、Qwen Code（`qwen`）、Kimi CLI（`kimi`），或通过 SSH 隧道连接实验室服务器（`ssh -N -L 11434:127.0.0.1:11434 user@gpu-server`）。

## 自由组合其他工具

只需修改 [`profile.json`](./profile.json)，即可任意挑选并重新编号 `PsychAI Scientist` 的五大独立阶段模块（`literature_hypotheses`、`experiment_design`、`data_collection`、`data_analysis`、`manuscript_writing`），快速组装成其他专属工具。

## 开源许可与引用方式

本项目采用 GNU Affero General Public License v3.0（AGPL-3.0） 开源许可，完整条款请参阅 [`LICENSE`](./LICENSE)。

若您在研究、软件或学术论文中使用 PsychAI RA，请引用以下文献（也可直接点击 GitHub 右侧的 “Cite this repository” 或参考 [`CITATION.cff`](./CITATION.cff)）：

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

## AI 辅助开发与作者贡献说明

本项目秉持开放科学与学术透明原则，明确披露人类作者与人工智能（AI）在研发与运行中的分工：

- 人类作者核心主导（刘世群 / Ivan Liu）：提出全部研究构想、心理学与心理测量方法学规范、函数库优先（Library-First） 解耦架构、五阶段实证与 PRISMA 系统综述流程设计、防数据泄漏与隐私气隙治理机制、全部交互需求与功能验收，并对所有计算结果、统计报表与学术表述承担最终责任。
- AI 编程助手的角色（开发期）：在人类作者的架构指令与逐项审查下，AI 编程代理（如 Antigravity/Gemini、Claude Code、Codex 等）参与了代码骨架实现、前端界面组件编写、三语（英／繁／简）本地化翻译、自动化验证脚本与文档草拟；所有由 AI 生成的代码均经人工审阅、本地确定性脚本验证与反复实测纠错后方才合入仓库。
- AI 在系统运行期的严格边界：所有统计检验、心理测量、多模态特征提取、机器学习与图表面板均由底层确定性 Python 库（`psychai`）实算产生，严禁大语言模型编造任何数据或统计量；大语言模型仅在用户明确授权的步骤中担任受控的文献辅助、工具箱白名单调度、文本润色或可选独立对照评委角色（人机协同，Human-in-the-Loop）。

---

## 第三方开源授权与版权宣告

本项目整合、封装或改写参考了多项开源科研项目与工具函数库，包括 **ASReview**（Apache-2.0）、**OpenScientist**（Apache-2.0）、**BabelDOC**（AGPL-3.0）、**PaperPush**（GPL-3.0）、**IS2AI 红外热成像地标**（MIT）、**MediaPipe**（Apache-2.0）、**PyMuPDF**（AGPL-3.0）、**openSMILE**（Python 封装为 MIT，但底层引擎仅限**非商业学术研究免费使用**，商业用途需另向 audEERING GmbH 获取授权），以及公开教学数据集（**CREMA-D** ODbL v1.0、**BIDMC** ODC-By v1.0、**NeuroKit2** MIT、**GoEmotions** Apache-2.0、**KTH / UCI EEG** 学术研究授权）。

- 所有改写或整合自 Apache-2.0、MIT、BSD、GPL-3.0 与 AGPL-3.0 项目的模块均与本仓库授权条款完全兼容，并依法保留原作者版权声明与修改说明（不代表原作者或机构的背书）。
- 公开数据集一律保留其原始授权条款，**不适用**本仓库的代码开源协议，仅供学术研究与教学示范。
- 完整第三方开源软件、预训练模型与数据集授权清册请见 [`THIRD_PARTY_NOTICES.md`](./THIRD_PARTY_NOTICES.md)。
