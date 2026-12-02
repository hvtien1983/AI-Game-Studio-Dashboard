# Studio Layout Specification — AI Game Studio Dashboard

## 1. Mô tả tổng quan
Tài liệu đặc tả cấu trúc bố cục chính (Main Shell Layout) cho ứng dụng Blazor Web App của **AI Game Studio Dashboard**, thiết kế theo nền tảng **Microsoft Fluent 2 / Modern Design**.

Bố cục được chia thành 4 khu vực chức năng độc lập nhưng phối hợp chặt chẽ:
- **A. Sidebar Navigation**
- **B. Top Navigation**
- **C. Main Workspace**
- **D. Context Panel**

## 2. Cấu trúc tổng thể (Architecture & Wireframe)

```mermaid
flowchart TB
    subgraph TopNav["B. Top Navigation (Cao: 56px)"]
        direction LR
        BC[Breadcrumb] --- GS[Global Search] --- AS[AI Agent Status] --- NF[Notifications] --- UP[User Profile]
    end

    subgraph ShellBody["Không gian làm việc chính"]
        direction LR
        subgraph SideNav["A. Sidebar Navigation (240px / 64px)"]
            direction TB
            S1[Studio Overview]
            S2[Projects]
            S3[Tasks]
            S4[AI Team]
            S5[Workflows]
            S6[Deliverables]
            S7[Activity / Audit Log]
            S8[Settings]
        end

        subgraph MainWS["C. Main Workspace (Fluid)"]
            direction TB
            WH[Workspace Header: Page Title + Page Description + Primary Actions]
            DCA[Dynamic Content Area]
        end

        subgraph CtxPanel["D. Context Panel (360px - Tùy chọn / Thu gọn)"]
            direction TB
            CH[Context Header & Close]
            CB[Project / Task / AI Agent Details]
            CF[Quick Actions]
        end
    end

    TopNav --> ShellBody
```

## 3. Component Hierarchy

```text
StudioShellLayout
├── TopNavigationBar
│   ├── MobileMenuTrigger (ẩn trên Desktop)
│   ├── BreadcrumbTrail
│   ├── GlobalSearchBox
│   ├── AiAgentStatusIndicator
│   ├── NotificationCenterTrigger
│   └── UserProfileMenu
├── StudioShellBody
│   ├── SidebarNavigation
│   │   ├── StudioBrandHeader
│   │   ├── PrimaryNavSection
│   │   │   ├── NavItem ("Studio Overview")
│   │   │   ├── NavItem ("Projects")
│   │   │   ├── NavItem ("Tasks")
│   │   │   ├── NavItem ("AI Team")
│   │   │   ├── NavItem ("Workflows")
│   │   │   └── NavItem ("Deliverables")
│   │   ├── SystemNavSection
│   │   │   ├── NavItem ("Activity / Audit Log")
│   │   │   └── NavItem ("Settings")
│   │   └── SidebarCollapseButton
│   ├── MainWorkspace
│   │   ├── WorkspaceHeader
│   │   │   ├── TitleGroup (PageTitle + PageDescription)
│   │   │   └── PrimaryActionsToolbar
│   │   └── DynamicContentArea (@Body)
│   └── ContextPanel (hiển thị có điều kiện)
│       ├── ContextPanelHeader (Entity Type + Title + Close Button)
│       ├── ContextPanelBody (Project / Task / AI Agent Inspector)
│       └── ContextPanelFooter (Scoped Actions)
```

## 4. Layout Dimensions đề xuất

| Khu vực | Desktop (`>= 1440px`) | Laptop (`1024px–1439px`) | Tablet (`768px–1023px`) | Mobile (`< 768px`) |
| :--- | :--- | :--- | :--- | :--- |
| **Top Navigation** | Cao `56px`, rộng `100%` | Cao `56px`, rộng `100%` | Cao `56px`, rộng `100%` | Cao `56px`, rộng `100%` |
| **Sidebar Navigation** | Rộng `240px` (mở) / `64px` (thu gọn) | Rộng `240px` (mở) / `64px` (thu gọn) | Thu gọn mặc định `64px` | Ẩn, mở dạng drawer `260px` |
| **Main Workspace** | `calc(100% - Sidebar - ContextPanel)`, padding `24px` | `calc(100% - Sidebar - ContextPanel)`, padding `20px` | `calc(100% - 64px)`, padding `16px` | `100%`, padding `16px` |
| **Context Panel** | Rộng `360px` (dải `340px–380px`) khi mở | Rộng `340px` khi mở (tự thu gọn Sidebar) | Mở dạng slide-over drawer `360px` | Mở dạng full-screen sheet |

