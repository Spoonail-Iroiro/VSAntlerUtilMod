using AntlerUtilMod.Core;
using AntlerUtilMod.Items;
using HarmonyLib;

namespace AntlerUtilMod.Tests {
    public class MyTestClass {
        int a = 0;

        int AProp {
            get { return a; }
            set { a = value; }
        }

        public MyTestClass(int a) {
            this.a = a;
        }

        private void ShowMyMember(string message) {
            Console.WriteLine($"{a} {message}");
        }
    }


    [TestClass]
    public sealed class Test1 {
        [TestMethod]
        public void TestMethod1() {
            var methodInfo = AccessTools.Method(typeof(MyTestClass), "ShowMyMember");
            var showMyMemberMethod = AccessTools.MethodDelegate<Action<MyTestClass, string>>(methodInfo);
            var inst = new MyTestClass(3);
            showMyMemberMethod(inst, "hi");

            var APropSetter = AccessTools.MethodDelegate<Action<MyTestClass, int>>(AccessTools.PropertySetter(typeof(MyTestClass), "AProp"));

            APropSetter(inst, 4);

            showMyMemberMethod(inst, "hello");

            var handler = MethodInvoker.GetHandler(methodInfo);
        }

        [TestMethod]
        public void TestCoolTimeCalc() {
            int currentYear = 10;
            int currentMonth = 6;
            int currentDay = 8;
            double currentHour = 23.0;

            int daysPerMonths = 9;
            int hoursPerDay = 24;
            int monthsPerYear = 12;

            var totalMonths = 1.0 * currentYear * monthsPerYear + 1.0 * currentMonth + 1.0 * currentDay / daysPerMonths + currentHour / hoursPerDay / daysPerMonths;

            var startOfYear = (int)(totalMonths / monthsPerYear) * monthsPerYear;

            var coolTimeTotalMonths = ForceShedController.CalcAntlerCoolTimeUntilTotalMonths(
                7.0,
                Vintagestory.API.Common.EnumHemisphere.North,
                totalMonths,
                startOfYear
            );

            Console.Write($"{coolTimeTotalMonths - totalMonths}");

        }
    }

}
