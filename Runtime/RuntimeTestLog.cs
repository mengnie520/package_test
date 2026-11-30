using UnityEngine;

namespace com.company.test.runtime
{
    public static class RuntimeTestLog
    {
        public static void Log(string msg)
        {
            Debug.Log("RuntimeTestLog: " + msg);
        }
    }
}