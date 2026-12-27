<div align="right"><sub>版本：<b>v0.2.0</b> · 最后更新：<b>2026-12-27</b></sub></div>

<div align="center">

# PsychAI RA

模块化实验设计与数据收集工作台（直接组合自 PsychAI Scientist）

[English](./README.md) | [繁體中文](./README.zh-TW.md) | 简体中文

</div>

---

PsychAI RA 是一套独立运行、专注于“实验设计”与“数据收集”的两步骤科研助理工作台，直接通过 `import` 引入共用核心与前端组件库 [`psychai.workbench`](https://github.com/8n98324n/psychai)，实现零代码复制且无须安装 `PsychAI Scientist`。本项目由北京师范大学湾区应用心理学院人工智能与积极心理课题组刘世群老师（[个人网页](https://basaps.bnu.edu.cn/szdw/zrjs/fg/ae50d47a263f4df38ab9fb3bac33f336.htm)）制作。主要提供：

| PsychAI RA 步骤 | 共用模块键名 | 对应共用组件（`psychai.workbench`） |
| :--- | :--- | :--- |
| 步骤 1 — 实验设计 | `experiment_design` | 实验设计模块（`renderStage2` + `/api/stage2/*`） |
| 步骤 2 — 数据收集 | `data_collection` | 数据收集模块（`renderStage3` + `/api/stage3/*`） |

`PsychAI RA` 与 `PsychAI Scientist` 为完全平级的两个独立应用，共同 `import PsychAIWorkbenchApp` 与共用 UI 组件库，但各自拥有专属界面外壳（`ui/index.html`、`ui/psychai_ra.css`）与 `profile.json`。

## 快速启动

```bash
# 仅需安装共用核心 `psychai`（不必安装 PsychAI Scientist）
pip install -e ../psychai
python run_psychai_ra.py
# 自动打开 http://127.0.0.1:8769/?profile=psychai_ra
```

在 Windows 上可直接双击 `PsychAI_RA.exe`（原生桌面启动器，以独立应用窗口打开）或 `Start_PsychAI_RA.bat`。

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
