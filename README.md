# WebGPA

Ứng dụng web full-stack giúp sinh viên đại học **nhập điểm**, **xem danh sách điểm**, và **giả lập tính toán GPA** với hỗ trợ cả thang điểm 4.0 và thang điểm 10.

---

## Tech Stack

| Layer | Công nghệ |
|---|---|
| **Frontend** | React 19 + Vite 8, TailwindCSS 4, React Router v7, Lucide React |
| **Backend** | .NET 10, ASP.NET Core Web API, Entity Framework Core 10 |
| **Database** | PostgreSQL |
| **ORM** | Npgsql.EntityFrameworkCore.PostgreSQL |
| **Validation** | FluentValidation |
| **API Docs** | OpenAPI / Swagger |

---

## Tính năng

- 📝 **Nhập điểm linh hoạt** — Mỗi môn có thể có nhiều đầu điểm tùy chỉnh (Chuyên cần, Giữa kỳ, Cuối kỳ, Bài tập lớn...) với trọng số tự do, tự động tính điểm tổng kết
- 📊 **Xem danh sách điểm** — Nhóm theo học kỳ, xem chi tiết đầu điểm, filter theo kỳ/năm
- 📈 **GPA Summary** — GPA tích lũy, theo kỳ, theo năm; biểu đồ trực quan
- 🔄 **Chuyển đổi thang điểm** — Toggle giữa thang 10 và thang 4.0 
- 🧪 **Giả lập điểm (What-If)** — Thay đổi từng đầu điểm của môn đã học, xem GPA thay đổi real-time
- 🔮 **Dự đoán GPA (Prediction)** — Thêm môn tương lai + điểm mục tiêu → tính GPA dự kiến
- 🌙 **Dark / Light mode** — Tùy chỉnh chế độ sáng tối
- 📱 **Responsive** — Mobile, Tablet, Desktop

---

## Kiến trúc hệ thống

```
client/                     # React + Vite (port 5173)
└── src/
    ├── components/
    │   ├── Layout/         # AppLayout, Navbar, Sidebar
    │   ├── common/         # Button, Input, Select, Modal, Card, Badge, LoadingSpinner
    │   ├── grade/          # GradeForm, GradeTable, ComponentEditor
    │   ├── gpa/            # GpaSummaryCard, GpaChart, GpaScaleToggle
    │   └── simulation/     # WhatIfEditor, PredictionForm
    ├── pages/              # LoginPage, GradeInputPage, GradeListPage, SimulationPage
    ├── services/           # api.js (axios), gradeService, semesterService, simulationService
    ├── hooks/              # useGrades, useSemesters, useGpaCalculation
    ├── utils/              # gradeConverter, gpaCalculator, formatters
    └── constants/          # gradeScale.js

server/                     # .NET 10 Web API (port 5062)
├── Controllers/            # GradeController, SemesterController, SubjectController, SimulationController
├── Services/               # GradeService, SemesterService, SubjectService, SimulationService, GradeConversionService
├── Models/                 # User, Semester, Subject, Grade, GradeComponent
├── DTOs/                   # Request/Response DTOs cho từng entity
├── Profiles/               # AutoMapper profiles
├── Data/                   # WebGpaContext (EF Core DbContext)
└── Migrations/
```

---

## Database Schema

```
User ──< Semester ──< Grade ──< GradeComponent
User ──< Grade
Subject ──< Grade
```

**Quy tắc:**
- `TotalScore = Σ(Component.Score × Component.Weight)` — tính tự động
- Tổng `Weight` của tất cả components trong 1 Grade **phải bằng 1.0 (100%)**
- `LetterGrade` và `GradePoint4` — quy đổi tự động từ `TotalScore`

---

## Bảng quy đổi điểm

| Thang 10 | Điểm chữ | Thang 4.0 |
|---|---|---|
| 9.0 – 10.0 | A+ | 4.0 |
| 8.5 – 8.9 | A | 3.7 |
| 8.0 – 8.4 | B+ | 3.5 |
| 7.0 – 7.9 | B | 3.0 |
| 6.5 – 6.9 | C+ | 2.5 |
| 5.5 – 6.4 | C | 2.0 |
| 5.0 – 5.4 | D+ | 1.5 |
| 4.0 – 4.9 | D | 1.0 |
| < 4.0 | F | 0.0 |

---

## API Endpoints

### Semesters
| Method | Route | Mô tả |
|---|---|---|
| GET | `/api/semesters` | Lấy tất cả học kỳ |
| GET | `/api/semesters/{id}` | Chi tiết học kỳ + danh sách điểm |
| POST | `/api/semesters` | Tạo học kỳ mới |
| PUT | `/api/semesters/{id}` | Cập nhật học kỳ |
| DELETE | `/api/semesters/{id}` | Xóa học kỳ |

### Subjects
| Method | Route | Mô tả |
|---|---|---|
| GET | `/api/subjects` | Lấy tất cả môn học |
| GET | `/api/subjects/search?q=` | Tìm kiếm môn học |
| POST | `/api/subjects` | Tạo môn học mới |

### Grades
| Method | Route | Mô tả |
|---|---|---|
| GET | `/api/grades` | Lấy tất cả điểm (filter: semester, year) |
| GET | `/api/grades/{id}` | Chi tiết điểm + đầu điểm thành phần |
| POST | `/api/grades` | Tạo điểm mới (kèm components) |
| PUT | `/api/grades/{id}` | Cập nhật điểm |
| DELETE | `/api/grades/{id}` | Xóa điểm |
| GET | `/api/grades/gpa-summary` | GPA tổng hợp: theo kỳ, năm, tích lũy |

### Simulation
| Method | Route | Mô tả |
|---|---|---|
| POST | `/api/simulation/what-if` | Giả lập thay đổi điểm hiện tại |
| POST | `/api/simulation/predict` | Dự đoán GPA với môn mới |

---

## Cài đặt & Chạy local

### Yêu cầu
- [Node.js](https://nodejs.org/) >= 20
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) >= 15

### 1. Clone repo

```bash
git clone https://github.com/m1nh4ke/WebGpa
cd WebGpa
```

### 2. Cấu hình Backend

```bash
cd server
```

Cập nhật connection string trong `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=webgpa;Username=postgres;Password=yourpassword"
  }
}
```

Chạy migration và khởi động server:

```bash
dotnet ef database update
dotnet run
```

Backend sẽ chạy tại `http://localhost:5062`. Swagger UI có tại `http://localhost:5062/swagger`.

### 3. Cấu hình Frontend

```bash
cd ../client
npm install
npm run dev
```

Frontend sẽ chạy tại `http://localhost:5173`.

---

## Cấu trúc thư mục

```
WebGpa/
├── client/                  # React + Vite frontend
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── services/
│   │   ├── hooks/
│   │   ├── utils/
│   │   └── constants/
│   ├── package.json
│   └── vite.config.js
├── server/                  # .NET 10 Web API backend
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   ├── DTOs/
│   ├── Profiles/
│   ├── Data/
│   ├── Migrations/
│   ├── Program.cs
│   └── WebGpa.Api.csproj
└── README.md
```

---

## License

MIT