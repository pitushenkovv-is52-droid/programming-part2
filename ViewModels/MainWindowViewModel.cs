using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DormitoryManagementGUI.Models;
using System.Collections.ObjectModel;

namespace DormitoryManagementGUI.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly DormitoryService service;

    [ObservableProperty] private int totalStudents;
    [ObservableProperty] private int totalRooms;
    [ObservableProperty] private int occupiedRooms;
    [ObservableProperty] private int availableRooms;
    [ObservableProperty] private decimal totalPayments;

    // Студенти
    [ObservableProperty] private string studentFullName = string.Empty;
    [ObservableProperty] private string studentPhone = string.Empty;
    [ObservableProperty] private string studentBirthDate = string.Empty;
    [ObservableProperty] private string studentSpeciality = string.Empty;
    [ObservableProperty] private Room? selectedRoom;
    [ObservableProperty] private string studentErrorMessage = string.Empty;

    [ObservableProperty] private Student? selectedStudent;
    [ObservableProperty] private bool isEditingStudent = false;
    [ObservableProperty] private string editStudentFullName = string.Empty;
    [ObservableProperty] private string editStudentPhone = string.Empty;
    [ObservableProperty] private string editStudentBirthDate = string.Empty;
    [ObservableProperty] private string editStudentSpeciality = string.Empty;
    [ObservableProperty] private Room? editStudentRoom;

    // Кімнати
    [ObservableProperty] private string roomNumber = string.Empty;
    [ObservableProperty] private string roomFloor = string.Empty;
    [ObservableProperty] private string roomCapacity = string.Empty;
    [ObservableProperty] private string roomFee = string.Empty;
    [ObservableProperty] private Room? selectedRoomInfo;
    [ObservableProperty] private ObservableCollection<Student> studentsInSelectedRoom = new();
    [ObservableProperty] private string roomErrorMessage = string.Empty;

    // Платежи
    [ObservableProperty] private string paymentSearchStudent = string.Empty;
    [ObservableProperty] private string paymentAmount = string.Empty;
    [ObservableProperty] private string paymentMonth = string.Empty;
    [ObservableProperty] private ObservableCollection<Payment> filteredPayments = new();
    [ObservableProperty] private bool showingDebtors = false;
    [ObservableProperty] private bool showingAllPayments = false;
    [ObservableProperty] private int totalPaymentCount = 0;
    [ObservableProperty] private string paymentErrorMessage = string.Empty;

    // Допоміжні property для видимості
    public bool ShowingNormalPayments => !ShowingDebtors && !ShowingAllPayments;

    public ObservableCollection<Student> Students { get; }
    public ObservableCollection<Room> Rooms { get; }
    public ObservableCollection<Payment> Payments { get; }

    public MainWindowViewModel()
    {
        service = new DormitoryService();
        Students = new ObservableCollection<Student>(service.GetAllStudents());
        Rooms = new ObservableCollection<Room>(service.GetAllRooms());
        Payments = new ObservableCollection<Payment>(service.GetAllPayments());
        FilteredPayments = new ObservableCollection<Payment>(service.GetAllPayments());
        UpdateStatistics();
    }

    [RelayCommand]
    public void AddStudent()
    {
        StudentErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(StudentFullName))
        {
            StudentErrorMessage = "❌ ПІБ студента обов'язковий";
            return;
        }

        if (SelectedRoom == null)
        {
            StudentErrorMessage = "❌ Необхідно обрати кімнату для студента";
            return;
        }

        if (!ValidateRoomCapacity(SelectedRoom))
            return;

        if (!TryParseBirthDate(out DateTime birthDate))
            return;

        var student = CreateStudent(birthDate);

        var validationErrors = ValidateModel(student);
        if (validationErrors.Any())
        {
            StudentErrorMessage = GetFirstValidationError(validationErrors);
            return;
        }

        try
        {
            service.AddStudent(student);
            Students.Add(student);

            // ✅ Оновити кімнати у UI (оновляємо OccupiedCount та Display)
            RefreshRoomsInUI();

            ClearStudentFields();
            UpdateStatistics();
        }
        catch (InvalidOperationException ex)
        {
            StudentErrorMessage = $"❌ {ex.Message}";
        }
        catch (Exception ex)
        {
            StudentErrorMessage = $"❌ Помилка при збереженні: {ex.Message}";
        }
    }

    private bool ValidateRoomCapacity(Room room)
    {
        var studentsInRoom = service.GetStudentsByRoom(room.Id).Count;
        if (studentsInRoom >= room.Capacity)
        {
            StudentErrorMessage = $"❌ В цій кімнаті заселено студентів {studentsInRoom}/{room.Capacity}";
            return false;
        }
        return true;
    }

    private bool TryParseBirthDate(out DateTime birthDate)
    {
        birthDate = DateTime.Now.AddYears(-20);

        if (string.IsNullOrWhiteSpace(StudentBirthDate))
            return true;

        if (!DateTime.TryParse(StudentBirthDate, out birthDate))
        {
            StudentErrorMessage = "❌ Невірна дата народження (формат: DD.MM.YYYY)";
            return false;
        }

        if (birthDate > DateTime.Now)
        {
            StudentErrorMessage = "❌ Дата народження не може бути у майбутньому";
            return false;
        }

        return true;
    }

    private Student CreateStudent(DateTime birthDate)
    {
        return new Student
        {
            FullName = StudentFullName,
            StudentId = $"СТ-{DateTime.Now.Year}-{Students.Count + 1:D3}",
            Email = "student@uni.ua",
            Phone = StudentPhone,
            DateOfBirth = birthDate,
            Speciality = StudentSpeciality,
            Year = 2,
            RoomId = SelectedRoom?.Id
        };
    }

    private void ClearStudentFields()
    {
        StudentFullName = string.Empty;
        StudentPhone = string.Empty;
        StudentBirthDate = string.Empty;
        StudentSpeciality = string.Empty;
        SelectedRoom = null;
    }

    [RelayCommand]
    public void EditStudent(Student student)
    {
        SelectedStudent = student;
        EditStudentFullName = student.FullName;
        EditStudentPhone = student.Phone;
        EditStudentBirthDate = student.DateOfBirth.ToString("dd.MM.yyyy");
        EditStudentSpeciality = student.Speciality;

        // Встановити кімнату студента для редагування
        if (student.RoomId.HasValue)
        {
            EditStudentRoom = service.GetRoom(student.RoomId.Value);
        }
        else
        {
            EditStudentRoom = null;
        }

        IsEditingStudent = true;
    }

    [RelayCommand]
    public void SaveStudent()
    {
        StudentErrorMessage = string.Empty;

        if (SelectedStudent == null) return;

        // ✅ Валідація: ПІБ не може бути порожним (захист від очищення при введенні тільки цифр)
        if (string.IsNullOrWhiteSpace(EditStudentFullName))
        {
            StudentErrorMessage = "❌ ПІБ студента не може бути порожним";
            return;
        }

        // ✅ Валідація: кімната обов'язкова
        if (EditStudentRoom == null)
        {
            StudentErrorMessage = "❌ Необхідно обрати кімнату для студента";
            return;
        }

        // ✅ Парсинг дати народження
        DateTime birthDate = SelectedStudent.DateOfBirth;
        if (!string.IsNullOrWhiteSpace(EditStudentBirthDate))
        {
            if (!DateTime.TryParse(EditStudentBirthDate, out birthDate))
            {
                StudentErrorMessage = "❌ Невірна дата народження (формат: DD.MM.YYYY)";
                return;
            }

            if (birthDate > DateTime.Now)
            {
                StudentErrorMessage = "❌ Дата народження не може бути у майбутньому";
                return;
            }
        }

        // ✅ Валідація: якщо змінилась кімната, то перевірити місткість
        if (EditStudentRoom.Id != SelectedStudent.RoomId)
        {
            var studentsInNewRoom = service.GetStudentsByRoom(EditStudentRoom.Id).Count;
            if (studentsInNewRoom >= EditStudentRoom.Capacity)
            {
                StudentErrorMessage = $"❌ В цій кімнаті заселено студентів {studentsInNewRoom}/{EditStudentRoom.Capacity}. Неможливо перемістити студента!";
                return;
            }
        }

        // ✅ Оновлення даних
        SelectedStudent.FullName = EditStudentFullName;
        SelectedStudent.Phone = EditStudentPhone;
        SelectedStudent.DateOfBirth = birthDate;
        SelectedStudent.Speciality = EditStudentSpeciality;
        SelectedStudent.RoomId = EditStudentRoom?.Id;

        // ✅ Валідація моделі перед збереженням
        var validationErrors = ValidateModel(SelectedStudent);
        if (validationErrors.Any())
        {
            StudentErrorMessage = GetFirstValidationError(validationErrors);
            return;
        }

        try
        {
            service.UpdateStudent(SelectedStudent);

            IsEditingStudent = false;
            SelectedStudent = null;
            EditStudentRoom = null;

            // ✅ Оновити студентів у UI
            Students.Clear();
            foreach (var s in service.GetAllStudents())
                Students.Add(s);

            // ✅ Оновити кімнати у UI (якщо студент змінив кімнату)
            RefreshRoomsInUI();

            UpdateStatistics();
        }
        catch (InvalidOperationException ex)
        {
            StudentErrorMessage = $"❌ {ex.Message}";
        }
        catch (Exception ex)
        {
            StudentErrorMessage = $"❌ Помилка при збереженні: {ex.Message}";
        }
    }

    [RelayCommand]
    public void CancelEdit()
    {
        IsEditingStudent = false;
        SelectedStudent = null;
        EditStudentFullName = string.Empty;
        EditStudentPhone = string.Empty;
        EditStudentBirthDate = string.Empty;
        EditStudentSpeciality = string.Empty;
        EditStudentRoom = null;
    }

    [RelayCommand]
    public void DeleteStudent(Student student)
    {
        if (student == null) return;
        service.DeleteStudent(student.Id);
        Students.Remove(student);

        // ✅ Оновити кімнати у UI (видалили студента, кімната тепер вільніша)
        RefreshRoomsInUI();

        UpdateStatistics();
    }

    // ===== КІМНАТИ =====
    [RelayCommand]
    public void AddRoom()
    {
        RoomErrorMessage = string.Empty;

        // Валідація полів
        if (!TryParseRoomFields(out int roomNum, out int floor, out int capacity, out decimal fee))
            return;

        var room = new Room
        {
            RoomNumber = roomNum,
            Floor = floor,
            Capacity = capacity,
            MonthlyFee = fee,
            Status = RoomStatus.Available
        };

        // Валідація кімнати за DataAnnotations
        var validationErrors = ValidateModel(room);
        if (validationErrors.Any())
        {
            RoomErrorMessage = GetFirstValidationError(validationErrors);
            return;
        }

        service.AddRoom(room);
        Rooms.Add(room);
        ClearRoomFields();
        UpdateStatistics();
    }

    private bool TryParseRoomFields(out int roomNum, out int floor, out int capacity, out decimal fee)
    {
        roomNum = floor = capacity = 0;
        fee = 0;

        if (string.IsNullOrWhiteSpace(RoomNumber))
        {
            RoomErrorMessage = "❌ Номер кімнати обов'язковий";
            return false;
        }

        if (!int.TryParse(RoomNumber, out roomNum))
        {
            RoomErrorMessage = "❌ Номер кімнати має бути числом";
            return false;
        }

        if (!int.TryParse(RoomFloor, out floor))
        {
            RoomErrorMessage = "❌ Поверх має бути числом";
            return false;
        }

        if (!int.TryParse(RoomCapacity, out capacity))
        {
            RoomErrorMessage = "❌ Місткість має бути числом";
            return false;
        }

        if (!decimal.TryParse(RoomFee, out fee))
        {
            RoomErrorMessage = "❌ Ціна має бути числом";
            return false;
        }

        return true;
    }

    private void ClearRoomFields()
    {
        RoomNumber = string.Empty;
        RoomFloor = string.Empty;
        RoomCapacity = string.Empty;
        RoomFee = string.Empty;
    }

    [RelayCommand]
    public void DeleteRoom(Room room)
    {
        if (room == null) return;
        service.DeleteRoom(room.Id);
        Rooms.Remove(room);
        UpdateStatistics();
    }

    [RelayCommand]
    public void SelectRoomInfo(Room room)
    {
        SelectedRoomInfo = room;
        StudentsInSelectedRoom.Clear();
        foreach (var student in service.GetStudentsByRoom(room.Id))
            StudentsInSelectedRoom.Add(student);
    }

    // ===== ПЛАТЕЖИ =====
    [RelayCommand]
    public void SearchPayments()
    {
        ShowingDebtors = false;
        ShowingAllPayments = false;
        FilteredPayments.Clear();

        if (string.IsNullOrWhiteSpace(PaymentSearchStudent))
        {
            foreach (var p in service.GetAllPayments())
                FilteredPayments.Add(p);
        }
        else
        {
            var foundStudents = service.GetAllStudents()
                .Where(s => s.FullName.Contains(PaymentSearchStudent, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var studentIds = foundStudents.Select(s => s.Id).ToList();

            foreach (var p in service.GetAllPayments().Where(p => studentIds.Contains(p.StudentId)))
                FilteredPayments.Add(p);
        }
    }

    [RelayCommand]
    public void AddPayment()
    {
        PaymentErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(PaymentAmount))
        {
            PaymentErrorMessage = "❌ Сума платежу обов'язкова";
            return;
        }

        if (!decimal.TryParse(PaymentAmount, out decimal amount))
        {
            PaymentErrorMessage = "❌ Сума має бути числом";
            return;
        }

        if (amount <= 0)
        {
            PaymentErrorMessage = "❌ Сума має бути більше нуля";
            return;
        }

        if (string.IsNullOrWhiteSpace(PaymentSearchStudent))
        {
            PaymentErrorMessage = "❌ Оберіть студента для платежу";
            return;
        }

        // Знаходимо студента за іменем
        var student = service.GetAllStudents()
            .FirstOrDefault(s => s.FullName.Contains(PaymentSearchStudent, StringComparison.OrdinalIgnoreCase));

        if (student == null)
        {
            PaymentErrorMessage = "❌ Студент не знайдений";
            return;
        }

        var payment = new Payment
        {
            StudentId = student.Id,
            StudentFullName = student.FullName,
            ResidenceId = 1,
            Amount = amount,
            PaymentDate = DateTime.Now,
            IsPaid = true,
            Description = $"Оплачено за {(string.IsNullOrWhiteSpace(PaymentMonth) ? DateTime.Now.ToString("MMMM yyyy") : PaymentMonth)}"
        };

        // Валідація платежу
        var validationErrors = ValidateModel(payment);
        if (validationErrors.Any())
        {
            PaymentErrorMessage = GetFirstValidationError(validationErrors);
            return;
        }

        service.AddPayment(payment);
        Payments.Add(payment);
        SearchPayments();

        PaymentAmount = string.Empty;
        PaymentMonth = string.Empty;

        UpdateStatistics();
    }

    [RelayCommand]
    public void MarkAsDebt(Payment payment)
    {
        if (payment == null) return;
        payment.IsPaid = false;
        service.UpdatePayment(payment);
        SearchPayments();
    }

    [RelayCommand]
    public void MarkAsPaid(Payment payment)
    {
        if (payment == null) return;
        payment.IsPaid = true;
        payment.PaymentDate = DateTime.Now;
        service.UpdatePayment(payment);
        SearchPayments();
    }

    [RelayCommand]
    public void DeletePayment(Payment payment)
    {
        if (payment == null) return;
        service.DeletePayment(payment.Id);
        Payments.Remove(payment);
        SearchPayments();
        UpdateStatistics();
    }

    [RelayCommand]
    public void ShowDebtors()
    {
        FilteredPayments.Clear();
        ShowingDebtors = true;
        ShowingAllPayments = false;

        var debtors = service.GetAllPayments().Where(p => !p.IsPaid).ToList();

        foreach (var payment in debtors)
            FilteredPayments.Add(payment);
    }

    [RelayCommand]
    public void ShowAllPayments()
    {
        FilteredPayments.Clear();
        ShowingAllPayments = true;
        ShowingDebtors = false;
        TotalPaymentCount = service.GetAllPayments().Count;

        foreach (var payment in service.GetAllPayments())
            FilteredPayments.Add(payment);
    }

    private void UpdateStatistics()
    {
        TotalStudents = service.GetTotalStudents();
        TotalRooms = service.GetTotalRooms();
        OccupiedRooms = service.GetOccupiedRooms();
        AvailableRooms = TotalRooms - OccupiedRooms;
        TotalPayments = service.GetTotalPaymentsAmount();
        TotalPaymentCount = service.GetAllPayments().Count;
    }

    public string GetRoomNumberDisplay(int? roomId)
    {
        if (!roomId.HasValue) return "Не заселено";
        var room = service.GetRoom(roomId.Value);
        // Явно повертаємо RoomNumber, а не ID
        return room != null ? $"Кімната №{room.RoomNumber}" : "Кімната не знайдена";
    }

    /// <summary>
    /// Отримує RoomNumber для студента (скорочена версія без "Кімната №")
    /// </summary>
    public string GetRoomNumberOnly(int? roomId)
    {
        if (!roomId.HasValue) return "—";
        var room = service.GetRoom(roomId.Value);
        return room != null ? room.RoomNumber.ToString() : "?";
    }

    // ✅ Валідація ПІБ - тільки букви та пробіли
    partial void OnStudentFullNameChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;

        // Дозволити тільки букви та пробіли
        string cleanedValue = new string(value.Where(c =>
            char.IsLetter(c) || c == ' ' ||
            "ЇїЄєҐґ".Contains(c)).ToArray());

        if (cleanedValue != value)
        {
            StudentErrorMessage = "⚠️ ПІБ: тільки букви та пробіли";
            StudentFullName = cleanedValue;
        }
        else
        {
            if (StudentErrorMessage?.Contains("ПІБ:") == true)
                StudentErrorMessage = string.Empty;
        }
    }

    // ✅ Валідація ПІБ при редагуванні
    partial void OnEditStudentFullNameChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;

        string cleanedValue = new string(value.Where(c =>
            char.IsLetter(c) || c == ' ' ||
            "ЇїЄєҐґ".Contains(c)).ToArray());

        if (cleanedValue != value)
        {
            StudentErrorMessage = "⚠️ ПІБ: тільки букви та пробіли";
            EditStudentFullName = cleanedValue;
        }
        else
        {
            if (StudentErrorMessage?.Contains("ПІБ:") == true)
                StudentErrorMessage = string.Empty;
        }
    }

    // ✅ Валідація Телефону - рівно 12 цифр
    partial void OnStudentPhoneChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;

        // Видалити всі нецифрові символи
        string digitsOnly = new string(value.Where(char.IsDigit).ToArray());

        // Якщо більше 12 цифр - обрізати
        if (digitsOnly.Length > 12)
        {
            StudentErrorMessage = "⚠️ Телефон повинен містити рівно 12 цифр";
            StudentPhone = digitsOnly.Substring(0, 12);
            return;
        }

        // Якщо містить нецифрові символи - видалити
        if (digitsOnly != value)
        {
            StudentErrorMessage = "⚠️ Телефон повинен містити тільки цифри";
            StudentPhone = digitsOnly;
            return;
        }

        // Якщо менше 12 - все норм (поки вводимо)
        if (digitsOnly.Length < 12)
        {
            StudentErrorMessage = string.Empty;
            return;
        }

        // Рівно 12 цифр - успіх
        if (digitsOnly.Length == 12)
        {
            StudentErrorMessage = string.Empty;
        }
    }

    // ✅ Валідація Телефону при редагуванні
    partial void OnEditStudentPhoneChanged(string value)
    {
        if (string.IsNullOrEmpty(value)) return;

        string digitsOnly = new string(value.Where(char.IsDigit).ToArray());

        if (digitsOnly.Length > 12)
        {
            StudentErrorMessage = "⚠️ Телефон повинен містити рівно 12 цифр";
            EditStudentPhone = digitsOnly.Substring(0, 12);
            return;
        }

        if (digitsOnly != value)
        {
            StudentErrorMessage = "⚠️ Телефон повинен містити тільки цифри";
            EditStudentPhone = digitsOnly;
            return;
        }

        if (digitsOnly.Length < 12)
        {
            StudentErrorMessage = string.Empty;
            return;
        }

        if (digitsOnly.Length == 12)
        {
            StudentErrorMessage = string.Empty;
        }
    }

    #region Validation
    private List<ValidationResult> ValidateModel<T>(T model) where T : class
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    private string GetFirstValidationError(List<ValidationResult> results)
    {
        if (results.Count == 0) return string.Empty;

        var error = results.FirstOrDefault();
        if (error != null && error.MemberNames.Any())
        {
            return $"❌ {error.ErrorMessage}";
        }

        return results.FirstOrDefault()?.ErrorMessage ?? "❌ Невідома помилка валідації";
    }
    #endregion

    #region Helper Methods
    /// <summary>
    /// Оновлює Rooms колекцію у UI після операцій зі студентами.
    /// Синхронізує OccupiedCount для кожної кімнати на основі реальної кількості студентів.
    /// </summary>
    private void RefreshRoomsInUI()
    {
        // ✅ ВАЖЛИВО: Оновити OccupiedCount для кожної кімнати, перш ніж додавати
        foreach (var room in Rooms)
        {
            var count = service.GetStudentsByRoom(room.Id).Count;
            room.OccupiedCount = count; // Це тригирує PropertyChanged через ObservableProperty
        }
    }

    /// <summary>
    /// Публічна команда для оновлення всіх даних - викликається з UI кнопки Refresh
    /// </summary>
    [RelayCommand]
    public void RefreshData()
    {
        RefreshRoomsInUI();

        // Перезавантажити студентів та платежі для повної синхронізації
        Students.Clear();
        foreach (var s in service.GetAllStudents())
            Students.Add(s);

        UpdateStatistics();
    }
    #endregion
}
