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
    public class KeyWrite : DetectBase
    {
        public override bool Start(IEnumerable<TestParameter> pars)
        {
             LogHelper.Debug("------密钥注入------");
            //model.
            CommonMethod.Unlock();

            bool result;

            if(ConfigHelper.UdsParameters.jiesuo == "AVATR_E518")
            {
                result = PlayUDSHelper.Keywrite();
            }
            else
            {
                result = PlayUDSHelper.Keywrite1();
            }

                AddModelAction(new TestResult()
                {
                    StartTime = DateTime.Now,
                    EndTime = DateTime.Now,
                    ChildrenItem = "密钥注入",

                    MeasureVal = result ? "注入成功" : "注入失败",
                    Result = result,
                    QualifiedValue = "密钥注入"
                });


            PlayUDSHelper.Reset();
            CommonMethod.Sleep(5000);
            CommonData.TestCount++;
            return true;
        }
    }
}
