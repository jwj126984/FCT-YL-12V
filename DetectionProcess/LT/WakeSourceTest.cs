using Common.Can;
using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Common.UDS;
using Common.SerialportHelper;
using Model;
using AllData;

namespace DetectionProcess.LT
{
    public class WakeSourceTest : DetectBase
    {
        //public event Action<TestResult> AddModelAction;
        TestParameter par;
        double currentVot;
        bool isTestSleepCurr = false;
        public override bool Start(IEnumerable<TestParameter> pars)
        {

            if (ConfigHelper.UdsParameters.jiesuo == "QR_C1068")
            {
                //判断是否存在休眠电流流程
                var tempPar = CommonData.CurrentUserDetects.Select(m => m.Item1).FirstOrDefault(m => m == "SleepingCurrent");
                isTestSleepCurr = !string.IsNullOrEmpty(tempPar);

                NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);
                LogHelper.Debug("------唤醒源测试------");
                par = pars.FirstOrDefault();
                if (par == null)
                {
                    //LogHelper.MessageBoxShow("未配置唤醒源参数");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试" });
                    throw new Exception($"未配置唤醒源参数");
                }
                currentVot = double.Parse(CommonData.N8331.GetVol4().Sum().ToString("0.0"));
                //    CommonData.IT6122B.SetVoltageAndStable(12.8);
                //CommonData.N8331.SetVol4(12 / 4);

                CommonMethod.SetN8331(12.8);



                bool isSuccess = true;
                bool b1 = true;
                TestResult model;


                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "Can唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_CAN;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_CAN;
                b1 = CanHX1068();


                CommonMethod.StartSendAwaken();

                //读取唤醒源
                GetWakeSource1068(model, 5);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.ShowMsg("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();




                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);




                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "硬件唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_YJ;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_YJ;
                b1 = YingJian1068();
                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }

                CommonMethod.StartSendAwaken();
                GetWakeSource1068(model, 3);


                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                CommonMethod.StartSendAwaken();

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);


                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "帮电唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_GY;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_GY;

