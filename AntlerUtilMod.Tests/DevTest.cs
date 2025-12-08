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
    }
}
