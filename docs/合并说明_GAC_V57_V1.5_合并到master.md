# GAC_V57 V1.5 合并到 master — 合并说明

## 1. 合并概述

| 项 | 值 |
|---|---|
| 源分支 | `GAC_V57`（提交 `9b9e3dc` feature: 广汽C57 v1.5版本需求） |
| 目标分支 | `master`（`72d0066` 新增蔚来产品） |
| 合并基线 | `5f25162fa73`（GAC_V57 的 merge-base，正好等于其父提交） |
| 合并结果分支 | `merge/GAC_V57_v1.5`（合并提交 `9aa7379`） |
| 需求文档 | `docs/广汽V57_12V-FCT测试_V1.5_20261120.xlsx` |

GAC_V57 相对基线仅 1 个提交；本次将其合入后续已有大量其它变更的 master。

### V1.5 需求变更（变更记录页）
1. 休眠及唤醒测试中，17-1 不可以帮电唤醒（帮电电压 13.5V→13.4V）、17-2 可以帮电唤醒、18 硬线唤醒的测试方法、供电电压阈值、帮电唤醒电压阈值调整；
2. 休眠及唤醒测试中每个测试项增加 `LBMS_CellTotVolt` 内总压值判断；
3. 模组温度采集测试增加温差测试验证。

> 注：本提交除上述需求外，还夹带了若干未写入变更记录的改动（均衡轮询、条码规则、`GetSleep2` 采样、`MOSSleepKeep` 等），这些是本说明第 3、4 节关注重点。

---

## 2. 变更影响范围分类

GAC_V57 运行配置为 `jiesuo = "T09_M"`（来自 `测试协议/V57.json`）+ `REPORT = "GAC_V57"`（运行期设置）。`T75.json`、`V57.json`、`T09_M.json` 的 `jiesuo` 也都是 `T09_M`。

### A. 仅 `REPORT == "GAC_V57"`（只影响 GAC_V57）
- `DetectionProcess/LT/ModuleTemperature.cs`：新增「温差测试」。
- `DetectionProcess/LT/WakeSourceTest.cs`：`AddAfterWakeNzTest`、`OopenAcqCircuit`/`CloseAcqCircuit`、各唤醒项电压台阶（`SetN8331(8/13/13.6)`、`Sleep(9000)` 等）——实现内总压判断。
- `Common/CommonMethod.cs`：`GetSleep1CurrentFromPower` 的 1s 采样仅在 `REPORT=="GAC_V57"` 时启用，其它产品保持原逻辑。

### B. 仅 `jiesuo == "T09_M"`（影响**所有** T09_M 产品：T09_M / T75 / V57 / GAC_V57，非仅 GAC_V57）
- `DetectionProcess/LT/BalancedTest.cs`：均衡关闭后通道电流改为 60 次轮询取样。
- `DetectionProcess/LT/LBMSWrite.cs`：条码 `Substring` 规则改为 `11+7+2`；`REPORT` 判定增加 `GAC_V57`。
- `DetectionProcess/LT/LBMSWriteBefor.cs`：新增 `REPORT=="GAC_V57"` 条码分支；注释掉 `Reset()/StartSendAwaken()/Unlock()`；新增 `Thread.Sleep(3000)`。
- `DetectionProcess/LT/WakeSourceTest.cs`：主流程（电流/CAN 唤醒顺序对调、`GetWakeSource` 参数 4/5/2、`Sleep(50→1000)`、去掉 `SetN8331(12.8)`、二级休眠 17-1/17-2/18 阈值调整等）。
- `Common/UDS/PlayUDSHelper.cs`：`GetYRGQ(int level)` 的 `else` 分支 `i<23 → i<22`（level=5 使用；调用点 `LBMSWrite` 在 T09_M 分支内，用于「BMS条码」`s6` 回读，与 `LBMSWrite` 条码 `11+7+2=20` 字符配套）。
- `FCT/Dialog/ParSettingDialog.xaml.cs`、`FCT/MainWindow.xaml.cs`：仅从 T09_M 检测项列表删除 `MOSSleepKeep`。

### C. 未加守卫（越出 T09_M/GAC_V57 范围）
| 变更 | 实际影响 | 处理决定 |
|---|---|---|
| `Common/CommonMethod.cs` `GetSleep2CurrentFromPower` 采样窗口 `GetCResult(0.1)/(0.001) → (1)` | 所有执行「二级休眠电流」的产品（含 LT 各 jiesuo 与 **SERES**） | **暂不加守卫；记录，实际影响待观察** |
| `DetectionProcess/LT/MOSSleepKeep.cs`（`13.2→13.6`、新增 `WakeOrSleep(false)`、删除第二处 `SetN8331(13.2)`） | `MOSSleepKeep` 流程的产品：SERES_V32、ChangAn_C390、AVATR_E15、WL_F710S、DF_DH1、QR_C1068 | **作废并还原为 master 版本**（master 后续未改动该文件；GAC_V57 已把 MOSSleepKeep 从 T09_M 流程移除，还原对本产品无影响） |

