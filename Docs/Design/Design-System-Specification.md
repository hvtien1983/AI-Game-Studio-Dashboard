# Design System Specification — AI Game Studio Dashboard

## 1. Mô tả tổng quan
Tài liệu đặc tả hệ thống thiết kế (Design System) dành cho **AI Game Studio Dashboard**, xây dựng trên nền tảng **Microsoft Fluent 2 / Modern Design**.

Mục tiêu của hệ thống thiết kế:
- **Modern & Professional**: Giao diện công cụ sản xuất game và điều phối AI chuẩn mực, tinh gọn, không mang cảm giác trang quản trị mẫu rập khuôn.
- **Minimalist & Clear Visual Hierarchy**: Giảm nhiễu thị giác, làm nổi bật trạng thái AI Agent, tiến độ task và các điểm cần con người ra quyết định.
- **Consistent Spacing & Responsive**: Mọi thành phần tuân theo một hệ lưới thống nhất và thích ứng mượt mà trên nhiều kích thước màn hình.
- **Accessible & Dual-Theme**: Hỗ trợ đầy đủ **Light Mode** và **Dark Mode**, đạt chuẩn tương phản và điều hướng bàn phím.
- **Extensible**: Kiến trúc token và component tách lớp rõ ràng, sẵn sàng mở rộng cho các tính năng ở các giai đoạn tiếp theo của dự án.

## 2. Cấu trúc Design System
1. **Design Tokens Layer**: Màu sắc bề mặt, văn bản, đường viền, màu thương hiệu, màu trạng thái ngữ nghĩa, độ cao (elevation).
2. **Typography & Iconography Layer**: Thang cỡ chữ, trọng số, chiều cao dòng, font monospace, chuẩn biểu tượng Fluent UI System Icons.
3. **Layout & Spacing Layer**: Hệ đơn vị `4px`, bo góc, viền, lưới bố cục.
4. **Core UI Primitives**: Button, Input, Select, Badge/Pill, Card, Table/List, Tabs, Drawer, Dialog, Toast, Tooltip.
5. **Studio Domain Components**: Agent Status Card/Badge, Task Lifecycle Pill, Workflow Stepper, Deliverable Preview Card, Audit Log Timeline Row.

## 3. Component Hierarchy (Phân tầng hệ thống thiết kế)

```mermaid
flowchart TD
    T[Design Tokens: Light & Dark Themes] --> P[Core UI Primitives]
    T --> L[Layout & Grid Primitives]
    P --> D[Studio Domain Components]
    L --> D
    D --> V[Workspace Views & Context Panels]
```

## 4. Layout Dimensions & Grid đề xuất
- **Đơn vị cơ sở (Base Unit)**: `4px`.
- **Thang khoảng cách (Spacing Tokens)**:
  - `--space-1`: `4px`
  - `--space-2`: `8px`
  - `--space-3`: `12px`
  - `--space-4`: `16px`
  - `--space-5`: `20px`
  - `--space-6`: `24px`
  - `--space-8`: `32px`
- **Bo góc (Border Radius Tokens)**:
  - `--radius-sm`: `4px` (Badge, tag nhỏ, checkbox)
  - `--radius-md`: `6px` (Button, input, nav item)
  - `--radius-lg`: `8px` (Card, popover, dialog)
  - `--radius-full`: `9999px` (Status dot, pill đếm số lượng)
- **Độ dày viền (Border Width)**:
  - `--border-thin`: `1px` (Chuẩn cho card, bảng, input, đường phân cách)
  - `--border-focus`: `2px` (Vòng focus bàn phím `:focus-visible`)

## 5. Màu sắc (Light Mode & Dark Mode Tokens)

### 5.1 Bề mặt, Văn bản & Viền (Neutral Palette — Fluent 2 Inspired)

| Token | Vai trò | Light Mode | Dark Mode |
| :--- | :--- | :--- | :--- |
| `--bg-canvas` | Nền chính Main Workspace | `#FAFAFA` | `#141414` |
| `--bg-shell` | Nền Sidebar & Top Navigation | `#F3F3F3` | `#1B1B1B` |
| `--bg-surface` | Nền Card & khối nội dung | `#FFFFFF` | `#222222` |
| `--bg-surface-elevated` | Nền Context Panel, Popover, Modal | `#FFFFFF` | `#292929` |
| `--bg-subtle-hover` | Nền khi hover item/row | `#EAEAEA` | `#2E2E2E` |
| `--text-primary` | Tiêu đề, nội dung chính | `#1F1F1F` | `#F5F5F5` |
| `--text-secondary` | Mô tả phụ, nhãn metadata | `#5C5C5C` | `#B3B3B3` |
| `--text-disabled` | Văn bản vô hiệu hóa | `#9E9E9E` | `#6E6E6E` |
| `--border-default` | Viền thẻ, khung bố cục | `#E0E0E0` | `#333333` |
| `--border-strong` | Viền input, trạng thái hover control | `#BDBDBD` | `#4D4D4D` |

### 5.2 Màu nhấn chủ đạo (Brand Accent)

