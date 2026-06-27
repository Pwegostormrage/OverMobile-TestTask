using System;
using UnityEngine;

[Serializable]
public struct LeaderboardEntry
{
    [SerializeField] private int _rank;
    [SerializeField] private string _playerName;
    [SerializeField] private int _score;
    [SerializeField] private int _league;
    [SerializeField] private bool _localPlayer;

    public int Rank => _rank;
    public string PlayerName => _playerName;
    public int Score => _score;
    public int League => _league;
    public bool IsLocalPlayer => _localPlayer;

    public LeaderboardEntry(int rank, string playerName, int score, int league, bool localPlayer)
    {
        this._rank = rank;
        this._playerName = playerName;
        this._score = score;
        this._league = league;
        this._localPlayer = localPlayer;
    }
}
