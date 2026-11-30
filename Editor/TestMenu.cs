using UnityEditor;
using com.company.test.runtime;

namespace com.company.test.editor
{
    public class TestMenu
    {
        [MenuItem("PackageTest/TestLog")]
        public static void TestLog()
        {
            RuntimeTestLog.Log("TestLog");
        }
    }
}