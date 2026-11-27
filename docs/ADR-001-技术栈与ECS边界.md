# ADR-001：阶段 A 技术栈与 ECS 边界

2026-11-27。**已用于本地工程探针；不是产品技术定版或业务规则审定。** 依据：[立项书 §3](../立项/项目立项书.md)、[工程标准正文 v2.4 §13.6、§21](../立项/AIrules/工程开发通用标准ENGINEERING_STANDARD_ENHANCED_v2.1.md)、[规则包 AX-01](../立项/AIrules/README.md)。

## 为什么这样分层

作者要的是一条可以反复调整的短片。换竖屏构图或只换配色，不该让原先的落空变成命中；若换装改变握点或有效长度，才需要重新求解。先验证最小链路：预览与录制各自运行同一夹具、使用同一个绘制入口，视图拿不到可写世界。A 至 D 按桌面创作工具推进；玩家输入与玩法平衡留在 E。

采用纯 C# 核心 + Godot .NET 桌面宿主 + 独立 FFmpeg 进程。Python 只跑现有立项检查。没有沿用历史 Python/OpenCV 架构，是因为当前要实测 Godot 的桌面预览和 GPU 录制；这不是两种方案的性能比较。暂不引入通用 ECS 库、调度器、事件总线或数据库：当前只有一个位置组件和一个只读投影，没有查询规模、写入冲突或持久化需求可指导这些选型。

## ECS 类与写入权

| 类型 | 可做什么 | 不可做什么 |
|---|---|---|
| `EntityID` | 来自夹具的稳定、区分大小写的逻辑 ID；同值表示同一实体 | 不用 Godot 节点 ID、角色职责、左右槽位或随机数替代 |
| `StagePositionComponent` | 保存世界坐标 `WorldX` / `WorldY` 的不可变值 | 不持有 Node，不做更新或投影。整数精度只属于探针 |
| `ECSWorld` | `addEntity` 登记实体；`setPosition` 附加或替换组件 | 重复 ID 或向未知实体写入会失败；不隐式创建、不向表现层暴露字典 |
| `StageSnapshotSystem` | `capture` 仅选有位置的实体；按 ID 序数排序，复制成只读快照 | 不修改世界；排序只为可复现展示，绝不是战斗优先级 |
| `ProbeScene` / `StageView` | 前者装配测试数据；后者只收到快照，绘制三个标记 | 视图不能沿引用写回世界；录样不会推动战斗时间 |

`Component` 以保存的数据命名，`System` 以执行的操作命名；世界只负责登记和写入。当前快照不等于作品修订，不含事件、随机状态或回退日志。以后由导演发命令，两名参与者应从同一快照求解，确认后再发布给表现层；这条业务路径要在相应规则可实现后另建，不用 Godot 节点回调代替裁决。

**命名裁决。** 文件名虽有 v2.1，工程标准以正文 v2.4 为准；前置评估中“C# 方法 PascalCase”的举例不适用。类型和属性首字母大写；缩写整个大写（`ECSWorld`、`EntityID`）；自有类方法小驼峰（`addEntity`）；局部函数大驼峰（`AddMarker`）；实例字段 `m_positions`，静态字段 `s_` + 小驼峰，常量 UPPER_SNAKE。使用 Allman 花括号。构造函数和真正的 Godot 重写 `_Ready`、`_Draw` 按 §13.6.4 豁免。编译检查能拒绝错误的方法、字段等命名；缩写词义和例外仍需人工核对。`test` 同时对 C# 做只读格式检查。

## 工具来源与本机证据

Windows x64 便携包固定于[工具锁](../config/toolchain-lock.json)。摘要分别取自 [Microsoft SDK 元数据](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json)、[Godot 发行资产](https://github.com/godotengine/godot-builds/releases/tag/4.6.3-stable)、[Gyan Windows 构建发行资产](https://github.com/GyanD/codexffmpeg/releases/tag/8.1.1)、[CPython 发布签名清单](https://www.python.org/ftp/python/3.14.4/python-3.14.4-embed-amd64.zip.sigstore) 和 [PyPI wheel 元数据](https://pypi.org/pypi/PyYAML/6.0.3/json)。安装离线包不代表已审查对外发布许可；本仓库不携带二进制。

| 检查 | 2026-11-27 本机结果 |
|---|---|
| 工具与落盘 | .NET SDK 10.0.404；Godot 4.6.3 .NET；FFmpeg/ffprobe 8.1.1；Python 3.14.4 + PyYAML 6.0.3。5 个归档共 534,753,399 字节；二次安装均复用。D 盘工程内的 NuGet 源、四项缓存、编辑器数据与 `user://` 已核对；传入 C 盘路径的反例在写入前被拒绝 |
| 核心与宿主 | 11 项核心检查，包括非法/重复 ID、0/1/3 个有位置的实体、写入乱序、旧快照隔离、拒绝集合修改及无 Godot 程序集引用。Debug 构建 0 警告、0 错误；无头宿主打印 `STAGE_PROBE_READY ids=M01,M02,M03`；独立命名反例 `WrongMethod` 触发编译错误 IDE1006 |
| 媒体 | Radeon RX 6650 XT，Godot Movie Maker 输出 AVI；FFmpeg 编码并完整解码 480×270、12 FPS、12 帧、1.000 秒的 H.264 视频和 48 kHz AAC 静音轨。解码首帧三个标记的像素均通过检查。重复命令及输出目录见 [README](../README.md) |
| 立项校验 | 30 份 Markdown、0 错误、4 条历史路径告警；15 条规则、19 项检查、2 个模板、31 条既有引用告警。没有为通过检查改写规则 |

## 下一次是否值得扩框架，看什么

1. 按[首轮纸面用例](../立项/AIrules/12_首轮纸面用例.md)独立核验 P01 格挡和 P02 落空，再核验 P03 锁定但缺资产、P04 同角色镜像及 N01–N04 反例。保留题面、推演和主持人审定记录；只有对应规则达到 AX-01 门槛，才实现行为。
2. 用同一修订的人工音乐锚点、双人骨架、握点与代表性特效，录一段 **1080×1920、60 FPS、20 秒 / 1,200 帧**的灰盒样片。记录全片解码、帧耗时、磁盘峰值与锚点误差，并对比预览与成片。当前小样中的静音轨不能证明音画同步。
3. 上述结果决定是否定版、是否需要更多 ECS 存储/查询抽象。暂不承诺工作台、导出模板、4K/120、动作资产完整性或可玩性。
