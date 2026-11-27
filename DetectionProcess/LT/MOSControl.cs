using AllData;
using Common;
using Common.Can;
using Common.UDS;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionProcess.LT
{
    public class MOSControl : DetectBase
    {
        IEnumerable<TestParameter> _pars;
        public override bool Start(IEnumerable<TestParameter> pars)
        {

            if (ConfigHelper.UdsParameters.jiesuo == "QR_C1068")
            {
                LogHelper.Debug("------MOS控制测试------");
                _pars = pars;
                DateTime start = DateTime.Now;

                //CommonData.Relay.CloseAllRelays();

                CommonMethod.SetN8331(12.8);

                CommonMethod.Unlock();

                if (PlayUDSHelper.MOSControl2510(MOSEnum2510.BUCK断) == false)
                {
                    AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                    throw new Exception("MOS闭合失败");
                }
               

                //CommonData.Relay.SetRelayStatus(1, true, 1);
                //CommonData.Relay.SetRelayStatus(3, true, 1);
                //CommonData.Relay.SetRelayStatus(5, true, 1);
                //CommonData.Relay.SetRelayStatus(6, true, 1);
                //CommonData.Relay.SetRelayStatus(17, true, 1);
                //CommonData.Relay.SetRelayStatus(18, true, 1);

                NewCanHelper.MOSControlVoltageEnable(true, false, false);

                CommonData.Relay.SetRelayCard2(1, true);
                CommonData.Relay.SetRelayCard2(4, true);
                CommonData.Relay.SetRelayCard2(5, true);

                CommonData.N69206H.SetCCMode();

                CommonData.N69206H.SetCCModecur(5);

                //    CommonData.IT6322.Selectindex(1);
                CommonMethod.Sleep(200);
                CommonData.IT6322.SetVol(3);
                CommonMethod.Sleep(50);
                CommonData.IT6322.SetCurr(5);
                CommonMethod.Sleep(50);
                CommonData.IT6322.SetOutput(true);
                CommonData.N69206H.SetOutput(true);


                CommonData.Relay.SetRelayCard1(10, true);
                CommonMethod.Sleep(2000);


                var fOpenChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                var fOpenDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();

                var wz = CommonData.NXI_6400.GetVResult();


                TestResult model = new TestResult();
                model.ChildrenItem = "充电MOS闭合正向 - G极电压";

                model.MeasurementStandard = "比供电电压大10V";
                model.MeasureVal = (fOpenChargeVoltage).ToString("0.000");
                model.QualifiedValue = "供电电压12.8V";
                model.DifferenceVal = $"{fOpenChargeVoltage - 12.8}";
                model.Result = fOpenChargeVoltage - 12.8 > 10;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "放电MOS闭合正向 - G极电压";

                model.MeasurementStandard = "比供电电压大10V";
                model.MeasureVal = (fOpenDisChargeVoltage).ToString("0.000");
                model.QualifiedValue = "供电电压12.8V";
                model.DifferenceVal = $"{fOpenChargeVoltage - 12.8}";
                model.Result = fOpenDisChargeVoltage - 12.8 > 10;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "闭合正向 - P+B+压差";

                model.MeasurementStandard = "0 - 0.01 V";
                model.MeasureVal = wz.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = wz <= 0.01 && wz > 0;

                AddModelAction(model);


                CommonMethod.Unlock();
                if (PlayUDSHelper.MOSControl2510(MOSEnum2510.全断) == false)
                {
                    AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                    throw new Exception("MOS闭合失败");
                }
                CommonMethod.Sleep(2000);
                fOpenChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                fOpenDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();

                wz = CommonData.NXI_6400.GetVResult();

                model = new TestResult();
                model.ChildrenItem = "充电MOS断开正向 - G极电压";

                model.MeasurementStandard = "0-1V";
                model.MeasureVal = fOpenChargeVoltage.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = fOpenChargeVoltage >= 0 && fOpenChargeVoltage <= 1;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "放电MOS断开正向 - G极电压";

                model.MeasurementStandard = "0-1V";
                model.MeasureVal = fOpenDisChargeVoltage.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = fOpenDisChargeVoltage >= 0 && fOpenDisChargeVoltage <= 1;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "断开正向 - P+B+压差";

                model.MeasurementStandard = "2.5 - 3 V";
                model.MeasureVal = wz.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = wz >= 2.5 && wz <= 3;

                AddModelAction(model);


                CommonData.IT6322.SetOutput(false);

                CommonData.Relay.SetRelayCard2(1, false);
                CommonData.Relay.SetRelayCard2(4, false);

                //CommonData.Relay.SetRelayStatus(3, false, 1);
                //CommonData.Relay.SetRelayStatus(5, false, 1);
                //CommonData.Relay.SetRelayStatus(2, true, 1);
                //CommonData.Relay.SetRelayStatus(4, true, 1);
                CommonData.Relay.SetRelayCard2(2, true);
                CommonData.Relay.SetRelayCard2(3, true);

                CommonData.IT6322.SetOutput(true);

                if (PlayUDSHelper.MOSControl2510(MOSEnum2510.BUCK断) == false)
                {
                    AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                    throw new Exception("MOS闭合失败");
                }

                CommonMethod.Sleep(2000);

                fOpenChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                fOpenDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();

                wz = CommonData.NXI_6400.GetVResult();


                model = new TestResult();
                model.ChildrenItem = "充电MOS闭合反向 - G极电压";

                model.MeasurementStandard = "比供电电压大10V";
                model.MeasureVal = (fOpenChargeVoltage).ToString("0.000");
                model.QualifiedValue = "供电电压12.8V";
                model.DifferenceVal = $"{fOpenChargeVoltage - 12.8}";
                model.Result = fOpenChargeVoltage - 12.8 > 10;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "放电MOS闭合反向 - G极电压";

                model.MeasurementStandard = "比供电电压大10V";
                model.MeasureVal = (fOpenDisChargeVoltage).ToString("0.000");
                model.QualifiedValue = "供电电压12.8V";
                model.DifferenceVal = $"{fOpenChargeVoltage - 12.8}";
                model.Result = (fOpenDisChargeVoltage - 12.8) > 10;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "MOS闭合反向 - P+B+压差";

                model.MeasurementStandard = "(-0.01) - 0 V";
                model.MeasureVal = wz.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = wz >= -0.01 && wz < 0;

                AddModelAction(model);


                CommonMethod.Unlock();
                if (PlayUDSHelper.MOSControl2510(MOSEnum2510.全断) == false)
                {
                    AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                    throw new Exception("MOS闭合失败");
                }
                CommonMethod.Sleep(2000);
                fOpenChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                fOpenDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();

                wz = CommonData.NXI_6400.GetVResult();

                model = new TestResult();
                model.ChildrenItem = "充电MOS断开反向 - G极电压";

                model.MeasurementStandard = "0-1V";
                model.MeasureVal = fOpenChargeVoltage.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = fOpenChargeVoltage >= 0 && fOpenChargeVoltage <= 1;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "放电MOS断开反向 - G极电压";

                model.MeasurementStandard = "0-1V";
                model.MeasureVal = fOpenDisChargeVoltage.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = fOpenDisChargeVoltage >= 0 && fOpenDisChargeVoltage <= 1;

                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "MOS断开反向 - P+B+压差";

                model.MeasurementStandard = "-3 - (-2.5) V";
                model.MeasureVal = wz.ToString("0.000");
                model.QualifiedValue = "";

                model.Result = wz <= -2.5 && wz >= -3;

                AddModelAction(model);
                CommonData.Relay.SetRelayCard1(10, false);
                CommonData.Relay.SetRelayCard2(5, false);
                CommonData.Relay.SetRelayCard2(2, false);
                CommonData.Relay.SetRelayCard2(3, false);
                CommonData.IT6322.SetOutput(false); 
                CommonData.N69206H.SetOutput(true);
                //  CommonData.Relay.CloseAllRelays();
                //     PlayUDSHelper.MOSControl(MOSEnum.取消控制);
                CommonData.TestCount++;
                return true;
            }
            else
            {
                CommonMethod.SetN8331(13);
                LogHelper.Debug("------MOS控制测试------");
                _pars = pars;

                DateTime start = DateTime.Now;
                if (ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B")
                {
                    NewCanHelper.WakeOrSleep(false);
                }


                if (ConfigHelper.Cantype)
                {
                    CommonMethod.Unlock();
                    //  CommonMethod.StartSendUnlock();
                }
                //CommonMethod.Unlock();

                // V0.5 岚图 VOYAH：MOS驱动输出测试增加内/外总压、MOS温度判断信号（仅 VOYAH，需守卫）
                bool isVOYAHV05 = ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97";
                (double, double) zcClosedV05 = (0, 0);
                double chgMosTempV05 = 0, disMosTempV05 = 0, nzInstrClosed = 0, wzInstrClosed = 0;
                double chrgStClosedV05 = 0, dischrgStClosedV05 = 0, chrgStOpenV05 = 0, dischrgStOpenV05 = 0;
                bool preC1_1 = false, preC1_2 = false, preC1_9 = false, preC1_11 = false, preC2_1 = false, preC2_24 = false;
                DateTime v05ClosedEnd = DateTime.Now;
                (double, double) zcOpenV05 = (0, 0);
                double nzInstrOpen = 0;
                DateTime v05OpenEnd = DateTime.Now;

                bool snapshotValid = false;
                try
                {
                if (PlayUDSHelper.MOSControl(MOSEnum.闭合) == false)
                {
                    AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                    throw new Exception("MOS闭合失败");
                }
                CommonMethod.Sleep(500);
                var fOpenChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                var fOpenDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();
                if (fOpenChargeVoltage < 23)
                {
                    if (PlayUDSHelper.MOSControl(MOSEnum.闭合) == false)
                    {
                        AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                        throw new Exception("MOS闭合失败");
                    }
                    CommonMethod.Sleep(100);
                    fOpenChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                    fOpenDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();
                }

                // V0.5 岚图 VOYAH：MOS闭合时读取内/外总压（NXI_6400 实测）与 MOS 温度（温度只读报文）（仅 VOYAH，需守卫）
                if (isVOYAHV05)
                {
                    // 切换继电器前，记录本方法会改动的继电器原状态（Card1: 1/2/9/11，Card2: 1/24），读完后恢复
                    bool[] _r1 = CommonData.Relay.ReadAllRelayCard1();
                    bool[] _r2 = CommonData.Relay.ReadAllRelayCard2();
                    if (_r1 == null || _r1.Length < 24 || _r2 == null || _r2.Length < 32) throw new Exception("继电器快照无效");
                    preC1_1 = _r1.Length >= 1 && _r1[0];
                    preC1_2 = _r1.Length >= 2 && _r1[1];
                    preC1_9 = _r1.Length >= 9 && _r1[8];
                    preC1_11 = _r1.Length >= 11 && _r1[10];
                    preC2_1 = _r2.Length >= 1 && _r2[0];
                    preC2_24 = _r2.Length >= 24 && _r2[23];
                    snapshotValid = true;
                    LogHelper.Debug($"[VOYAH][MOSControl] 切换前继电器状态：Card1-1={preC1_1}, Card1-2={preC1_2}, Card1-9={preC1_9}, Card1-11={preC1_11}, Card2-1={preC2_1}, Card2-24={preC2_24}");
                    // 内总仪器：MOS闭合、内总采样ON、外总OFF（同 VoltageTest afe 口径）
                    if (!NewCanHelper.MOSControlVoltageEnable(true, false, true, false, false) && isVOYAHV05) throw new Exception("MOS测量路由切换失败");
                    CommonMethod.Sleep(200);
                    nzInstrClosed = (isVOYAHV05 ? CommonData.NXI_6400.ReadVoltageChecked() : CommonData.NXI_6400.GetVResult());
                    // 外总仪器：MOS闭合、外总采样ON、四线（同 VoltageTest wdy 口径）
                    if (!NewCanHelper.MOSControlVoltageEnable(true, true, true, true, false) && isVOYAHV05) throw new Exception("MOS测量路由切换失败");
                    CommonMethod.Sleep(200);
                    wzInstrClosed = (isVOYAHV05 ? CommonData.NXI_6400.ReadVoltageChecked() : CommonData.NXI_6400.GetVResult());
                    // BCU 报文内外总 + MOS 温度（温度只读报文）+ 闭合态 MOS 状态
                    zcClosedV05 = ZCData.NAndWZDY;
                    chgMosTempV05 = ZCData.ChargeMOSTemperature;
                    disMosTempV05 = ZCData.DischargeMOSTemperature;
                    chrgStClosedV05 = ZCData.ChargeMOSStateH97;
                    dischrgStClosedV05 = ZCData.DischargeMOSStateH97;
                    v05ClosedEnd = DateTime.Now;
                }

                var mosOffTimer = System.Diagnostics.Stopwatch.StartNew();
                if (PlayUDSHelper.MOSControl(MOSEnum.断开) == false)
                {
                    AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                    throw new Exception("断开");
                }
                CommonMethod.Sleep(1500);
                if (!NewCanHelper.MOSControlVoltageEnable(true, false, true, true,gd:false) && isVOYAHV05) throw new Exception("MOS测量路由切换失败");
                CommonMethod.Sleep(2000);
                var wz = (isVOYAHV05 ? CommonData.NXI_6400.ReadVoltageChecked() : CommonData.NXI_6400.GetVResult());
                if (isVOYAHV05)
                {
                    var retry = System.Diagnostics.Stopwatch.StartNew();
                    while ((wz < 0 || wz > 3) && retry.Elapsed.TotalSeconds < 3) wz = CommonData.NXI_6400.ReadVoltageChecked();
                    LogHelper.Event("state_change", "MOS断开电压观察", new { value = wz, unit = "V", duration_ms = retry.Elapsed.TotalMilliseconds, since_command_ms = mosOffTimer.Elapsed.TotalMilliseconds, code = "TIMING_WARNING" }, "Warn");
                }
                else if (wz > 3)
                {
                    if (!PlayUDSHelper.MOSControl(MOSEnum.断开)) throw new Exception("MOS断开失败");
                    wz = CommonData.NXI_6400.GetVResult();
                }
                    // V0.5 岚图 VOYAH：MOS断开时读取内总压（NXI_6400 实测）、BCU 内外总及 MOS 状态（仅 VOYAH，需守卫）
                    if (isVOYAHV05)
                    {
                        // 内总仪器（断开态：内总采样ON、外总OFF、三线）
                        if (!NewCanHelper.MOSControlVoltageEnable(true, false, true, false, false) && isVOYAHV05) throw new Exception("MOS测量路由切换失败");
                        CommonMethod.Sleep(200);
                        nzInstrOpen = (isVOYAHV05 ? CommonData.NXI_6400.ReadVoltageChecked() : CommonData.NXI_6400.GetVResult());
                        // 恢复四线（P+P- 残差已由 wz 读取）
                        if (!NewCanHelper.MOSControlVoltageEnable(true, false, true, true, gd: false) && isVOYAHV05) throw new Exception("MOS测量路由切换失败");
                        zcOpenV05 = ZCData.NAndWZDY;
                        chrgStOpenV05 = ZCData.ChargeMOSStateH97;
                        dischrgStOpenV05 = ZCData.DischargeMOSStateH97;
                        v05OpenEnd = DateTime.Now;

                    }
                    var fCloseDisChargeVoltage = PlayUDSHelper.GetMOSDischargeVoltage();
                //（断开）充放电P+电压

                if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_C390" || ConfigHelper.UdsParameters.jiesuo == "HQ_E702" || ConfigHelper.UdsParameters.jiesuo == "HQ_C1079" || ConfigHelper.UdsParameters.jiesuo == "ChangAn_B216")
                {
                    if (PlayUDSHelper.MOSControl(MOSEnum.放电闭合) == false)
                    {
                        AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                        throw new Exception("放电闭合");
                    }
                }
                CommonMethod.Sleep(1500);
                var fCloseChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                if (fCloseChargeVoltage > 12 && fCloseChargeVoltage < 10)
                {
                    if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_C390" || ConfigHelper.UdsParameters.jiesuo == "HQ_E702" || ConfigHelper.UdsParameters.jiesuo == "HQ_C1079" || ConfigHelper.UdsParameters.jiesuo == "ChangAn_B216")
                    {
                        if (PlayUDSHelper.MOSControl(MOSEnum.放电闭合) == false)
                        {
                            AddModelAction(new TestResult() { ChildrenItem = "MOS控制测试失败", Result = false });
                            throw new Exception("放电闭合");
                        }
                    }
                    CommonMethod.Sleep(1500);
                    fCloseChargeVoltage = PlayUDSHelper.GetMOSChargeVoltage();
                }



                var end = DateTime.Now;
                var span = (end - start).TotalSeconds;

                Result("1", true, start, span, fOpenChargeVoltage);
                Result("2", true, start.AddSeconds(span * 1), span, fOpenDisChargeVoltage);
                //Result("3", true, start.AddSeconds(span * 2), span, uex2);
                Result("4", true, start.AddSeconds(span * 3), span, fCloseChargeVoltage);
                Result("5", false, start.AddSeconds(span * 4), span, fCloseDisChargeVoltage);
                if (ConfigHelper.UdsParameters.jiesuo == "DF_DH1" || ConfigHelper.UdsParameters.jiesuo == "DF_XY-A" ||
                ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97")
                {
                    Result("6", false, start.AddSeconds(span * 5), span, wz);
                }

                // V0.5 岚图 VOYAH：MOS驱动输出测试增加内/外总压、MOS温度、MOS状态判断信号
                if (isVOYAHV05)
                {
                    // 结果标记本组采集完成时刻；单项实际采样时刻由sample事件记录。
                    //       使用采集完成时刻，不再用均分耗时伪造子项计时
                    double closedStep = 0;
                    double openStep = 0;
                    DateTime cT = v05ClosedEnd;
                    AddMosDiffResult("内总压（闭合MOS）(V)", nzInstrClosed, zcClosedV05.Item1, 0, 0.1, cT, closedStep); cT = cT.AddSeconds(closedStep);
                    AddMosDiffResult("外总压（闭合MOS）(V)", wzInstrClosed, zcClosedV05.Item2, 0, 0.1, cT, closedStep); cT = cT.AddSeconds(closedStep);
                    AddMosSignalResult("充电MOS温度（闭合MOS）(℃)", chgMosTempV05, double.MinValue, 60, "≤60℃", cT, closedStep); cT = cT.AddSeconds(closedStep);
                    AddMosSignalResult("放电MOS温度（闭合MOS）(℃)", disMosTempV05, double.MinValue, 60, "≤60℃", cT, closedStep); cT = cT.AddSeconds(closedStep);
                    AddMosStateResult("充电MOS状态（闭合MOS）", chrgStClosedV05, 1, cT, closedStep); cT = cT.AddSeconds(closedStep);
                    AddMosStateResult("放电MOS状态（闭合MOS）", dischrgStClosedV05, 1, cT, closedStep); cT = cT.AddSeconds(closedStep);
                    DateTime oT = v05OpenEnd;
                    AddMosDiffResult("内总压（断开MOS）(V)", nzInstrOpen, zcOpenV05.Item1, 0, 0.1, oT, openStep); oT = oT.AddSeconds(openStep);
                    AddMosSignalResult("外总压（断开MOS）(V)", zcOpenV05.Item2, 0, 3, "[0,3]V", oT, openStep); oT = oT.AddSeconds(openStep);
                    AddMosStateResult("充电MOS状态（断开MOS）", chrgStOpenV05, 0, oT, openStep); oT = oT.AddSeconds(openStep);
                    AddMosStateResult("放电MOS状态（断开MOS）", dischrgStOpenV05, 0, oT, openStep); oT = oT.AddSeconds(openStep);
                }

                CommonData.TestCount++;
                return true;
                }
                finally
                {
                    if (snapshotValid)
                    {
                        bool restored = true;
                        restored &= CommonData.Relay.SetRelayCard1(1, preC1_1);
                        restored &= CommonData.Relay.SetRelayCard1(2, preC1_2);
                        restored &= CommonData.Relay.SetRelayCard1(9, preC1_9);
                        restored &= CommonData.Relay.SetRelayCard1(11, preC1_11);
                        restored &= CommonData.Relay.SetRelayCard2(1, preC2_1);
                        restored &= CommonData.Relay.SetRelayCard2(24, preC2_24);
                        var r1 = CommonData.Relay.ReadAllRelayCard1(); var r2 = CommonData.Relay.ReadAllRelayCard2();
                        restored &= r1 != null && r1.Length >= 24 && r2 != null && r2.Length >= 32 && r1[0] == preC1_1 && r1[1] == preC1_2 && r1[8] == preC1_9 && r1[10] == preC1_11 && r2[0] == preC2_1 && r2[23] == preC2_24;
                        LogHelper.Event("state_change", "恢复MOS测量继电器", new { action = "restore", success = restored }, restored ? "Info" : "Error");
                        if (!restored) throw new Exception("RELAY_RESTORE_FAILED: MOS测量路由未恢复");
                    }
                }

            }
            void Result(string eIndex, bool fh, DateTime now, double span, double m)
            {
                TestParameter par = _pars.FirstOrDefault(x => x.Extend1 == eIndex);

                TestResult model = new TestResult();
                model.ChildrenItem = par.ChildrenItem;
                model.StartTime = now;
                model.EndTime = now.AddSeconds(span);
                model.MeasurementStandard = par.MeasurementStandard;
                model.MeasureVal = m.ToString("0.000");
                model.QualifiedValue = par.MeasurementStandard;

                double num = (double)par.MeasurementStandard.GetNumber();
                //大于等于

                model.Result = m >= par.MinVal.Value && m <= par.MaxVal.Value;



                AddModelAction(model);
            }
            void AddMosSignalResult(string name, double val, double min, double max, string std, DateTime now, double span)
            {
                TestResult model = new TestResult();
                model.ChildrenItem = name;
                model.StartTime = now;
                model.EndTime = now.AddSeconds(span);
                model.MeasurementStandard = std;
                model.MeasureVal = val.ToString("0.000");
                model.QualifiedValue = std;
                model.Result = val >= min && val <= max;
                AddModelAction(model);
            }
            // 压差判定：0 < |仪器电压(NXI_6400实测) - BCU报文电压| < upper
            void AddMosDiffResult(string name, double instrument, double bcu, double lower, double upper, DateTime now, double span)
            {
                double diff = Math.Abs(instrument - bcu);
                TestResult model = new TestResult();
                model.ChildrenItem = name;
                model.StartTime = now;
                model.EndTime = now.AddSeconds(span);
                model.MeasurementStandard = $"0≤|供电-报文|≤{upper}V";
                model.MeasureVal = diff.ToString("0.000");
                model.QualifiedValue = $"{lower}~{upper}";
                model.DifferenceVal = $"仪器{instrument:0.000}/报文{bcu:0.000}";
                model.Result = MeasurementJudgement.InRange(diff, lower, upper);
                AddModelAction(model);
            }
            // MOS 状态判定（0x0:未使能 / 0x1:使能），expected 为期望值
            void AddMosStateResult(string name, double state, double expected, DateTime now, double span)
            {
                TestResult model = new TestResult();
                model.ChildrenItem = name;
                model.StartTime = now;
                model.EndTime = now.AddSeconds(span);
                model.MeasurementStandard = expected == 0 ? "0x0:未使能" : "0x1:使能";
                model.MeasureVal = state.ToString("0");
                model.QualifiedValue = expected.ToString("0");
                model.Result = Math.Abs(state - expected) < 0.5;
                AddModelAction(model);
            }
        }
               


            
    }
}
