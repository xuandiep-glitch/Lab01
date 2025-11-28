using System;

namespace TroChoiDoanSo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Thiết lập hỗ trợ hiển thị tiếng Việt (nếu console hỗ trợ)
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Random random = new Random();

            // 1. Máy tính phát sinh ngẫu nhiên số từ 100 đến 999
            // Random.Next(min, max) thì max là exclusive (không bao gồm), nên dùng 1000
            int targetNumber = random.Next(100, 1000);

            // Chuyển số cần đoán sang chuỗi để dễ xử lý từng ký tự
            string targetString = targetNumber.ToString();

            // Khai báo các biến theo hướng dẫn
            int attempt = 1; // Lần đoán hiện tại
            const int MAX_GUESS = 7; // Số lần đoán tối đa
            string guess = ""; // Chuỗi số người chơi đoán
            string feedback = ""; // Chuỗi phản hồi
            bool isWin = false; // Cờ kiểm tra chiến thắng

            Console.WriteLine("=== TRÒ CHƠI ĐOÁN SỐ ===");
            Console.WriteLine("Máy tính đã nghĩ ra một số có 3 chữ số (100-999).");
            Console.WriteLine($"Bạn có {MAX_GUESS} lần đoán.");
            // Dòng dưới dùng để test (bỏ comment nếu muốn biết trước đáp án)
            // Console.WriteLine($"[Debug] Đáp án là: {targetString}");
            Console.WriteLine("------------------------");

            // 2. Vòng lặp while khi chưa đoán đúng hoặc còn lượt đoán
            while (attempt <= MAX_GUESS && !isWin)
            {
                Console.Write($"Lần đoán thứ {attempt}: Nhập số 3 chữ số: ");
                guess = Console.ReadLine();

                // Kiểm tra đầu vào cơ bản (phải là 3 chữ số)
                if (guess.Length != 3 || !int.TryParse(guess, out _))
                {
                    Console.WriteLine("Lỗi: Vui lòng chỉ nhập số có đúng 3 chữ số!");
                    continue; // Bỏ qua vòng lặp này, không tăng số lần đoán
                }

                // 3. Gọi hàm GetFeedback để lấy phản hồi
                feedback = GetFeedback(targetString, guess);

                Console.WriteLine($"Kết quả phản hồi: {feedback}");

                // Kiểm tra điều kiện thắng (3 dấu +)
                if (feedback == "+++")
                {
                    isWin = true;
                }
                else
                {
                    attempt++; // Tăng số lần đoán nếu chưa thắng
                }
                Console.WriteLine(); // Xuống dòng cho đẹp
            }

            // 4. Thông báo kết quả sau khi vòng lặp kết thúc
            if (isWin)
            {
                Console.WriteLine($"CHÚC MỪNG! Bạn đã đoán đúng số {targetNumber} sau {attempt} lần đoán.");
            }
            else
            {
                Console.WriteLine("RẤT TIẾC! Bạn đã hết lượt đoán.");
                Console.WriteLine($"Số bí mật máy tính chọn là: {targetNumber}");
            }

            // Giữ màn hình dừng lại để xem kết quả
            Console.Write("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }

        // Hàm xử lý logic phản hồi dựa trên hướng dẫn
        static string GetFeedback(string target, string guess)
        {
            string result = "";

            // Lặp qua từng chữ số (vì số có 3 chữ số nên index từ 0 đến 2)
            for (int i = 0; i < 3; i++)
            {
                char targetDigit = target[i]; // Số của máy
                char guessDigit = guess[i];   // Số người chơi nhập

                // Kiểm tra vị trí chính xác
                if (guessDigit == targetDigit)
                {
                    result += "+";
                }
                // Kiểm tra số có tồn tại trong đáp án nhưng sai vị trí
                else if (target.Contains(guessDigit.ToString()))
                {
                    result += "?";
                }
                // Nếu không đúng và không tồn tại thì không thêm gì cả
            }

            return result;
        }
    }
}