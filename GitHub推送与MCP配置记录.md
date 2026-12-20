# GitHub 推送与 MCP 配置记录

## GitHub 推送账户切换

### 问题

推送 `ww5552031/DataverseCode` 时出现权限拒绝，提示当前使用的 GitHub 账户 `aimediak` 没有写入权限。更换 VS Code 或 SourceTree 中显示的登录账户后，推送仍可能使用 Windows 中缓存的旧 Git 凭据。

### 已验证的解决方法

在 Windows 中打开 **凭据管理器 → Windows 凭据**，删除 GitHub 相关凭据，然后重新推送并按提示登录。此操作后推送成功。

### 下次排查

1. 确认远程仓库地址指向预期的仓库：`git remote -v`。
2. 如果推送仍使用旧账户，检查并删除 Windows 凭据管理器中的 GitHub 凭据，再重新认证。
3. VS Code 可通过左下角账户菜单退出并重新登录 GitHub。
4. SourceTree 可在 **Tools → Options → Authentication** 中管理 GitHub 账号；如果仍使用旧凭据，也检查 Windows 凭据管理器。
5. 确认目标账户本身拥有仓库写入权限。提交记录中的作者姓名/邮箱与推送认证账户是两回事；修改 `git config user.name` 或 `git config user.email` 不会切换推送账户。

## MCP 配置

仓库根目录的 [`.mcp.json`](./.mcp.json) 保存 MCP 服务配置。当前配置使用顶层 `mcpServers`，其中包含名为 `my-mcp-server-d365` 的 HTTP 服务；服务地址以该文件中的 `url` 为准。

修改配置时：

- 保持 JSON 结构有效，并使用当前环境对应的 MCP 服务地址。
- 不要把访问令牌、密码或其他凭据写入配置文件。
- 修改后若服务或工具列表未更新，可重新加载 VS Code 窗口或重启 MCP 宿主，再确认服务可用。
