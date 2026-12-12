using UniversityManagement.API.Models;
using UniversityManagement.API.DTOs;
using Microsoft.EntityFrameworkCore;
using UniversityManagement.API.Data;
namespace UniversityManagement.API.Services;

public class UniversityService
{
    private readonly UniversityDbContext _context;

    public UniversityService(UniversityDbContext context)
    {
        _context = context;
    }
    private List<UniversityMember> members = new();

    public async Task<Student?> FindStudentAsync(string studentId)
    {
        return await _context.UniversityMembers
            .OfType<Student>()
            .FirstOrDefaultAsync(s => s.StudentId == studentId);
    }

    public void AddMember(UniversityMember member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (member is Student student)
        {
            bool AlreadyExists = members.OfType<Student>().Any(s => s.StudentId == student.StudentId);
            if (AlreadyExists)
            {
                throw new ArgumentException("Student already exists!");
            }
        }
        else if (member is Lecturer lecturer)
        {
            bool AlreadyExists = members.OfType<Lecturer>().Any(s => s.EmployeeId == lecturer.EmployeeId);
            if (AlreadyExists)
            {
                throw new ArgumentException("Lecturer already exists!");
            }
        }
        else if (member is Administrator administrator)
        {
             bool AlreadyExists = members.OfType<Administrator>().Any(s => s.EmployeeId == administrator.EmployeeId);
            if (AlreadyExists)
            {
                throw new ArgumentException("Admin already exists!");
            }
        }
      
        members.Add(member);

    }

    public async Task<List<Student>> GetAllStudentsAsync()
    {
        return await _context.UniversityMembers.OfType<Student>().ToListAsync();
    }

    public async Task<List<UniversityMember>> GetAllMembersAsync()
    {
        return await _context.UniversityMembers.ToListAsync();

    }


    public async Task<Lecturer?> FindLecturerAsync(string employeeId)
    {
        return await _context.UniversityMembers
            .OfType<Lecturer>()
            .FirstOrDefaultAsync(l=>l.EmployeeId == employeeId);
    }
    public async Task<Administrator?> FindAdministratorAsync(string employeeId)
    {
        return await _context.UniversityMembers
            .OfType<Administrator>()
            .FirstOrDefaultAsync(a=>a.EmployeeId == employeeId);
    }

    public async Task<UniversityMember?> FindMemberByNameAsync(string name)
    {
        return await _context.UniversityMembers
            .FirstOrDefaultAsync(m=>m.Name == name);
    }


    //public  Task<int> RemoveStudentAsync(string studentId)
    //{

    //    int removedCount = _context.UniversityMembers.OfType<Student>().(s => s is Student student && student.StudentId == studentId);
    //    return Task.FromResult(removedCount);
    //}

    public async Task DeleteStudentAsync(string studentId)
    {
        Student? student = await FindStudentAsync(studentId);
        if (student == null)
        {
            throw new KeyNotFoundException("Student does not exist");
        }
         _context.UniversityMembers.Remove(student);
         await _context.SaveChangesAsync();
    }
    
    public async Task<UniversityMember?> FindMemberByIdAsync(int id)
    {
        return await _context.UniversityMembers.FirstOrDefaultAsync(m => m.Id == id);
    }
    public int RemoveLecturer(string employeeId)
    {
        return members.RemoveAll(l=> l is Lecturer lecturer && lecturer.EmployeeId == employeeId);
    }

    public int RemoveAdministrator(string employeeId)
    {
        return members.RemoveAll(a=> a is Administrator admin && admin.EmployeeId == employeeId);
    }

    public async Task RemoveMemberAsync(UniversityMember member)
    {
        ArgumentNullException.ThrowIfNull(member);
         _context.UniversityMembers.Remove(member);
       await _context.SaveChangesAsync();
    }

    public async Task UpdateStudentGPAAsync(string studentId, double newGPA)
    {
        Student? student = await FindStudentAsync(studentId);

        if (student == null)
        {
            throw new KeyNotFoundException(
                $"Student with ID {studentId} not found!");
        }

        student.UpdateGPA(newGPA);

        await _context.SaveChangesAsync();
    }


