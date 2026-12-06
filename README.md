# TicketSystem 工单系统

TicketSystem 是包含 ASP.NET Core Web API 和 React 前端的工单系统，采用分层架构和 MediatR 请求处理模式，提供账号认证、工单生命周期管理、评论、审计记录以及基于角色和权限码的授权能力。

## 1. 部署流程

### 目录结构

```text
src/
  TicketSystem.Api/                 HTTP API、认证授权、中间件和依赖注入
  TicketSystem.Application/         Commands、Queries、验证器和业务处理
  TicketSystem.Domain/              领域实体和枚举
  TicketSystem.Infrastructure/      EF Core、SQL Server、迁移和基础设施服务
  TicketSystem.Frontend/            React、TypeScript、Vite 前端
tests/
  TicketSystem.Application.UnitTests/ 应用层及相关组件的单元测试
TicketSystem.slnx
```

### 技术栈

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 和 SQL Server
- MediatR、FluentValidation
- JWT Bearer 身份认证
- 基于角色、权限码的动态授权
- Redis 分布式缓存（可选；未配置时使用进程内缓存）
- xUnit v3、Moq、FluentAssertions

### 环境要求

- 支持 `net10.0` 的 .NET SDK（建议安装 .NET 10 SDK）
- Node.js `^20.19.0` 或 `>=22.12.0` 及 npm（构建或运行前端）
- SQL Server 或 SQL Server LocalDB
- Redis：可选。仅在需要多实例共享权限缓存时建议配置
- `dotnet-ef`：仅在生成或应用 EF Core 迁移时需要

仓库根目录的 `global.json` 用于配置 Microsoft Testing Platform 测试运行器，不负责选择 .NET SDK 版本。

### 本地运行 API

在仓库根目录执行：

```powershell
dotnet restore .\TicketSystem.slnx
dotnet build .\TicketSystem.slnx
dotnet run --project .\src\TicketSystem.Api\TicketSystem.Api.csproj --launch-profile http
```

HTTP 开发配置默认监听 `http://localhost:5218`；HTTPS 配置使用 `https://localhost:7287` 和 `http://localhost:5218`。开发环境可通过以下地址访问 API 文档：

- Scalar：`http://localhost:5218/scalar/v1`
- OpenAPI 文档：`http://localhost:5218/openapi/v1.json`

数据库连接默认使用 SQL Server LocalDB（`TicketSystemDb`）。启动前需确保 LocalDB 可用并完成下方迁移步骤。应用启动时不会自动执行数据库迁移。

### 配置 API

应用使用 ASP.NET Core 标准配置系统。开发配置位于 `src/TicketSystem.Api/appsettings*.json`；生产环境建议通过环境变量或密钥管理系统提供配置，不要把生产凭据提交到仓库。

| 配置项 | 用途 | 示例/说明 |
|---|---|---|
| `ConnectionStrings:TicketDb` | SQL Server 连接字符串 | 生产环境用 `ConnectionStrings__TicketDb` 覆盖 |
| `JwtSettings:SecretKey` | JWT 签名密钥 | 生产环境必须换成高强度随机密钥 |
| `JwtSettings:Issuer` | Token 签发者 | 必须与验证配置一致 |
| `JwtSettings:Audience` | Token 接收方 | 必须与验证配置一致 |
| `JwtSettings:ExpiresMinutes` | Token 有效分钟数 | 当前示例配置为 60 分钟 |
| `Redis:Configuration` | Redis 连接配置 | 留空时使用单实例内存缓存 |
| `AllowedOrigins` | CORS 允许的前端源 | 配置为 URL 数组，不要在生产开放不受信任的来源 |

PowerShell 示例：

```powershell
$env:ConnectionStrings__TicketDb = "Server=localhost;Database=TicketSystemDb;Trusted_Connection=True;TrustServerCertificate=True"
$env:JwtSettings__SecretKey = "<至少使用高强度随机密钥替换>"
$env:JwtSettings__Issuer = "TicketSystem"
$env:JwtSettings__Audience = "TicketSystem.Client"
$env:JwtSettings__ExpiresMinutes = "60"
$env:Redis__Configuration = "localhost:6379"
$env:AllowedOrigins__0 = "https://your-frontend.example.com"
```

不要在生产环境使用仓库中的开发 JWT 密钥。使用 HTTPS 终止代理时，应按部署环境配置 ASP.NET Core 转发头和 TLS，且仅信任受控的代理。

