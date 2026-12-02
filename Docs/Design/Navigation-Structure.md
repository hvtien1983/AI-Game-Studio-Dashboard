# Navigation Structure & Dashboard Specification — AI Game Studio Dashboard

## 1. Mô tả tổng quan
Tài liệu đặc tả kiến trúc điều hướng toàn hệ thống (Information Architecture & Navigation) và thiết kế chi tiết cho trang trung tâm **Dashboard (Studio Overview)** của **AI Game Studio Dashboard**.

Thiết kế đảm bảo người điều phối (Studio Director) có thể chuyển đổi mạch lạc giữa việc quan sát toàn cảnh studio và đi sâu vào từng dự án, nhiệm vụ, tác nhân AI hoặc sản phẩm bàn giao, với trọng tâm đặc biệt là **giám sát trực quan trạng thái hoạt động của đội ngũ AI Agent**.

## 2. Cấu trúc điều hướng toàn cục

```mermaid
flowchart LR
    subgraph TopBar["Top Navigation (Luôn hiện diện)"]
        TB1[Breadcrumb]
        TB2[Global Search]
        TB3[AI Agent Status]
        TB4[Notifications]
        TB5[User Profile]
    end

    subgraph Sidebar["Sidebar Navigation (8 phân hệ chính)"]
        M1["1. Studio Overview (Dashboard)"]
        M2["2. Projects"]
        M3["3. Tasks"]
        M4["4. AI Team"]
        M5["5. Workflows"]
        M6["6. Deliverables"]
        M7["7. Activity / Audit Log"]
        M8["8. Settings"]
    end

    subgraph Context["Context Panel (Mở theo ngữ cảnh)"]
        CP1[Project Quick Inspector]
        CP2[Task Quick Inspector]
        CP3[AI Agent Quick Inspector]
    end

    Sidebar --> MainContent[Main Workspace]
    TopBar --> MainContent
    MainContent <--> Context
```

### 2.1 Danh mục Sidebar Navigation (8 khu vực bắt buộc)

| STT | Tên mục | Tuyến điều hướng đề xuất | Mục đích chức năng chính |
| :--- | :--- | :--- | :--- |
| 1 | **Studio Overview** | `/` | Trang Dashboard tổng hợp toàn bộ hoạt động vận hành của Studio |
| 2 | **Projects** | `/projects` | Quản lý danh sách dự án game, phạm vi, mục tiêu và tiến độ từng dự án |
| 3 | **Tasks** | `/tasks` | Điều phối nhiệm vụ phát triển game theo vòng đời trạng thái và tiêu chí nghiệm thu |
| 4 | **AI Team** | `/ai-team` | Quản lý danh sách AI Agent, vai trò chuyên môn, chế độ phối hợp và trạng thái hoạt động |
| 5 | **Workflows** | `/workflows` | Giám sát quy trình phối hợp nhiều bước, tác vụ nền, retry và điểm chờ phê duyệt |
| 6 | **Deliverables** | `/deliverables` | Quản lý tài liệu thiết kế game, mã nguồn, đặc tả, asset và kết quả bàn giao chờ duyệt |
| 7 | **Activity / Audit Log** | `/audit-log` | Nhật ký truy vết toàn bộ thao tác của người dùng, AI Agent và thay đổi trạng thái |
| 8 | **Settings** | `/settings` | Cấu hình studio, giao diện (Light/Dark), quy tắc phê duyệt và thiết lập hệ thống |

## 3. Thiết kế chi tiết Dashboard (`Studio Overview`)

Trang **Studio Overview** được tổ chức thành **6 khu vực chức năng**, trong đó **AI Team Status** giữ vị trí trọng tâm để người dùng nắm bắt ngay năng lực và trạng thái vận hành của các AI Agent.

### 3.1 Component Hierarchy của Dashboard

