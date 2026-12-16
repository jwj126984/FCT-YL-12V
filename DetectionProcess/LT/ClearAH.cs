    using AllData;
using Common;
using Common.UDS;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DetectionProcess.LT
{
    public class ClearAH : DetectBase
    {
        public override bool Start(IEnumerable<TestParameter> pars)
        {
            if (ConfigHelper.UdsParameters.jiesuo == "VOYAH_H47A" || ConfigHelper.UdsParameters.jiesuo == "VOYAH_H97")
            {
                CommonMethod.Unlock();
                bool sent; byte[] response;
                bool passed = PlayUDSHelper.VoyahClearWithResponse(true, out sent, out response);
                AddModelAction(new TestResult { ChildrenItem = "清除累积充放电AH",MeasureVal = "05 31 01 64 81 01", Result = sent });
                AddModelAction(new TestResult { ChildrenItem = "UDS响应清除累计充放电AH结果", QualifiedValue = "05 71 01 64 81 00", MeasurementStandard = "05 71 01 64 81 00", MeasureVal = FormatClearResponse(response), Result = passed });
                CommonData.TestCount++;
                return passed;
            }
            var model = new TestResult() { ChildrenItem = "清除累积充放电AH" };

            if (ConfigHelper.UdsParameters.jiesuo == "WL_F710S")
            {
                CommonData.TestCount++;
                return true;
            }
            if (ConfigHelper.UdsParameters.jiesuo == "CN_D7")
            {
                CommonMethod.Unlock();
                PlayUDSHelper.ClearAH();



                var ahc = ZCData.AHC;

                var ahf = ZCData.AHF;

                model.ChildrenItem = "充电AH数";
                model.MeasurementStandard = "<2";
                model.MeasureVal = ahc.ToString();
                model.Result = ahc < 2;
                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "放电AH数";
                model.MeasurementStandard = "<2";
                model.MeasureVal = ahf.ToString();
                model.Result = ahf < 2;
                AddModelAction(model);

                CommonData.TestCount++;
                return true;
            }

            if(ConfigHelper.UdsParameters.jiesuo == "RC_PK1B" || ConfigHelper.UdsParameters.jiesuo == "RC_PK2C" || ConfigHelper.UdsParameters.jiesuo == "LINKTOUR_LL01" )
            {
                CommonMethod.Unlock();
                PlayUDSHelper.ClearAH();

                var ahc = ZCData.AHCS;

                var ahf = ZCData.AHFS;

                model.ChildrenItem = "充电AH数";
                model.MeasurementStandard = "<1";
                model.MeasureVal = ahc.ToString();
                model.Result = ahc < 1;
                AddModelAction(model);

                model = new TestResult();
                model.ChildrenItem = "放电AH数";
                model.MeasurementStandard = "<1";
                model.MeasureVal = ahf.ToString();
                model.Result = ahf < 1;
                AddModelAction(model);

                CommonData.TestCount++;
                return true;
            }
            LogHelper.Debug("------清除累积充放电AH------");
            //model.
            CommonMethod.Unlock();
            if (PlayUDSHelper.ClearAH())
            {
                model.Result = true;
                AddModelAction(model);
            }
            else
            {
                model.Result = false;
                AddModelAction(model);
                return false;
            }
            CommonData.TestCount++;
            return true;
        }

        internal static string FormatClearResponse(byte[] response)
        {
            if (response == null || response.Length == 0) return "无有效响应";
            int count = Math.Min(response.Length, 1 + response[0]);
            return BitConverter.ToString(response, 0, count).Replace("-", " ");
        }
    }
}
