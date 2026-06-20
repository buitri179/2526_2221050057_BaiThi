# Hướng dẫn CRUD với AJAX trong ASP.NET Core

## 📋 Mục lục
1. [Giới thiệu](#giới-thiệu)
2. [Cấu trúc dự án](#cấu-trúc-dự-án)
3. [Bước 1: Tạo Model](#bước-1-tạo-model)
4. [Bước 2: Cấu hình DbContext](#bước-2-cấu-hình-dbcontext)
5. [Bước 3: Tạo API Controller](#bước-3-tạo-api-controller)
6. [Bước 4: Tạo View](#bước-4-tạo-view)
7. [Bước 5: Tạo JavaScript xử lý AJAX](#bước-5-tạo-javascript-xử-lý-ajax)
8. [Bước 6: Cấu hình routing](#bước-6-cấu-hình-routing)
9. [Ví dụ hoàn chỉnh](#ví-dụ-hoàn-chỉnh)
10. [Testing](#testing)
11. [Lưu ý và Best Practices](#lưu-ý-và-best-practices)

---

## Giới thiệu

CRUD (Create, Read, Update, Delete) là những hoạt động cơ bản của cơ sở dữ liệu. AJAX (Asynchronous JavaScript and XML) cho phép thực hiện các hoạt động này mà không cần làm mới toàn bộ trang.

Hướng dẫn này sẽ giúp bạn tạo một ứng dụng CRUD hoàn chỉnh với AJAX trong ASP.NET Core.

---

## Cấu trúc dự án

```
2526_2221050057_BaiThi/
├── Controllers/
│   ├── HomeController.cs
│   └── ApiController.cs (sẽ tạo)
├── Models/
│   └── [YourModel].cs (sẽ tạo)
├── Data/
│   └── AppDbContext.cs
├── Views/
│   ├── Home/
│   │   └── Index.cshtml (sẽ sửa)
│   └── ...
├── wwwroot/
│   ├── js/
│   │   └── crud-ajax.js (sẽ tạo)
│   └── css/
├── Program.cs
└── ...
```

---

## Bước 1: Tạo Model

Tạo một Model để đại diện cho dữ liệu. Ví dụ: Model `Student` (Học sinh)

**Tệp: `Models/Student.cs`**

```csharp
namespace _2526_2221050057_BaiThi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
```

---

## Bước 2: Cấu hình DbContext

Cập nhật `AppDbContext.cs` để thêm DbSet cho Model:

**Tệp: `Data/AppDbContext.cs`**

```csharp
using Microsoft.EntityFrameworkCore;
using _2526_2221050057_BaiThi.Models;

namespace BaiThi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Thêm DbSet cho mỗi model
        public DbSet<Student> Students { get; set; }
    }
}
```

### Tạo Migration

Chạy các lệnh sau trong Package Manager Console:

```bash
# Tạo migration
Add-Migration InitialCreate

# Cập nhật database
Update-Database
```

---

## Bước 3: Tạo API Controller

Tạo một API Controller để xử lý các yêu cầu CRUD từ AJAX.

**Tệp: `Controllers/ApiController.cs`**

```csharp
using Microsoft.AspNetCore.Mvc;
using _2526_2221050057_BaiThi.Models;
using BaiThi.Data;

namespace _2526_2221050057_BaiThi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/studentapi - Lấy tất cả học sinh
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            return await Task.FromResult(_context.Students.ToList());
        }

        // GET: api/studentapi/5 - Lấy học sinh theo ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await Task.FromResult(_context.Students.Find(id));

            if (student == null)
            {
                return NotFound();
            }

            return student;
        }

        // POST: api/studentapi - Tạo học sinh mới
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent([FromBody] Student student)
        {
            if (student == null)
            {
                return BadRequest("Student data is required");
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
        }

        // PUT: api/studentapi/5 - Cập nhật học sinh
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Student student)
        {
            if (id != student.Id)
            {
                return BadRequest("ID mismatch");
            }

            var existingStudent = _context.Students.Find(id);
            if (existingStudent == null)
            {
                return NotFound();
            }

            existingStudent.Name = student.Name;
            existingStudent.Email = student.Email;
            existingStudent.Age = student.Age;

            _context.Students.Update(existingStudent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/studentapi/5 - Xóa học sinh
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
```

---

## Bước 4: Tạo View

Tạo một View để hiển thị giao diện CRUD.

**Tệp: `Views/Home/Index.cshtml`**

```html
@{
    ViewData["Title"] = "CRUD với AJAX";
}

<div class="container mt-5">
    <h1>Quản lý Học sinh</h1>

    <!-- Form thêm/sửa học sinh -->
    <div class="card mb-4">
        <div class="card-header bg-primary text-white">
            <h5 class="mb-0">Thêm/Sửa Học sinh</h5>
        </div>
        <div class="card-body">
            <form id="studentForm">
                <input type="hidden" id="studentId" />

                <div class="mb-3">
                    <label for="name" class="form-label">Tên học sinh:</label>
                    <input type="text" class="form-control" id="name" required />
                </div>

                <div class="mb-3">
                    <label for="email" class="form-label">Email:</label>
                    <input type="email" class="form-control" id="email" required />
                </div>

                <div class="mb-3">
                    <label for="age" class="form-label">Tuổi:</label>
                    <input type="number" class="form-control" id="age" required />
                </div>

                <button type="submit" class="btn btn-success" id="submitBtn">Thêm</button>
                <button type="button" class="btn btn-secondary" id="resetBtn" onclick="resetForm()">Hủy</button>
            </form>
        </div>
    </div>

    <!-- Danh sách học sinh -->
    <div class="card">
        <div class="card-header bg-info text-white">
            <h5 class="mb-0">Danh sách Học sinh</h5>
        </div>
        <div class="card-body">
            <div id="message" class="alert alert-info d-none" role="alert"></div>
            <table class="table table-striped table-hover" id="studentTable">
                <thead class="table-dark">
                    <tr>
                        <th>ID</th>
                        <th>Tên</th>
                        <th>Email</th>
                        <th>Tuổi</th>
                        <th>Ngày Tạo</th>
                        <th>Hành động</th>
                    </tr>
                </thead>
                <tbody id="studentList"></tbody>
            </table>
        </div>
    </div>
</div>

@section Scripts {
    <script src="~/js/crud-ajax.js"></script>
}
```

---

## Bước 5: Tạo JavaScript xử lý AJAX

Tạo file JavaScript để xử lý các hoạt động CRUD thông qua AJAX.

**Tệp: `wwwroot/js/crud-ajax.js`**

```javascript
// URL API
const API_URL = '/api/studentapi';

// Hàm hiển thị thông báo
function showMessage(message, type = 'success') {
    const messageDiv = document.getElementById('message');
    messageDiv.textContent = message;
    messageDiv.className = `alert alert-${type} d-block`;
    
    // Tự động ẩn thông báo sau 3 giây
    setTimeout(() => {
        messageDiv.classList.add('d-none');
    }, 3000);
}

// Hàm tải danh sách học sinh
async function loadStudents() {
    try {
        const response = await fetch(API_URL);
        if (!response.ok) throw new Error('Lỗi khi tải dữ liệu');
        
        const students = await response.json();
        renderStudentsTable(students);
    } catch (error) {
        showMessage('Lỗi: ' + error.message, 'danger');
    }
}

// Hàm hiển thị danh sách học sinh trên bảng
function renderStudentsTable(students) {
    const studentList = document.getElementById('studentList');
    studentList.innerHTML = '';

    if (students.length === 0) {
        studentList.innerHTML = '<tr><td colspan="6" class="text-center">Không có dữ liệu</td></tr>';
        return;
    }

    students.forEach(student => {
        const row = document.createElement('tr');
        row.innerHTML = `
            <td>${student.id}</td>
            <td>${student.name}</td>
            <td>${student.email}</td>
            <td>${student.age}</td>
            <td>${new Date(student.createdDate).toLocaleDateString('vi-VN')}</td>
            <td>
                <button class="btn btn-sm btn-warning" onclick="editStudent(${student.id})">Sửa</button>
                <button class="btn btn-sm btn-danger" onclick="deleteStudent(${student.id})">Xóa</button>
            </td>
        `;
        studentList.appendChild(row);
    });
}

// Hàm lấy thông tin học sinh để chỉnh sửa
async function editStudent(id) {
    try {
        const response = await fetch(`${API_URL}/${id}`);
        if (!response.ok) throw new Error('Lỗi khi tải dữ liệu');
        
        const student = await response.json();
        
        // Điền dữ liệu vào form
        document.getElementById('studentId').value = student.id;
        document.getElementById('name').value = student.name;
        document.getElementById('email').value = student.email;
        document.getElementById('age').value = student.age;
        
        // Thay đổi nút submit
        document.getElementById('submitBtn').textContent = 'Cập nhật';
        document.getElementById('submitBtn').className = 'btn btn-primary';
        
        // Cuộn lên form
        document.querySelector('.card').scrollIntoView({ behavior: 'smooth' });
    } catch (error) {
        showMessage('Lỗi: ' + error.message, 'danger');
    }
}

// Hàm xóa học sinh
async function deleteStudent(id) {
    if (confirm('Bạn chắc chắn muốn xóa học sinh này?')) {
        try {
            const response = await fetch(`${API_URL}/${id}`, {
                method: 'DELETE'
            });
            
            if (!response.ok) throw new Error('Lỗi khi xóa dữ liệu');
            
            showMessage('Xóa học sinh thành công', 'success');
            loadStudents();
        } catch (error) {
            showMessage('Lỗi: ' + error.message, 'danger');
        }
    }
}

// Hàm đặt lại form
function resetForm() {
    document.getElementById('studentForm').reset();
    document.getElementById('studentId').value = '';
    document.getElementById('submitBtn').textContent = 'Thêm';
    document.getElementById('submitBtn').className = 'btn btn-success';
}

// Xử lý submit form
document.getElementById('studentForm').addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const id = document.getElementById('studentId').value;
    const student = {
        id: id ? parseInt(id) : 0,
        name: document.getElementById('name').value,
        email: document.getElementById('email').value,
        age: parseInt(document.getElementById('age').value),
        createdDate: new Date().toISOString()
    };

    try {
        let response;
        if (id) {
            // Cập nhật
            response = await fetch(`${API_URL}/${id}`, {
                method: 'PUT',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(student)
            });
            if (!response.ok) throw new Error('Lỗi khi cập nhật');
            showMessage('Cập nhật học sinh thành công', 'success');
        } else {
            // Thêm mới
            response = await fetch(API_URL, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(student)
            });
            if (!response.ok) throw new Error('Lỗi khi thêm mới');
            showMessage('Thêm học sinh thành công', 'success');
        }

        resetForm();
        loadStudents();
    } catch (error) {
        showMessage('Lỗi: ' + error.message, 'danger');
    }
});

// Tải danh sách khi trang được tải
document.addEventListener('DOMContentLoaded', loadStudents);
```

---

## Bước 6: Cấu hình routing

Đảm bảo `Program.cs` có cấu hình đúng:

**Tệp: `Program.cs`** (Kiểm tra)

```csharp
using Microsoft.EntityFrameworkCore;
using BaiThi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Thêm DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

// Cấu hình routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

---

## Ví dụ hoàn chỉnh

### Tóm tắt các bước thực hiện:

1. **Tạo Model** `Student.cs` trong thư mục `Models/`
2. **Cập nhật** `AppDbContext.cs` với DbSet
3. **Tạo Migration** và cập nhật Database
4. **Tạo Controller** `StudentApiController.cs` trong `Controllers/`
5. **Tạo/Cập nhật View** `Index.cshtml`
6. **Tạo JavaScript** `crud-ajax.js` trong `wwwroot/js/`

### Kiểm tra hoạt động:

- Chạy ứng dụng: `F5` hoặc `dotnet run`
- Truy cập: `https://localhost:xxxx`
- Thử các chức năng CRUD

---

## Testing

### Test Thêm (Create)
```javascript
fetch('/api/studentapi', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
        name: 'Nguyễn Văn A',
        email: 'vana@example.com',
        age: 20,
        createdDate: new Date().toISOString()
    })
})
.then(r => r.json())
.then(d => console.log(d));
```

### Test Lấy (Read)
```javascript
fetch('/api/studentapi/1')
    .then(r => r.json())
    .then(d => console.log(d));
```

### Test Cập nhật (Update)
```javascript
fetch('/api/studentapi/1', {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
        id: 1,
        name: 'Nguyễn Văn B',
        email: 'vanb@example.com',
        age: 21,
        createdDate: new Date().toISOString()
    })
})
.then(r => console.log(r.status));
```

### Test Xóa (Delete)
```javascript
fetch('/api/studentapi/1', { method: 'DELETE' })
    .then(r => console.log(r.status));
```

---

## Lưu ý và Best Practices

### 1. **Xử lý Lỗi**
   - Luôn kiểm tra `response.ok` hoặc status code
   - Hiển thị thông báo lỗi thân thiện cho người dùng

### 2. **Bảo mật**
   - Sử dụng HTTPS trong production
   - Validate dữ liệu phía server
   - Sử dụng authorization/authentication khi cần

### 3. **Performance**
   - Implement pagination cho danh sách lớn
   - Sử dụng debounce cho search
   - Cache dữ liệu khi cần thiết

### 4. **UX/UI**
   - Hiển thị loading spinner khi chờ
   - Disable button khi đang xử lý
   - Confirm trước khi xóa

### 5. **Code Organization**
   ```javascript
   // Tách logic ra các hàm nhỏ
   // Dùng async/await thay cho .then()
   // Thêm comments cho code phức tạp
   ```

### 6. **Validation**
   ```csharp
   // Server-side validation
   [Required]
   [StringLength(100)]
   public string Name { get; set; }
   
   [EmailAddress]
   public string Email { get; set; }
   
   [Range(1, 120)]
   public int Age { get; set; }
   ```

### 7. **Logging**
   ```csharp
   _logger.LogInformation($"Creating student: {student.Name}");
   _logger.LogError($"Error creating student: {ex.Message}");
   ```

---

## Tham khảo thêm

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [AJAX with Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API)
- [Bootstrap Documentation](https://getbootstrap.com/docs/)

---

**Chúc bạn thành công! 🚀**