```text
StudioOverviewPage
├── WorkspaceHeader
│   ├── PageTitle ("Studio Overview")
│   ├── PageDescription ("Giám sát vận hành AI Game Studio, trạng thái đội ngũ AI Agent và tiến độ phát triển game.")
│   └── PrimaryActions ("+ New Task", "+ New Project")
└── StudioOverviewGrid
    ├── Row 1: Khối trọng tâm điều phối (AI Team & Tasks)
    │   ├── AiTeamStatusPanel (Trọng tâm - Chiếm ưu tiên thị giác)
    │   │   ├── PanelHeader (Bộ lọc trạng thái Agent + Liên kết "Xem toàn bộ AI Team")
    │   │   └── AiAgentStatusGrid
    │   │       └── AiAgentStatusCard (Avatar/Icon + Tên Agent + Vai trò + Trạng thái hiện tại + Task đang xử lý + Nhãn chế độ phối hợp)
    │   └── TasksOverviewPanel
    │       ├── TaskLifecycleSummaryBar (Số lượng theo trạng thái: Draft, Ready, Assigned/In Progress, Review, Approved, Blocked/Failed)
    │       └── PriorityTasksList (Danh sách task cần chú ý / chờ duyệt ngay)
    ├── Row 2: Khối vận hành luồng & Dự án
    │   ├── WorkflowActivityPanel
    │   │   └── ActiveWorkflowList (Tên workflow, bước hiện tại, tiến độ bước, trạng thái chạy/chờ duyệt)
    │   └── ActiveProjectsPanel
    │       └── ActiveProjectCards (Tên dự án game, giai đoạn hiện tại, tiến độ task, số agent tham gia)
    └── Row 3: Khối đầu ra & Truy vết
        ├── RecentDeliverablesPanel
        │   └── DeliverableRowList (Tên sản phẩm bàn giao, loại, Agent tạo, Task liên kết, trạng thái duyệt)
        └── RecentActivitiesPanel
            └── AuditTimelineList (Thời gian, tác nhân thực hiện, hành động, đối tượng tác động)
```

### 3.2 Chi tiết hiển thị 6 khu vực trên Dashboard

1. **AI Team Status *(Khu vực trọng tâm)***
   - Hiển thị danh sách thẻ trạng thái của từng AI Agent / công cụ trong đội: **ChatGPT** (Studio Director / Chief Architect), **Gemini** (Game Designer / Research), **Claude** (Principal Engineer / Reviewer), **GitHub Copilot Pro** (Primary Coding Agent), **Kilo Code** (Implementation / QA Agent).
   - Mỗi thẻ Agent hiển thị rõ 5 thông tin cốt lõi:
     - **Danh tính & Vai trò**: Tên Agent và vai trò chuyên môn được giao.
     - **Trạng thái hoạt động thời gian thực / hiện tại**: Huy hiệu trực quan (`Working`, `Waiting Review`, `Idle`, `Blocked / Quota Alert`, `Manual Controlled`).
     - **Ngữ cảnh công việc hiện tại**: Mã và tên Task đang đảm nhận (hoặc hiển thị `"Sẵn sàng nhận nhiệm vụ"` khi `Idle`).
     - **Chế độ vận hành**: Phân biệt rõ `Manual Controlled` (phối hợp thủ công có kiểm soát qua prompt/kết quả) và `Local / Workflow Execution` (thực thi qua môi trường dev/worker).
     - **Hành động nhanh**: Nút mở **Context Panel** để xem chi tiết prompt/nhiệm vụ hoặc điều hướng tới trang **AI Team**.
2. **Tasks Overview**
   - Thanh tổng hợp số lượng task theo các trạng thái chuẩn: `Draft`, `Ready`, `Assigned / In Progress`, `Review`, `Approved`, cùng nhóm ngoại lệ cần xử lý (`Changes Requested`, `Blocked`, `Failed`, `Cancelled`).
   - Danh sách rút gọn các task đang ở trạng thái `Review` hoặc `Blocked` để Studio Director ưu tiên xử lý ngay.
3. **Workflow Activity**
   - Hiển thị các luồng công việc đa bước đang chạy hoặc tạm dừng chờ xác nhận (ví dụ: *GDD Concept → Architecture Review → Implementation → Build & Test*).
   - Thể hiện rõ bước đang thực thi, trạng thái retry/timeout (nếu có) và nút xem chi tiết.
4. **Active Projects**
   - Thẻ tóm tắt các dự án game đang hoạt động: tên dự án, trạng thái tổng thể, tỷ lệ hoàn thành task và lối tắt mở trang chi tiết dự án.
5. **Recent Deliverables**
   - Danh sách các kết quả bàn giao mới nhất (tài liệu thiết kế, đặc tả kỹ thuật, bản cập nhật mã nguồn, báo cáo kiểm thử) kèm trạng thái phê duyệt (`Pending Review`, `Approved`, `Changes Requested`).
