using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Test
{
    [AddComponentMenu("Test/StatTest")]
    public class StatTest : MonoBehaviour
    {
        [ContextMenu("Test")]
        private void Test()
        {
            Debug.Log("<color=yellow>[StatTest] Start</color>");

            var stat = ScriptableObject.CreateInstance<Stat>();
            stat.MaxValue = float.MaxValue;

            stat.SetBonusValue("Test", 10f);
            Debug.Assert(stat.ContainsBonusValue("Test"), "Test Bonus Value가 없습니다.");
            Debug.Assert(Mathf.Approximately(stat.GetBonusValue("Test"), 10f), "Stat의 Test Bonus Value가 10이 아닙니다.");
            Debug.Log($"Test Bonus Value: {stat.GetBonusValue("Test")}");

            Debug.Assert(stat.RemoveBonusValue("Test"), "Test Bonus Value의 삭제 실패");
            Debug.Assert(!stat.ContainsBonusValue("Test"), "Test Bonus Value를 삭제하였으나 아직 남아있습니다.");
            Debug.Log("Remove Test Bonus Value");

            stat.SetBonusValue("Test", "Test2", 10f);
            Debug.Assert(stat.ContainsBonusValue("Test", "Test2"), "Test-Test2 Bonus Value가 없습니다.");
            Debug.Assert(Mathf.Approximately(stat.GetBonusValue("Test", "Test2"), 10f), "Test-Test2 Bonus Value가 10이 아닙니다.");
            Debug.Log($"Test-Test2 Bonus Value: {stat.GetBonusValue("Test", "Test2")}");

            Debug.Assert(stat.RemoveBonusValue("Test", "Test2"), "Test-Test2 Bonus Value의 삭제 실패");
            Debug.Assert(!stat.ContainsBonusValue("Test", "Test2"), "Test-Test2 Bonus Value를 삭제하였으나 아직 남아있습니다.");
            Debug.Log("Remove Test-Test2 Bonus Value");

            stat.RemoveBonusValue("Test");
            Debug.Log("Remove Test Bonus Value");

            stat.SetBonusValue("Test", 100f);
            Debug.Log("Set Test Bonus: " + stat.GetBonusValue("Test"));
            stat.SetBonusValue("Test2", 100f);
            Debug.Log("Set Test2 Bonus: " + stat.GetBonusValue("Test2"));
            Assert.IsTrue(Mathf.Approximately(stat.BonusValue, 200f), "Bonus Value의 합계가 200이 아닙니다.");
            Debug.Log($"Total Bonus Value: {stat.BonusValue}");

            stat.DefaultValue = 100f;
            Debug.Log("Set Default Value: " + stat.DefaultValue);
            Debug.Assert(Mathf.Approximately(stat.Value, 300f), "Total Value가 300이 아닙니다.");
            Debug.Log($"Value: {stat.Value}");

            stat.SetBonusScale("Test", 0.1f);
            Debug.Log("Set Test Scale: " + stat.GetBonusScale("Test"));
            Debug.Assert(Mathf.Approximately(stat.GetBonusScale("Test"), 0.1f), "Stat의 Test Bonus Scale이 0.1이 아닙니다.");
            Debug.Assert(Mathf.Approximately(stat.Value, 330f), "Total Value가 330이 아닙니다.");

            Debug.Log($"Value: {stat.Value}");

            if (Application.isPlaying)
                Destroy(stat);
            else
                DestroyImmediate(stat);

            Debug.Log("<color=green>[StatTest] Success</color>");
        }
    }
}