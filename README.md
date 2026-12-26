# Audio Player

基于 Unity `AudioSource` 的单音频播放器，提供 Clip、Resources 和外部音频加载，播放/暂停/恢复/停止、
完成回调、采样进度，以及可选频谱和波形数据。命名空间为 `Yvsim.AudioPlayer`。

## 安装与依赖

当前源码版本为 **1.0.1**。Unity 最低版本为 **2021.3**。安装本地源码时：

1. 在 Package Manager 选择 **Add package from disk**，选择本包 `com.yvsim.audio-player/package.json`。
2. 等待 Unity 完成依赖解析和编译。也可将本包完整目录放入工程的 `Packages/`，作为 Embedded Package。

本包不依赖 Inspector Groups 或其他 Yvsim 包。所需 Unity 依赖由 `package.json` 声明并由 UPM 解析。
AudioPlayer 使用 Unity 默认 Inspector，保留 Script 引用行；频谱与波形开关的中文悬停说明由 Unity 原生 `Tooltip` 提供。
本包提供本地源码、Git 和 OpenUPM 安装方式；固定版本使用 `1.0.1`，具体步骤见下文。

依赖 Unity Audio、UnityWebRequestAudio 和 uGUI 模块；uGUI 用于导入的示例界面。

## 基本用法

```csharp
using Player = Yvsim.AudioPlayer.AudioPlayer;
using UnityEngine;

public sealed class AudioExample : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    private Player player;

    private void Awake() => player = gameObject.AddComponent<Player>();
    public void Play() => player.Play(clip, () => Debug.Log("自然播放结束"));
    public void Pause() => player.Pause();
    public void Resume() => player.Resume();
    public void Stop() => player.Stop();
}
```

播放器自动获取或创建同对象上的 AudioSource。用 `player.AudioSource` 配置音量、AudioMixer、循环等参数；
播放控制应通过本包入口完成，直接操作 AudioSource 的播放方法会绕过本包状态管理。
播放时长的 DSP 兜底在开始播放时按 `pitch` 计算；需要变速时先设置 pitch，再开始播放。

```csharp
player.PlayResource("Audio/notice"); // Resources 路径，不含扩展名
player.PlayExternal("Audio/notice.wav"); // 相对 StreamingAssets
player.PlayExternal("https://example.com/notice.ogg", AudioType.OGGVORBIS,
    () => Debug.Log("播放完成"), error => Debug.LogError(error));
```

`PlayExternal` 接收 URL、本地绝对路径或 StreamingAssets 相对路径；`AudioType.UNKNOWN` 时根据扩展名推断格式。
本包使用 UnityWebRequest 加载完整音频，不提供流媒体边下载边播放接口。
新的有效播放请求会替换当前音频并取消旧外部加载；`Stop`、组件禁用或销毁也取消未完成的加载。
空 Clip、无效 Resources 路径或空外部地址会报告问题，不应作为正常停止方式。

## 状态与回调

| 成员 | 含义 |
| --- | --- |
| `State` | `Stopped`、`Playing`、`Paused` |
| `CurrentClip` | 当前被跟踪的音频 |
| `TotalSamples` / `CurrentTimeSamples` | 每声道总采样数/当前位置 |
| `Duration` / `CurrentTime` | 按采样位置和采样率计算的秒数 |
| `Progress` / `ProgressChanged` | 归一化进度及变化事件 |

自然结束时先转为 Stopped 并清理当前 Clip，再调用完成回调；进度保留为 1。
主动停止或被下一次播放替换不会触发旧完成回调，Stop 后进度归零。
循环音频不会触发自然结束回调。完成判断结合采样进度和 DSP 时间，不仅依赖 `AudioSource.isPlaying`。

## 频谱与波形

设置 `SpectrumEnabled` / `OutputDataEnabled` 并订阅 `SpectrumDataChanged` / `OutputDataChanged`。
两个开关默认关闭；开启且有订阅者时才采集。事件数组为复用的 512 元素缓冲区，需长期保存时自行复制。
Unity 2021.3 WebGL 的 AudioSource API 支持范围有限，本包没有另接浏览器 AnalyserNode；不能依赖这些事件取得有效的频谱/波形，缓冲区可能始终为零。正常音频播放不受影响。
平台能力参考 [Unity 2021.3 WebGL 音频说明](https://docs.unity3d.com/2021.3/Documentation/Manual/webgl-audio.html)。

## 示例与验证

在 Package Manager 导入 **Audio Player Examples**，打开其中的 `Audio Player.unity`。
未指定 AudioClip 时，示例会生成 6 秒测试音；界面覆盖播放控制、外部加载、进度及频谱/波形显示。
示例代码位于 `Samples~/Audio Player`。示例场景已搭建并绑定 UGUI，导入场景后无需手工绑定；单独添加示例脚本不会创建界面。
示例各自附带并绑定完整 Noto 中文字体，中文文案不依赖操作系统字体；字体按对应 `Fonts/OFL-Noto-CJK.txt` 的 SIL Open Font License 1.1 分发，不依赖 Noto TMP 包。

包内 PlayMode 回归覆盖外部加载与新播放之间的替换/停止行为。运行包测试需在项目安装 Test Framework，并把
`com.yvsim.audio-player` 加入项目 manifest 的 `testables`。
音频编码、解码器和网络支持由 Unity 与目标平台决定；WebGL 需要用户手势触发播放，跨域音频需要服务器允许 CORS。
编译或编辑器测试不能替代目标浏览器的实际声音验收。

## 许可证

代码使用 MIT License。示例测试音运行时生成。

## 从 GitHub 安装

仓库：[com.yvsim.audio-player](https://github.com/liuyan7669/com.yvsim.audio-player)。仓库名与 UPM 包名一致。

在 Unity Package Manager 选择 Add package from git URL，输入：

```text
https://github.com/liuyan7669/com.yvsim.audio-player.git#main
```

此地址跟随 main 分支。需要固定 1.0.1 源码时，将 `#main` 改为 `#v1.0.1`；Unity 官方依赖仍按 package.json 解析。

## 从 OpenUPM 安装

在 Unity 的 Project Settings > Package Manager 中添加 Scoped Registry：

- Name：OpenUPM
- URL：`https://package.openupm.com`
- Scope：`com.yvsim`

然后在 Package Manager 中通过 Add package by name 输入 `com.yvsim.audio-player`，版本填 `1.0.1`。也可从 My Registries 中选择本包。声明的 Yvsim 依赖由 OpenUPM 解析，Unity 官方依赖仍由 Unity 注册表提供。

如果已安装 OpenUPM CLI，可在工程根目录执行：

```sh
openupm add com.yvsim.audio-player@1.0.1
```

[OpenUPM 包页面](https://openupm.com/packages/com.yvsim.audio-player/)
