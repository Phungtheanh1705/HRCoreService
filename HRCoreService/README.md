# HR Core Service — Nhóm 1

Service quản lý hồ sơ nhân viên, phòng ban, chức vụ và hợp đồng.

## Thông tin kết nối

| Thông tin | Giá trị |
|-----------|---------|
| Base URL (local) | `http://localhost:5232` |
| Base URL (Docker) | `http://hr-core-api:5232` |
| Swagger UI | `http://localhost:5232/swagger` |

---

## Xác thực

Tất cả API đều yêu cầu JWT Bearer Token trong header:
Authorization: Bearer {token}
Token do **Auth Service** cấp. Các role hợp lệ: `Admin`, `HR`, `Manager`, `Employee`.

---

## API Endpoints

### Department — Phòng ban

| Method | Endpoint | Role | Mô tả |
|--------|----------|------|-------|
| GET | `/api/Department` | Admin, HR | Danh sách phòng ban |
| GET | `/api/Department/tree` | Admin, HR | Danh sách dạng cây cha-con |
| GET | `/api/Department/{id}` | Admin, HR | Chi tiết phòng ban |
| POST | `/api/Department` | Admin, HR | Tạo phòng ban mới |
| PUT | `/api/Department/{id}` | Admin, HR | Cập nhật phòng ban |
| DELETE | `/api/Department/{id}` | Admin, HR | Xóa mềm phòng ban |

**Ví dụ tạo phòng ban:**
```json
POST /api/Department
{
  "code": "IT",
  "name": "Phòng Công Nghệ Thông Tin",
  "parentId": null,
  "description": "Quản lý hệ thống IT"
}
```

---

### Position — Chức vụ

| Method | Endpoint | Role | Mô tả |
|--------|----------|------|-------|
| GET | `/api/Position` | Admin, HR | Danh sách chức vụ |
| GET | `/api/Position/{id}` | Admin, HR | Chi tiết chức vụ |
| POST | `/api/Position` | Admin, HR | Tạo chức vụ mới |
| PUT | `/api/Position/{id}` | Admin, HR | Cập nhật chức vụ |
| DELETE | `/api/Position/{id}` | Admin, HR | Xóa mềm chức vụ |

**Ví dụ tạo chức vụ:**
```json
POST /api/Position
{
  "code": "DEV",
  "name": "Lập trình viên",
  "departmentId": 1,
  "level": "Junior"
}
```

---

### Employee — Nhân viên

> **Nhóm Attendance và Payroll chú ý:** Dùng các endpoint này để lấy thông tin nhân viên.

| Method | Endpoint | Role | Mô tả |
|--------|----------|------|-------|
| GET | `/api/Employee` | Admin, HR, Manager | Danh sách nhân viên |
| GET | `/api/Employee/{id}` | Admin, HR, Manager, Employee | Chi tiết nhân viên |
| POST | `/api/Employee` | Admin, HR | Tạo nhân viên mới |
| PUT | `/api/Employee/{id}` | Admin, HR | Cập nhật hồ sơ |
| DELETE | `/api/Employee/{id}` | Admin | Xóa mềm nhân viên |

**Query params cho GET /api/Employee:**
| Param | Kiểu | Mô tả |
|-------|------|-------|
| `departmentId` | int | Lọc theo phòng ban |
| `status` | string | Lọc theo trạng thái: `Active`, `Inactive` |
| `page` | int | Trang hiện tại (mặc định: 1) |
| `pageSize` | int | Số bản ghi mỗi trang (mặc định: 10) |

**Ví dụ response GET /api/Employee/{id}:**
```json
{
  "id": 1,
  "employeeCode": "NV001",
  "fullName": "Nguyễn Văn A",
  "email": "nguyenvana@company.com",
  "phone": "0901234567",
  "gender": "Male",
  "dateOfBirth": "1995-01-15T00:00:00",
  "address": "Hà Nội",
  "status": "Active",
  "hireDate": "2024-01-01T00:00:00",
  "department": {
    "id": 1,
    "name": "Phòng Công Nghệ Thông Tin"
  },
  "position": {
    "id": 1,
    "name": "Lập trình viên"
  }
}
```

---

### Contract — Hợp đồng

| Method | Endpoint | Role | Mô tả |
|--------|----------|------|-------|
| GET | `/api/Contract` | Admin, HR | Danh sách hợp đồng |
| GET | `/api/Contract?employeeId={id}` | Admin, HR | Hợp đồng của 1 nhân viên |
| GET | `/api/Contract/{id}` | Admin, HR | Chi tiết hợp đồng |
| POST | `/api/Contract` | Admin, HR | Tạo hợp đồng mới |
| PUT | `/api/Contract/{id}` | Admin, HR | Cập nhật hợp đồng |
| DELETE | `/api/Contract/{id}` | Admin, HR | Hủy hợp đồng |

**Loại hợp đồng (contractType):** `Chính thức`, `Thử việc`, `Part time`

---

## Events — Thông báo sang service khác

Khi có thay đổi nhân viên, HR Core Service tự động gửi event đến:
- `http://attendance-service:5001/api/events`
- `http://payroll-service:5002/api/events`

**Event employee.created** — khi tạo nhân viên mới:
```json
{
  "eventType": "employee.created",
  "payload": {
    "employeeId": 1,
    "employeeCode": "NV001",
    "fullName": "Nguyễn Văn A",
    "email": "nguyenvana@company.com",
    "departmentId": 1,
    "positionId": 1,
    "hireDate": "2024-01-01T00:00:00"
  },
  "publishedAt": "2026-05-17T14:30:00Z"
}
```

**Event employee.updated** — khi cập nhật nhân viên:
```json
{
  "eventType": "employee.updated",
  "payload": {
    "employeeId": 1,
    "fullName": "Nguyễn Văn A",
    "email": "nguyenvana@company.com",
    "departmentId": 1,
    "positionId": 1,
    "status": "Active"
  },
  "publishedAt": "2026-05-17T14:30:00Z"
}
```

---

## Chạy local

```bash
# Chạy SQL Server
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPass123!" \
  -p 1433:1433 --name hr-sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest

# Chạy service
cd HRCoreService
dotnet run --launch-profile http
```

## Chạy Docker

```bash
docker compose up --build
```

---

## Cấu trúc project