## 5. Màu sắc theo vùng bố cục
- **Top Navigation & Sidebar Navigation**: Sử dụng lớp bề mặt khung điều hướng (Neutral Background 2 / Subtle Surface) tách biệt với vùng làm việc chính bằng đường viền `1px` tinh tế.
- **Main Workspace**: Sử dụng lớp bề mặt nền chính (Neutral Background 1 / Canvas) làm nền cho các thẻ nội dung (Card Surface).
- **Context Panel**: Sử dụng lớp bề mặt nổi (Elevated Surface) kèm viền trái `1px` (và đổ bóng nhẹ khi ở chế độ drawer nổi trên màn hình nhỏ).
- **Mục điều hướng đang chọn (Active Nav Item)**: Nền nhấn nhẹ theo màu chủ đạo (Subtle Brand Tint), chữ đậm vừa (`Semibold`) và thanh chỉ thị dọc `3px` bên trái biểu tượng.

## 6. Typography theo vùng bố cục
- **Breadcrumb**: `12px`, Regular/Medium, màu chữ phụ (`Text Secondary`), mục hiện tại màu chữ chính (`Text Primary`).
- **Sidebar Nav Item**: `14px`, Medium (`500`), trạng thái active dùng Semibold (`600`).
- **Page Title**: `24px` (Desktop) / `20px` (Mobile), Semibold (`600`), line-height `1.3`.
- **Page Description**: `14px`, Regular (`400`), màu chữ phụ, giới hạn tối đa 1–2 dòng ngắn gọn.
- **Context Panel Header**: `16px`, Semibold (`600`).

## 7. Spacing
- Khoảng cách nội bộ Top Navigation: padding ngang `16px`–`24px`, gap giữa các cụm công cụ bên phải `8px`–`12px`.
- Khoảng cách giữa các mục trong Sidebar Navigation: `4px` dọc; padding mỗi item `8px 12px`; khoảng cách giữa nhóm điều hướng chính và nhóm hệ thống (`Activity / Audit Log`, `Settings`): `16px` + đường kẻ phân cách `1px`.
- Khoảng cách giữa `WorkspaceHeader` và `DynamicContentArea`: `20px`–`24px`.
- Khoảng cách bên trong `ContextPanel`: padding `16px`–`20px`, khoảng cách giữa các block thuộc tính `16px`.

## 8. Responsive Behavior
- **Bảo vệ không gian Main Workspace**: Khi chiều rộng viewport dưới `1280px` và người dùng mở `Context Panel`, `Sidebar Navigation` tự động chuyển sang chế độ thu gọn (`64px`, chỉ hiện icon + tooltip) để vùng nội dung chính không bị ép quá hẹp.
- **Thu gọn Top Navigation trên màn hình nhỏ**: Dưới `768px`, thanh `Global Search` thu gọn thành nút icon kính lúp (bấm để mở thanh tìm kiếm phủ); `Breadcrumb` chỉ hiển thị cấp hiện tại và nút quay lại cấp trước.

## 9. Interaction Behavior
- **A. Sidebar Navigation**:
  - Hỗ trợ chuyển đổi trạng thái mở rộng (`240px`) / thu gọn (`64px`) và ghi nhớ tùy chọn người dùng.
  - Khi thu gọn, di chuột (hover) hoặc focus bàn phím vào biểu tượng sẽ hiển thị tooltip tên mục.
- **B. Top Navigation**:
  - **Breadcrumb**: Phản ánh chính xác cấu trúc trang hiện tại (ví dụ: `Projects / CyberDrift RPG / Tasks`).
  - **Global Search**: Tìm kiếm nhanh xuyên suốt Project, Task, AI Agent, Workflow và Deliverable.
  - **AI Agent Status**: Hiển thị tóm tắt trạng thái đội AI (ví dụ: số agent đang hoạt động / chờ duyệt) và mở popover xem nhanh.
  - **Notifications**: Hiển thị số lượng thông báo chưa đọc liên quan đến task chờ review, task bị blocked hoặc cảnh báo hạn mức.
  - **User Profile**: Mở menu chuyển đổi **Light Mode / Dark Mode**, thông tin tài khoản và lối tắt tới Settings.
- **C. Main Workspace**:
  - `Page Title` và `Page Description` luôn cố định ở đầu vùng nội dung để định hướng ngữ cảnh.
  - `Primary Actions` đặt bên phải `WorkspaceHeader` (tối đa 1 nút hành động chính nổi bật và 1–2 hành động phụ).
- **D. Context Panel**:
  - **Không bắt buộc xuất hiện ở mọi trang**: Mặc định đóng ở các trang tổng quan nếu chưa chọn đối tượng cụ thể, và mở ra khi người dùng chọn một **Project**, **Task** hoặc **AI Agent** cần xem chi tiết/thao tác nhanh.
  - Luôn có nút đóng (`X`) ở góc trên bên phải và hỗ trợ phím `Esc` để đóng.