    public async Task<int> GetMemberCountAsync()
    {
       return await _context.UniversityMembers.CountAsync();
    }

   
    public async Task<List<UniversityMember>> SearchMembersByNameAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException("Enter the name you want to search");
        }
        return await  _context.UniversityMembers.Where(m => m.Name.Contains(searchTerm)).ToListAsync();
    }

    public async  Task<List<UniversityMember>> GetMembersSortedByNameAsync()
    {
        return await _context.UniversityMembers
            .OrderBy(m => m.Age )
            .ThenBy(m=> m.Name)
            .ToListAsync();
        
    }
    public async  Task<List<UniversityMember>> GetMembersSortedByNameDescendingAsync()
    {
        return await _context.UniversityMembers
            .OrderByDescending(m => m.Age )
            .ThenBy(m=> m.Name)
            .ToListAsync();
        
    }

    public List<UniversityMember> GetMembersAboveAge(int age)
    {
        if (age < 0)
        {
        throw new ArgumentOutOfRangeException(nameof(age), "Age is less than 0");

        }
        return members.FindAll(m=> m.Age > age);
    }

    public async Task<List<UniversityMember>> GetMembersPagedAsync(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));

        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        int recordsToSkip = (pageNumber - 1) * pageSize;

        return await _context.UniversityMembers
            .OrderBy(m => m.Name)
            .ThenBy(m=> m.Id)
            .Skip(recordsToSkip)
            .Take(pageSize)
            .ToListAsync();
    }

    public int GetTotalPages(int pageSize)
    {
        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize), "Page size must be greater than 0.");
        }

        int totalpages = (members.Count()+ pageSize-1)/pageSize;
        return totalpages;
    }

    public async Task<List<UniversityMember>> GetMembersSortedByAgeAsync(int pageNumber, int pageSize)
    {
        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize), "Page size must be greater than 0.");
        }

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber), "Page number must be at least 1.");
        }

        int recordsToSkip = (pageNumber - 1) * pageSize;

        return await _context.UniversityMembers
            .OrderByDescending(m => m.Age)
            .ThenBy(m => m.Name)
            .Skip(recordsToSkip)
            .Take(pageSize)
            .ToListAsync();


    }

    public List<Student> GetStudentsSortedByName(int pageNumber, int pageSize)
    {
        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize), "Page size must be greater than 0.");
        }

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber), "Page number must be at least 1.");
        }
        int recordsToSkip = (pageNumber - 1) * pageSize;

        return members
            .OfType<Student>()
            .OrderBy(s=>s.Name)
            .Skip(recordsToSkip)
            .Take(pageSize)
            .ToList();


    }

    public List<Student> GetTopStudents(int pageNumber, int pageSize)
    {
        if (pageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageSize), "Page size must be greater than 0.");
        }

        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber), "Page number must be at least 1.");
        }
        int recordsToSkip = (pageNumber - 1) * pageSize;

        return members
            .OfType<Student>()
            .Where(s => s.GPA >= 3.5)
            .OrderByDescending(s=>s.GPA)
            .Skip(recordsToSkip)
            .Take(pageSize)
            .ToList();
    }

    public List<Student> GetStudentsByGPARange(double minGPA, double maxGPA)
    {
        if (double.IsNaN(minGPA) || double.IsNaN(maxGPA))
        {
            throw new ArgumentException("Mininum or Maximum GPA cannot be 0!");
        }
        if(minGPA > maxGPA)
        {
            throw new ArgumentException("Minimum GPA must be less than Maximum GPA!");

        }
        if (minGPA < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minGPA), "Minimum GPA must be greater than 0.");
        }

        if (maxGPA > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxGPA), "Maximum GPA must be at least 4.");
        }


        return members
            .OfType<Student>()
            .Where(s=> s.GPA >= minGPA && s.GPA <= maxGPA)
            .ToList();
    }

    public int UpdateStudentsBelowGPA(double threshold, double newGPA)
    {
        if (double.IsNaN(threshold) || double.IsNaN(newGPA))
        {
            throw new ArgumentException("GPA values cannot be NaN.");
        }

        if (threshold < 0 || threshold > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold));
        }

        if (newGPA < 0 || newGPA > 4)
        {
            throw new ArgumentOutOfRangeException(nameof(newGPA));
        }

        List<Student> studentsToUpdate = members
            .OfType<Student>()
            .Where(s => s.GPA < threshold)
            .ToList();

        foreach (Student student in studentsToUpdate)
        {
            student.UpdateGPA(newGPA);
        }

        return studentsToUpdate.Count;
    }

    public async Task<double?> GetAverageStudentGpaAsync()
    {
      return await _context.UniversityMembers.OfType<Student>().Select(s=>(double?)s.GPA).AverageAsync() ?? 0;
    }

    public async Task<double?> GetHighestStudentGPAAsync()
    {
      return await _context.UniversityMembers.OfType<Student>().Select(s=> (double?)s.GPA).MaxAsync();
    }
    public async Task<double?> GetLowestStudentGPAAsync()
    {
      return await _context.UniversityMembers.OfType<Student>().Select(s=> (double?)s.GPA).MinAsync() ?? 0;
    }


    public async Task<StudentGpaStatisticsDto> GetStudentGpaStatisticsAsync()
    {
        return new StudentGpaStatisticsDto
        {
            TotalStudents = await _context.UniversityMembers
                .OfType<Student>()
                .CountAsync(),

            HighestGPA = await _context.UniversityMembers
                .OfType<Student>()
                .Select(s => (double?)s.GPA)
                .MaxAsync(),

            LowestGPA = await _context.UniversityMembers
                .OfType<Student>()
                .Select(s => (double?)s.GPA)
                .MinAsync(),

            AverageGPA = await _context.UniversityMembers
                .OfType<Student>()
                .Select(s => (double?)s.GPA)
                .AverageAsync()
        };
    }




    public Student? FindStudentByGPA(double gpa)
    {
        return members
            .OfType<Student>()
            .FirstOrDefault(s=> s.GPA == gpa);
    }

    public bool HasStudentsBelowGPA(double threshold)
    {
        if (double.IsNaN(threshold) || threshold < 0 || threshold > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(threshold), "Threshold must be between 0 and 4.");
        }
        return members.OfType<Student>().Any(s=> s.GPA < threshold);
    }

    public bool AreAllStudentsAboveGPA(double threshold)
    {
        if (double.IsNaN(threshold) || threshold < 0 || threshold > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(threshold), "Threshold must be between 0 and 4.");
        }
        return members.OfType<Student>().All(s => s.GPA >= threshold);
    }

    public async Task<List<string>> GetNamesOfStudentsAboveGPA(double threshold)
    {
        if (double.IsNaN(threshold) || threshold < 0 || threshold > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(threshold), "Threshold must be between 0 and 4.");
        }

        return await _context.UniversityMembers
            .OfType<Student>()
            .Where(s => s.GPA > threshold)
            .Select(s => s.Name)
            .ToListAsync();
    }


    public async Task<List<GpaClassificationDto>> GetStudentsByGPAClassificationAsync()
    {
        var students = await _context.UniversityMembers
            .OfType<Student>()
            .ToListAsync();

        var groupedStudents = students.GroupBy(s => s.GPA >= 3.5
            ? "Excellent"
            : s.GPA >= 3.0
                ? "Good"
                : "Needs Improvement");

        var result = groupedStudents.Select(group => new GpaClassificationDto
        {
            Category = group.Key,

            Students = group.Select(s => new StudentGpaDto
            {
                Name = s.Name,
                StudentId = s.StudentId,
                GPA = s.GPA
            }).ToList()
        }).ToList();

        return result;
    }


    public void DisplayMembersByRole()
    {
        var groupedMembers = members
            .GroupBy(m => m.GetType().Name);

        foreach (var group in groupedMembers)
        {
            Console.WriteLine(group.Key);

            
            foreach (var member in group)
            {
                Console.WriteLine(member.Name);
            }
            
        }
    }

    public void DisplayAdministratorsByDepartment()
    {
        var groupedAdmins = members
            .OfType<Administrator>()
            .GroupBy(a => a.Department);

        foreach(var group in groupedAdmins)
        {
            Console.WriteLine(group.Key);

            foreach(Administrator admin in group)
            {
                Console.WriteLine(admin.Name);
            }
        }
    }

    public void DisplayMemberCountByRole()
    {
        var groupedMembers = members
            .GroupBy(m => m.GetType().Name);

        foreach (var group in groupedMembers)
        {
            Console.WriteLine(group.Key);
            Console.WriteLine(group.Count());
        }
    }

    public void DisplayAverageGPAByClassification()
    {
        var groupedStudents = members
            .OfType<Student>()
            .GroupBy(s => s.GPA >= 3.5
                ? "Excellent"
                : s.GPA >= 3.0
                    ? "Good"
                    : "Needs Improvement");

        foreach (var group in groupedStudents)
        {
            Console.WriteLine($"{group.Key}: Average GPA = {group.Average(s => s.GPA)}");

        }
    }

    public void DisplayTopStudentByClassification()
    {
        var groupedStudents = members
            .OfType<Student>()
            .GroupBy(s => s.GPA >= 3.5
                ? "Excellent"
                : s.GPA >= 3.0
                    ? "Good"
                    : "Needs Improvement");

       foreach(var group in groupedStudents)
        {
            double highestGPA = group.Max(s => s.GPA);
            Student? topStudent = group.FirstOrDefault(s => s.GPA == highestGPA);
            Console.WriteLine($"{group.Key}: {topStudent?.Name} - {highestGPA:F2}");
        }
    }

    public void DisplayAllTopStudentsByClassification()
    {
        var groupedStudents = members
            .OfType<Student>()
            .GroupBy(s => s.GPA >= 3.5
                ? "Excellent"
                : s.GPA >= 3.0
                    ? "Good"
                    : "Needs Improvement");

        foreach( var group in groupedStudents)
        {
            double highestGPA = group.Max(s => s.GPA);
            List<Student> topStudents = group.Where(s => s.GPA == highestGPA).ToList();

            Console.WriteLine(group.Key);
            foreach ( var student in topStudents)
            {

            Console.WriteLine($"{student.Name} - {highestGPA:F2}");
            }
        }
    }

    public void DisplayTotalGPAByClassification()
    {
        var groupedStudents = members
            .OfType<Student>()
            .GroupBy(s => s.GPA >= 3.5
                ? "Excellent"
                : s.GPA >= 3.0
                    ? "Good"
                    : "Needs Improvement");

        // Your implementation
        foreach (var group in groupedStudents)
        {
            Console.WriteLine($"{group.Key}: Average GPA = {group.Sum(s => s.GPA)}");
        }
    }

    public void DisplayDepartmentStatistics()
    {
        var groupedAdmins = members
            .OfType<Administrator>()
            .GroupBy(a => a.Department);

        foreach(var group in groupedAdmins)
        {
            Console.WriteLine(group.Key, group.Count());
        }
    }

    public void DisplayStudentPerformanceReport()
    {
        var groupedStudents = members
            .OfType<Student>()
            .GroupBy(s => s.GPA >= 3.5
                ? "Excellent"
                : s.GPA >= 3.0
                    ? "Good"
                    : "Needs Improvement");


        foreach(var group in groupedStudents)
        {
            Console.WriteLine($"\nClassification: {group.Key}");
            Console.WriteLine($"Number of students: {group.Count()}");
            Console.WriteLine($"Average GPA: {group.Average(s => s.GPA):F2}");
            Console.WriteLine($"Highest GPA: {group.Max(s => s.GPA):F2}");
        }
    }

    public List<string> GetNamesOfAllStudents()
    {
        return members
            .OfType<Student>()
            .Select(s => s.Name)
            .ToList();
    }
    public List<string> GetExcellentStudentNames()
    {
        return members
           .OfType<Student>()
           .Where(s => s.GPA >= 3.5)
           .Select(s => s.Name)
           .ToList();
    }

    public void DisplayStudentNamesAndGPA()
    {
        var studentGroup = members
           .OfType<Student>()
           .Where(s => s.GPA >= 3.5)
           .Select(s => new { 
                s.Name,
                s.GPA
           })
           .ToList();

        foreach(var student in studentGroup)
        {
            Console.WriteLine($"{student.Name} - GPA: {student.GPA:F2}");
        }
    }

    public List<string> GetStudentSummary()
    {
            return members
            .OfType<Student>()
            .Select (s => new
                      { s.Name,
                        s.StudentId,
                        s.GPA})
            .Select(s=> $"{s.Name} | {s.StudentId} | {s.GPA:F2}")
            .ToList();  
    }

    public List<LecturerSummaryDto> GetLecturerSummaries()
    {
        return members
            .OfType<Lecturer>()
            .Select(l=> new LecturerSummaryDto
            {
               Name= l.Name,
               EmployeeId = l.EmployeeId,
               Salary = l.Salary
            })
           .ToList() ;
    }

    public async Task AddStudentAsync(CreateStudentDto dto)
    {

        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException(
                "Student name cannot be empty.",
                nameof(dto.Name));
        }

        if (string.IsNullOrWhiteSpace(dto.StudentId))
        {
            throw new ArgumentException(
                "Student's Id cannot be empty.",
                nameof(dto.StudentId));
        }

        bool idExists = await _context.UniversityMembers.OfType<Student>().AnyAsync(s => s.StudentId == dto.StudentId);
        if (idExists)
        {
            throw new ArgumentException(
                        "Student already exists!",
                         nameof(dto.StudentId));
        }

        if (dto.Age <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dto.Age), "Age must be greater than zero.");
        }

        if (double.IsNaN(dto.GPA) || dto.GPA < 0 || dto.GPA > 4)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dto.GPA), "GPA must be between 0 and 4.");
        }
        Student student = new(dto.Name, dto.Age, dto.StudentId, dto.GPA);
        _context.UniversityMembers.Add(student);
        await _context.SaveChangesAsync();
    }
}