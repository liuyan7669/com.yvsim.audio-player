# Changelog

## 1.0.1 - 2026-12-26

- 说明 Unity 2021.3 WebGL 下频谱/波形采集的平台限制，不把全零缓冲区当作有效分析数据。

## 1.0.0

首次发布。

- 提供 AudioClip、Resources、外部音频加载与播放状态、进度、频谱和波形事件。
- 提供 UGUI 示例与播放请求替换/取消回归测试。
- 使用 Unity 默认 Inspector，保留 Script 引用行及中文悬停说明；不依赖 Inspector Groups 或其他 Yvsim 包。
- 示例自带 OFL 许可的完整 Noto 中文字体并绑定界面，修复 WebGL 内置字体缺少中文的问题，保持独立导入。
