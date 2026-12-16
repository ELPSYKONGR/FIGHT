# 双人动作编排

[MusicCueSheet](MusicCueSheet.cs) 提供音乐提示，[SaberDuelLibrary](SaberDuelLibrary.cs) 提供 [DuelExchangeBlock](DuelExchangeBlock.cs) 动作块。[DuelChoreographer.compose](DuelChoreographer.cs) 将二者编排成时间表，场景用 CompiledDuel.sample 在同一帧取得双方姿态。

[StickPose](StickPose.cs)、[StickRig](StickRig.cs)、[MonotoneCurve](MonotoneCurve.cs) 和 [Vec2](Vec2.cs) 负责姿态、几何与插值。[DuelVerifier](DuelVerifier.cs) 核验编排结果；绘制和声音由[桌面场景](../../desktop/experiments/duel-choreo/README.md)负责。
