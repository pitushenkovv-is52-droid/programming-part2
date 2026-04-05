using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.ComponentModel.DataAnnotations;

namespace DormitoryManagementGUI.Models;

public class DormitoryService
{
    private List<Student> students = new();
    private List<Room> rooms = new();
    private List<Residence> residences = new();
    private List<Payment> payments = new();

    private int studentIdCounter = 1;
    private int roomIdCounter = 1;
    private int residenceIdCounter = 1;
    private int paymentIdCounter = 1;

    private const string DATA_FOLDER = "DormitoryData";
    private const string STUDENTS_FILE = "students.json";
    private const string ROOMS_FILE = "rooms.json";
    private const string RESIDENCES_FILE = "residences.json";
    private const string PAYMENTS_FILE = "payments.json";

    public DormitoryService()
    {
        EnsureDataFolder();
        LoadAllData();
    }

    #region Data Persistence
    private void EnsureDataFolder()
    {
        string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DATA_FOLDER);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
    }

    private string GetFilePath(string fileName)
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DATA_FOLDER, fileName);
    }

    public void LoadAllData()
    {
        try
        {
            LoadStudents();
            LoadRooms();
            LoadResidences();
            LoadPayments();

            // Оновити лічильники на основі завантажених даних
            if (students.Any()) studentIdCounter = students.Max(s => s.Id) + 1;
            if (rooms.Any()) roomIdCounter = rooms.Max(r => r.Id) + 1;
            if (residences.Any()) residenceIdCounter = residences.Max(r => r.Id) + 1;
            if (payments.Any()) paymentIdCounter = payments.Max(p => p.Id) + 1;

            // ✅ Скинути OccupiedCount на 0 перед перерахунком
            foreach (var room in rooms)
            {
                room.OccupiedCount = 0;
            }

            // Оновити занятість кімнат на основі завантажених студентів
            foreach (var room in rooms)
            {
                UpdateRoomStatus(room.Id);
            }

            // ✅ Синхронізувати CachedRoomNumber для кожного студента
            foreach (var student in students)
            {
                if (student.RoomId.HasValue)
                {
                    var room = GetRoom(student.RoomId.Value);
                    student.CachedRoomNumber = room?.RoomNumber;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Помилка при завантаженні даних: {ex.Message}");
            // Якщо помилка, залишаємо порожні списки
        }
    }

    private void LoadStudents()
    {
        string filePath = GetFilePath(STUDENTS_FILE);
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            students = JsonSerializer.Deserialize<List<Student>>(json) ?? new();
        }
    }

    private void LoadRooms()
    {
        string filePath = GetFilePath(ROOMS_FILE);
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            rooms = JsonSerializer.Deserialize<List<Room>>(json) ?? new();
        }
    }

    private void LoadResidences()
    {
        string filePath = GetFilePath(RESIDENCES_FILE);
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            residences = JsonSerializer.Deserialize<List<Residence>>(json) ?? new();
        }
    }

    private void LoadPayments()
    {
        string filePath = GetFilePath(PAYMENTS_FILE);
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            payments = JsonSerializer.Deserialize<List<Payment>>(json) ?? new();
        }
    }

    public void SaveAllData()
    {
        try
        {
            SaveStudents();
            SaveRooms();
            SaveResidences();
            SavePayments();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Помилка при збереженні даних: {ex.Message}");
        }
    }

    private void SaveStudents()
    {
        string filePath = GetFilePath(STUDENTS_FILE);
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(students, options);
        File.WriteAllText(filePath, json);
    }

    private void SaveRooms()
    {
        string filePath = GetFilePath(ROOMS_FILE);
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(rooms, options);
        File.WriteAllText(filePath, json);
    }

    private void SaveResidences()
    {
        string filePath = GetFilePath(RESIDENCES_FILE);
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(residences, options);
        File.WriteAllText(filePath, json);
    }

    private void SavePayments()
    {
        string filePath = GetFilePath(PAYMENTS_FILE);
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(payments, options);
        File.WriteAllText(filePath, json);
    }

    public void DeleteAllData()
    {
        try
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DATA_FOLDER);
            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath, true);
            }
            EnsureDataFolder();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Помилка при видаленні даних: {ex.Message}");
        }
    }
    #endregion

    #region Students
    public List<Student> GetAllStudents() => students;
    public Student? GetStudent(int id) => students.FirstOrDefault(s => s.Id == id);

    public void AddStudent(Student student)
    {
        // ✅ Валідація перед збереженням у БД
        ValidateStudentForDatabase(student);

        student.Id = studentIdCounter++;
        students.Add(student);

        // ✅ Синхронізувати CachedRoomNumber
        SyncStudentRoomNumber(student);

        if (student.RoomId.HasValue)
        {
            UpdateRoomStatus(student.RoomId.Value);
        }

        SaveAllData();
    }

    public void UpdateStudent(Student student)
    {
        // ✅ Валідація перед збереженням у БД
        ValidateStudentForDatabase(student);

        var existing = students.FirstOrDefault(s => s.Id == student.Id);
        if (existing != null)
        {
            var oldRoomId = existing.RoomId;

            existing.FullName = student.FullName;
            existing.StudentId = student.StudentId;
            existing.Email = student.Email;
            existing.Phone = student.Phone;
            existing.DateOfBirth = student.DateOfBirth;
            existing.Speciality = student.Speciality;
            existing.Year = student.Year;
            existing.RoomId = student.RoomId;

            // ✅ Синхронізувати CachedRoomNumber
            SyncStudentRoomNumber(existing);

            // Оновити статус старої кімнати, якщо студента переселили
            if (oldRoomId.HasValue && oldRoomId != student.RoomId)
            {
                UpdateRoomStatus(oldRoomId.Value);
            }

            // Оновити статус нової кімнати
            if (student.RoomId.HasValue)
            {
                UpdateRoomStatus(student.RoomId.Value);
            }
        }

        SaveAllData();
    }

    public void DeleteStudent(int id)
    {
        var student = students.FirstOrDefault(s => s.Id == id);
        students.RemoveAll(s => s.Id == id);

        if (student?.RoomId.HasValue == true)
        {
            UpdateRoomStatus(student.RoomId.Value);
        }

        SaveAllData();
    }
    #endregion

    #region Rooms
    public List<Room> GetAllRooms() => rooms;
    public Room? GetRoom(int id) => rooms.FirstOrDefault(r => r.Id == id);

    public void AddRoom(Room room)
    {
        room.Id = roomIdCounter++;
        rooms.Add(room);
        SaveAllData();
    }

    public void UpdateRoom(Room room)
    {
        var existing = rooms.FirstOrDefault(r => r.Id == room.Id);
        if (existing != null)
        {
            existing.RoomNumber = room.RoomNumber;
            existing.Floor = room.Floor;
            existing.Capacity = room.Capacity;
            existing.MonthlyFee = room.MonthlyFee;
            existing.Status = room.Status;
        }

        SaveAllData();
    }

    public void DeleteRoom(int id)
    {
        rooms.RemoveAll(r => r.Id == id);
        SaveAllData();
    }

    public int GetAvailableRoomCount() => rooms.Count(r => r.Status == RoomStatus.Available);

    public List<Student> GetStudentsByRoom(int roomId)
    {
        return students.Where(s => s.RoomId == roomId).ToList();
    }
    #endregion

    #region Residences
    public List<Residence> GetAllResidences() => residences;
    public Residence? GetResidence(int id) => residences.FirstOrDefault(r => r.Id == id);

    public void AddResidence(Residence residence)
    {
        residence.Id = residenceIdCounter++;
        residences.Add(residence);

        var room = GetRoom(residence.RoomId);
        if (room != null)
        {
            room.Status = RoomStatus.Occupied;
        }

        SaveAllData();
    }

    public void UpdateResidence(Residence residence)
    {
        var existing = residences.FirstOrDefault(r => r.Id == residence.Id);
        if (existing != null)
        {
            existing.CheckOutDate = residence.CheckOutDate;
            existing.Status = residence.Status;

            if (residence.Status == ResidenceStatus.Completed || residence.Status == ResidenceStatus.Cancelled)
            {
                var room = GetRoom(existing.RoomId);
                if (room != null)
                {
                    room.Status = RoomStatus.Available;
                }
            }
        }

        SaveAllData();
    }

    public void DeleteResidence(int id)
    {
        residences.RemoveAll(r => r.Id == id);
        SaveAllData();
    }

    public List<Residence> GetActiveResidences()
        => residences.Where(r => r.Status == ResidenceStatus.Active).ToList();
    #endregion

    #region Payments
    public List<Payment> GetAllPayments() => payments;
    public Payment? GetPayment(int id) => payments.FirstOrDefault(p => p.Id == id);

    public void AddPayment(Payment payment)
    {
        payment.Id = paymentIdCounter++;
        payments.Add(payment);
        SaveAllData();
    }

    public void UpdatePayment(Payment payment)
    {
        var existing = payments.FirstOrDefault(p => p.Id == payment.Id);
        if (existing != null)
        {
            existing.Amount = payment.Amount;
            existing.PaymentDate = payment.PaymentDate;
            existing.IsPaid = payment.IsPaid;
            existing.Description = payment.Description;
        }

        SaveAllData();
    }

    public void DeletePayment(int id)
    {
        payments.RemoveAll(p => p.Id == id);
        SaveAllData();
    }

    public List<Payment> GetPaymentsByStudent(int studentId)
    {
        return payments.Where(p => p.StudentId == studentId).ToList();
    }

    public decimal GetTotalPayments() => payments.Sum(p => p.Amount);
    #endregion

    #region Statistics
    public int GetTotalStudents() => students.Count;
    public int GetTotalRooms() => rooms.Count;
    public int GetOccupiedRooms() => rooms.Count(r => r.OccupiedCount >= r.Capacity);
    public int GetActiveResidencies() => residences.Count(r => r.Status == ResidenceStatus.Active);
    public decimal GetTotalPaymentsAmount() => payments.Sum(p => p.Amount);
    #endregion

    #region Helpers
    private void UpdateRoomStatus(int roomId)
    {
        var room = GetRoom(roomId);
        if (room == null) return;

        var studentCount = students.Count(s => s.RoomId == roomId);
        room.OccupiedCount = studentCount;

        // ✅ Правильне встановлення статусу в залежності від кількості студентів
        if (studentCount == 0)
            room.Status = RoomStatus.Available;
        else if (studentCount >= room.Capacity)
            room.Status = RoomStatus.Occupied;
        else
            room.Status = RoomStatus.Occupied; // Частково заповнена кімната також "Occupied"
    }

    // ✅ Синхронізує CachedRoomNumber студента з актуальним RoomNumber з бази
    private void SyncStudentRoomNumber(Student student)
    {
        if (student.RoomId.HasValue)
        {
            var room = GetRoom(student.RoomId.Value);
            student.CachedRoomNumber = room?.RoomNumber;
        }
        else
        {
            student.CachedRoomNumber = null;
        }
    }
    #endregion

    #region Validation
    /// <summary>
    /// Валідує студента перед збереженням у БД
    /// Викидає InvalidOperationException якщо дані не валідні
    /// </summary>
    private void ValidateStudentForDatabase(Student student)
    {
        var context = new ValidationContext(student);
        var results = new List<ValidationResult>();

        if (!Validator.TryValidateObject(student, context, results, validateAllProperties: true))
        {
            var errorMessage = string.Join("; ", results.Select(r => r.ErrorMessage));
            throw new InvalidOperationException($"Помилка валідації студента: {errorMessage}");
        }
    }
    #endregion

    private void InitializeSampleData()
    {
        // Add sample rooms
        var room1 = new Room { RoomNumber = 101, Floor = 1, Capacity = 2, MonthlyFee = 3000, Status = RoomStatus.Available };
        var room2 = new Room { RoomNumber = 102, Floor = 1, Capacity = 2, MonthlyFee = 3000, Status = RoomStatus.Available };

        AddRoom(room1);
        AddRoom(room2);
    }
}
