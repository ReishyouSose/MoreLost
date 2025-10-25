using Duckov;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using UnityEngine;
using static Duckov.DeadBodyManager;

namespace MoreLost.Scripts
{
    [HarmonyPatch(typeof(DeadBodyManager))]
    public static class DeadBodyManagerPatch
    {
        [HarmonyPatch(nameof(AppendDeathInfo)), HarmonyPrefix]
        private static void AppendDeathInfo(List<DeathInfo> ___deaths)
        {
            for (int i = ___deaths.Count - 1; i >= 0; i--)
            {
                if (___deaths[i].touched)
                {
                    ___deaths.RemoveAt(i);
                    Debug.Log($"remove touched death at {i}");
                }
            }
        }

        [HarmonyPatch(nameof(AppendDeathInfo)), HarmonyTranspiler]
        private static List<CodeInstruction> AppendDeathInfo(IEnumerable<CodeInstruction> codes)
        {
            var list = codes.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                var code = list[i];
                if (code.opcode != OpCodes.Callvirt)
                    continue;
                if (!code.operand.ToString().Contains("SaveDeadbodyCount"))
                    continue;
                list.InsertRange(i + 1, new CodeInstruction[]
                {
                    new CodeInstruction(OpCodes.Pop),
                    new CodeInstruction(OpCodes.Ldc_I4_S, 10)
                });
                break;
            }
            return list;
        }
    }
}
