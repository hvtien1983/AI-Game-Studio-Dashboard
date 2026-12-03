# Phase 1 — Responsive & Navigation Hardening Report

> Ngày: 2026-12-03
> Agent: Kilo Code — Implementation Agent
> Nhánh: `feature/core-studio-ui-foundation` (KHÔNG commit/push/PR)
> Phạm vi: Responsive Sidebar/Topbar, Mobile Navigation Drawer, Theme Selector.

## 1. Tóm tắt thay đổi

- **Desktop Sidebar:** Collapsed width 64px → **48px** (token `--studio-sidebar-width-collapsed`); icon hiển thị thực tế **20×20px**; nav item cao tối thiểu **40px**; căn giữa icon 2 trục khi Collapsed; giữ active/hover/focus; `aria-label` trên từng item giữ accessible name khi ẩn label; Tooltip sẵn có.
- **Mobile Navigation (< 768px):** Sidebar Desktop **ẩn hoàn toàn** (`display:none`, không chiếm layout); Dashboard dùng toàn bộ chiều rộng; nút **Menu** trên Topbar mở **Navigation Drawer overlay** (Fluent `ShowDrawerAsync`, `DialogAlignment.Start`, Modal, backdrop); đóng bằng Escape/nút đóng/backdrop/chọn item/đổi route; `aria-expanded`/`aria-controls` đồng bộ; focus do Fluent Dialog quản lý (trap + trả focus).
- **Theme Selector:** Bỏ 3 nút Light/Dark/System khỏi Topbar; di chuyển xuống **cuối Sidebar** dạng **Dropdown** (`FluentMenuButton` + 3 `FluentMenuItem`: Sáng/Tối/Hệ thống); dùng lại `ThemeState`; hoạt động cả khi Collapsed (icon + accessible name) và trong Mobile Drawer.
- **Topbar:** Bỏ nhóm theme; giữ Breadcrumb + nút Menu; breadcrumb `text-overflow:ellipsis` chống chồng lấn.
- **FluentProviders:** Giữ nguyên `<FluentProviders />` độc lập, KHÔNG đặt Shell bên trong (theo yêu cầu người dùng).

## 2. Root cause RWD-01..05

| Mã | Hiện tượng | Nguyên nhân gốc | Cách sửa |
|---|---|---|---|
| RWD-01 | Collapsed 64px quá rộng | CSS hardcode `width:64px` | Token `--studio-sidebar-width-collapsed:48px` |
| RWD-02 | SVG icon ~7×7px | `FluentNavItem` anchor có padding + SVG không đặt kích thước + `flex-shrink` mặc định 1 → bị ép | `.studio-sidebar__menu a svg { width/height:20px; flex-shrink:0 }` |
| RWD-03 | Anchor cao ~27px | Thiếu `min-height`, padding ép icon | `min-height:40px; display:flex; align-items:center; box-sizing:border-box` |
| RWD-04 | Mobile Sidebar vẫn hiện dạng thu gọn, đẩy Dashboard | Media query cũ cho Sidebar `width:100%` dạng row | `@media(max-width:767px) .studio-sidebar{display:none}`; main full width; nút Menu mở Drawer overlay |
| RWD-05 | ≤700px 3 nút theme va chạm Breadcrumb | Topbar chứa nhóm theme + breadcrumb không co | Bỏ nhóm theme khỏi Topbar; breadcrumb `min-width:0; overflow:hidden; text-overflow:ellipsis` |

## 3. Danh sách file thay đổi

| File | Thay đổi | Lý do |
|---|---|---|
| `wwwroot/css/tokens.css` | Thêm token sidebar width/nav item height/nav icon size | Quản lý kích thước tập trung (A) |
| `wwwroot/css/base.css` | Sidebar 48px, icon 20×20, nav item 40px, căn giữa Collapsed; media mobile ẩn Sidebar; topbar mobile-nav; mobile drawer styles; breadcrumb ellipsis | RWD-01..05 |
| `Services/ShellState.cs` | Thêm `MobileNavOpen` + `SetMobileNavOpen` (tách khỏi `SidebarCollapsed`) | Không để trạng thái mobile làm sai desktop |
| `Components/Layout/SidebarNavigation.razor` | Tham số `Id`/`InDrawer`/`OnNavigate`; `aria-label` từng item | Dùng chung desktop+drawer; accessible name khi Collapsed |
| `Components/Layout/ThemeSelector.razor` (mới) | Dropdown 3 lựa chọn, tái dùng ThemeState | C |
| `Components/Layout/TopNavigationBar.razor` | Bỏ nhóm theme; nút mobile Menu mở Drawer; desktop toggle | C/D |
| `Components/Layout/MobileNavContent.razor` (mới) | Nội dung Drawer: header + Sidebar + ThemeSelector; đóng khi Esc/backdrop/item/route | B |

> Không sửa: `StudioShellLayout.razor` (giữ FluentProviders độc lập), `ThemeState.cs`, `ContextPanel*`, Domain/Application/Infrastructure, Docs/Design.

## 4. Design Tokens & breakpoint

- `--studio-sidebar-width:240px`, `--studio-sidebar-width-collapsed:48px`, `--studio-nav-item-height:40px`, `--studio-nav-icon-size:20px`.
- Breakpoint: `--studio-bp-tablet:768px` (dùng 767px cho mobile drawer theo baseline).
- Không tạo hệ token song song; token mới là extension thuần kích thước.
- Contrast token giữ nguyên (đã kiểm).

## 5. Quản lý trạng thái Desktop Sidebar & Mobile Drawer