6. **Recent Activities**
   - Dòng sự kiện kiểm toán gần nhất ghi nhận rõ: **Ai / Agent nào** đã thực hiện **hành động gì**, trên **Project/Task nào**, vào **thời điểm nào**.

## 4. Layout Dimensions đề xuất cho Dashboard
- **Khoảng cách giữa các hàng (Row Gap)**: `24px`.
- **Khoảng cách giữa các cột (Column Gap)**: `20px`.
- **Tỷ lệ phân chia cột trên Desktop (`>= 1440px`)**:
  - **Row 1**: `AI Team Status` chiếm `7/12` chiều rộng (`~58%`), `Tasks Overview` chiếm `5/12` chiều rộng (`~42%`) để làm nổi bật trạng thái đội AI.
  - **Row 2**: `Workflow Activity` (`6/12`) và `Active Projects` (`6/12`).
  - **Row 3**: `Recent Deliverables` (`6/12`) và `Recent Activities` (`6/12`).
- **Padding bên trong từng Panel**: `20px`.

## 5. Màu sắc & Nhận diện trực quan trên Dashboard
- **AI Team Status**:
  - Thẻ của Agent đang ở trạng thái `Working` hoặc `Waiting Review` có viền nhấn nhẹ theo màu trạng thái để thu hút ánh nhìn tự nhiên.
  - Thẻ của Agent ở trạng thái `Idle` giữ viền trung tính (`--border-default`) để giảm nhiễu thị giác.
- **Chỉ số thống kê**: Sử dụng chữ số dạng bảng (`tabular-nums`), kích thước `20px–24px` (`Semibold`) cho các bộ đếm tổng hợp trong `Tasks Overview`.

## 6. Typography trên Dashboard
- Tiêu đề mỗi trong 6 khu vực: `16px`, `Semibold`, kèm liên kết hành động phụ (`"Xem tất cả →"`) cỡ `13px`, màu `--accent-primary`.
- Tên Agent / Tên Project / Tên Deliverable: `14px`, `Semibold`.
- Dòng phụ mô tả task đang chạy hoặc thời gian hoạt động: `12px`–`13px`, màu `--text-secondary`.

## 7. Spacing
- Khoảng cách giữa các thẻ trong `AiAgentStatusGrid`: `12px`.
- Khoảng cách giữa các dòng trong danh sách `Recent Deliverables` và `Recent Activities`: `8px`–`10px` với đường kẻ mờ phân tách hoặc nền hover nhẹ.

## 8. Responsive Behavior
- **Desktop (`>= 1440px`)**: Bố cục 2 cột theo tỷ lệ `7:5` (Row 1) và `6:6` (Row 2, Row 3); `AiAgentStatusGrid` hiển thị 2–3 thẻ trên một hàng.
- **Laptop / Tablet (`768px–1439px`)**: Các panel chuyển sang xếp 1 cột toàn chiều rộng (`12/12`) nếu mở Context Panel, hoặc giữ 2 cột khi Context Panel đóng.
- **Mobile (`< 768px`)**: Toàn bộ 6 khu vực xếp dọc 1 cột theo thứ tự ưu tiên: `AI Team Status` → `Tasks Overview` → `Workflow Activity` → `Active Projects` → `Recent Deliverables` → `Recent Activities`.

## 9. Interaction Behavior
- **Tương tác với AI Team Status**:
  - Bấm vào một thẻ **AI Agent** trên Dashboard sẽ mở **Context Panel** bên phải hiển thị: vai trò chi tiết, task đang gán, lịch sử bàn giao gần nhất và nút chuyển nhanh sang trang `AI Team` hoặc `Tasks`.
  - Cho phép lọc nhanh các thẻ Agent ngay trên Dashboard theo trạng thái (`Tất cả`, `Đang hoạt động`, `Chờ duyệt`, `Sẵn sàng`).
- **Tương tác Drill-down từ các số liệu**:
  - Bấm vào nhãn trạng thái trong `Tasks Overview` (ví dụ: `Review (3)` hoặc `Blocked (1)`) sẽ điều hướng sang trang `/tasks` với bộ lọc trạng thái tương ứng được kích hoạt sẵn.
  - Bấm vào một mục trong `Recent Deliverables` mở trực tiếp chi tiết sản phẩm bàn giao để kiểm tra và phê duyệt.