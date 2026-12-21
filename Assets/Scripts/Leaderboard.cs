/* 暫停本機排行榜，保留原始程式碼供後續參考。
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Leaderboard
{
    private const string Key = "Christmas.Top5";
    [Serializable]
    public struct Entry
    {
        public string name;
        public int score;
    }

    [SerializeField] private List<Entry> entries = new List<Entry>();
    public IReadOnlyList<Entry> Entries => entries;
    public static Leaderboard Load() =>
        JsonUtility.FromJson<Leaderboard>(PlayerPrefs.GetString(Key, "")) ?? new Leaderboard();

    public int Record(string player, int score)
    {
        int rank = entries.FindIndex(e => e.score < score);
        if (rank < 0) rank = entries.Count;
        if (rank >= 5) return -1;
        entries.Insert(rank, new Entry { name = player, score = score });
        if (entries.Count > 5) entries.RemoveAt(5);
        Save();
        return rank;
    }

    public void Rename(int rank, string player)
    {
        var entry = entries[rank];
        entry.name = player;
        entries[rank] = entry;
        Save();
    }

    private void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }
}
*/