### 数据库迁移

迁移文件位于 `src/TicketSystem.Infrastructure/Data/Migrations`。迁移会创建数据库结构并写入默认角色、权限和角色权限关系。生产部署前应先备份数据库，并确认连接指向目标环境。

安装 EF Core CLI（版本应与项目的 EF Core 版本一致）：

```powershell
dotnet tool install --global dotnet-ef --version 10.0.13
```

应用迁移到当前连接：

```powershell
dotnet ef database update `
  --project .\src\TicketSystem.Infrastructure\TicketSystem.Infrastructure.csproj `
  --startup-project .\src\TicketSystem.Api\TicketSystem.Api.csproj `
  --connection $env:ConnectionStrings__TicketDb
```

仓库中的设计时 DbContext 工厂含有 LocalDB 默认连接；使用其他环境时应显式通过 `--connection` 指定目标数据库。不要在未核对连接字符串的情况下运行迁移命令。

新增迁移的示例：

```powershell
dotnet ef migrations add MigrationName `
  --project .\src\TicketSystem.Infrastructure\TicketSystem.Infrastructure.csproj `
  --startup-project .\src\TicketSystem.Api\TicketSystem.Api.csproj `
  --output-dir Data\Migrations
```

### 构建、测试与发布 API

构建解决方案：

```powershell
dotnet build .\TicketSystem.slnx
```

运行全部单元测试：

```powershell
dotnet test .\tests\TicketSystem.Application.UnitTests\TicketSystem.Application.UnitTests.csproj
```

发布 API：

```powershell
dotnet publish .\src\TicketSystem.Api\TicketSystem.Api.csproj `
  --configuration Release `
  --output .\publish
```

将发布目录部署到支持 ASP.NET Core 的主机，并配置上文所需的生产环境变量。数据库迁移应作为发布流程中的独立、受控步骤执行；本应用不会在启动时自动更新数据库。部署主机还必须能够访问 SQL Server；如果配置 Redis，也必须能访问相应 Redis 服务。

推荐部署顺序：备份并迁移数据库；配置并发布 API；按“前端使用介绍”构建并部署静态前端；配置同源反向代理，将 `/api` 转发到 API；最后调用一次性管理员初始化接口创建首个管理员。生产环境应先验证目标连接、密钥和代理配置。

## 2. 接口说明

除登录、注册外，用户管理、角色、工单和评论接口要求携带有效 JWT。请求头格式：

```http
Authorization: Bearer <token>
```

