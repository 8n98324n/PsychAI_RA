<div align="center">

# PsychAI RA

**模块化实验设计与数据收集工作台（直接组合自 PsychAI Scientist）**

[English](./README.md) | [繁體中文](./README.zh-TW.md) | **简体中文**

</div>

---

**PsychAI RA** 是一套专注于“实验设计”与“数据收集”的两步骤科研辅助工具，通过 `PsychAIStageRegistry` 模块注册表直接复用 [`PsychAI Scientist`](../psychai_scientist) 的原始模块，实现**零代码复制**：

| PsychAI RA 步骤 | 共用模块键名 | 对应 PsychAI Scientist 模块 |
| :--- | :--- | :--- |
| **步骤 1 — 实验设计** | `experiment_design` | 原阶段 2（`renderStage2` + `/api/stage2/*`） |
| **步骤 2 — 数据收集** | `data_collection` | 原阶段 3（`renderStage3` + `/api/stage3/*`） |

所有功能、模型连接与后续更新均与 `PsychAI Scientist` 单一来源同步，仅在界面层自动将标签重映射为 **步骤 1 / 步骤 2**。

## 快速启动

```bash
# 确认同层已放置 psychai_scientist 与 psychai 仓库
python run_psychai_ra.py
# 自动打开 http://127.0.0.1:8769/?profile=psychai_ra
```

在 Windows 上可直接双击 **`PsychAI_RA.exe`**（原生桌面启动器，以独立应用窗口打开）或 `Start_PsychAI_RA.bat`。

## 自由组合其他工具

只需修改 [`profile.json`](./profile.json)，即可任意挑选并重新编号 `PsychAI Scientist` 的五大独立阶段模块（`literature_hypotheses`、`experiment_design`、`data_collection`、`data_analysis`、`manuscript_writing`），快速组装成其他专属工具。

## 开源许可与引用方式

本项目采用 **GNU Affero General Public License v3.0（AGPL-3.0）** 许可，详见 [`LICENSE`](./LICENSE) 与 [`CITATION.cff`](./CITATION.cff)。
