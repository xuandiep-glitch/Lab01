using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab01_03
{
    class Program
    {
        static void Main(string[] args)
        {
            // BẮT BUỘC: Thiết lập hiển thị tiếng Việt
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // --- KHỞI TẠO DỮ LIỆU MẪU TIẾNG VIỆT ---
            List<Student> studentList = new List<Student>
            {
                new Student("SV001", "Nguyễn Văn An", 9.5f, "CNTT"),           // Xuất sắc
                new Student("SV002", "Trần Thị Bích", 8.0f, "Kinh Tế"),        // Giỏi
                new Student("SV003", "Lê Văn Cường", 4.5f, "CNTT"),            // Yếu
                new Student("SV004", "Phạm Thị Duyên", 7.0f, "Ngôn Ngữ Anh"),  // Khá
                new Student("SV005", "Hoàng Văn Em", 10.0f, "CNTT"),           // Thủ khoa
                new Student("SV006", "Ngô Thị Lan", 2.5f, "Kinh Tế"),          // Kém
                new Student("SV007", "Đặng Văn Giàu", 6.5f, "CNTT")            // Trung bình
            };

            List<Teacher> teacherList = new List<Teacher>
            {
                new Teacher("GV001", "Nguyễn Thị Xuân", "Quận 1, TP.HCM"),
                new Teacher("GV002", "Trần Văn Yên", "Lê Văn Việt, Quận 9"),  // Có chữ Quận 9
                new Teacher("GV003", "Lê Thị Dung", "Nguyễn Xiển, Quận 9"),   // Có chữ Quận 9
                new Teacher("GV004", "Phạm Văn Hùng", "Thủ Đức, TP.HCM")
            };

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== MENU QUẢN LÝ (Lab01-03) ===");
                Console.WriteLine("1. Thêm Sinh Viên");
                Console.WriteLine("2. Thêm Giáo Viên");
                Console.WriteLine("3. Xuất DS Sinh Viên (Dạng bảng)");
                Console.WriteLine("4. Xuất DS Giáo Viên (Dạng bảng)");
                Console.WriteLine("5. Tổng số lượng (SV & GV)");
                Console.WriteLine("6. Xuất SV theo Khoa (Nhập từ bàn phím)");
                Console.WriteLine("7. Xuất GV có địa chỉ chứa 'Quận 9'");
                Console.WriteLine("8. SV có điểm cao nhất theo Khoa (Nhập từ bàn phím)");
                Console.WriteLine("9. Thống kê xếp loại SV");
                Console.WriteLine("0. Thoát");
                Console.Write("Chọn chức năng: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Student s = new Student();
                        s.Input();
                        studentList.Add(s);
                        break;
                    case "2":
                        Teacher t = new Teacher();
                        t.Input();
                        teacherList.Add(t);
                        break;
                    case "3":
                        DisplayStudentTable(studentList);
                        break;
                    case "4":
                        DisplayTeacherTable(teacherList);
                        break;
                    case "5":
                        Console.WriteLine($"\nTổng Sinh viên: {studentList.Count}");
                        Console.WriteLine($"Tổng Giáo viên: {teacherList.Count}");
                        break;

                    // Case 6: Nhập 'CNTT' hoặc 'Kinh Tế' để test
                    case "6":
                        Console.Write("Nhập tên Khoa cần tìm (VD: CNTT, Kinh Tế): ");
                        string f6 = Console.ReadLine();
                        // Dùng ToLower để so sánh chính xác hơn khi có dấu
                        var list6 = studentList.Where(x => x.Faculty.ToLower().Contains(f6.ToLower())).ToList();
                        DisplayStudentTable(list6);
                        break;

                    case "7":
                        // Tìm địa chỉ chứa chuỗi "Quận 9"
                        var list7 = teacherList.Where(x => x.Address.Contains("Quận 9")).ToList();
                        Console.WriteLine("\n--- Giáo viên ở Quận 9 ---");
                        DisplayTeacherTable(list7);
                        break;

                    // Case 8: Nhập 'CNTT' để tìm 'Hoàng Văn Em'
                    case "8":
                        Console.Write("Nhập tên Khoa cần tìm thủ khoa: ");
                        string f8 = Console.ReadLine();
                        FindTopStudentByFaculty(studentList, f8);
                        break;

                    case "9":
                        ShowStatistics(studentList);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Sai chức năng!");
                        break;
                }
            }
        }

        // --- HÀM HỖ TRỢ HIỂN THỊ BẢNG ---
        static void DisplayStudentTable(List<Student> list)
        {
            if (list.Count == 0) { Console.WriteLine("Danh sách trống hoặc không tìm thấy!"); return; }

            Console.WriteLine("\n+" + new string('-', 12) + "+" + new string('-', 22) + "+" + new string('-', 17) + "+" + new string('-', 7) + "+");
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-15} | {3,-5} |", "MSSV", "Họ Tên", "Khoa", "ĐTB");
            Console.WriteLine("+" + new string('-', 12) + "+" + new string('-', 22) + "+" + new string('-', 17) + "+" + new string('-', 7) + "+");

            foreach (var s in list) s.Show();

            Console.WriteLine("+" + new string('-', 12) + "+" + new string('-', 22) + "+" + new string('-', 17) + "+" + new string('-', 7) + "+");
        }

        static void DisplayTeacherTable(List<Teacher> list)
        {
            if (list.Count == 0) { Console.WriteLine("Danh sách trống hoặc không tìm thấy!"); return; }

            Console.WriteLine("\n+" + new string('-', 12) + "+" + new string('-', 22) + "+" + new string('-', 25) + "+");
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-23} |", "Mã GV", "Họ Tên", "Địa Chỉ");
            Console.WriteLine("+" + new string('-', 12) + "+" + new string('-', 22) + "+" + new string('-', 25) + "+");

            foreach (var t in list) t.Show();

            Console.WriteLine("+" + new string('-', 12) + "+" + new string('-', 22) + "+" + new string('-', 25) + "+");
        }

        // --- HÀM XỬ LÝ NGHIỆP VỤ ---
        static void FindTopStudentByFaculty(List<Student> list, string faculty)
        {
            // Dùng ToLower().Contains() để tìm kiếm tương đối (Ví dụ nhập "kinh te" vẫn ra "Kinh Tế")
            var facList = list.Where(x => x.Faculty.ToLower().Contains(faculty.ToLower())).ToList();

            if (facList.Count == 0)
            {
                Console.WriteLine($"Không tìm thấy SV khoa '{faculty}'");
                return;
            }

            float maxScore = facList.Max(x => x.AverageScore);
            var result = facList.Where(x => x.AverageScore == maxScore).ToList();

            Console.WriteLine($"\n--- Thủ khoa khoa {faculty} (Điểm: {maxScore}) ---");
            DisplayStudentTable(result);
        }

        static void ShowStatistics(List<Student> list)
        {
            Console.WriteLine("\n=== THỐNG KÊ XẾP LOẠI ===");
            var stats = list.GroupBy(s =>
            {
                if (s.AverageScore >= 9) return "Xuất sắc";
                if (s.AverageScore >= 8) return "Giỏi";
                if (s.AverageScore >= 7) return "Khá";
                if (s.AverageScore >= 5) return "Trung bình";
                if (s.AverageScore >= 4) return "Yếu";
                return "Kém";
            }).Select(g => new { Loai = g.Key, SoLuong = g.Count() });

            foreach (var item in stats)
            {
                Console.WriteLine($"- {item.Loai}: {item.SoLuong} sinh viên");
            }
        }
    }
}