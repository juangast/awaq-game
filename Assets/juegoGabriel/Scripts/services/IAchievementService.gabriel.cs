using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAchievementService{
    public Task<List<Achievement>> GetAchievementList();
    public Task<List<Achievement>> GetPlayerAchievements(int playerId);
    public Task<bool> UnlockAchievement(int playerId);
    public Task<UnityEngine.Sprite> DownloadImage(string path);
}