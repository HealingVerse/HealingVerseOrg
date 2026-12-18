using UnityEngine;

public static class Config
{
    static readonly int[] Pairs = { 4, 6, 8, 10 };   // 각 레벨 카드 쌍
    static readonly int[] Times = { 60, 85, 110, 140 }; // 각 레벨 시간
    static readonly int[] Hints = { 2, 2, 1, 1 };    // 각 레벨 힌트 수

    public static int GetPairs(int level) => Pairs[Mathf.Clamp(level - 1, 0, Pairs.Length - 1)];
    public static int GetTime(int level) => Times[Mathf.Clamp(level - 1, 0, Times.Length - 1)];
    public static int GetHints(int level) => Hints[Mathf.Clamp(level - 1, 0, Hints.Length - 1)];
}
