<div align="center">

# PsychAI RA

**模組化實驗設計與數據收集工作台（直接組合自 PsychAI Scientist）**

[English](./README.md) | **繁體中文** | [简体中文](./README.zh-CN.md)

</div>

---

**PsychAI RA** 是一套專注於「實驗設計」與「數據收集」的兩步驟科研輔助工具，透過 `PsychAIStageRegistry` 模組註冊表直接複用 [`PsychAI Scientist`](../psychai_scientist) 的原始模組，達成**零程式碼複製**：

| PsychAI RA 步驟 | 共用模組鍵名 | 對應 PsychAI Scientist 模組 |
| :--- | :--- | :--- |
| **步驟 1 — 實驗設計** | `experiment_design` | 原階段 2（`renderStage2` + `/api/stage2/*`） |
| **步驟 2 — 數據收集** | `data_collection` | 原階段 3（`renderStage3` + `/api/stage3/*`） |

所有功能、模型連線與後續更新皆與 `PsychAI Scientist` 單一來源同步，僅於介面層自動將標籤重映射為 **步驟 1 / 步驟 2**。

## 快速啟動

```bash
# 確認同層已放置 psychai_scientist 與 psychai 倉庫
python run_psychai_ra.py
# 自動開啟 http://127.0.0.1:8769/?profile=psychai_ra
```

在 Windows 上可直接雙擊 **`PsychAI_RA.exe`**（原生桌面啟動器，以獨立應用程式視窗開啟）或 `Start_PsychAI_RA.bat`。

## 自由組合其他工具

只需修改 [`profile.json`](./profile.json)，即可任意挑選並重新編號 `PsychAI Scientist` 的五大獨立階段模組（`literature_hypotheses`、`experiment_design`、`data_collection`、`data_analysis`、`manuscript_writing`），快速組裝成其他專屬工具。

## 授權條款與引用方式

本專案採用 **GNU Affero General Public License v3.0（AGPL-3.0）** 授權，詳見 [`LICENSE`](./LICENSE) 與 [`CITATION.cff`](./CITATION.cff)。