| Token | Vai trò | Light Mode | Dark Mode |
| :--- | :--- | :--- | :--- |
| `--accent-primary` | Nút hành động chính, chỉ thị active | `#0F6CBD` | `#479EF5` |
| `--accent-primary-hover` | Trạng thái hover nút chính | `#115EA3` | `#62ABF5` |
| `--accent-tint` | Nền nhấn nhẹ (active nav, selected row) | `#EBF3FC` | `#172B42` |

### 5.3 Màu ngữ nghĩa cho Trạng thái Task & AI Agent

| Nhóm trạng thái | Áp dụng cho | Light Mode (Nền / Chữ) | Dark Mode (Nền / Chữ) |
| :--- | :--- | :--- | :--- |
| **Active / Running** | `Assigned / In Progress`, `Working`, `Running` | `#E8F3FE` / `#0B5CAD` | `#162C46` / `#6CB4FA` |
| **Review / Attention** | `Review`, `Waiting Review`, `Changes Requested` | `#FFF4CE` / `#8A5300` | `#3B2E12` / `#F7C96B` |
| **Success / Ready** | `Approved`, `Completed`, `Ready`, `Healthy` | `#DFF6DD` / `#107C10` | `#163318` / `#6CCB5F` |
| **Blocked / Error** | `Blocked`, `Failed`, `Quota Exceeded` | `#FDE7E9` / `#C50F1F` | `#3F181C` / `#F47A82` |
| **Neutral / Manual** | `Draft`, `Idle`, `Manual Controlled`, `Cancelled` | `#EFEFEF` / `#4A4A4A` | `#2C2C2C` / `#BDBDBD` |

## 6. Typography

| Cấp độ | Font Family | Cỡ chữ | Trọng số | Line Height | Mục đích sử dụng |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Page Title (H1)** | `'Segoe UI Variable', 'Segoe UI', Inter, system-ui, sans-serif` | `24px` | `600` | `1.3` | Tiêu đề chính của từng trang trong Workspace |
| **Section Heading (H2)** | Sans-serif hệ thống | `16px` | `600` | `1.4` | Tiêu đề các khu vực trên Dashboard & Panel |
| **Card / Item Title (H3)** | Sans-serif hệ thống | `14px` | `600` | `1.4` | Tên Project, Task, AI Agent, Deliverable |
| **Body Default** | Sans-serif hệ thống | `14px` | `400` | `1.5` | Mô tả công việc, nội dung tài liệu, form |
| **Caption / Meta** | Sans-serif hệ thống | `12px` | `400`–`500` | `1.4` | Nhãn trạng thái, mốc thời gian, breadcrumb |
| **Code / Identifier** | `'Cascadia Code', 'JetBrains Mono', Consolas, monospace` | `12px`–`13px` | `400` | `1.5` | Task ID, đường dẫn file, branch, prompt/log |

- **Quy tắc số liệu**: Sử dụng `font-variant-numeric: tabular-nums` cho mọi bộ đếm, thời gian và chỉ số tiến độ để tránh xô lệch bố cục khi cập nhật.

## 7. Spacing Rules
- **Bên trong Card / Widget**: `16px` (compact) hoặc `20px` (standard).
- **Giữa các Card trong Grid**: `16px` (trên màn hình nhỏ) đến `24px` (trên desktop).
- **Trong Form**: Khoảng cách từ `Label` đến `Input` là `6px`; khoảng cách giữa các trường nhập liệu là `16px`.
- **Trong cụm nút hành động (Action Group)**: Khoảng cách giữa các nút là `8px`.

## 8. Responsive Behavior
- **Fluid Grid System**: Sử dụng CSS Grid tự động thích ứng (`repeat(auto-fit, minmax(...))` hoặc breakpoint chuẩn `768px`, `1024px`, `1440px`) thay vì cố định chiều rộng pixel cứng cho thẻ nội dung.
- **Bảng & Danh sách dày dữ liệu**: Trên màn hình `< 768px`, bảng dữ liệu chuyển sang dạng danh sách thẻ xếp chồng (stacked cards) hiển thị các trường quan trọng nhất (Tên, Trạng thái, Agent phụ trách, Thời gian cập nhật).

## 9. Interaction & Accessibility Behavior
- **Độ tương phản (Contrast)**: Mọi cặp màu chữ/nền đạt tối thiểu chuẩn **WCAG 2.1 AA (`>= 4.5:1`)** trên cả Light Mode và Dark Mode.
- **Đa tín hiệu nhận diện trạng thái**: Không bao giờ chỉ dùng màu sắc đơn lẻ để biểu thị trạng thái AI Agent hoặc Task; luôn kết hợp **Icon trạng thái + Nhãn văn bản rõ ràng + Màu sắc**.
- **Focus & Keyboard**: Mọi thành phần tương tác hỗ trợ phím `Tab`, `Enter`, `Space`, `Esc` và hiển thị vòng viền `:focus-visible` `2px` rõ nét.
- **Motion tiết chế**: Hiệu ứng chuyển đổi (đóng/mở Context Panel, hover card) giữ ở mức `120ms–180ms` (`ease-out`) và tôn trọng tùy chọn `prefers-reduced-motion`.