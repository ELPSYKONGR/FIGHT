$ErrorActionPreference = 'Stop'
$dest = 'reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742'
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path 'src/core/bin/Debug/net10.0/FlashManFight.Core.dll'))
$ctor = $assembly.GetType('FlashManFight.Core.Solo.SparkyTrack+Mark').GetConstructors()[0]
$solve = $assembly.GetType('FlashManFight.Core.Solo.SparkyStudy').GetMethod('solve',[Reflection.BindingFlags]'Static, NonPublic')
$size = [FlashManFight.Core.Solo.SparkyStudy]::dimensions($true)
$source = Get-Content "$dest/samples.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$keys = 'Head','Chest','Hip','ElbowA','WristA','ElbowB','WristB','KneeA','KneeB','FootA','FootB'
$cases = foreach ($clip in $source.samples) {
  foreach ($factor in 0.8,0.52) {
    $origin = [Numerics.Vector2]::new($clip.rows[0].hip[0],($(if ($clip.window -eq '伸腿保持') {375.22} else {385})))
    $rows = foreach ($r in $clip.rows) {
      $argsMark = [Collections.Generic.List[object]]::new()
      $argsMark.Add([int]$r.j)
      $argsMark.Add([single]0)
      $valid = $true
      foreach ($key in $keys) {
        $p = $r.local.$key
        if ($null -eq $p) { $valid = $false; break }
        $x = $p[0] + $r.hip[0]
        $y = $p[1] + $r.hip[1]
        if ($clip.window -eq '伸腿保持' -and $key -eq 'FootA') { $x = 285.71; $y = 375.22 }
        $argsMark.Add([Numerics.Vector2]::new($x,$y))
      }
      if (!$valid) { continue }
      $keyframe = $ctor.Invoke($argsMark.ToArray())
      $fit = $solve.Invoke($null,[object[]]@($keyframe,$size,$origin,[single]$factor,[Numerics.Vector2]::new(-9,9)))
      $pts = $fit.Pose.points()
      $bones = @(@(5,6,64),@(6,7,62),@(10,11,46),@(11,12,44),@(13,14,64),@(14,15,62),@(18,19,46),@(19,20,44))
      $errs = foreach ($bone in $bones) { [math]::Abs([Numerics.Vector3]::Distance($pts[$bone[0]],$pts[$bone[1]]) - $bone[2]) }
      $xyz = foreach ($pt in $pts) { ,@([math]::Round($pt.X,4),[math]::Round($pt.Y,4),[math]::Round($pt.Z,4)) }
      [ordered]@{ j=$r.j; s=$r.source_s; head_error=[math]::Round($fit.HeadError,3); hip_error=[math]::Round($fit.HipError,3); bone_error=($errs|Measure-Object -Maximum).Maximum; xyz=$xyz }
    }
    [ordered]@{clip=$clip.window; actor=$clip.id; hz=$clip.rate; scale=$factor; samples_total=$clip.rows.Count; valid=@($rows).Count; peak_head=($rows.head_error|Measure-Object -Maximum).Maximum; peak_hip=($rows.hip_error|Measure-Object -Maximum).Maximum; peak_bone=($rows.bone_error|Measure-Object -Maximum).Maximum; frames=@($rows)}
  }
}
$data = [ordered]@{method='读取工程构建的 FlashManFight.Core，使用 SparkyStudy.solve 和项目标准骨长。输入为去背景的屏幕估读点，A 映射 Right 仅作试算。Y 向上，Z 符号由求解器假定。原片深度未知。0.80 按头径估计，0.52 按伸腿长度估计。参考地面 375.22 或 385。只在伸腿保持区间固定 FootA。缺任一标记的样本跳过。误差单位为项目单位。'; points='Pelvis Spine Chest Neck Head HipA KneeA AnkleA SoleA ToeA ShoulderA ElbowA WristA HipB KneeB AnkleB SoleB ToeB ShoulderB ElbowB WristB'; assembly_sha256=(Get-FileHash $assembly.Location).Hash; cases=$cases }
$data | ConvertTo-Json -Depth 12 -Compress | Set-Content -LiteralPath "$dest/rig_study.json" -Encoding utf8
$cases | ForEach-Object { [pscustomobject]$_ } | Select-Object clip,actor,hz,scale,samples_total,valid,peak_head,peak_hip,peak_bone | Format-Table -AutoSize