> 其余未守卫项说明：`Common/UDS/ZCData.cs` 的 `NZDY` 虽未加守卫，但**唯一调用方** `AddAfterWakeNzTest` 仅 `REPORT=="GAC_V57"` 时执行，实际仅影响 GAC_V57。`CommonMethod`/`WakeSourceTest` 其余差异为空白或 `LogHelper.Debug` 增补，无功能影响。

---

## 3. 未加 GAC_V57 守卫、影响所有 `jiesuo=="T09_M"` 的变更项（随合并生效）

以下项未按 `REPORT=="GAC_V57"` 收窄，合并后对 T09_M / T75 / V57 / GAC_V57 一并生效，需在跑测时对 T75/V57 一并验证：

1. `BalancedTest` 均衡关闭后通道电流轮询取样；
2. `LBMSWrite` 条码 `Substring(0,11)+Substring(12,7)+Substring(20,2)` 规则；
3. `LBMSWrite` 经 `GetYRGQ(5)` 解析的「BMS条码」长度（21→20 字符）；
4. `LBMSWriteBefor` 注释 `Reset()/StartSendAwaken()/Unlock()` 及新增 `Thread.Sleep(3000)`；
5. `WakeSourceTest` 唤醒顺序、`GetWakeSource` 参数、二级休眠电压阈值、`Sleep` 时长等；
6. FCT 检测项列表删除 `MOSSleepKeep`；
7. `PlayUDSHelper.GetYRGQ` else 分支解析长度。

---

## 4. 冲突解决记录

| 文件 | 冲突原因 | 解决 |
|---|---|---|
| `Common/CommonMethod.cs`（`GetWorkCurrentFromPower` 阈值判断） | master 已将 `WL_C1046` 拆为独立 `threshold=25` 分支并从长条件中删除；GAC 仅删行尾空格 | **采用 master 逻辑**（保留独立 `WL_C1046` 分支，长条件不含 `WL_C1046`）；GAC 该行无功能改动 |
| `DetectionProcess/LT/WakeSourceTest.cs`（过压唤醒休眠延时判断） | GAC 把 `"T09-M"` 改为 `"T09_M"`（修正拼写，实际生效）；master 仅调空格仍保留 `"T09-M"` | **采用 GAC 的 `T09_M` 修正**；注意修正后 T09_M 系产品会走 `Sleep(5000)` 分支（原因拼写不匹配落入 `else` 500ms），属行为修正 |

其它 9 个文件自动合并无冲突；其中 `BalancedTest.cs`、`MainWindow.xaml.cs`、`ParSettingDialog.xaml.cs`、`PlayUDSHelper.cs`、`ModuleTemperature.cs` 在 master 侧另有较多改动，已复核拼接位置正确。

---

## 5. 合并后变更文件清单（相对 master）

| 文件 | 说明 |
|---|---|
| `Common/CommonMethod.cs` | GetSleep1/GetSleep2 采样调整 |
| `Common/UDS/PlayUDSHelper.cs` | GetYRGQ else 解析长度 |
| `Common/UDS/ZCData.cs` | NZDY 按配置解析 |
| `DetectionProcess/LT/BalancedTest.cs` | T09_M 均衡轮询 |
| `DetectionProcess/LT/LBMSWrite.cs` | 条码规则 + GAC_V57 判定 |
| `DetectionProcess/LT/LBMSWriteBefor.cs` | GAC_V57 条码分支 + 复位流程调整 |
| `DetectionProcess/LT/ModuleTemperature.cs` | 温差测试(GAC_V57) |
| `DetectionProcess/LT/WakeSourceTest.cs` | V1.5 休眠唤醒调整 |
| `FCT/Dialog/ParSettingDialog.xaml.cs` | T09_M 检测项删除 MOSSleepKeep |
| `FCT/MainWindow.xaml.cs` | 同上 |

> `DetectionProcess/LT/MOSSleepKeep.cs`：**已还原为 master 版本，无净变更。**

---

## 6. 编译验证

- 工具链：Visual Studio 18 Professional / MSBuild 18.12.2，.NET Framework v4.8，`Configuration=Debug`。
- 结果：**编译通过，0 error**；213 个警告均为既有代码风格/未使用变量类警告（CS0219/CS0162/CS0168/CS0169/CS0414/CS0472），非本次合并引入。
- 产物全部生成成功：`AllData.dll`、`Models_C.dll`、`Common.dll`、`DetectionProcess.dll`、`Lib.dll`、`FCT.exe`。
- 备注：本机 DSH 沙箱下 MSBuild 多进程 `/m` 因命名管道受限会静默失败，改用单进程 `/m:1 /nodeReuse:false` 完成构建（与代码无关）。

---

## 7. 后续验证建议

1. `REPORT` 必须精确等于 `"GAC_V57"` 时上述 A 类与 B 类中的 GAC 专属子项才生效；请确认部署环境 `测试协议` 配置的 `REPORT` 值。
2. T75/V57 若仍要与本次合并前保持一致，需与产线确认其条码格式（20 字符）及唤醒时序是否可接受；否则应对 B 类项改用 `REPORT=="GAC_V57"` 收窄。
3. `GetSleep2CurrentFromPower` 的采样窗口变化影响面最广，建议优先在 T75/V57、SERES、DF_DH1、VOYAH 等产品抽测二级休眠电流判定是否稳定。