成功的 HTTP 200 对象响应通常会由全局过滤器包装为：

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {},
  "requestId": null,
  "timestamp": "2026-01-01T00:00:00Z"
}
```

成功响应通常使用 HTTP 200 和统一 `ApiResult` 包装；无业务数据的操作 `data` 为 `null`。创建接口返回 HTTP 201。错误响应通过全局异常处理器生成，包含错误状态、消息和请求标识；验证错误通常返回 HTTP 400。实际响应状态以 HTTP 状态码为准。

### 认证与账号

| 方法 | 路径 | 权限 | 用途 |
|---|---|---|---|
| `POST` | `/api/auth/bootstrap-admin` | 匿名（一次性） | 初始化首个管理员账号；已存在管理员时拒绝创建 |
| `POST` | `/api/auth/register` | 匿名 | 用户自行注册，自动分配普通 `User` 角色 |
| `POST` | `/api/auth/login` | 匿名 | 使用用户名和密码登录，返回 JWT |
| `GET` | `/api/auth/profile` | 已认证 | 获取当前用户资料 |
| `GET` | `/api/roles` | `role:read` | 获取角色 ID、名称和描述列表 |
| `GET` | `/api/users/list` | `user:read` | 分页查询用户，可按搜索词和角色筛选 |
| `GET` | `/api/users/{id}` | `user:read` | 获取用户详情及其角色 |
| `POST` | `/api/users` | `user:create` | 管理员创建用户并指定角色 |
| `PUT` | `/api/users/permissions` | `user:update` | 替换用户的角色集合（用户权限由角色派生） |

#### 初始化管理员

首次部署时，先按照“数据库迁移”一节将迁移应用到目标数据库，再调用 `POST /api/auth/bootstrap-admin` 创建首个管理员。此接口匿名可调用，但只在数据库中尚无关联 `Admin` 角色的用户时创建账号。

请求示例：

```json
{
  "username": "admin",
  "password": "请设置强密码"
}
```

用户名须为 3–50 个英文字母、数字或下划线；密码须为 8–100 个字符，且包含英文字母和数字。管理员账号无需邮箱；密码由服务端使用 BCrypt 哈希后保存。创建成功返回 HTTP 201；管理员已存在时返回 HTTP 409。并发初始化由数据库唯一索引保证最多只有一个用户关联 Admin 角色；接口不会重置已有管理员的密码。

唯一筛选索引当前按 `RoleId = 1` 约束，依赖种子数据中 Admin 角色 ID 为 `1`。若目标数据库已有多个 Admin 角色关联，应用 `EnforceSingleAdmin` 迁移前须先清理重复关联，否则迁移会失败。

登录请求示例：

```json
{
  "username": "alice_1",
  "password": "Password9"
}
```

从登录响应中取得 `data.token`，并在后续需要认证的请求中设置 `Authorization: Bearer <token>`。

创建用户请求示例：

```json
{
  "username": "agent_1",
  "password": "Password9",
  "email": "agent@example.com",
  "roleIds": [2]
}
```

权限更新请求示例：

```json
{
  "userId": 12,
  "roleIds": [2, 3]
}
```

`roleIds` 必须引用数据库中未删除的角色。更新权限时传入空数组会清除用户全部角色；创建用户时至少需要指定一个角色。默认角色 ID：`1` 为 `Admin`、`2` 为 `Agent`、`3` 为 `User`。请以目标数据库中的实际角色数据为准。

用户列表接口使用查询参数 `pageIndex`（默认 1）、`pageSize`（默认 20，最大 100）、`searchKey` 和 `roleId`。搜索词会匹配用户名、显示名或邮箱；响应分页数据包含 `items`、`totalItems`、`pageIndex`、`pageSize` 和 `totalPages`。

### 工单

| 方法 | 路径 | 权限 | 用途 |
|---|---|---|---|
| `POST` | `/api/tickets/createTicket` | `ticket:create` | 创建工单 |
| `GET` | `/api/tickets/{id}` | `ticket:read` | 查询工单详情 |
| `POST` | `/api/tickets/list` | `ticket:read` | 按条件分页查询工单 |
| `GET` | `/api/tickets/assignable-users` | `ticket:assign` | 获取拥有 `ticket:update` 权限的有效用户 |
| `POST` | `/api/tickets/assign` | `ticket:assign` | 指派工单 |
| `POST` | `/api/tickets/updateStatus` | `ticket:update` | 更新工单状态（受状态机约束） |
| `POST` | `/api/tickets/submitResolution` | `ticket:resolve` | 提交解决方案并转为已解决 |
| `POST` | `/api/tickets/close` | `ticket:update` | 关闭工单 |
| `DELETE` | `/api/tickets/{id}` | `ticket:delete` | 删除工单 |
| `GET` | `/api/tickets/audits/{id}` | `ticket:audit` | 查询工单审计记录 |

创建工单请求示例：

```json
{
  "title": "支付失败",
  "description": "提交支付请求后超时",
  "ticketType": 0,
  "priority": 2
}
```

状态、类型和优先级请求字段为枚举数值；其数值含义见下文。列表查询是 POST 请求，支持以下字段：`pageIndex`（默认 1）、`pageSize`（默认 20，最大 100）、`status`、`priority`、`assignedTo` 和 `searchKey`（在创建者、标题、描述中进行包含匹配）。列表按创建时间倒序返回 `items`、`totalItems`、`pageIndex`、`pageSize` 和 `totalPages`。

工单数据范围由服务端统一按当前用户角色限制：`Admin` 可访问全部工单；`Agent` 可访问自己创建或指派给自己的工单；`User` 仅可访问自己创建的工单。该范围适用于工单列表、详情、评论、审计记录及相关变更操作。请求中的 `assignedTo`、`searchKey` 等筛选条件只能进一步缩小结果，不能扩大可访问范围。无权访问的工单按不存在处理。

指派请求示例：`{"ticketId": 10, "assigneeId": 20}`。状态更新请求示例：`{"ticketId": 10, "newStatus": 2}`。提交解决方案请求示例：`{"ticketId": 10}`。

### 评论

| 方法 | 路径 | 权限 | 用途 |
|---|---|---|---|
| `POST` | `/api/ticketcomments` | `comment:create` | 为工单添加评论 |
| `GET` | `/api/ticketcomments/{ticketId}` | `comment:read` | 查询工单评论 |

创建评论请求示例：

```json
{
  "ticketId": 10,
  "content": "已联系申请人",
  "isInternal": false
}
```

### 工单状态与流转

状态数值定义：

| 数值 | 状态 | 含义 |
|---:|---|---|
| 1 | `Open` | 待分配 |
| 2 | `InProgress` | 处理中 |
| 3 | `PendingUser` | 等待申请人回复 |
| 4 | `Resolved` | 已解决 |
| 5 | `Closed` | 已关闭 |
| 6 | `Reopened` | 已重开 |

允许的流转如下。重复设置为当前状态不允许；`Closed` 为终态：

| 当前状态 | 可流转到 |
|---|---|
| `Open` | `InProgress`、`Resolved`、`Closed`、`PendingUser` |
| `InProgress` | `Resolved`、`PendingUser`、`Closed` |
| `PendingUser` | `InProgress`、`Closed` |
| `Resolved` | `Reopened`、`Closed` |
| `Reopened` | `InProgress`、`Resolved` |
| `Closed` | 无 |

`submitResolution` 固定将工单转为 `Resolved`，仍须符合当前状态的允许规则。`close` 固定将工单转为 `Closed`。

### 工单类型和优先级

工单类型数值：
`0` `Bug`（故障）、`1` `FeatureRequest`（功能需求）、`2` `Question`（咨询）、`3` `AccountData`（账户或数据异常）、`4` `Other`（其他）。

优先级数值：`0` `Low`、`1` `Medium`、`2` `High`、`3` `Urgent`。

### 角色与权限

系统通过 `UserRoles` 和 `RolePermissions` 关联用户、角色及权限。接口上的 `[RequirePermission]` 会从用户当前角色查询权限码，授权结果缓存最多 60 秒；更改角色后，缓存过期前权限可能仍使用旧值。

完成全部数据库迁移后，权限数据包含：`ticket:create`、`ticket:read`、`ticket:update`、`ticket:resolve`、`ticket:assign`、`ticket:delete`、`ticket:audit`、`comment:create`、`comment:read`、`user:create`、`user:read`、`user:update`、`role:read`。`Admin` 默认拥有全部权限；`Agent` 获得工单处理相关权限（包括 `ticket:resolve`），`User` 只获得种子迁移明确关联的基础权限。请不要仅凭角色名称推断权限，以数据库关联为准。

### 接口与安全注意事项

- 生产部署前应更换 JWT 签名密钥、限制 CORS 来源并使用 HTTPS。
- Redis 未配置时使用进程内缓存，不适合多实例共享权限缓存。
- 用户权限更新接口操作的是角色集合，不支持直接给用户单独添加任意权限码。
- SQL Server 数据库需先应用迁移；生产环境建议在发布流水线中单独执行并做好备份。
- 当前 API 未配置容器编排文件；可使用 `dotnet publish` 输出部署包，并托管于 IIS、systemd 管理的 Kestrel 服务或其他 ASP.NET Core 主机。

## 3. 前端使用介绍

前端位于 `src/TicketSystem.Frontend`，使用 React、TypeScript、Redux Toolkit 和 Vite。提供登录/注册、工单列表与详情、创建工单、评论、用户列表/详情以及按权限控制的用户管理和角色选择功能。

### 本地开发

使用 Node.js `^20.19.0` 或 `>=22.12.0`，在仓库根目录执行：

```powershell
cd .\src\TicketSystem.Frontend
npm ci
npm run dev
```

Vite 默认在 `http://localhost:5173` 启动，开发代理会将 `/api` 请求转发到 `http://localhost:5218`。如 API 使用其他地址，请修改 `vite.config.ts` 中的代理目标。请先按部署流程启动 API、配置数据库并完成迁移；需要跨域访问时，同时正确设置 API 的 `AllowedOrigins`。

### 构建与部署前端

```powershell
cd .\src\TicketSystem.Frontend
npm ci
npm run build
```

构建产物位于 `dist/`，可部署到静态 Web 主机。生产环境需将前端来源下的 `/api` 路径反向代理到 API 服务，或在同源网关中同时托管前后端；当前前端使用相对 `/api` 地址，Vite 开发代理不会包含在生产构建中。构建后可用 `npm run preview` 本地预览。

登录后，界面依据登录用户的权限码显示可用功能；例如用户管理需要 `user:read` 或 `user:create`，创建用户还需要 `user:create`，角色选择数据通过 `role:read` 接口获取。
