# 双人音乐编排场景

[DuelChoreoScene.tscn](DuelChoreoScene.tscn) 使用[场景控制器](DuelChoreoScene.cs)加载两份音乐提示表，调用[编排核心](../../../core/Duel/README.md)生成两套时间表。按 1 或 2 切换，场景按当前帧绘制双方与武器。

场景参数 `check` 运行检查，`capture song_a <已有目录>` 或 `capture song_b <已有目录>` 导出逐帧 PNG 和由 [DuelAudioSynth](DuelAudioSynth.cs) 生成的 audio.wav。输出放在 scratch 下。
