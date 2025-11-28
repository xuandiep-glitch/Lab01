using System;

namespace Lab01_03
{
    public class Student : Person
    {
        // Thuộc tính riêng
        public float AverageScore { get; set; }
        public string Faculty { get; set; }

        public Student() { }

        // Constructor đầy đủ (gọi base của Person)
        public Student(string id, string name, float score, string faculty) : base(id, name)
        {
            AverageScore = score;
            Faculty = faculty;
        }

        public override void Input()
        {
            base.Input(); // Gọi nhập ID, Name từ cha
            Console.Write("Nhập Điểm TB: ");
            AverageScore = float.Parse(Console.ReadLine());
            Console.Write("Nhập Khoa: ");
            Faculty = Console.ReadLine();
        }

        // YÊU CẦU THÊM: Hiển thị dạng bảng
        public override void Show()
        {
            // {0,-10}: Căn trái, độ rộng 10
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-15} | {3,-5} |",
                this.ID, this.FullName, this.Faculty, this.AverageScore);
        }
    }
}