using System;

namespace Lab01_03
{
    public class Teacher : Person
    {
        // Thuộc tính riêng
        public string Address { get; set; }

        public Teacher() { }

        public Teacher(string id, string name, string address) : base(id, name)
        {
            Address = address;
        }

        public override void Input()
        {
            base.Input(); // Gọi nhập ID, Name từ cha
            Console.Write("Nhập Địa chỉ: ");
            Address = Console.ReadLine();
        }

        // YÊU CẦU THÊM: Hiển thị dạng bảng
        public override void Show()
        {
            // {2,-20}: Căn trái, độ rộng 20 cho địa chỉ
            Console.WriteLine("| {0,-10} | {1,-20} | {2,-20} |",
                this.ID, this.FullName, this.Address);
        }
    }
}