- **Desktop:** `ShellState.SidebarCollapsed` + `ToggleSidebar()` (giữ nguyên). Nút desktop toggle `aria-expanded=!collapsed`, `aria-controls=studio-sidebar`.
- **Mobile:** `ShellState.MobileNavOpen` riêng biệt. Nút mobile Menu gọi `ShowDrawerAsync<MobileNavContent>` (Modal, Start, 280px, backdrop, Esc). `MobileNavOpen=true` khi mở, `false` ở `finally` sau khi drawer đóng. `aria-expanded=MobileNavOpen`, `aria-controls=studio-mobile-sidebar`.
- **Không xung đột:** hai trạng thái độc lập; desktop dùng collapse, mobile dùng drawer; CSS ẩn/hiện theo breakpoint.
- **Context Panel:** dùng `IDialogService.ShowDrawerAsync` riêng; không mở đồng thời với Mobile Nav (người dùng chỉ mở một). Không sửa ContextPanel.

## 6. Theme Selector

- `FluentMenuButton` (Subtle) + 3 `FluentMenuItem` (`Checked` theo `Theme.Current`, `OnClick` gọi `Theme.SetAsync`).
- Tái sử dụng `ThemeState` (localStorage, System watcher, lifecycle, resource cleanup giữ nguyên).
- `aria-label`/`Title` = nhãn hiện tại (Sáng/Tối/Hệ thống) → accessible name khi chỉ icon.
- Đặt cuối Sidebar (desktop) và cuối Mobile Drawer → dùng được cả hai.

## 7. Build & Test Results

- `dotnet build AI.GameStudio.slnx`: **0 Warning, 0 Error**.
- `dotnet test AI.GameStudio.slnx`: **Passed 17, Failed 0, Skipped 0**.
- Runtime (HTTP headless): `/health` Healthy; `/`, `/coming-soon?section=projects`, `/preview` 200; route lạ 404; head `lang=vi`, tokens/base css, no bootstrap; log không exception.
- Ranh giới: Pages không Fluent; Components không Infra/EF.

## 8. Acceptance Matrix

| Hạng mục | Status | Ghi chú |
|---|---|---|
| RWD-01 collapsed 48px | PASS (code) | Token 48px |
| RWD-02 icon 20×20 | PASS (code) | CSS width/height + flex-shrink:0 |
| RWD-03 nav item ≥40px | PASS (code) | min-height 40px |
| RWD-04 mobile sidebar ẩn | PASS (code) | display:none <768px |
| RWD-05 theme không va breadcrumb | PASS (code) | Bỏ nhóm theme + ellipsis |
| Mobile Drawer overlay/backdrop/Esc | PASS (code) | Fluent ShowDrawerAsync Modal |
| Drawer đóng khi chọn item/route | PASS (code) | OnNavigate + LocationChanged |
| aria-expanded/aria-controls | PASS (code) | Desktop + mobile |
| Focus management drawer | PARTIAL | Fluent Dialog trap; chưa verify runtime |
| Theme Selector dropdown | PASS (code) | FluentMenuButton + ThemeState |
| Theme persistence/live | PARTIAL | Code giữ nguyên; runtime NOT VERIFIED |
| Keyboard nav | NOT VERIFIED | Cần trình duyệt |
| Target 24px / reflow 320px / 2.4.11 | NOT VERIFIED | Cần trình duyệt |
| Browser console | NOT VERIFIED | Không có browser |

## 9. Regression risks

- Mobile Drawer và Context Panel đều dùng `IDialogService` — nếu mở đồng thời có thể lồng dialog; kịch bản hiện tại không mở đồng thời.
- `FluentNavItem` `aria-label` + `Tooltip` đồng thời: tooltip vẫn hiện, accessible name lấy aria-label.
- Collapsed 48px: icon 20px + padding phải vừa; nếu FluentNavItem padding lớn hơn 48px có thể tràn — cần kiểm runtime.
- Theme dropdown trong drawer 280px: menu có thể bị cắt nếu drawer overflow — cần kiểm runtime.

## 10. Cần người dùng kiểm thử thủ công

- 8 viewport: 1920/1366/1024/768/767/700/375/320.
- Desktop collapse/expand; mobile drawer mở/đóng (Esc, backdrop, nút, chọn item).
- Theme dropdown (desktop collapsed + mobile drawer); reload persistence; đổi OS theme.
- Keyboard: Tab/Enter/Space/Esc; focus không vào sidebar khi drawer đóng; focus trap trong drawer.
- Context Panel + Mobile Nav không xung đột.
- Browser console errors.

## 11. Quyết định kỹ thuật phát sinh

- Dùng **hai nút** (desktop toggle + mobile Menu) thay vì một nút đa năng, để tránh JS phát hiện viewport; CSS ẩn/hiện theo breakpoint.
- `MobileNavOpen` tách riêng `SidebarCollapsed` (không tái dùng) để tránh trạng thái chéo.
- Dùng `FluentMenuButton` (không `FluentMenu`+`Trigger`) do API v5.1.0 ổn định hơn.
- `DialogAlignment.Start` (không `Alignment.Start`).

## 12. Git status cuối

```
 M src/Studio.Web/Components/Layout/SidebarNavigation.razor
 M src/Studio.Web/Components/Layout/TopNavigationBar.razor
 M src/Studio.Web/Services/ShellState.cs
 M src/Studio.Web/wwwroot/css/base.css
 M src/Studio.Web/wwwroot/css/tokens.css
?? src/Studio.Web/Components/Layout/MobileNavContent.razor
?? src/Studio.Web/Components/Layout/ThemeSelector.razor
```

> Dừng tại đây. Không commit/push/PR. Không sang Phase 2. Chờ Studio Director đánh giá độc lập.