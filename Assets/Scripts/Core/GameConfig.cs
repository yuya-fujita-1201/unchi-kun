using UnityEngine;

namespace Unchikun.Core
{
    public static class GameConfig
    {
        public const float Tile = 1f;

        public const float Gravity = -30f;
        public const float GravityScale = 3.0f;
        public const float JumpV = 16f;
        public const float JumpVSmall = 10f;
        public const float MaxFall = 20f;
        public const float MoveAccel = 30f;
        public const float MoveMax = 6.5f;
        public const float Friction = 0.82f;
        public const float VariableJumpCap = 6f;

        public const float PlayerWidth = 0.83f;
        public const float PlayerHeight = 1.17f;

        public const int StartLives = 3;
        public const int StartTime = 300;
        public const float InvincibleDuration = 1.5f;
        public const float CoyoteTime = 0.1f;
        public const float JumpBuffer = 0.1f;

        public const int ScoreTP = 100;
        public const int ScoreStomp = 200;
        public const int ScoreWashlet = 300;
        public const int ScoreStar = 1000;
        public const int ScoreTimeBonus = 10;

        public const float WashletShield = 5f;
        public const float StarShield = 7f;

        public const int LogicalWidth = 960;
        public const int LogicalHeight = 624;
        public const int PixelsPerUnit = 48;

        public const float CameraFollowLerp = 0.14f;
        public const float CameraLeftOffsetRatio = 0.35f;
    }
}
