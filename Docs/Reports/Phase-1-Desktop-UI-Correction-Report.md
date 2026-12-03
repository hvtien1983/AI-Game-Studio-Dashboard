# Phase 1 — Desktop UI Runtime Correction Report

> Ngày: 2026-12-03
> Agent: Kilo Code — Implementation Agent
> Nhánh: `feature/core-studio-ui-foundation` (KHÔNG commit/push/PR)
> Nguồn: Runtime Acceptance G1 (4 vấn đề UI-01..UI-04).

## 1. Root cause & Fix

### UI-01 — Topbar Navigation Button 96×32
- **Root cause:** `FluentButton` render web component `<fluent-button>` (Shadow DOM). Host không đặt kích thước → control mặc định `min-width`/padding nội tại cho nút có nhãn → 96×32. SVG 20×20 nhưng nút không vuông.
- **Fix:** Host `fluent-button.studio-topbar__desktop-nav/__mobile-nav` đặt `width/height/min-width:40px; padding:0; box-sizing:border-box; display:inline-flex; align-items/justify-content:center`. Reset shadow part công khai `::part(control){min-width:0;padding:0;width/height:100%}`. Giữ aria-label/tooltip/aria-expanded/focus.
- **API/CSS evidence:** `FluentButton` base `FluentComponentBase`, host `<fluent-button>`; part `control` là part FAST công khai. (Shadow CSS nội bộ không đọc được từ package; đã style host + part công khai, KHÔNG đoán selector nội bộ khác.)

### UI-02 — Icon Sidebar Collapsed lệch phải
- **Root cause:** `a.fluent-navitem` chỉ 32px (co theo nội dung) trong nav 47px, icon ở đầu → lệch phải so với sidebar 48px. Padding/indent mặc định của FluentNavItem.
- **Fix:** Collapsed `a{width:100%; justify-content:center; padding:0; margin:0; gap:0}` → item 40×40 căn giữa sidebar 48px, icon 20×20 căn giữa item. Không transform/margin âm. Không ảnh hưởng Expanded/Drawer (selector `.studio-shell--collapsed`).

### UI-03 — Theme Selector luôn hiển thị Menu Items
- **Root cause:** `FluentMenu` + `Trigger` (CSS selector string) trong 5.1.0 không đảm bảo đóng mặc định/định vị ổn định (menu items render thường trực, tràn sidebar khi Collapsed). `FluentMenuButton` 5.1.0 **không có property `Menu`** (đã reflect) → không dùng được.
- **Fix (Studio Component layer, theo cho phép task):** Dropdown tối thiểu = `FluentButton` (chính thức) + overlay Studio: backdrop trong suốt (click ngoài → đóng) + menu `role=menu` với 3 `menuitemradio` (Sáng/Tối/Hệ thống, `aria-checked`). Đóng mặc định; mở khi click trigger; đóng khi chọn item / click ngoài / Escape (`@onkeydown`). Menu mở lên trên ở footer; Collapsed mở sang phải. Không đổi kích thước/layout sidebar. Không thêm framework. ThemeState/persistence giữ nguyên.

### UI-04 — Expanded Navigation Alignment (thụt lề lớn)
- **Root cause:** Cộng dồn padding nhiều lớp `FluentNav` + `FluentNavItem` mặc định.
- **Fix:** `.studio-sidebar__menu{padding:0}`; `a{padding-inline:12px; gap:12px; margin:0}`; section header `padding-inline:12px`. Icon 20×20 cùng trục dọc (tại 12px), label cùng trục (tại 12+20+12=44px). Giữ active/hover/tooltip/keyboard.

## 2. Bằng chứng API/CSS Fluent UI 5.1.0
- Reflect DLL: `FluentMenuButton` base=`FluentButton`, không có `Menu`; `FluentMenu.Trigger`=`String` (selector); `FluentMenuItem.Checked/OnClick`.
- Package CSS: `default-fuib.css` (4KB, không chứa host `fluent-button/nav`), bundle `.scp.css` (utility, minified). Web components dùng Shadow DOM → style qua host + `::part(control)`.

## 3. Danh sách file thay đổi
| File | Thay đổi |
|---|---|
| `wwwroot/css/tokens.css` | `--studio-control-size:40px`, `--studio-nav-padding-inline:12px`, `--studio-nav-gap:12px` |
| `wwwroot/css/base.css` | Topbar nav 40×40 + `::part(control)`; nav item expanded padding/gap; collapsed 40×40 căn giữa; section header; theme dropdown (backdrop/menu/items/collapsed-right) |
| `Components/Layout/ThemeSelector.razor` | Dropdown Studio layer (FluentButton + overlay), Escape/backdrop/select, aria-checked |
| `Docs/Reports/Phase-1-Desktop-UI-Correction-Report.md` | Báo cáo |

> Không sửa: ThemeState, StudioShellLayout, Domain/Application/Infrastructure, package version.