                b1 = GuoYa1068();


                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源
                GetWakeSource1068(model, 2);

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);




                //CommonMethod.Unlock();
                //PlayUDSHelper.MOSControl(MOSEnum.全断);//MOS断开





                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "RTC唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_RTC;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_RTC;
                b1 = RTC1068();
                if (b1 == false)
                {
                    isSuccess = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                GetWakeSource1068(model, 1);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.ShowMsg("工装唤醒失败");
                }
                CommonMethod.Sleep(100);
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);


                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "电流唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_DL;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_DL;
                b1 = DianLiu1068();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }
                CommonMethod.StartSendAwaken();

                GetWakeSource1068(model, 4);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }

                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                //CommonData.IT6122B.SetVoltageAndStable(currentVot);
                CommonMethod.SetN8331(12.8);


                foreach (var item in sleepCurrResult.OrderByDescending(m => m.ChildrenItem))
                {
                    AddModelAction(item);
                }
                NewCanHelper.MOSControlVoltageEnable(true, false);
                CommonData.TestCount++;
                return isSuccess;
            }
            else if (ConfigHelper.UdsParameters.jiesuo == "T09_M")
            {
                //判断是否存在休眠电流流程
                var tempPar = CommonData.CurrentUserDetects.Select(m => m.Item1).FirstOrDefault(m => m == "SleepingCurrent");
                isTestSleepCurr = !string.IsNullOrEmpty(tempPar);

                NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);

                LogHelper.Debug("------唤醒源测试------");
                par = pars.FirstOrDefault();
                if (par == null)
                {
                    //LogHelper.MessageBoxShow("未配置唤醒源参数");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试" });
                    throw new Exception($"未配置唤醒源参数");
                }
                currentVot = double.Parse(CommonData.N8331.GetVol4().Sum().ToString("0.0"));

                CommonMethod.SetN8331(13.6);



                CommonData.IT6322.SetVol(13.2);

                CommonMethod.Unlock();
                PlayUDSHelper.SetSOC(100);

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {


                    CommonMethod.Unlock();
                    CommonMethod.Sleep(200);
                    PlayUDSHelper.GoToGC();
                    CommonMethod.Sleep(200);
                    PlayUDSHelper.SetSOC(98);
                }


                List<(double, double, double)> CalibrateTempVal = new List<(double, double, double)>();
                CalibrateTempVal.Add((0, 0, 5));
                CalibrateTempVal.Add((10, 5, 20));
                CalibrateTempVal.Add((20, 5, 30));
                CalibrateTempVal.Add((30, 5, 30));
                CalibrateTempVal.Add((50, 5, 50));
                CalibrateTempVal.Add((100, 10, 50));
                CalibrateTempVal.Add((120, 10, 50));
                CalibrateTempVal.Add((150, 10, 50));

                bool isSuccess = true;
                bool b1 = true;
                TestResult model;

                if (ConfigHelper.UdsParameters.jiesuo != "ChangAn_B216" && ConfigHelper.UdsParameters.jiesuo != "ChangAn_C390" && ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) != "AVATR" &&
                    ConfigHelper.UdsParameters.jiesuo != "RC_PK2C" && ConfigHelper.UdsParameters.jiesuo != "WL_F710S" && ConfigHelper.UdsParameters.jiesuo != "T09_M" && ConfigHelper.UdsParameters.jiesuo != "WL_C1046")
                {
                    model = new TestResult();
                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "RTC唤醒";
                    model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_RTC;
                    model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_RTC;
                    b1 = RTC();
                    if (b1 == false)
                    {
                        isSuccess = false;
                    }
                    else
                    {
                        //model.Result = true;
                    }
                    CommonMethod.StartSendAwaken();
                    GetWakeSource(model, 1);
                    if (NewCanHelper.WakeOrSleep(true) == false)
                    {
                        LogHelper.ShowMsg("工装唤醒失败");
                    }
                    CommonMethod.Unlock();
                    CommonMethod.StartSendUnlock();
                    //读取唤醒源

                    model.EndTime = DateTime.Now;
                    if (model.Result == true)
                    {
                        model.DifferenceVal = "0.000";
                    }
                    else if (model.Result == false)
                    {
                        model.DifferenceVal = "1.000";
                    }
                    AddModelAction?.Invoke(model);

                }





                if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H56C")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        for (int t = 0; t < 7; t++)
                        {
                            for (int j = 0; j < 2; j++)
                            {
                                model = new TestResult();

                                model.StartTime = DateTime.Now;


                                if (i == 0)
                                {
                                    if (j == 0)
                                    {
                                        model.MeasurementStandard = "[0.92,1.09]";
                                        model.ChildrenItem = $"回读正向[{CalibrateTempVal[t].Item1}-{CalibrateTempVal[t + 1].Item1}]K";
                                        GetK2(model, i * 14 + t * 2 + j);
                                    }
                                    else
                                    {
                                        model.MeasurementStandard = "[-1.2,1.2]";
                                        model.ChildrenItem = $"回读正向[{CalibrateTempVal[t].Item1} - {CalibrateTempVal[t + 1].Item1}]B";
                                        GetB(model, i * 14 + t * 2 + j);
                                    }

                                }
                                else
                                {
                                    if (j == 0)
                                    {
                                        model.MeasurementStandard = "[0.92,1.09]";
                                        model.ChildrenItem = $"回读反向[{CalibrateTempVal[t].Item1}-{CalibrateTempVal[t + 1].Item1}]K";
                                        GetK2(model, i * 14 + t * 2 + j);
                                    }
                                    else
                                    {
                                        model.MeasurementStandard = "[-1.2,1.2]";
                                        model.ChildrenItem = $"回读反向[{CalibrateTempVal[t].Item1} - {CalibrateTempVal[t + 1].Item1}]B";
                                        GetB(model, i * 14 + t * 2 + j);
                                    }
                                }

                                model.EndTime = DateTime.Now;

                                AddModelAction?.Invoke(model);
                            }

                        }
                    }

                }

                else if (ConfigHelper.UdsParameters.jiesuo != "VOYAH_H47A" && ConfigHelper.UdsParameters.jiesuo != "WL_C1046" && ConfigHelper.UdsParameters.jiesuo != "VOYAH_H97" &&
                    ConfigHelper.UdsParameters.jiesuo != "ChangAn_B216" && ConfigHelper.UdsParameters.jiesuo != "ChangAn_C390" &&
                    ConfigHelper.UdsParameters.jiesuo != "HQ_E702" && ConfigHelper.UdsParameters.jiesuo != "HQ_C1079" &&
                    ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) != "AVATR" && ConfigHelper.UdsParameters.jiesuo != "RC_PK2C" &&
                    ConfigHelper.UdsParameters.jiesuo != "WL_F710S" && ConfigHelper.UdsParameters.jiesuo != "T09_M" && ConfigHelper.UdsParameters.jiesuo != "DF_DH1" && ConfigHelper.UdsParameters.jiesuo != "DF_XY-A")
                {
                    model = new TestResult();

                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "电流标定K值读取";
                    model.MeasurementStandard = "0000 - FFFE";

                    GetK(model);

                    model.EndTime = DateTime.Now;

                    AddModelAction?.Invoke(model);
                }



                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 一级休眠
                    // 设置供电电压

                    CommonMethod.SetN8331(13.6);
                    CommonMethod.Sleep(1000);
                }

                #region 电流唤醒
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "电流唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_DL;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_DL;
                // 打开采集回路电流唤醒-休眠会失败
                b1 = DianLiu();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }
                CommonMethod.Sleep(3000);
                CommonMethod.StartSendAwaken();
                CommonMethod.Sleep(100);

                if (ConfigHelper.UdsParameters.jiesuo != "WL_F710S")
                {
                    GetWakeSource(model, 4);

                }
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }

                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                // 唤醒后测试
                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 打开回采回路
                    this.OopenAcqCircuit();
                    CommonMethod.Sleep(1000);
                    AddAfterWakeNzTest("电流", 13.4);
                    //this.CloseAcqCircuit();
                    //CommonMethod.Sleep(1000);
                }

                #endregion


                #region CAN唤醒
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "Can唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_CAN;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_CAN;
                b1 = CanHX();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }

                CommonMethod.StartSendAwaken();

                if (ConfigHelper.UdsParameters.jiesuo != "WL_F710S")
                {
                    CommonMethod.Sleep(3000);
                    GetWakeSource(model, 5);
                }
                //读取唤醒源

                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.ShowMsg("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();

                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                // 唤醒后测试
                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 打开回采回路，

                    AddAfterWakeNzTest("CAN", 13.4);

                }

                #endregion


                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 切换N8331到13V
                    CommonMethod.SetN8331(13);
                }


                #region 不可帮电唤醒
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "不可以帮电唤醒测试";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_CAN;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_CAN;

                b1 = GuoYa(2);


                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                CommonMethod.Sleep(1000);
                GetWakeSource(model, 2);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源


                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);
                // 唤醒后测试
                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 打开回采回路，

                    AddAfterWakeNzTest("不可帮电", 12.8);
                }
                #endregion

                #region 可以帮电唤醒
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "可以帮电唤醒测试";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_GY;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_GY;

                b1 = GuoYa();


                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                CommonMethod.Sleep(1000);
                GetWakeSource(model, 2);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源
                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);
                // 唤醒后测试
                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 打开回采回路，

                    AddAfterWakeNzTest("可以帮电", 12.8);
                }

                #endregion
                CommonData.IT6322.SetVol(13);
                CommonMethod.Sleep(1000);

                #region 硬件唤醒
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "硬件唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_YJ;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_YJ;
                b1 = YingJian();
                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {
                    NewCanHelper.WakeOrSleep(false);
                    GetWakeSource(model, 3);
                    CommonMethod.StartSendAwaken();
                }
                else
                {
                    CommonMethod.StartSendAwaken();


                    GetWakeSource(model, 3);
                }



                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                CommonMethod.StartSendAwaken();

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);
                // 唤醒后测试
                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 打开回采回路，

                    AddAfterWakeNzTest("硬件唤醒", 12.8);
                }
                #endregion


                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    // 打开回采回路，

                    this.CloseAcqCircuit();

                }

                CommonMethod.Unlock();
                PlayUDSHelper.MOSControl(MOSEnum.断开);//MOS断开



                //CommonData.IT6122B.SetVoltageAndStable(currentVot);
                CommonMethod.SetN8331(12.8);
                PlayUDSHelper.SetSOC(80);

                foreach (var item in sleepCurrResult.OrderByDescending(m => m.ChildrenItem))
                {
                    AddModelAction(item);
                }
                NewCanHelper.MOSControlVoltageEnable(true, false);
                CommonData.TestCount++;
                return isSuccess;
            }
            else if (ConfigHelper.UdsParameters.jiesuo == "DF_DH1" || ConfigHelper.UdsParameters.jiesuo == "DF_XY-A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97")
            {
                //判断是否存在休眠电流流程
                var tempPar = CommonData.CurrentUserDetects.Select(m => m.Item1).FirstOrDefault(m => m == "SleepingCurrent");
                isTestSleepCurr = !string.IsNullOrEmpty(tempPar);

                NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);

                LogHelper.Debug("------唤醒源测试------");
                par = pars.FirstOrDefault();
                if (par == null)
                {
                    //LogHelper.MessageBoxShow("未配置唤醒源参数");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试" });
                    throw new Exception($"未配置唤醒源参数");
                }
                currentVot = double.Parse(CommonData.N8331.GetVol4().Sum().ToString("0.0"));

                //CommonData.Relay.SetRelayCard1(18, true);
                //CommonData.Relay.SetRelayCard1(19, true);
                //CommonData.Relay.SetRelayCard1(20, true);
                //CommonData.Relay.SetRelayCard1(21, true);
                CommonMethod.SetN8331(13.6);



                CommonData.IT6322.SetVol(13.2);

                CommonMethod.Unlock();
                PlayUDSHelper.SetSOC(100);

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {


                    CommonMethod.Unlock();
                    CommonMethod.Sleep(200);
                    PlayUDSHelper.GoToGC();
                    CommonMethod.Sleep(200);
                    PlayUDSHelper.SetSOC(98);
                }


                List<(double, double, double)> CalibrateTempVal = new List<(double, double, double)>();
                CalibrateTempVal.Add((0, 0, 5));
                CalibrateTempVal.Add((10, 5, 20));
                CalibrateTempVal.Add((20, 5, 30));
                CalibrateTempVal.Add((30, 5, 30));
                CalibrateTempVal.Add((50, 5, 50));
                CalibrateTempVal.Add((100, 10, 50));
                CalibrateTempVal.Add((120, 10, 50));
                CalibrateTempVal.Add((150, 10, 50));

                bool isSuccess = true;
                bool b1 = true;
                TestResult model;

                if (ConfigHelper.UdsParameters.jiesuo != "ChangAn_B216" && ConfigHelper.UdsParameters.jiesuo != "ChangAn_C390" && ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) != "AVATR" &&
                    ConfigHelper.UdsParameters.jiesuo != "RC_PK2C" && ConfigHelper.UdsParameters.jiesuo != "WL_F710S" && ConfigHelper.UdsParameters.jiesuo != "T09_M" && ConfigHelper.UdsParameters.jiesuo != "WL_C1046")
                {
                    model = new TestResult();
                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "RTC唤醒";
                    model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_RTC;
                    model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_RTC;
                    b1 = RTCdf();
                    if (b1 == false)
                    {
                        isSuccess = false;
                    }
                    else
                    {
                        //model.Result = true;
                    }
                    CommonMethod.StartSendAwaken();
                    GetWakeSource(model, 1);
                    if (NewCanHelper.WakeOrSleep(true) == false)
                    {
                        LogHelper.ShowMsg("工装唤醒失败");
                    }
                    CommonMethod.Unlock();
                    CommonMethod.StartSendUnlock();
                    //读取唤醒源

                    model.EndTime = DateTime.Now;
                    if (model.Result == true)
                    {
                        model.DifferenceVal = "0.000";
                    }
                    else if (model.Result == false)
                    {
                        model.DifferenceVal = "1.000";
                    }
                    AddModelAction?.Invoke(model);

                }





                if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H56C")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        for (int t = 0; t < 7; t++)
                        {
                            for (int j = 0; j < 2; j++)
                            {
                                model = new TestResult();

                                model.StartTime = DateTime.Now;


                                if (i == 0)
                                {
                                    if (j == 0)
                                    {
                                        model.MeasurementStandard = "[0.92,1.09]";
                                        model.ChildrenItem = $"回读正向[{CalibrateTempVal[t].Item1}-{CalibrateTempVal[t + 1].Item1}]K";
                                        GetK2(model, i * 14 + t * 2 + j);
                                    }
                                    else
                                    {
                                        model.MeasurementStandard = "[-1.2,1.2]";
                                        model.ChildrenItem = $"回读正向[{CalibrateTempVal[t].Item1} - {CalibrateTempVal[t + 1].Item1}]B";
                                        GetB(model, i * 14 + t * 2 + j);
                                    }

                                }
                                else
                                {
                                    if (j == 0)
                                    {
                                        model.MeasurementStandard = "[0.92,1.09]";
                                        model.ChildrenItem = $"回读反向[{CalibrateTempVal[t].Item1}-{CalibrateTempVal[t + 1].Item1}]K";
                                        GetK2(model, i * 14 + t * 2 + j);
                                    }
                                    else
                                    {
                                        model.MeasurementStandard = "[-1.2,1.2]";
                                        model.ChildrenItem = $"回读反向[{CalibrateTempVal[t].Item1} - {CalibrateTempVal[t + 1].Item1}]B";
                                        GetB(model, i * 14 + t * 2 + j);
                                    }
                                }

                                model.EndTime = DateTime.Now;

                                AddModelAction?.Invoke(model);
                            }

                        }
                    }

                }

                else if (ConfigHelper.UdsParameters.jiesuo != "VOYAH_H47A" && ConfigHelper.UdsParameters.jiesuo != "WL_C1046" && ConfigHelper.UdsParameters.jiesuo != "VOYAH_H97" &&
                    ConfigHelper.UdsParameters.jiesuo != "ChangAn_B216" && ConfigHelper.UdsParameters.jiesuo != "ChangAn_C390" &&
                    ConfigHelper.UdsParameters.jiesuo != "HQ_E702" && ConfigHelper.UdsParameters.jiesuo != "HQ_C1079" &&
                    ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) != "AVATR" && ConfigHelper.UdsParameters.jiesuo != "RC_PK2C" &&
                    ConfigHelper.UdsParameters.jiesuo != "WL_F710S" && ConfigHelper.UdsParameters.jiesuo != "T09_M" && ConfigHelper.UdsParameters.jiesuo != "DF_DH1" && ConfigHelper.UdsParameters.jiesuo != "DF_XY-A")
                {
                    model = new TestResult();

                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "电流标定K值读取";
                    model.MeasurementStandard = "0000 - FFFE";

                    GetK(model);

                    model.EndTime = DateTime.Now;

                    AddModelAction?.Invoke(model);
                }







                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "Can唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_CAN;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_CAN;
                b1 = CanHXdf();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }

                CommonMethod.StartSendAwaken();

                if (ConfigHelper.UdsParameters.jiesuo != "WL_F710S")
                {
                    GetWakeSource(model, 5);
                }
                //读取唤醒源

                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.ShowMsg("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();




                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);
                DateTime dateTime = DateTime.Now;
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "电流唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_DL;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_DL;
                b1 = DianLiudf();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                var dateTime1 = DateTime.Now - dateTime;
                LogHelper.ShowMsg($"电流唤醒时间{dateTime1.TotalMilliseconds}");
                if (dateTime1.TotalMilliseconds > 5000)
                {
                    throw new Exception("休眠时间超5s");
                }
                if (ConfigHelper.UdsParameters.jiesuo != "WL_F710S")
                {
                    GetWakeSource(model, 4);

                }
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }

                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源
                model.EndTime = DateTime.Now;

                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);


                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "电流唤醒时间";
                model.QualifiedValue = "<5s";
                model.MeasurementStandard = "<5s";
                model.MeasureVal = (dateTime1.TotalMilliseconds/1000).ToString("0.000");
                model.Result = (dateTime1.TotalMilliseconds / 1000) < 5;


                AddModelAction?.Invoke(model);



                // V0.5：增加 0.7A 电流不能唤醒测试（一级休眠，供电 13.6V）
                if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97")
                {
                    model = new TestResult();
                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "0.7A电流不唤醒";
                    model.QualifiedValue = "0";
                    model.MeasurementStandard = "不唤醒(功耗≤0.5mA)";
                    b1 = NoWake07Adf();
                    if (b1 == false)
                    {
                        isSuccess = false;
                        model.Result = false;
                    }
                    else
                    {
                        model.Result = true;
                    }
                    CommonMethod.StartSendAwaken();
                    if (NewCanHelper.WakeOrSleep(true) == false)
                    {
                        LogHelper.ShowMsg("工装唤醒失败");
                    }
                    CommonMethod.Unlock();
                    CommonMethod.StartSendUnlock();
                    model.EndTime = DateTime.Now;
                    model.DifferenceVal = (model.Result == true) ? "0.000" : "1.000";
                    AddModelAction?.Invoke(model);

                    // V0.5：增加 单体过压唤醒 测试（一级休眠，供电 13.6V）
                    model = new TestResult();
                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "单体过压唤醒";
                    model.QualifiedValue = "1";
                    model.MeasurementStandard = "1";
                    b1 = CellOverVoltagedf();
                    if (b1 == false)
                    {
                        isSuccess = false;
                        model.Result = false;
                    }
                    else
                    {
                        model.Result = true;
                    }
                    CommonMethod.StartSendAwaken();
                    GetWakeSource(model, 6);
                    if (NewCanHelper.WakeOrSleep(true) == false)
                    {
                        LogHelper.ShowMsg("工装唤醒失败");
                    }
                    CommonMethod.Unlock();
                    CommonMethod.StartSendUnlock();
                    model.EndTime = DateTime.Now;
                    model.DifferenceVal = (model.Result == true) ? "0.000" : "1.000";
                    AddModelAction?.Invoke(model);

                    // V0.5：增加 单体欠压唤醒 测试（一级休眠，供电 13.6V）
                    model = new TestResult();
                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "单体欠压唤醒";
                    model.QualifiedValue = "1";
                    model.MeasurementStandard = "1";
                    b1 = CellUnderVoltagedf();
                    if (b1 == false)
                    {
                        isSuccess = false;
                        model.Result = false;
                    }
                    else
                    {
                        model.Result = true;
                    }
                    CommonMethod.StartSendAwaken();
                    GetWakeSource(model, 7);
                    if (NewCanHelper.WakeOrSleep(true) == false)
                    {
                        LogHelper.ShowMsg("工装唤醒失败");
                    }
                    CommonMethod.Unlock();
                    CommonMethod.StartSendUnlock();
                    model.EndTime = DateTime.Now;
                    model.DifferenceVal = (model.Result == true) ? "0.000" : "1.000";
                    AddModelAction?.Invoke(model);
                }

                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "硬件唤醒一级休眠";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_YJ;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_YJ;
                b1 = YingJiandf(1);
                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {
                    NewCanHelper.WakeOrSleep(false);
                    GetWakeSource(model, 3);
                    CommonMethod.StartSendAwaken();
                }
                else
                {
                    CommonMethod.StartSendAwaken();


                    GetWakeSource(model, 3);
                }



                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                CommonMethod.StartSendAwaken();

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);




                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "硬件唤醒二级休眠";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_YJ;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_YJ;
                b1 = YingJiandf(2);
                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {
                    NewCanHelper.WakeOrSleep(false);
                    GetWakeSource(model, 3);
                    CommonMethod.StartSendAwaken();
                }
                else
                {
                    CommonMethod.StartSendAwaken();


                    GetWakeSource(model, 3);
                }



                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                CommonMethod.StartSendAwaken();

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);


                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "不可以帮电唤醒测试";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_CAN;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_CAN;

                CommonMethod.SetN8331(12.8);

                b1 = GuoYadf(2);


                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                CommonMethod.Sleep(1000);
                GetWakeSource(model, 5);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源


                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);



                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "可以帮电唤醒测试";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_GY;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_GY;

                b1 = GuoYadf();


                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();
                CommonMethod.Sleep(50);
                GetWakeSource(model, 2);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源


                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                CommonMethod.Unlock();
                PlayUDSHelper.MOSControl(MOSEnum.断开);//MOS断开




                //CommonData.IT6122B.SetVoltageAndStable(currentVot);
                CommonMethod.SetN8331(12.8);
                PlayUDSHelper.SetSOC(80);

                foreach (var item in sleepCurrResult)
                {
                    AddModelAction(item);
                }


                NewCanHelper.MOSControlVoltageEnable(true, false);
                CommonData.TestCount++;
                return isSuccess;
            }

            else
            {
                //判断是否存在休眠电流 流程
                var tempPar = CommonData.CurrentUserDetects.Select(m => m.Item1).FirstOrDefault(m => m == "SleepingCurrent");
                isTestSleepCurr = !string.IsNullOrEmpty(tempPar);

                NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);

                LogHelper.Debug("------唤醒源测试------");
                par = pars.FirstOrDefault();
                if (par == null)
                {
                    //LogHelper.MessageBoxShow("未配置唤醒源参数");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试" });
                    throw new Exception($"未配置唤醒源参数");
                }
                currentVot = double.Parse(CommonData.N8331.GetVol4().Sum().ToString("0.0"));

                CommonMethod.SetN8331(12);



                CommonData.IT6322.SetVol(13.2);

                CommonMethod.Unlock();
                PlayUDSHelper.SetSOC(100);

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {


                    CommonMethod.Unlock();
                    CommonMethod.Sleep(200);
                    PlayUDSHelper.GoToGC();
                    CommonMethod.Sleep(200);
                    PlayUDSHelper.SetSOC(98);
                }


                List<(double, double, double)> CalibrateTempVal = new List<(double, double, double)>();
                CalibrateTempVal.Add((0, 0, 5));
                CalibrateTempVal.Add((10, 5, 20));
                CalibrateTempVal.Add((20, 5, 30));
                CalibrateTempVal.Add((30, 5, 30));
                CalibrateTempVal.Add((50, 5, 50));
                CalibrateTempVal.Add((100, 10, 50));
                CalibrateTempVal.Add((120, 10, 50));
                CalibrateTempVal.Add((150, 10, 50));

                bool isSuccess = true;
                bool b1 = true;
                TestResult model;

                if (ConfigHelper.UdsParameters.jiesuo != "ChangAn_B216" && ConfigHelper.UdsParameters.jiesuo != "ChangAn_C390" && ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) != "AVATR" &&
                    ConfigHelper.UdsParameters.jiesuo != "RC_PK2C" && ConfigHelper.UdsParameters.jiesuo != "WL_F710S" && ConfigHelper.UdsParameters.jiesuo != "T09_M" && ConfigHelper.UdsParameters.jiesuo != "WL_C1046")
                {
                    model = new TestResult();
                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "RTC唤醒";
                    model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_RTC;
                    model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_RTC;
                    b1 = RTC();
                    if (b1 == false)
                    {
                        isSuccess = false;
                    }
                    else
                    {
                        //model.Result = true;
                    }
                    CommonMethod.StartSendAwaken();
                    GetWakeSource(model, 1);
                    if (NewCanHelper.WakeOrSleep(true) == false)
                    {
                        LogHelper.ShowMsg("工装唤醒失败");
                    }
                    CommonMethod.Unlock();
                    CommonMethod.StartSendUnlock();
                    //读取唤醒源

                    model.EndTime = DateTime.Now;
                    if (model.Result == true)
                    {
                        model.DifferenceVal = "0.000";
                    }
                    else if (model.Result == false)
                    {
                        model.DifferenceVal = "1.000";
                    }
                    AddModelAction?.Invoke(model);

                }





                if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H56C")
                {
                    for (int i = 0; i < 2; i++)
                    {
                        for (int t = 0; t < 7; t++)
                        {
                            for (int j = 0; j < 2; j++)
                            {
                                model = new TestResult();

                                model.StartTime = DateTime.Now;


                                if (i == 0)
                                {
                                    if (j == 0)
                                    {
                                        model.MeasurementStandard = "[0.92,1.09]";
                                        model.ChildrenItem = $"回读正向[{CalibrateTempVal[t].Item1}-{CalibrateTempVal[t + 1].Item1}]K";
                                        GetK2(model, i * 14 + t * 2 + j);
                                    }
                                    else
                                    {
                                        model.MeasurementStandard = "[-1.2,1.2]";
                                        model.ChildrenItem = $"回读正向[{CalibrateTempVal[t].Item1} - {CalibrateTempVal[t + 1].Item1}]B";
                                        GetB(model, i * 14 + t * 2 + j);
                                    }

                                }
                                else
                                {
                                    if (j == 0)
                                    {
                                        model.MeasurementStandard = "[0.92,1.09]";
                                        model.ChildrenItem = $"回读反向[{CalibrateTempVal[t].Item1}-{CalibrateTempVal[t + 1].Item1}]K";
                                        GetK2(model, i * 14 + t * 2 + j);
                                    }
                                    else
                                    {
                                        model.MeasurementStandard = "[-1.2,1.2]";
                                        model.ChildrenItem = $"回读反向[{CalibrateTempVal[t].Item1} - {CalibrateTempVal[t + 1].Item1}]B";
                                        GetB(model, i * 14 + t * 2 + j);
                                    }
                                }

                                model.EndTime = DateTime.Now;

                                AddModelAction?.Invoke(model);
                            }

                        }
                    }

                }

                else if (ConfigHelper.UdsParameters.jiesuo != "VOYAH_H47A" && ConfigHelper.UdsParameters.jiesuo != "WL_C1046" && ConfigHelper.UdsParameters.jiesuo != "VOYAH_H97" &&
                    ConfigHelper.UdsParameters.jiesuo != "ChangAn_B216" && ConfigHelper.UdsParameters.jiesuo != "ChangAn_C390" &&
                    ConfigHelper.UdsParameters.jiesuo != "HQ_E702" && ConfigHelper.UdsParameters.jiesuo != "HQ_C1079" &&
                    ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) != "AVATR" && ConfigHelper.UdsParameters.jiesuo != "RC_PK2C" &&
                    ConfigHelper.UdsParameters.jiesuo != "WL_F710S" && ConfigHelper.UdsParameters.jiesuo != "CN_D7" && ConfigHelper.UdsParameters.jiesuo != "T09_M" && ConfigHelper.UdsParameters.jiesuo != "DF_DH1" && ConfigHelper.UdsParameters.jiesuo != "DF_XY-A")
                {
                    model = new TestResult();

                    model.StartTime = DateTime.Now;
                    model.ChildrenItem = "电流标定K值读取";
                    model.MeasurementStandard = "0000 - FFFE";

                    GetK(model);

                    model.EndTime = DateTime.Now;

                    AddModelAction?.Invoke(model);
                }




                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "硬件唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_YJ;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_YJ;
                b1 = YingJian();
                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }

                if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
                {
                    NewCanHelper.WakeOrSleep(false);
                    GetWakeSource(model, 3);
                    CommonMethod.StartSendAwaken();
                }
                else
                {
                    CommonMethod.StartSendAwaken();


                    GetWakeSource(model, 3);
                }



                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                CommonMethod.StartSendAwaken();

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);


                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "Can唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_CAN;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_CAN;
                b1 = CanHX();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }

                CommonMethod.StartSendAwaken();

                if (ConfigHelper.UdsParameters.jiesuo != "WL_F710S")
                {
                    CommonMethod.Sleep(200);
                    GetWakeSource(model, 5);
                }
                //读取唤醒源

                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.ShowMsg("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();




                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "电流唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_DL;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_DL;
                b1 = DianLiu();
                if (b1 == false)
                {
                    isSuccess = false;
                    model.Result = false;
                }
                else
                {
                    model.Result = true;
                }
                CommonMethod.StartSendAwaken();

                if (ConfigHelper.UdsParameters.jiesuo != "WL_F710S")
                {
                    GetWakeSource(model, 4);

                }
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }

                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源

                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                //if (ConfigHelper.UdsParameters.jiesuo == "T09_M")
                //{
                //    PlayUDSHelper.ClearError();
                //}
                model = new TestResult();
                model.StartTime = DateTime.Now;
                model.ChildrenItem = "帮电唤醒";
                model.QualifiedValue = ConfigHelper.UdsParameters.GetHX_GY;
                model.MeasurementStandard = ConfigHelper.UdsParameters.GetHX_GY;

                b1 = GuoYa();


                if (b1 == false)
                {
                    isSuccess = false;
                    //model.Result = false;
                }
                else
                {
                    //model.Result = true;
                }
                CommonMethod.StartSendAwaken();

                GetWakeSource(model, 2);
                if (NewCanHelper.WakeOrSleep(true) == false)
                {
                    LogHelper.MessageBoxShow("工装唤醒失败");
                }
                CommonMethod.Unlock();
                CommonMethod.StartSendUnlock();
                //读取唤醒源


                model.EndTime = DateTime.Now;
                if (model.Result == true)
                {
                    model.DifferenceVal = "0.000";
                }
                else if (model.Result == false)
                {
                    model.DifferenceVal = "1.000";
                }
                AddModelAction?.Invoke(model);

                CommonMethod.Unlock();
                PlayUDSHelper.MOSControl(MOSEnum.断开);//MOS断开




                //CommonData.IT6122B.SetVoltageAndStable(currentVot);
                CommonMethod.SetN8331(12.8);
                PlayUDSHelper.SetSOC(80);

                foreach (var item in sleepCurrResult.OrderByDescending(m => m.ChildrenItem))
                {
                    AddModelAction(item);
                }
                NewCanHelper.MOSControlVoltageEnable(true, false);
                CommonData.TestCount++;
                return isSuccess;
            }



        }

        void AddAfterWakeNzTest(string sourceName, double gtNz)
        {
            TestResult result = new TestResult();
            result.ChildrenItem = $"{sourceName}-唤醒后内总测试";
            result.StartTime = DateTime.Now;
            double nz = ZCData.NZDY;
            result.MeasurementStandard = $">{gtNz:F3}";

            result.MeasureVal = nz.ToString("0.000");
            result.Result = nz > gtNz;
            result.EndTime = DateTime.Now;

            LogHelper.Debug($"{sourceName}-唤醒后内总:{result.MeasureVal}");
            AddModelAction?.Invoke(result);
        }


        bool XiuMian1068(int level, bool isMOS = false)
        {


            //第一步休眠
            PlayUDSHelper.Reset();
            CommonMethod.Sleep(1000);


            CommonMethod.Unlock();
            PlayUDSHelper.MOSControl2510(MOSEnum2510.充电放电断);


            //Class1.HuanXing(false);
            //发送休眠指令
            if (NewCanHelper.WakeOrSleep(false) == false)
            {
                LogHelper.ShowMsg("休眠失败");
                return false;
            }
            if (level == 0)
            {
                CommonMethod.Sleep(3000);
            }
            CommonMethod.StopSendAwaken();
            CommonMethod.StopSendUnlock();
            CommonMethod.Sleep(100);

            CommonMethod.Unlock();
            LogHelper.Debug("休眠产品");
            List<byte> data = new List<byte>();
            if (level == 0)
            {

                data = new List<byte> { 0x01, 0x74, 0x13, 0x1a };
            }

            else if (level == 1)
            {

                data = PlayUDSHelper.HexChange(ConfigHelper.UdsParameters.XM1_DID);
            }
            else if (level == 2)
            {
                data = PlayUDSHelper.HexChange(ConfigHelper.UdsParameters.XM2_DID);
            }
            //uds发送休眠
            var temp = PlayUDSHelper.Send(data.ToArray(), 0x31);
            //if (level == 0)
            //{
            //    temp = PlayUDSHelper.Send(data.ToArray(), 0x31);
            //}
            if (temp == null)
            {
                temp = PlayUDSHelper.Send(data.ToArray(), 0x31);
                if (temp == null)
                {
                    LogHelper.ShowMsg("uds休眠失败");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                    throw new Exception("uds休眠失败");
                }

            }
            return true;
        }

        bool XiuMian(int level, bool isMOS = false)
        {
            //第一步休眠
            CommonMethod.Unlock();
            //Class1.HuanXing(false);
            //发送休眠指令



            if (isMOS)
            {

                if (NewCanHelper.WakeOrSleep(false) == false)
                {
                    LogHelper.ShowMsg("休眠失败");
                    return false;
                }
                CommonMethod.Sleep(100);
                if (PlayUDSHelper.MOSControl(MOSEnum.闭合) == false)
                {
                    //LogHelper.ShowMsg("MOS闭合失败");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                    throw new Exception("MOS闭合失败");
                }
            }
            else
            {
                if (NewCanHelper.WakeOrSleep(false) == false)
                {
                    LogHelper.ShowMsg("休眠失败");
                    return false;
                }
                CommonMethod.Sleep(100);
                if (PlayUDSHelper.MOSControl(MOSEnum.断开) == false)
                {
                    //LogHelper.ShowMsg("MOS闭合失败");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                    throw new Exception("MOS断开失败");
                }

            }

            CommonMethod.StopSendAwaken();
            CommonMethod.StopSendUnlock();
            if (ConfigHelper.UdsParameters.jiesuo == "HQ_E702" && level == 1)
            {
                if (PlayUDSHelper.MOSControl(MOSEnum.闭合) == false)
                {
                    //LogHelper.ShowMsg("MOS闭合失败");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                    throw new Exception("MOS闭合失败");
                }
            }
            LogHelper.Debug("休眠产品");
            List<byte> data = new List<byte>();
            if (level == 1)
                data = PlayUDSHelper.HexChange(ConfigHelper.UdsParameters.XM1_DID);
            else if (level == 2)
            {
                data = PlayUDSHelper.HexChange(ConfigHelper.UdsParameters.XM2_DID);
            }
            //uds发送休眠
            var temp = PlayUDSHelper.Send(data.ToArray(), byte.Parse(ConfigHelper.UdsParameters.XM1_SID, System.Globalization.NumberStyles.HexNumber));
            if (temp == null)
            {
                temp = PlayUDSHelper.Send(data.ToArray(), byte.Parse(ConfigHelper.UdsParameters.XM1_SID, System.Globalization.NumberStyles.HexNumber));
                if (temp == null)
                {
                    LogHelper.ShowMsg("uds休眠失败");
                    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                    throw new Exception("uds休眠失败");
                }

            }
            return true;
        }


        void GetWakeSource1068(TestResult model, int index)
        {
            CommonMethod.Sleep(50);



            {
                CommonMethod.Sleep(200);
                //读取唤醒源
                var data = PlayUDSHelper.HexChange(ConfigHelper.UdsParameters.GetHX_DID);
                //string huanxingFangshi = "";
                var temp = PlayUDSHelper.Send(data.ToArray(), 0x22);
                if (temp == null)
                {
                    LogHelper.ShowMsg("读取唤醒源失败");
                    return;
                }
                else
                {

                    {
                        string str = "";
                        foreach (var item in temp.Item2)
                        {
                            str += item.ToString("X2") + " ";
                        }
                        LogHelper.ShowMsg(str);
                        model.MeasureVal = temp.Item2[2].ToString("X2");
                        model.Result = model.MeasureVal == model.QualifiedValue;
                    }

                    //model.MeasurementStandard = str;
                }
            }

        }
        void GetWakeSource(TestResult model, int index)
        {
            CommonMethod.Sleep(50);
            if (ConfigHelper.UdsParameters.jiesuo == "HQ_E702" || ConfigHelper.UdsParameters.jiesuo == "HQ_C1079" || ConfigHelper.UdsParameters.jiesuo == "WL_C1046" ||
                ConfigHelper.UdsParameters.jiesuo == "WL_F710S" || ConfigHelper.UdsParameters.jiesuo == "AVATR_E15" || ConfigHelper.UdsParameters.jiesuo == "T09_M")
            {

                model.MeasureVal = ZCData.HXY.ToString();

                LogHelper.ShowMsg($"唤醒源:{model.MeasureVal}");
                LogHelper.Debug($"唤醒源:{model.MeasureVal}");
                model.Result = model.MeasureVal == model.QualifiedValue;

            }
            else if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_C390")
            {
                if (index == 1)
                {
                    model.MeasureVal = ZCData.RTC.ToString();
                }
                else if (index == 2)
                {
                    model.MeasureVal = ZCData.GuoYa.ToString();
                }
                else if (index == 3)
                {
                    model.MeasureVal = ZCData.YingJian.ToString();
                }
                else if (index == 4)
                {
                    model.MeasureVal = ZCData.DianLiu.ToString();
                }
                else if (index == 5)
                {
                    model.MeasureVal = ZCData.CanHX.ToString();
                }
                LogHelper.ShowMsg($"{ZCData.GuoYa},{ZCData.YingJian},{ZCData.DianLiu},{ZCData.CanHX}");
                model.Result = model.MeasureVal == model.QualifiedValue;

            }
            else if (ConfigHelper.UdsParameters.jiesuo == "CN_D7")
            {
                CommonMethod.Sleep(1000);
                if (index == 1)
                {
                    model.MeasureVal = ZCData.RTCCN.ToString();
                }
                else if (index == 2)
                {
                    model.MeasureVal = ZCData.GuoYaCN.ToString();
                }
                else if (index == 3)
                {
                    CommonMethod.Sleep(2000);
                    model.MeasureVal = ZCData.YingJianCN.ToString();
                }
                else if (index == 4)
                {
                    model.MeasureVal = ZCData.DianLiuCN.ToString();
                }
                else if (index == 5)
                {
                    model.MeasureVal = ZCData.CanHXCN.ToString();
                }

                model.Result = model.MeasureVal == model.QualifiedValue;

            }

            else if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A")
            {
                if (index == 1)
                {
                    model.MeasureVal = ZCData.RTCH97.ToString();
                }
                else if (index == 2)
                {
                    CommonMethod.Sleep(2000);
                    model.MeasureVal = ZCData.GuoYaH97.ToString();
                }
                else if (index == 3)
                {
                    CommonMethod.Sleep(4000);
                    model.MeasureVal = ZCData.YingJianH97.ToString();
                }
                else if (index == 4)
                {
                    CommonMethod.Sleep(4000);
                    model.MeasureVal = ZCData.DianLiuH97.ToString();
                }
                else if (index == 5)
                {
                    model.MeasureVal = ZCData.CanHXH97.ToString();
                }
                else if (index == 6)
                {
                    model.MeasureVal = ZCData.CellOverUH97.ToString();
                }
                else if (index == 7)
                {
                    model.MeasureVal = ZCData.CellUnderUH97.ToString();
                }

                model.Result = model.MeasureVal == model.QualifiedValue;

            }
            else if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_B216")
            {
                if (index == 1)
                {
                    model.MeasureVal = ZCData.RTC612.ToString();
                }
                else if (index == 2)
                {
                    model.MeasureVal = ZCData.GuoYa612.ToString();
                }
                else if (index == 3)
                {
                    model.MeasureVal = ZCData.YingJian612.ToString();
                }
                else if (index == 4)
                {
                    model.MeasureVal = ZCData.DianLiu612.ToString();
                }
                else if (index == 5)
                {
                    model.MeasureVal = ZCData.CanHX612.ToString();
                }

                model.Result = model.MeasureVal == model.QualifiedValue;

            }
            else if (ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B")
            {
                if (index == 1)
                {
                    model.MeasureVal = ZCData.RTCRC.ToString();
                }
                else if (index == 2)
                {
                    model.MeasureVal = ZCData.GuoYaRC.ToString();
                }
                else if (index == 3)
                {
                    model.MeasureVal = ZCData.YingJianRC.ToString();
                }
                else if (index == 4)
                {
                    model.MeasureVal = ZCData.DianLiuRC.ToString();
                }
                else if (index == 5)
                {
                    model.MeasureVal = ZCData.CanHXRC.ToString();
                }

                model.Result = model.MeasureVal == model.QualifiedValue;

            }
            else if (ConfigHelper.UdsParameters.jiesuo == "DF_DH1" || ConfigHelper.UdsParameters.jiesuo == "DF_XY-A")
            {
                if (index == 1)
                {
                    model.MeasureVal = ZCData.RTCDF.ToString();
                }
                else if (index == 2)
                {
                    CommonMethod.Sleep(2000);
                    model.MeasureVal = ZCData.GuoYaDF.ToString();
                }
                else if (index == 3)
                {
                    CommonMethod.Sleep(4000);
                    model.MeasureVal = ZCData.YingJianDF.ToString();
                }
                else if (index == 4)
                {
                    CommonMethod.Sleep(3000);
                    model.MeasureVal = ZCData.DianLiuDF.ToString();
                }
                else if (index == 5)
                {

                    model.MeasureVal = ZCData.CanHXDF.ToString();
                }

                model.Result = model.MeasureVal == model.QualifiedValue;

            }
            else
            {
                CommonMethod.Sleep(200);
                //读取唤醒源
                var data = PlayUDSHelper.HexChange(ConfigHelper.UdsParameters.GetHX_DID);
                //string huanxingFangshi = "";
                var temp = PlayUDSHelper.Send(data.ToArray(), 0x22);
                if (temp == null)
                {
                    LogHelper.ShowMsg("读取唤醒源失败");
                    return;
                }
                else
                {
                    if (ConfigHelper.UdsParameters.jiesuo == "M18_3")
                    {
                        string str = "";
                        foreach (var item in temp.Item2)
                        {
                            str += item.ToString("X2") + " ";
                        }
                        LogHelper.ShowMsg(str);
                        model.MeasureVal = int.Parse((temp.Item2[2] & 0x07).ToString("X2")).ToString();
                        model.Result = model.MeasureVal == model.QualifiedValue;
                    }
                    else if (ConfigHelper.UdsParameters.jiesuo == "CN_D7")
                    {
                        string str = "";
                        foreach (var item in temp.Item2)
                        {
                            str += item.ToString("X2") + " ";
                        }
                        LogHelper.ShowMsg(str);
                        model.MeasureVal = int.Parse((temp.Item2[4] & 0x07).ToString("X2")).ToString();
                        model.Result = model.MeasureVal == model.QualifiedValue;
                    }
                    else
                    {
                        string str = "";
                        foreach (var item in temp.Item2)
                        {
                            str += item.ToString("X2") + " ";
                        }
                        LogHelper.ShowMsg(str);
                        model.MeasureVal = int.Parse(temp.Item2[2].ToString("X2")).ToString();
                        model.Result = model.MeasureVal == model.QualifiedValue;
                    }

                    //model.MeasurementStandard = str;
                }
            }

        }

        void GetK(TestResult model)
        {
            CommonMethod.Sleep(200);
            //读取唤醒源
            var data = HexChange(ConfigHelper.UdsParameters.DLB_DID);
            //string huanxingFangshi = "";
            var temp = PlayUDSHelper.Send(data.ToArray(), 0x22);
            if (temp == null)
            {
                LogHelper.ShowMsg("读取唤醒源失败");
                return;
            }
            else
            {
                string str = "";
                foreach (var item in temp.Item2)
                {
                    str += item.ToString("X2") + " ";
                }
                LogHelper.ShowMsg(str);
                model.MeasureVal = temp.Item2[4].ToString("X2") + temp.Item2[5].ToString("X2");
                model.Result = model.MeasureVal != "FFFF";
                //model.MeasurementStandard = str;
            }
        }

        void GetK2(TestResult model, int i)
        {
            CommonMethod.Sleep(200);
            //读取唤醒源
            var data = new byte[] { 0x08, (byte)(0x99 + i) };
            //string huanxingFangshi = "";
            var temp = PlayUDSHelper.Send(data.ToArray(), 0x22);
            if (temp == null)
            {
                LogHelper.ShowMsg("读取唤醒源失败");
                return;
            }
            else
            {
                string str = "";
                foreach (var item in temp.Item2)
                {
                    str += item.ToString("X2") + " ";
                }
                LogHelper.ShowMsg(str);

                model.MeasureVal = ((temp.Item2[4] * 256 + temp.Item2[5]) / 1000.0).ToString("0.000");
                model.Result = (temp.Item2[4] * 256 + temp.Item2[5] > 920) && (temp.Item2[4] * 256 + temp.Item2[5] < 1090);
                //model.MeasurementStandard = str;
            }
        }

        void GetB(TestResult model, int i)
        {
            CommonMethod.Sleep(200);
            //读取唤醒源
            var data = new byte[] { 0x08, (byte)(0x99 + i) };
            //string huanxingFangshi = "";
            var temp = PlayUDSHelper.Send(data.ToArray(), 0x22);
            if (temp == null)
            {
                LogHelper.ShowMsg("读取唤醒源失败");
                return;
            }
            else
            {
                string str = "";
                foreach (var item in temp.Item2)
                {
                    str += item.ToString("X2") + " ";
                }
                LogHelper.ShowMsg(str);

                model.MeasureVal = ((temp.Item2[4] * 256 + temp.Item2[5]) / 1000.0 - 60.0).ToString("0.000");
                model.Result = (((temp.Item2[4] * 256 + temp.Item2[5]) / 1000.0 - 60) > -1.2) && (((temp.Item2[4] * 256 + temp.Item2[5]) / 1000.0 - 60) < 1.2);
                //model.MeasurementStandard = str;
            }
        }
        public static List<byte> HexChange(string hexStr)
        {
            string[] hexParts = hexStr.Split(' ');
            List<byte> byteList = new List<byte>();

            foreach (string part in hexParts)
            {
                if (byte.TryParse(part, System.Globalization.NumberStyles.HexNumber, null, out byte result))
                {
                    byteList.Add(result);
                }
                else
                {
                    Console.WriteLine($"无效的十六进制数: {part}");
                }
            }
            return byteList;

        }
        public bool RTC()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();

            #region rtc唤醒
            XiuMian(1);

            if (ConfigHelper.UdsParameters.jiesuo != "RC_PK1B")
            {
                CommonMethod.Sleep(3000);
            }


            (bool, double) dl;
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 5, threshold: 3);

            if (dl.Item1 == false)
            {
                //LogHelper.ShowMsg("RTC休眠失败");
                AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                throw new Exception("RTC休眠失败");
                //return false;
            }
            else
            {



                dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);
                if (dl.Item1 == false)
                {
                    LogHelper.ShowMsg("RTC唤醒失败");
                    return false;
                }
                return true;
            }
            #endregion
        }


        public bool GuoYa(int flag = 1)
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;

            if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
            {
                CommonMethod.SetN8331(8);
                // 电压设置后要求等待9s，因为下面已经等待了1s，所以这里只等8s
                CommonMethod.Sleep(8000);
            }
            else
            {
                CommonMethod.SetN8331(12.8);
            }
            //Class1.HuanXing(false);
            //发送休眠指令

            if (flag == 1)
            {
                if (ConfigHelper.UdsParameters.jiesuo == "T09_M")
                {
                    if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                    {
                        CommonData.IT6322.SetVol(13.8);
                    }
                    else
                    {
                        CommonData.IT6322.SetVol(13.6);
                    }
                }
                else
                {
                    CommonData.IT6322.SetVol(13.5);
                }


            }
            else
            {

                if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
                {
                    CommonData.IT6322.SetVol(13.4);
                }
                else
                {
                    CommonData.IT6322.SetVol(13);
                }
            }

            CommonMethod.Sleep(1000);


            #region 过压唤醒
            //关闭MOS
            ////MOS控制断开cmd
            //var temp = PlayUDSHelper.MOSControl(MOSEnum.断开);

            //if (temp == false)
            //{
            //    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
            //    throw new Exception("过压唤醒MOS控制断开失败");
            //}
            ////二级休眠
            XiuMian(2);


            dl = CommonMethod.GetSleep2CurrentFromPower(awatiTime: 8, threshold: GetSleepCurrMax("2"));

            if (flag == 1)
            {

                if (dl.Item1 == false)
                {
                    AddSleepCurr("2", dl.Item2);
                    LogHelper.ShowMsg("过压唤醒二级休眠失败");
                    LogHelper.Debug("过压唤醒二级休眠失败");

                }
                else
                {
                    AddSleepCurr("2", dl.Item2);
                    LogHelper.Debug("过压唤醒二级休眠成功");
                }
            }



            NewCanHelper.MOSControlVoltageEnable(true, true, false, gd: false);

            //控制外电压使能


            if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
            {
                CommonMethod.SetN8331(13);
            }
            CommonData.IT6322.SetOutput(true);

            if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97" || ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B" ||
                ConfigHelper.UdsParameters.jiesuo == "DF_XY-A" || ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
            {
                CommonMethod.Sleep(10000);
            }
            else if (ConfigHelper.UdsParameters.jiesuo == "T09_M" || ConfigHelper.UdsParameters.jiesuo == "DF_DH1")
            {
                CommonMethod.Sleep(5000);
            }
            else
            {
                CommonMethod.Sleep(500);
            }

            if (ConfigHelper.UdsParameters.jiesuo == "HQ_C1079")
            {
                CommonMethod.Sleep(2000);
            }
            //控制外电压不使能
            //     CommonMethod.StartSendAwaken();
            //  CommonMethod.Sleep(5000);

            CommonData.IT6322.SetOutput(false);
            NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);

            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("过压唤醒失败");
                LogHelper.Debug("过压唤醒失败");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("过压唤醒成功");
                LogHelper.Debug("过压唤醒成功");
            }


            return true;
            #endregion
        }

        public bool YingJian(int level = 2)
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
            {
                CommonMethod.SetN8331(8);
                // 电压设置后要求等待9s
                CommonMethod.Sleep(9000);
            }

            if (NewCanHelper.WakeOrSleep(false) == false)
            {
                LogHelper.ShowMsg("休眠失败");
                return false;
            }
            var temp = PlayUDSHelper.MOSControl(MOSEnum.断开);
            if (temp == false)
            {
                AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                throw new Exception("过压唤醒MOS控制断开失败");
            }

            #region 硬件唤醒
            if (level == 1)
            {
                XiuMian(1);

                dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 8, threshold: GetSleepCurrMax("1"));
            }
            else
            {
                XiuMian(2);

                dl = CommonMethod.GetSleep2CurrentFromPower(awatiTime: 8, threshold: GetSleepCurrMax("2"));
            }


            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("硬件唤醒休眠失败");
                return false;
            }

            if (ConfigHelper.UdsParameters.REPORT == "GAC_V57")
            {
                CommonMethod.SetN8331(13);
                CommonMethod.Sleep(500);
            }

            if (NewCanHelper.WakeOrSleep(true) == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败");
            }
            if (NewCanHelper.WakeOrSleep(true) == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败");
            }
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败电流过低");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("硬件唤醒成功");
            }

            if (ConfigHelper.UdsParameters.jiesuo == "T09_M" || ConfigHelper.UdsParameters.jiesuo == "CN_D7" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A")
            {
                CommonMethod.Sleep(1000);
            }
            if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
            {
                CommonMethod.Sleep(5000);
            }
            return true;

            #endregion
        }

        public bool DianLiu()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region 电流唤醒

            LogHelper.Debug("进入电流休眠时间");
            XiuMian(1, true);
            //CommonMethod.Sleep(1000);

            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 8, threshold: 10);
            if (dl.Item1 == false)
            {
                AddSleepCurr("1", dl.Item2);
                LogHelper.ShowMsg("电流唤醒休眠失败");
                LogHelper.Debug("电流唤醒休眠失败");
                return false;
            }
            else
            {
                AddSleepCurr("1", dl.Item2);
            }

            NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: true);
            CommonMethod.Sleep(100);
            //控制电流正向采集
            if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_B216" || ConfigHelper.UdsParameters.jiesuo == "ChangAn_C390" || ConfigHelper.UdsParameters.jiesuo == "HQ_C1079" || ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) == "AVATR" ||
                ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "T09_M"  || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B")
            {
                NewCanHelper.CtrolTotalCurrentCollection(false);
            }
            else
            {
                NewCanHelper.CtrolTotalCurrentCollection(true);
            }

            CommonData.N69206H.SetCCMode();
            CommonMethod.Sleep(100);
            CommonData.N69206H.SetOutput(true);
            CommonData.N69206H.SetCCModecur(5);
            //设置电源

            CommonData.M3905D.SetVoltage(1);
            CommonData.M3905D.SetCurrent(5);
            CommonData.M3905D.SetOUTPut(1);
            CommonMethod.Sleep(100);
            NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 20);
            if (ConfigHelper.UdsParameters.jiesuo == "T09_M")
            {
                CommonMethod.Sleep(5000);
            }
            LogHelper.Debug("电流唤醒时间");
            TestResult test = new TestResult();


            //CommonMethod.Sleep(5000);


            CommonData.N69206H.SetOutput(false);
            CommonData.M3905D.SetVoltage(0);
            CommonData.M3905D.SetOUTPut(0);
            NewCanHelper.CloseTotalCurrentCollection();

            LogHelper.ShowMsg("电流唤醒成功");
            LogHelper.Debug("电流唤醒成功");
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("电流唤醒失败");
                LogHelper.Debug("电流唤醒失败");
                return false;
            }

            return true;
            #endregion
        }

        public bool CanHX()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region Can唤醒
            XiuMian(1);
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 8, threshold: 10);

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("Can唤醒休眠失败");
                LogHelper.Debug("Can唤醒休眠失败");
                return false;
            }
            else
            {
                LogHelper.Debug("Can唤醒休眠成功");
            }
            CommonMethod.StartSendAwaken();

            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 20);

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("Can唤醒失败");
                LogHelper.Debug("Can唤醒失败");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("Can唤醒成功");
                LogHelper.Debug("Can唤醒成功");
            }
            //       CommonMethod.Unlock();
            //         CommonMethod.StartSendUnlock();
            return true;
            #endregion
        }



        ///////////////////////////////////////////////////
        ///




        public bool RTCdf()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();

            #region rtc唤醒
            XiuMian(1);

            if (ConfigHelper.UdsParameters.jiesuo != "RC_PK1B")
            {
                CommonMethod.Sleep(3000);
            }


            (bool, double) dl;
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: 3);
            AddSleepCurr("1", dl.Item2, "RTC");
            if (dl.Item1 == false)
            {
                //LogHelper.ShowMsg("RTC休眠失败");
                AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                throw new Exception("RTC休眠失败");
                //return false;
            }
            else
            {



                dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);
                AddWorkCurr(dl.Item2, "RTC");
                if (dl.Item1 == false)
                {
                    LogHelper.ShowMsg("RTC唤醒失败");
                    return false;
                }
                return true;
            }
            #endregion
        }


        public bool GuoYadf(int flag = 1)
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;

            CommonMethod.SetN8331(12.8);
            //Class1.HuanXing(false);
            //发送休眠指令

            if (flag == 1)
            {
                if (ConfigHelper.UdsParameters.jiesuo == "T09_M")
                {
                    CommonData.IT6322.SetVol(13.6);
                }
                else
                {
                    CommonData.IT6322.SetVol(13.5);
                }


            }
            else
            {


                CommonData.IT6322.SetVol(13);
            }

            CommonMethod.Sleep(1000);


            #region 过压唤醒
            //关闭MOS
            ////MOS控制断开cmd
            //var temp = PlayUDSHelper.MOSControl(MOSEnum.断开);

            //if (temp == false)
            //{
            //    AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
            //    throw new Exception("过压唤醒MOS控制断开失败");
            //}
            ////二级休眠
            XiuMian(2);


            dl = CommonMethod.GetSleep2CurrentFromPower(awatiTime: 3, threshold: GetSleepCurrMax("2"));

            if (flag == 1)
            {

                if (dl.Item1 == false)
                {
                    AddSleepCurr("2", dl.Item2, "帮电");
                    LogHelper.ShowMsg("过压唤醒二级休眠失败");

                }
                else
                {
                    AddSleepCurr("2", dl.Item2, "帮电");
                }
            }



            NewCanHelper.MOSControlVoltageEnable(true, true, false, gd: false);

            //控制外电压使能


            CommonData.IT6322.SetOutput(true);


            if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97" || ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B" ||
                 ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
            {
                CommonMethod.Sleep(10000);
            }
            else if (ConfigHelper.UdsParameters.jiesuo == "T09-M" || ConfigHelper.UdsParameters.jiesuo == "DF_XY-A" || ConfigHelper.UdsParameters.jiesuo == "DF_DH1")
            {
                CommonMethod.Sleep(5000);
            }
            else
            {
                CommonMethod.Sleep(500);
            }

            if (ConfigHelper.UdsParameters.jiesuo == "HQ_C1079")
            {
                CommonMethod.Sleep(2000);
            }
            //控制外电压不使能
            //     CommonMethod.StartSendAwaken();
            //  CommonMethod.Sleep(5000);

            CommonData.IT6322.SetOutput(false);
            NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);

            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 1.5, threshold: 50);
            if (flag == 1)
            {
                AddWorkCurr(dl.Item2, "帮电");
            }
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("过压唤醒失败");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("过压唤醒成功");
            }


            return true;
            #endregion
        }

        public bool YingJiandf(int level = 2)
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            if (NewCanHelper.WakeOrSleep(false) == false)
            {
                LogHelper.ShowMsg("休眠失败");
                return false;
            }
            var temp = PlayUDSHelper.MOSControl(MOSEnum.断开);
            if (temp == false)
            {
                AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                throw new Exception("过压唤醒MOS控制断开失败");
            }

            #region 硬件唤醒
            if (level == 1)
            {
                XiuMian(1);

                dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: GetSleepCurrMax("1"));
                AddSleepCurr("1", dl.Item2, "硬线");
            }
            else
            {
                XiuMian(2);

                dl = CommonMethod.GetSleep2CurrentFromPower(awatiTime: 3, threshold: GetSleepCurrMax("2"));
                AddSleepCurr("2", dl.Item2, "硬线");
            }


            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("硬件唤醒休眠失败");
                return false;
            }

            if (NewCanHelper.WakeOrSleep(true) == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败");
            }
            if (NewCanHelper.WakeOrSleep(true) == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败");
            }
            CommonMethod.Sleep(1000);
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 1.5, threshold: 50);
            AddWorkCurr(dl.Item2, "硬线");
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败电流过低");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("硬件唤醒成功");
            }

            if (ConfigHelper.UdsParameters.jiesuo == "T09_M" || ConfigHelper.UdsParameters.jiesuo == "CN_D7" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A")
            {
                CommonMethod.Sleep(1000);
            }
            if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
            {
                CommonMethod.Sleep(5000);
            }
            return true;

            #endregion
        }

        public bool DianLiudf()
        {
           
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region 电流唤醒

            LogHelper.Debug("进入电流休眠时间");
            XiuMian(1, true);
            //CommonMethod.Sleep(1000);

            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: 10);
            if (dl.Item1 == false)
            {
                AddSleepCurr("1", dl.Item2, "电流");
                LogHelper.ShowMsg("电流唤醒休眠失败");
                return false;
            }
            else
            {
                AddSleepCurr("1", dl.Item2, "电流");
            }
            DateTime now = DateTime.Now;
         //   NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: true);
            CommonMethod.Sleep(100);
            //控制电流正向采集
            if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_B216" || ConfigHelper.UdsParameters.jiesuo == "ChangAn_C390" || ConfigHelper.UdsParameters.jiesuo == "HQ_C1079" || ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) == "AVATR" ||
                ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "T09_M" || ConfigHelper.UdsParameters.jiesuo == "WL_C1046" || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B")
            {
                NewCanHelper.CtrolTotalCurrentCollection(false);
            }
            else
            {
                NewCanHelper.CtrolTotalCurrentCollection(true);
            }

            CommonData.N69206H.SetCCMode();
            CommonMethod.Sleep(100);
            CommonData.N69206H.SetOutput(true);
            CommonData.N69206H.SetCCModecur(5);
            //设置电源

            CommonData.M3905D.SetVoltage(1);
            CommonData.M3905D.SetCurrent(5);
            CommonData.M3905D.SetOUTPut(1);
            CommonMethod.Sleep(100);
       //     NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);
            CommonMethod.Sleep(500);

            var dateTime1 = DateTime.Now - now;
            LogHelper.ShowMsg($"设备操时间时间一：{dateTime1.TotalMilliseconds}");
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 1.5, threshold: 20);
            AddWorkCurr(dl.Item2, "电流");
            //if (ConfigHelper.UdsParameters.jiesuo == "T09_M")
            //{
            //    Thread.Sleep(10000);
            //}
            LogHelper.Debug("电流唤醒时间");
            TestResult test = new TestResult();

            DateTime now1 = DateTime.Now;

            CommonData.N69206H.SetOutput(false);
            CommonData.M3905D.SetVoltage(0);
            CommonData.M3905D.SetOUTPut(0);
            NewCanHelper.CloseTotalCurrentCollection();
            var dateTime2 = DateTime.Now - now1;
            LogHelper.ShowMsg($"设备操时间时间二：{dateTime2.TotalMilliseconds}");
            LogHelper.ShowMsg("电流唤醒成功");
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("电流唤醒失败");
                return false;
            }

            return true;
            #endregion
        }

        public bool CanHXdf()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region Can唤醒
            XiuMian(1);
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: 10);
            AddSleepCurr("1", dl.Item2, "CAN");
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("Can唤醒休眠失败");
                return false;
            }
            CommonMethod.StartSendAwaken();
            CommonMethod.Sleep(500);
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 1.5, threshold: 20);
            AddWorkCurr(dl.Item2, "RTC");
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("Can唤醒失败");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("Can唤醒成功");
            }
            //       CommonMethod.Unlock();
            //         CommonMethod.StartSendUnlock();
            return true;
            #endregion
        }

        /// <summary>
        /// V0.5 岚图 VOYAH：0.7A 电流不能唤醒测试（一级休眠注入 0.7A/2s，应不唤醒，功耗≤0.5mA）
        /// </summary>
        public bool NoWake07Adf()
        {
            (bool, double) dl;
            #region 0.7A电流不唤醒
            LogHelper.Debug("进入0.7A不唤醒测试");
            XiuMian(1, true); // 一级休眠（MOS闭合，与电流唤醒一致）

            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: 10);
            if (dl.Item1 == false)
            {
                AddSleepCurr("1", dl.Item2, "0.7A");
                LogHelper.ShowMsg("0.7A休眠失败");
                return false;
            }
            AddSleepCurr("1", dl.Item2, "0.7A");

            // 注入 0.7A 放电电流持续 2s
            if (ConfigHelper.UdsParameters.jiesuo == "ChangAn_B216" || ConfigHelper.UdsParameters.jiesuo == "ChangAn_C390" || ConfigHelper.UdsParameters.jiesuo == "HQ_C1079" || ConfigHelper.UdsParameters.jiesuo.Substring(0, 5) == "AVATR" ||
                ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "T09_M" || ConfigHelper.UdsParameters.jiesuo == "WL_C1046" || ConfigHelper.UdsParameters.jiesuo == "RC_PK1B")
            {
                NewCanHelper.CtrolTotalCurrentCollection(false);
            }
            else
            {
                NewCanHelper.CtrolTotalCurrentCollection(true);
            }

            CommonData.N69206H.SetCCMode();
            CommonMethod.Sleep(100);
            CommonData.N69206H.SetOutput(true);
            CommonData.N69206H.SetCCModecur(0.7);
            CommonData.M3905D.SetVoltage(1);
            CommonData.M3905D.SetCurrent(0.7);
            CommonData.M3905D.SetOUTPut(1);
            CommonMethod.Sleep(2000);

            // 2s 内不应被唤醒（工作电流应保持休眠水平）
            var work = CommonMethod.GetWorkCurrentFromPower(awatiTime: 2, threshold: 30, threshold1: 60);
            bool noWake = !work.Item1;

            CommonData.N69206H.SetOutput(false);
            CommonData.M3905D.SetVoltage(0);
            CommonData.M3905D.SetOUTPut(0);
            NewCanHelper.CloseTotalCurrentCollection();

            // 停止注入后仍应保持休眠电流（功耗≤0.5mA）
            var sleepAfter = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 2, threshold: 10);
            if (sleepAfter.Item1)
            {
                AddSleepCurr("1", sleepAfter.Item2, "0.7A");
            }
            if (noWake && sleepAfter.Item1)
            {
                LogHelper.ShowMsg("0.7A不唤醒成功");
                return true;
            }
            LogHelper.ShowMsg("0.7A不唤醒失败");
            return false;
            #endregion
        }

        /// <summary>
        /// V0.5 岚图 VOYAH：单体过压唤醒测试（一级休眠 13.6V/4×3.4V；随机单体 3.65V 不唤醒、3.75V 唤醒，信号 LBMS_WakeupByCellOverU）
        /// </summary>
        public bool CellOverVoltagedf()
        {
            (bool, double) dl;
            #region 单体过压唤醒
            LogHelper.Debug("进入单体过压唤醒测试");
            CommonMethod.SetN8331(13.6); // 四个单体复位为 3.4V
            XiuMian(1);

            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: 10);
            if (dl.Item1 == false)
            {
                AddSleepCurr("1", dl.Item2, "过压");
                LogHelper.ShowMsg("过压唤醒休眠失败");
                return false;
            }
            AddSleepCurr("1", dl.Item2, "过压");

            // 随机一个单体调到 3.65V（1s），不应唤醒
            CommonData.N8331.SetVol(1, 3.65);
            CommonMethod.Sleep(1000);
            var work1 = CommonMethod.GetWorkCurrentFromPower(awatiTime: 1.5, threshold: 30, threshold1: 60);
            bool noWake = !work1.Item1;

            // 调到 3.75V，应唤醒
            CommonData.N8331.SetVol(1, 3.75);
            var work2 = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 30, threshold1: 60);
            AddWorkCurr(work2.Item2, "过压");

            // 恢复单体电压
            CommonData.N8331.SetVol(1, 3.4);

            if (noWake && work2.Item1)
            {
                LogHelper.ShowMsg("单体过压唤醒成功");
                return true;
            }
            LogHelper.ShowMsg("单体过压唤醒失败");
            return false;
            #endregion
        }

        /// <summary>
        /// V0.5 岚图 VOYAH：单体欠压唤醒测试（一级休眠 13.6V/4×3.4V；随机单体 1.6V 不唤醒、1.45V 唤醒，信号 LBMS_WakeupByHwOverCurrent）
        /// </summary>
        public bool CellUnderVoltagedf()
        {
            (bool, double) dl;
            #region 单体欠压唤醒
            LogHelper.Debug("进入单体欠压唤醒测试");
            CommonMethod.SetN8331(13.6); // 四个单体复位为 3.4V
            XiuMian(1);

            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 3, threshold: 10);
            if (dl.Item1 == false)
            {
                AddSleepCurr("1", dl.Item2, "欠压");
                LogHelper.ShowMsg("欠压唤醒休眠失败");
                return false;
            }
            AddSleepCurr("1", dl.Item2, "欠压");

            // 随机一个单体调到 1.6V（1s），不应唤醒
            CommonData.N8331.SetVol(1, 1.6);
            CommonMethod.Sleep(1000);
            var work1 = CommonMethod.GetWorkCurrentFromPower(awatiTime: 1.5, threshold: 30, threshold1: 60);
            bool noWake = !work1.Item1;

            // 调到 1.45V，应唤醒
            CommonData.N8331.SetVol(1, 1.45);
            var work2 = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 30, threshold1: 60);
            AddWorkCurr(work2.Item2, "欠压");

            // 恢复单体电压
            CommonData.N8331.SetVol(1, 3.4);

            if (noWake && work2.Item1)
            {
                LogHelper.ShowMsg("单体欠压唤醒成功");
                return true;
            }
            LogHelper.ShowMsg("单体欠压唤醒失败");
            return false;
            #endregion
        }





























        ///////////////////////////////
        public bool RTC1068()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();

            #region rtc唤醒
            XiuMian1068(0);


            (bool, double) dl;
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 5, threshold: GetSleepCurrMax("1"));

            if (dl.Item1 == false)
            {
                //LogHelper.ShowMsg("RTC休眠失败");
                AddModelAction(new TestResult() { ChildrenItem = "唤醒源测试失败" });
                throw new Exception("RTC休眠失败");
                //return false;
            }
            else
            {



                dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);
                if (dl.Item1 == false)
                {
                    LogHelper.ShowMsg("RTC唤醒失败");
                    return false;
                }
                return true;
            }
            #endregion
        }


        public bool GuoYa1068()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;



            //二级休眠
            XiuMian1068(2);
            dl = CommonMethod.GetSleep2CurrentFromPower(awatiTime: 5, threshold: GetSleepCurrMax("2"));

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("过压唤醒二级休眠失败");
                return false;
            }
            else
            {
                AddSleepCurr("2", dl.Item2);
            }



            //控制外电压使能
            NewCanHelper.MOSControlVoltageEnable(true, true, false, gd: false);
            CommonData.IT6322.SetVol(13.7);
            CommonData.IT6322.SetOutput(true);

            CommonMethod.Sleep(1000);
            //控制外电压不使能
            CommonData.IT6322.SetOutput(false);


            NewCanHelper.MOSControlVoltageEnable(true, false, false, gd: false);
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("过压唤醒失败");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("过压唤醒成功");
            }

            return true;

        }

        public bool YingJian1068()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region 硬件唤醒
            XiuMian1068(1);
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 5, threshold: GetSleepCurrMax("1"));

            if (dl.Item1 == false)
            {
                AddSleepCurr("1", dl.Item2);
                LogHelper.ShowMsg("硬件唤醒休眠失败");
                return false;
            }
            else
            {
                AddSleepCurr("1", dl.Item2);
            }
            if (NewCanHelper.WakeOrSleep(true) == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败");
            }
            if (NewCanHelper.WakeOrSleep(true) == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败");
            }
            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 50);
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("硬件唤醒失败电流过低");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("硬件唤醒成功");
            }

            return true;

            #endregion
        }

        public bool DianLiu1068()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region 电流唤醒

            XiuMian1068(1, true);
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 5, threshold: 10);

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("电流唤醒休眠失败");
                return false;
            }

            CommonData.N69206H.SetOutput(false);
            CommonMethod.Sleep(100);
            CommonData.N69206H.SetCCMode();
            CommonMethod.Sleep(100);
            CommonData.N69206H.SetOutput(true);

            CommonData.N69206H.SetCCModecur(1);
            //设置电源
            CommonData.M3905D.SetOUTPut(1);
            CommonData.M3905D.SetVoltage(1);
            CommonData.M3905D.SetCurrent(1);
            //      CommonMethod.Sleep(1000);
            //控制电流正向采集

            NewCanHelper.CtrolTotalCurrentCollection(true);




            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 20);

            //Thread.Sleep(2000);

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("电流唤醒失败");
                return false;
            }
            CommonData.M3905D.SetVoltage(0);
            CommonData.M3905D.SetOUTPut(0);
            CommonData.N69206H.SetOutput(false);
            NewCanHelper.CloseTotalCurrentCollection();
            LogHelper.ShowMsg("电流唤醒成功");


            return true;
            #endregion
        }

        public bool CanHX1068()
        {
            DateTime now = DateTime.Now;
            List<byte> data = new List<byte>();
            (bool, double) dl;
            #region Can唤醒
            XiuMian1068(1);
            dl = CommonMethod.GetSleep1CurrentFromPower(awatiTime: 5, threshold: 10);

            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("Can唤醒休眠失败");
                return false;
            }
            CommonMethod.StartSendAwaken();

            dl = CommonMethod.GetWorkCurrentFromPower(awatiTime: 8, threshold: 20);
            if (dl.Item1 == false)
            {
                LogHelper.ShowMsg("Can唤醒失败");
                return false;
            }
            else
            {
                LogHelper.ShowMsg("Can唤醒成功");
            }
            //       CommonMethod.Unlock();
            //         CommonMethod.StartSendUnlock();
            return true;
            #endregion
        }

        List<TestResult> sleepCurrResult = new List<TestResult>();
        public void AddSleepCurr(string level, double curr, string XMN = "")
        {
            var par = CommonData.TestParameters.FirstOrDefault(m => m.Extend1 == level && m.MedthodName.ToLower() == "SleepingCurrent".ToLower());
            if (par == null)
            {
                LogHelper.Debug("休眠电流参数未配置");
            }
            else
            {
                if (isTestSleepCurr == true)
                {
                    TestResult model = new TestResult();
                    model.MeasureVal = curr.ToString("0.000");
                    model.Result = double.Parse(model.MeasureVal) <= par.MaxVal && double.Parse(model.MeasureVal) >= par.MinVal;
                    model.ChildrenItem = XMN + level + "级休眠电流";
                    model.MeasurementStandard = par.MeasurementStandard;
                    sleepCurrResult.Add(model);
                }
            }
        }

        public void AddWorkCurr(double curr, string XMN)
        {
            var par = CommonData.TestParameters.FirstOrDefault(m => m.MedthodName.ToLower() == "WorkingCurrent".ToLower());
            if (par == null)
            {
                LogHelper.Debug("休眠电流参数未配置");
            }
            else
            {
                if (isTestSleepCurr == true)
                {
                    TestResult model = new TestResult();
                    model.MeasureVal = curr.ToString("0.000");
                    model.Result = double.Parse(model.MeasureVal) <= par.MaxVal && double.Parse(model.MeasureVal) >= par.MinVal;
                    model.ChildrenItem = XMN + "工作电流";
                    model.MeasurementStandard = par.MeasurementStandard;
                    sleepCurrResult.Add(model);
                }
            }
        }
        public double GetSleepCurrMax(string level)
        {
            var par = CommonData.TestParameters.FirstOrDefault(m => m.Extend1 == level && m.MedthodName.ToLower() == "SleepingCurrent".ToLower());
            if (par == null)
            {
                LogHelper.Debug("休眠电流参数未配置");
                return 0;
            }
            else
            {
                return par.MaxVal.Value;
            }
        }

        /**
         * 打开电压/电流采集回路，如果不开，则会掉1v左右电压
         */
        public bool OopenAcqCircuit()
        {
            List<bool> results = new List<bool>(4);
            results.Add(CommonData.Relay.SetRelayCard1(18, true));
            results.Add(CommonData.Relay.SetRelayCard1(19, true));
            results.Add(CommonData.Relay.SetRelayCard1(20, true));
            results.Add(CommonData.Relay.SetRelayCard1(21, true));
            LogHelper.Debug($"电压回采继电器打开:{results.ToArray()}");
            return results.All(x => x);
        }


        /**
         * 关闭电压/电流采集回路
         */
        public bool CloseAcqCircuit()
        {
            List<bool> results = new List<bool>(4);
            results.Add(CommonData.Relay.SetRelayCard1(18, false));
            results.Add(CommonData.Relay.SetRelayCard1(19, false));
            results.Add(CommonData.Relay.SetRelayCard1(20, false));
            results.Add(CommonData.Relay.SetRelayCard1(21, false));
            LogHelper.Debug($"电压回采继电器关闭:{results.ToArray()}");
            return results.All(x => !x);
        }
    }
}
