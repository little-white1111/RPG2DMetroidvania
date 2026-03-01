# Unity C# 开发配置指南

## 推荐的扩展插件

为了让 Cursor 能够正确识别和提示 Unity C# 脚本的编译错误，请安装以下扩展：

### 必需扩展

1. **C# Dev Kit** (`ms-dotnettools.csdevkit`)
   - 提供完整的 C# 开发支持
   - 包括 IntelliSense、调试、代码导航等功能
   - 支持 Unity 项目

2. **C#** (`ms-dotnettools.csharp`)
   - C# 语言支持的基础扩展
   - 提供语法高亮和基本代码补全

### Unity 专用扩展（可选但推荐）

3. **Unity Code Snippets** (`kleber-swf.unity-code-snippets`)
   - 提供 Unity 常用的代码片段
   - 快速生成 Unity 脚本模板

4. **Unity Tools** (`tobiah.unity-tools`)
   - Unity 开发工具集
   - 提供 Unity 相关的代码补全和提示

5. **Visual Studio Tools for Unity** (`visualstudiotoolsforunity.vstuc`)
   - Unity 官方工具
   - 增强 Unity 项目支持

## 安装方法

1. 打开 Cursor
2. 按 `Ctrl+Shift+X` 打开扩展面板
3. 搜索并安装上述扩展
4. 或者点击右下角弹出的"安装推荐扩展"提示

## Unity 项目设置

确保 Unity 编辑器中的设置正确：

1. 打开 Unity 编辑器
2. 进入 `Edit` > `Preferences` > `External Tools`
3. 将 `External Script Editor` 设置为 Cursor 的路径
4. 确保 `Generate .csproj files for:` 中勾选了相关选项

## 故障排除

如果编译错误提示不工作：

1. **重启 OmniSharp 服务器**
   - 按 `Ctrl+Shift+P`
   - 输入 "OmniSharp: Restart OmniSharp"

2. **检查 .csproj 文件**
   - Unity 会自动生成 .csproj 文件
   - 如果缺失，在 Unity 中右键点击项目 > `Reimport All`

3. **检查 Unity 版本兼容性**
   - 确保 Unity 版本支持 C# 9.0 或更高版本
   - 某些旧版本可能需要额外配置

4. **查看输出面板**
   - 按 `Ctrl+Shift+U` 打开输出面板
   - 选择 "OmniSharp Log" 查看详细错误信息

## 常见编译错误提示

配置完成后，Cursor 会显示：
- ✅ 语法错误（红色波浪线）
- ✅ 类型错误（黄色波浪线）
- ✅ 未使用的变量警告
- ✅ 代码补全建议
- ✅ 快速修复建议（灯泡图标）

