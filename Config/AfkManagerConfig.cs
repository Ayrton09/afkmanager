using System.Text.Json.Serialization;
using CounterStrikeSharp.API.Core;

namespace AfkManager.Config;

public sealed class AfkManagerConfig : BasePluginConfig
{
    // Without the name here the override is written a second time as "Version".
    [JsonPropertyName("ConfigVersion")]
    public override int Version { get; set; } = 7;

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("check_interval_seconds")]
    public float CheckIntervalSeconds { get; set; } = 5.0f;

    [JsonPropertyName("spawn_warning_time_seconds")]
    public float SpawnWarningTimeSeconds { get; set; } = 10.0f;

    [JsonPropertyName("spawn_move_to_spectator_time_seconds")]
    public float SpawnMoveToSpectatorTimeSeconds { get; set; } = 15.0f;

    [JsonPropertyName("warning_time_seconds")]
    public float WarningTimeSeconds { get; set; } = 30.0f;

    [JsonPropertyName("move_to_spectator_time_seconds")]
    public float MoveToSpectatorTimeSeconds { get; set; } = 90.0f;

    [JsonPropertyName("kick_time_seconds")]
    public float KickTimeSeconds { get; set; } = 0.0f;

    [JsonPropertyName("no_team_move_to_spectator_time_seconds")]
    public float NoTeamMoveToSpectatorTimeSeconds { get; set; } = 10.0f;

    [JsonPropertyName("no_team_kick_time_seconds")]
    public float NoTeamKickTimeSeconds { get; set; } = 0.0f;

    [JsonPropertyName("repeat_warning_interval_seconds")]
    public float RepeatWarningIntervalSeconds { get; set; } = 5.0f;

    [JsonPropertyName("min_players")]
    public int MinPlayers { get; set; } = 0;

    [JsonPropertyName("kick_min_players")]
    public int KickMinPlayers { get; set; } = 0;

    [JsonPropertyName("warning_sound")]
    public string WarningSound { get; set; } = string.Empty;

    /// <summary>
    /// The warning_sound value Normalize turned off because it had characters a sound path never
    /// has, so it cannot add a second command to the client's console line. Null when accepted.
    /// </summary>
    [JsonIgnore]
    public string? RejectedWarningSound { get; private set; }

    [JsonPropertyName("ignore_bots")]
    public bool IgnoreBots { get; set; } = true;

    [JsonPropertyName("ignore_spectators")]
    public bool IgnoreSpectators { get; set; } = true;

    [JsonPropertyName("admin_immunity")]
    public bool AdminImmunity { get; set; } = false;

    [JsonPropertyName("admin_immunity_flags")]
    public List<string> AdminImmunityFlags { get; set; } = ["@css/generic"];

    [JsonIgnore]
    public string[] AdminImmunityFlagsArray { get; private set; } = ["@css/generic"];

    [JsonPropertyName("log_actions")]
    public bool LogActions { get; set; } = false;

    public void Normalize()
    {
        CheckIntervalSeconds = Math.Clamp(CheckIntervalSeconds, 1.0f, 60.0f);
        SpawnWarningTimeSeconds = NormalizeThreshold(SpawnWarningTimeSeconds);
        SpawnMoveToSpectatorTimeSeconds = NormalizeThreshold(SpawnMoveToSpectatorTimeSeconds);
        WarningTimeSeconds = NormalizeThreshold(WarningTimeSeconds);
        MoveToSpectatorTimeSeconds = NormalizeThreshold(MoveToSpectatorTimeSeconds);
        KickTimeSeconds = NormalizeThreshold(KickTimeSeconds);
        NoTeamMoveToSpectatorTimeSeconds = NormalizeThreshold(NoTeamMoveToSpectatorTimeSeconds);
        NoTeamKickTimeSeconds = NormalizeThreshold(NoTeamKickTimeSeconds);
        RepeatWarningIntervalSeconds = NormalizeThreshold(RepeatWarningIntervalSeconds);
        MinPlayers = Math.Clamp(MinPlayers, 0, 64);
        KickMinPlayers = Math.Clamp(KickMinPlayers, 0, 64);

        WarningSound = WarningSound?.Trim() ?? string.Empty;
        RejectedWarningSound = null;
        if (!WarningSound.All(IsSoundPathCharacter))
        {
            RejectedWarningSound = WarningSound;
            WarningSound = string.Empty;
        }

        AdminImmunityFlags ??= [];
        AdminImmunityFlags = AdminImmunityFlags
            .Where(flag => !string.IsNullOrWhiteSpace(flag))
            .Select(flag => flag.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        AdminImmunityFlagsArray = AdminImmunityFlags.ToArray();
    }

    // Derived from the times above; not written to the config file.
    [JsonIgnore]
    public bool IsSpawnMoveEnabled => SpawnMoveToSpectatorTimeSeconds > 0;

    [JsonIgnore]
    public bool IsMoveEnabled => MoveToSpectatorTimeSeconds > 0;

    [JsonIgnore]
    public bool IsKickEnabled => KickTimeSeconds > 0;

    [JsonIgnore]
    public bool IsNoTeamMoveEnabled => NoTeamMoveToSpectatorTimeSeconds > 0;

    [JsonIgnore]
    public bool IsNoTeamKickEnabled => NoTeamKickTimeSeconds > 0;

    [JsonIgnore]
    public bool IsRepeatWarningEnabled => RepeatWarningIntervalSeconds > 0;

    [JsonIgnore]
    public int RepeatWarningIntervalSecondsInt => Math.Max(1, (int)Math.Round(RepeatWarningIntervalSeconds));

    private static bool IsSoundPathCharacter(char character)
    {
        return char.IsAsciiLetterOrDigit(character) || character is '_' or '-' or '.' or '/';
    }

    private static float NormalizeThreshold(float value)
    {
        return value <= 0 ? -1.0f : value;
    }
}
