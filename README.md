
# HỆ THỐNG TRA CỨU DỮ LIỆU HỌC TẬP
## Student Learning System
Họ và tên: LÊ THỊ HIỀN
Mã Sinh Viên: DTC245300038
## 1. Giới thiệu dự án

Student Learning System là hệ thống tra cứu dữ liệu học tập được xây dựng bằng ASP.NET Core và .NET 11.

Hệ thống hỗ trợ quản lý, tra cứu thông tin sinh viên, môn học và xử lý các yêu cầu học tập thông qua kiến trúc dịch vụ phân tán.

Dự án áp dụng các công nghệ REST API, SignalR, GraphQL, gRPC, RabbitMQ, Background Worker và Event-Driven Architecture.

## 2. Mục tiêu dự án

- Xây dựng hệ thống gồm nhiều dịch vụ độc lập.
- Quản lý và tra cứu thông tin sinh viên, môn học.
- Xây dựng REST API phục vụ trao đổi dữ liệu.
- Sử dụng SignalR để gửi thông báo thời gian thực.
- Sử dụng GraphQL để truy vấn dữ liệu linh hoạt.
- Sử dụng gRPC để giao tiếp giữa các dịch vụ.
- Sử dụng RabbitMQ để xử lý thông điệp bất đồng bộ.
- Áp dụng Background Worker để xử lý tác vụ nền.
- Xây dựng kiến trúc hướng sự kiện và mô hình Publish/Subscribe.

## 3. Công nghệ sử dụng

| Công nghệ | Chức năng |
|---|---|
| C# | Ngôn ngữ lập trình |
| .NET 11 | Nền tảng phát triển |
| ASP.NET Core Web API | Xây dựng REST API |
| Entity Framework Core | Truy cập cơ sở dữ liệu |
| SQLite | Lưu trữ dữ liệu |
| SignalR | Giao tiếp thời gian thực |
| GraphQL | Truy vấn dữ liệu |
| Hot Chocolate | Xây dựng GraphQL |
| gRPC | Giao tiếp giữa các dịch vụ |
| Protocol Buffers | Định nghĩa dữ liệu gRPC |
| RabbitMQ | Hàng đợi thông điệp |
| BackgroundService | Xử lý tác vụ nền |
| Docker | Đóng gói ứng dụng |
| Docker Compose | Quản lý các container |
| GitHub | Quản lý mã nguồn |

## 4. Cấu trúc dự án

```text
StudentLearningSystem_LamLai/
│
├── StudentService/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Hubs/
│   ├── GraphQL/
│   ├── GrpcServices/
│   ├── Events/
│   └── Program.cs
│
├── CourseService/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── GrpcServices/
│   └── Program.cs
│
├── Learning.Data/
│
├── Learning.Worker/
│
├── LearningClient/
│
├── Shared.Contracts/
│
├── docker-compose.yml
│
└── StudentLearningSystem.slnx
```

## 5. Các chức năng đã triển khai

### Bài 1: Xây dựng REST API

- Xây dựng các dịch vụ Web API.
- Xây dựng các endpoint quản lý và tra cứu dữ liệu.
- Kết nối cơ sở dữ liệu SQLite.
- Sử dụng Entity Framework Core.

### Bài 2: Xử lý thời gian thực với SignalR

- Cấu hình SignalR trong StudentService.
- Xây dựng NotificationHub.
- Cho phép gửi thông báo đến các client đang kết nối.
- Sử dụng phương thức SendNotification để gửi thông báo.

Endpoint:

```text
http://localhost:5103/notificationHub
```

### Bài 3: Xây dựng GraphQL

- Tích hợp thư viện Hot Chocolate.
- Xây dựng Query để truy vấn dữ liệu sinh viên.
- Hỗ trợ lấy danh sách sinh viên.
- Hỗ trợ tìm sinh viên theo ID.

Endpoint:

```text
http://localhost:5103/graphql
```

### Bài 4: Giao tiếp giữa các dịch vụ bằng gRPC

- Xây dựng StudentGrpcService.
- Xây dựng CourseGrpcService.
- Sử dụng Protocol Buffers để định nghĩa hợp đồng giao tiếp.
- Cấu hình HTTP/2 cho gRPC.
- Cho phép các dịch vụ trao đổi dữ liệu với nhau.

### Bài 5: Xử lý bất đồng bộ với hàng đợi và dịch vụ nền

- Tích hợp RabbitMQ.
- Xây dựng hàng đợi xử lý yêu cầu học tập.
- Xây dựng Learning Worker.
- Worker nhận thông điệp từ RabbitMQ.
- Worker gọi các dịch vụ thông qua gRPC.
- Lưu kết quả xử lý vào cơ sở dữ liệu.
- Cập nhật trạng thái yêu cầu học tập.

### Bài 6: Hoàn thiện xử lý bất đồng bộ

- Tiếp nhận yêu cầu học tập thông qua REST API.
- Đưa yêu cầu vào hàng đợi RabbitMQ.
- Xử lý yêu cầu ở Background Worker.
- Theo dõi trạng thái xử lý.
- Trả kết quả sau khi xử lý hoàn tất.

### Bài 7: Kiến trúc hướng sự kiện và Pub/Sub

