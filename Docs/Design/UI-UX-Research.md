# UI-UX Research — AI Game Studio Dashboard

## 1. Mô tả tổng quan
Tài liệu nghiên cứu trải nghiệm người dùng (UX Research) cho **AI Game Studio Dashboard** — nền tảng web quản lý và điều phối nhiều AI Agent cùng tham gia quy trình phát triển game.

Khác với các Admin Dashboard quản trị dữ liệu CRUD truyền thống (chủ yếu xoay quanh biểu đồ doanh thu và bảng danh sách tĩnh), giao diện của AI Game Studio được thiết kế như một **trung tâm chỉ huy vận hành đa tác nhân (Multi-Agent Studio Orchestration Workspace)**, tập trung vào:
- Điều phối luồng công việc giữa con người (Studio Director / Game Creator) và các AI Agent chuyên trách.
- Minh bạch hóa trạng thái hoạt động, ranh giới tự động hóa và điểm kiểm duyệt (Human-in-the-Loop).
- Truy vết đầy đủ từ ý tưởng thiết kế game (GDD, lore, mechanics, balancing) đến triển khai kỹ thuật, kiểm thử và bàn giao sản phẩm (deliverables).

## 2. Cấu trúc nghiên cứu & Phân tích bài toán
1. **Chân dung người dùng & Hệ sinh thái cộng tác AI**
   - **Human Studio Director / Game Creator**: Người định hướng tầm nhìn game, chia nhỏ task, rà soát thiết kế, phê duyệt kết quả và quyết định các hành động quan trọng.
   - **AI Agents & Công cụ phối hợp (Mô hình Hybrid Collaboration)**:
     - Nhóm tư duy thiết kế, kiến trúc & phản biện: **ChatGPT** (Studio Director / Product Owner / Chief Architect), **Gemini** (Game Designer / Research / Creative), **Claude** (Principal Engineer / Technical Reviewer).
     - Nhóm triển khai mã nguồn & kiểm thử trong môi trường phát triển: **GitHub Copilot Pro** (coding agent chính trong VS Code), **Kilo Code** (coding/automation/QA agent bổ trợ trong VS Code).
2. **Nỗi đau (Pain Points) đặc thù khi làm game với nhiều AI**
   - Mất dấu trạng thái: Không rõ AI nào đang xử lý task nào, task nào đang chờ người dùng duyệt, hay task nào bị kẹt (`Blocked` / `Changes Requested`).
   - Đứt gãy ngữ cảnh: Kết quả từ phiên thảo luận thiết kế game khó liên kết trực tiếp với task lập trình và deliverable đầu ra.
   - Rủi ro tự động hóa mù: Dễ nhầm lẫn giữa tác vụ tự động chạy trong hệ thống và bước phối hợp thủ công có kiểm soát với các phiên chat bên ngoài.
   - Quá tải thông tin: Nhiều luồng song song (Game Design, Art/UI Spec, Gameplay Code, Build/Test) cần phân cấp thị giác rõ ràng để ra quyết định nhanh.
3. **Nguyên tắc thiết kế trải nghiệm cốt lõi**
   - **Clarity over Decoration**: Tối giản chi tiết trang trí thừa, ưu tiên khả năng đọc lướt trạng thái và hành động tiếp theo.
   - **Human-in-the-Loop Gatekeeping**: Mọi điểm chuyển giao quan trọng đều hiển thị rõ trạng thái chờ duyệt và tiêu chí nghiệm thu.
   - **Honest Automation Boundaries**: Phân biệt rạch ròi giữa tác vụ tự động thực thi trong hệ thống và tác vụ vận hành thủ công có kiểm soát (không giả định Studio tự đọc phiên chat web bên ngoài khi chưa có API/connector chính thức).
   - **Full Traceability**: Mọi deliverable, log và thay đổi trạng thái đều truy ngược được tới Project, Task, Agent và Audit Log.

## 3. Component Hierarchy (Sơ đồ luồng & Phân cấp khái niệm UX)