## 4. Before/After (dự kiến — chưa đo runtime)
| Thành phần | Before | After (mục tiêu) |
|---|---|---|
| Topbar nav button | 96×32 | 40×40 |
| Topbar SVG | 20×20 | 20×20 |
| Collapsed sidebar | 48 | 48 |
| Collapsed nav item | 32×40 (lệch) | 40×40 (giữa) |
| Collapsed SVG | 20×20 | 20×20 |
| Expanded nav padding | lớn (cộng dồn) | 12px |
| Icon–Label gap | không nhất quán | 12px |
| Theme menu | luôn hiện | đóng mặc định |

## 5. Build / Test Results
- `dotnet build AI.GameStudio.slnx`: **0 Warning, 0 Error**.
- `dotnet test AI.GameStudio.slnx`: **Passed 17, Failed 0, Skipped 0**.
- Runtime HTTP: `/health` Healthy; `/`, `/coming-soon?section=projects`, `/preview` 200; route lạ 404; log không exception.

## 6. Runtime Verification Status
- **NOT VERIFIED** (headless, không browser): toàn bộ số đo computed dimensions/alignment, theme menu đóng/mở, shadow part `control` áp dụng thực tế. Không đánh dấu PASS chỉ vì build/CSS.
- **Hướng dẫn DevTools cho Studio Director:**
  1. Mở DevTools → Elements. Chọn `fluent-button.studio-topbar__desktop-nav` → Computed: kiểm 40×40; SVG 20×20; icon căn giữa.
  2. Chọn `aside.studio-sidebar` (Collapsed 48px) → `a.fluent-navitem` phải 40×40, icon căn giữa; kiểm `::part(control)` nếu dùng.
  3. Expanded: đo `padding-inline` của `a` = 12px, gap 12px; icon/label thẳng trục.
  4. Theme: click trigger → menu hiện; click ngoài/Escape/chọn item → đóng; Collapsed menu mở sang phải, không tràn layout.
  5. Kiểm `getComputedStyle(el, '::part(control)')` nếu cần xác minh shadow.

## 7. Regression Risks
- `::part(control)` phụ thuộc tên part FAST; nếu version đổi part → cần điều chỉnh (đã ghim 5.1.0).
- Theme dropdown tùy biến (không FluentMenu) → cần kiểm keyboard (Tab/Escape) và focus; runtime NOT VERIFIED.
- Collapsed 40×40 với FluentNavItem shadow padding dư có thể vẫn lệch nếu shadow ép; đã reset host padding, cần đo runtime.

## 8. FluentNavItem Spacer Correction (bổ sung)
- **Bằng chứng runtime (Studio Director, DevTools):** `FluentNavItem` tự sinh `<span style="width:20px"></span>` rỗng trước `StudioIcon`, chiếm 20px + gap → icon/label thụt sâu. Ẩn span rỗng → căn chỉnh đúng (đã kiểm trực tiếp).
- **Fix:** Thêm rule vào `base.css`:
  ```css
  .studio-sidebar__menu a.fluent-navitem > span:first-child:empty { display: none; }
  ```
- **Phạm vi selector:** `span:first-child:empty` chỉ khớp span con đầu tiên **rỗng** → không ẩn `.studio-sidebar__label` (có chữ) hay thành phần chức năng khác. Áp dụng chung Desktop Expanded/Collapsed + Mobile Drawer (selector chung `.studio-sidebar__menu a.fluent-navitem`).
- **Không** dùng JS sửa DOM; không đổi cấu trúc Navigation; giữ 240/48/280px, item ≥40px, SVG 20×20, padding/gap, StudioIcon, active/tooltip/a11y.
- **Build/Test:** 0/0; 17/17.
- **Runtime:** NOT VERIFIED (headless) — Studio Director xác minh lại bằng DevTools.

## 9. Git status sau báo cáo
```
 M src/Studio.Web/Components/Layout/ContextPanelContent.razor
 M src/Studio.Web/Components/Layout/SidebarNavigation.razor
 M src/Studio.Web/Components/Layout/TopNavigationBar.razor
 M src/Studio.Web/Services/ShellState.cs
 M src/Studio.Web/wwwroot/css/base.css
 M src/Studio.Web/wwwroot/css/tokens.css
 M src/Studio.Web/wwwroot/js/studio.js
?? Docs/Reports/Phase-1-Responsive-Final-Fix-Report.md
?? Docs/Reports/Phase-1-Responsive-Navigation-Hardening-Report.md
?? Docs/Reports/Phase-1-Desktop-UI-Correction-Report.md
?? src/Studio.Web/Components/Layout/MobileNavContent.razor
?? src/Studio.Web/Components/Layout/ThemeSelector.razor
```

> Dừng tại đây. Không commit/push/merge/reset/clean/PR. Không sang Phase 2. Chờ nghiệm thu.