- Xây dựng mô hình Event-Driven Architecture.
- Sử dụng RabbitMQ Topic Exchange.
- Worker phát sự kiện khi yêu cầu học tập hoàn tất.
- StudentService đăng ký nhận sự kiện.
- Sử dụng SignalR gửi thông báo đến client.
- Client nhận thông báo khi quá trình xử lý hoàn thành.

Các thành phần sự kiện:

```text
Exchange: learning.events

Routing Key: learning.request.completed

Queue: studentservice.learning.completed

Event: LearningRequestCompletedEvent
```

## 6. Kiến trúc hệ thống

```mermaid
flowchart TD
    A[Learning Client] --> B[Student Service]
    A --> C[Course Service]

    B --> D[REST API]
    B --> E[GraphQL]
    B --> F[SignalR Hub]

    B --> G[RabbitMQ Queue]
    G --> H[Learning Worker]

    H --> I[Student Service gRPC]
    H --> J[Course Service gRPC]

    H --> K[Learning Database]

    H --> L[RabbitMQ Exchange]
    L --> M[Student Service Subscriber]

    M --> F
    F --> A
```

## 7. Cấu hình cổng dịch vụ

| Dịch vụ | Cổng | Giao thức |
|---|---:|---|
| StudentService | 5103 | HTTP/1 |
| StudentService gRPC | 5105 | HTTP/2 |
| CourseService | 5104 | HTTP/1 |
| CourseService gRPC | 5106 | HTTP/2 |
| RabbitMQ | 5672 | AMQP |
| RabbitMQ Management | 15672 | Web |

## 8. Hướng dẫn cài đặt và chạy dự án

### Bước 1: Clone source code

```bash
git clone https://github.com/dtc245300038-bit/StudentLearningSystem_LamLai.git
```

### Bước 2: Di chuyển vào thư mục dự án

```bash
cd StudentLearningSystem_LamLai
```

### Bước 3: Kiểm tra .NET SDK

```bash
dotnet --version
```

Yêu cầu .NET SDK 11.

### Bước 4: Khởi động RabbitMQ

Khởi động RabbitMQ trước khi chạy hệ thống.

Đảm bảo RabbitMQ có thể truy cập tại cổng 5672 và thông tin đăng nhập khớp với cấu hình ứng dụng.

### Bước 5: Chạy hệ thống bằng Docker Compose

```bash
docker compose up --build
```

Hoặc chạy ở chế độ nền:

```bash
docker compose up --build -d
```

### Bước 6: Kiểm tra container

```bash
docker compose ps
```

### Bước 7: Xem log hệ thống

```bash
docker compose logs -f
```

### Bước 8: Dừng hệ thống

```bash
docker compose down
```

## 9. Các địa chỉ truy cập

| Thành phần | Địa chỉ |
|---|---|
| StudentService | http://localhost:5103 |
| CourseService | http://localhost:5104 |
| GraphQL | http://localhost:5103/graphql |
| SignalR Hub | http://localhost:5103/notificationHub |

Lưu ý: gRPC sử dụng HTTP/2 nên cần công cụ hỗ trợ gRPC để kiểm tra.

## 10. Dữ liệu mẫu

### Danh sách sinh viên

| Mã sinh viên | Họ tên | Email |
|---|---|---|
| SV001 | Nguyen Van An | an@gmail.com |
| SV002 | Tran Thi Binh | |
| SV003 | Le Van Cuong | |

### Danh sách môn học

| Mã môn học | Tên môn học | Số tín chỉ |
|---|---|---:|
| CS101 | Lap trinh C# | 3 |
| CS102 | Co so du lieu | 3 |
| CS103 | Lap trinh mang | 4 |
| CS104 | Lap trinh Web | 3 |

## 11. Kết quả đạt được

- Xây dựng hệ thống gồm nhiều dịch vụ độc lập.
- Triển khai REST API để trao đổi dữ liệu.
- Tích hợp SignalR để gửi thông báo thời gian thực.
- Tích hợp GraphQL để truy vấn dữ liệu.
- Xây dựng giao tiếp gRPC giữa các dịch vụ.
- Tích hợp RabbitMQ để xử lý thông điệp bất đồng bộ.
- Xây dựng Background Worker để xử lý tác vụ nền.
- Triển khai mô hình Event-Driven Architecture.
- Sử dụng Docker Compose để chạy các dịch vụ.

## 12. Hướng phát triển

- Xây dựng giao diện người dùng hoàn chỉnh.
- Bổ sung chức năng đăng nhập và phân quyền.
- Tăng cường bảo mật hệ thống.
- Bổ sung kiểm thử tự động.
- Tối ưu hiệu năng xử lý dữ liệu.
- Bổ sung logging và giám sát hệ thống.

## 13. Thông tin dự án

**Tên dự án:** Student Learning System

**Đề tài:** Đề tài 19 – Hệ thống tra cứu dữ liệu học tập

**Nền tảng:** ASP.NET Core / .NET 11

**Repository GitHub:**

https://github.com/dtc245300038-bit/StudentLearningSystem_LamLai

---

**Student Learning System – Hệ thống tra cứu dữ liệu học tập**