```mermaid
flowchart TD
    A[Studio Director / Game Creator] --> B[Intent & Task Framing]
    B --> C[Role & Agent Assignment]
    C --> D{Chế độ phối hợp}
    D -->|Thủ công có kiểm soát| E[Prompt Dispatch & Result Capture]
    D -->|Workflow / Coding Agent| F[Execution & Build/Test Run]
    E --> G[Deliverable & Evidence Attachment]
    F --> G
    G --> H[Human Review & Gatekeeping]
    H -->|Approved| I[Next Pipeline Stage / Release]
    H -->|Changes Requested / Blocked| B
```

## 4. Layout Dimensions đề xuất
- **Desktop chuẩn (`>= 1440px`)**:
  - Top Navigation Bar: cao `56px`.
  - Sidebar Navigation: rộng `240px` (mở rộng) / `64px` (thu gọn).
  - Context Panel: rộng `360px` (dải linh hoạt `340px–380px`) khi mở.
  - Main Workspace: chiếm phần chiều rộng còn lại, vùng đọc nội dung tối ưu không bị bóp nghẹt.
- **Mật độ hiển thị (Information Density)**: Cân bằng theo chuẩn Fluent 2 — đủ gọn để giám sát đồng thời nhiều AI Agent và trạng thái task, nhưng luôn giữ khoảng thở `16px–24px` giữa các khối chức năng.

## 5. Màu sắc (Định hướng UX)
- Hỗ trợ đồng bộ **Light Mode** (làm việc ban ngày, đọc tài liệu thiết kế game dài) và **Dark Mode** (môi trường phát triển tập trung cao độ).
- Phân tách rõ tầng nền (Canvas, Card, Elevated Panel) và nhóm màu ngữ nghĩa cho vòng đời công việc (`Draft`, `Ready`, `Assigned / In Progress`, `Review`, `Approved`, `Changes Requested`, `Blocked`, `Failed`, `Cancelled`) cùng trạng thái AI Agent (`Working`, `Waiting Review`, `Idle`, `Blocked / Quota Alert`, `Manual Controlled`).

## 6. Typography (Định hướng UX)
- Sử dụng họ chữ sans-serif hiện đại theo hệ thống Fluent 2 cho văn bản giao diện và tài liệu thiết kế game.
- Sử dụng font monospace cho mã định danh (`Task ID`, `Project Code`), tên nhánh Git/worktree, đường dẫn file (`src/...`, `Docs/...`), prompt template và nhật ký thực thi.

## 7. Spacing (Định hướng UX)
- Áp dụng lưới cơ sở `4px` / `8px`.
- Khoảng cách nội bộ card: `16px`–`20px`; khoảng cách giữa các cụm widget điều phối: `20px`–`24px`.

## 8. Responsive Behavior
- **Desktop (`>= 1440px`)**: Hiển thị đầy đủ Sidebar, Main Workspace và Context Panel khi cần.
- **Laptop / Tablet (`768px–1439px`)**: Sidebar tự động ưu tiên trạng thái thu gọn (`64px`) khi mở Context Panel để bảo toàn chiều rộng làm việc chính.
- **Mobile (`< 768px`)**: Sidebar chuyển thành ngăn kéo phủ (overlay drawer); Context Panel chuyển thành ngăn trượt toàn màn hình hoặc bottom sheet.

## 9. Interaction Behavior
- **Phê duyệt & Xác nhận an toàn**: Các thao tác thay đổi trạng thái phê duyệt (`Approve`, `Request Changes`), hủy bỏ (`Cancel`) hoặc kích hoạt luồng xử lý nền/phát hành đều có phản hồi trực quan tức thì và hộp thoại xác nhận khi có tác động lớn.
- **Kiểm tra nhanh không rời ngữ cảnh**: Bấm vào một AI Agent, Task hoặc Project trên bất kỳ danh sách nào có thể mở **Context Panel** bên phải để xem thông tin chi tiết mà không làm mất vị trí đang theo dõi.
- **Điều hướng bàn phím**: Hỗ trợ phím tắt mở nhanh Global Search (`Ctrl + K` / `/`) và phím `Esc` để đóng Context Panel hoặc hộp thoại.