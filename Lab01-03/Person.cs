using System;

namespace Lab01_03
{
    public class Person
    {
        // 1. Properties chung
        public string ID { get; set; }
        public string FullName { get; set; }

        // 2. Constructors
        public Person() { }
        public Person(string id, string fullName)
        {
            this.ID = id;
            this.FullName = fullName;
        }

        // 3. Methods (Virtual để cho phép ghi đè)
        public virtual void Input()
        {
            Console.Write("Nhập Mã số: ");
            ID = Console.ReadLine();
            Console.Write("Nhập Họ tên: ");
            FullName = Console.ReadLine();
        }

        // Hàm Show chỉ là khung sườn, lớp con sẽ định dạng cụ thể
        public virtual void Show()
        {
            // Để trống hoặc xử lý cơ bản, lớp con sẽ override lại
        }
    }
}