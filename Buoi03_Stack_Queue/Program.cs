using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Buoi03_Stack_Queue
{
    // ==========================================
    // BÀI 1: KIỂM TRA DẤU NGOẶC HỢP LỆ (STACK)
    // ==========================================
    class Bai1
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BÀI 1: KIỂM TRA CẶP NGOẶC HỢP LỆ ---");
            Console.Write("Nhập biểu thức (Enter dùng mẫu '[(a + b) * {c - d}]'): ");
            string bieuThuc = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(bieuThuc))
            {
                bieuThuc = "[(a + b) * {c - d}]";
            }

            Console.WriteLine($"Biểu thức kiểm tra: \"{bieuThuc}\"");
            Console.WriteLine(KiemTraNgoacHopLe(bieuThuc)
                ? "-> Kết quả: Biểu thức có cặp ngoặc hợp lệ."
                : "-> Kết quả: Biểu thức có cặp ngoặc không hợp lệ.");
        }

        static bool KiemTraNgoacHopLe(string bieuThuc)
        {
            Stack<char> nganXep = new();

            foreach (char kyTu in bieuThuc)
            {
                if (kyTu is '(' or '[' or '{')
                {
                    nganXep.Push(kyTu);
                }
                else if (kyTu is ')' or ']' or '}')
                {
                    if (nganXep.Count == 0)
                    {
                        return false;
                    }

                    char ngoacMo = nganXep.Pop();
                    if (!LaCapNgoacDung(ngoacMo, kyTu))
                    {
                        return false;
                    }
                }
            }

            return nganXep.Count == 0;
        }

        static bool LaCapNgoacDung(char ngoacMo, char ngoacDong) =>
            (ngoacMo, ngoacDong) is ('(', ')') or ('[', ']') or ('{', '}');
    }

    // ==========================================
    // BÀI 2: LỊCH SỬ DUYỆT WEB (BACK / FORWARD STACK)
    // ==========================================
    class Bai2
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BÀI 2: LỊCH SỬ TRÌNH DUYỆT (STACK) ---");
            Stack<string> backStack = new();
            Stack<string> forwardStack = new();
            string currentPage = "Trang chủ";

            while (true)
            {
                Console.WriteLine($"\nTrang hiện tại: [{currentPage}]");
                Console.WriteLine("1. Mở trang mới  2. Back  3. Forward  4. Xem lịch sử  0. Quay lại menu chính");
                Console.Write("Chọn: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Nhập địa chỉ trang mới: ");
                        string? newPage = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newPage))
                        {
                            backStack.Push(currentPage);
                            currentPage = newPage;
                            forwardStack.Clear();
                            Console.WriteLine($"-> Đã chuyển sang: {currentPage}");
                        }
                        break;
                    case "2":
                        if (backStack.Count > 0)
                        {
                            forwardStack.Push(currentPage);
                            currentPage = backStack.Pop();
                            Console.WriteLine($"-> Back: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("-> Không còn trang trước.");
                        }
                        break;
                    case "3":
                        if (forwardStack.Count > 0)
                        {
                            backStack.Push(currentPage);
                            currentPage = forwardStack.Pop();
                            Console.WriteLine($"-> Forward: {currentPage}");
                        }
                        else
                        {
                            Console.WriteLine("-> Không còn trang tiếp theo.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Back: " + FormatHistory(backStack));
                        Console.WriteLine("Forward: " + FormatHistory(forwardStack));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }

        static string FormatHistory(Stack<string> history) =>
            history.Count == 0 ? "(trống)" : string.Join(" -> ", history);
    }

    // ==========================================
    // BÀI 3: MÔ PHỎNG CALL STACK LỜI GỌI HÀM
    // ==========================================
    class Bai3
    {
        record FunctionFrame(string FunctionName, string Parameters, string ReturnAddress);

        public static void Run()
        {
            Console.WriteLine("\n--- BÀI 3: STACK LỜI GỌI HÀM (CALL STACK) ---");
            Stack<FunctionFrame> callStack = new();

            while (true)
            {
                Console.WriteLine("\n1. Gọi hàm  2. Kết thúc hàm  3. Xem Call Stack  0. Quay lại menu chính");
                Console.Write("Chọn: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Tên hàm: ");
                        string? functionName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(functionName))
                        {
                            Console.WriteLine("Tên hàm không được để trống.");
                            break;
                        }

                        Console.Write("Tham số: ");
                        string parameters = Console.ReadLine() ?? string.Empty;
                        Console.Write("Địa chỉ quay về: ");
                        string returnAddress = Console.ReadLine() ?? string.Empty;
                        callStack.Push(new FunctionFrame(functionName, parameters, returnAddress));
                        Console.WriteLine($"-> Đã gọi hàm {functionName}.");
                        break;
                    case "2":
                        if (callStack.Count > 0)
                        {
                            FunctionFrame finished = callStack.Pop();
                            Console.WriteLine($"-> Kết thúc {finished.FunctionName}; quay về {finished.ReturnAddress}.");
                        }
                        else
                        {
                            Console.WriteLine("-> Call Stack đang rỗng.");
                        }
                        break;
                    case "3":
                        if (callStack.Count == 0)
                        {
                            Console.WriteLine("-> Call Stack đang rỗng.");
                            break;
                        }

                        Console.WriteLine("Call Stack (trên cùng trước):");
                        foreach (FunctionFrame frame in callStack)
                        {
                            Console.WriteLine($" - {frame.FunctionName}({frame.Parameters}) -> {frame.ReturnAddress}");
                        }
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }
    }

    // ==========================================
    // BÀI 4: HÀNG ĐỢI HỆ THỐNG IN ẤN (QUEUE)
    // ==========================================
    class Bai4
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BÀI 4: HỆ THỐNG IN ẤN (QUEUE) ---");
            Queue<string> printQueue = new();

            while (true)
            {
                Console.WriteLine("\n1. Thêm yêu cầu in  2. In tài liệu tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính");
                Console.Write("Chọn: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Tên tài liệu: ");
                        string? document = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(document))
                        {
                            printQueue.Enqueue(document);
                            Console.WriteLine($"-> Đã thêm '{document}' vào hàng đợi.");
                        }
                        else
                        {
                            Console.WriteLine("Tên tài liệu không được để trống.");
                        }
                        break;
                    case "2":
                        if (printQueue.Count > 0)
                        {
                            Console.WriteLine($"-> Đang in: {printQueue.Dequeue()}");
                        }
                        else
                        {
                            Console.WriteLine("-> Không có tài liệu chờ in.");
                        }
                        break;
                    case "3":
                        Console.WriteLine(printQueue.Count == 0
                            ? "-> Hàng đợi đang trống."
                            : "-> Thứ tự in: " + string.Join(" -> ", printQueue.ToArray()));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }
    }

    // ==========================================
    // BÀI 5: HÀNG ĐỢI TRUYỀN DỮ LIỆU / PACKET (QUEUE)
    // ==========================================
    class Bai5
    {
        record DataPacket(int Id, string Content);

        public static void Run()
        {
            Console.WriteLine("\n--- BÀI 5: TRUYỀN DỮ LIỆU - PACKET QUEUE ---");
            Queue<DataPacket> packetQueue = new();
            int nextPacketId = 1;

            while (true)
            {
                Console.WriteLine("\n1. Gửi gói tin  2. Xử lý gói tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính");
                Console.Write("Chọn: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Nội dung gói tin: ");
                        string? content = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(content))
                        {
                            DataPacket packet = new(nextPacketId++, content);
                            packetQueue.Enqueue(packet);
                            Console.WriteLine($"-> Đã thêm gói #{packet.Id} vào hàng đợi.");
                        }
                        else
                        {
                            Console.WriteLine("Nội dung không được để trống.");
                        }
                        break;
                    case "2":
                        if (packetQueue.Count > 0)
                        {
                            DataPacket packet = packetQueue.Dequeue();
                            Console.WriteLine($"-> Đã xử lý gói #{packet.Id}: {packet.Content}");
                        }
                        else
                        {
                            Console.WriteLine("-> Không có gói tin chờ xử lý.");
                        }
                        break;
                    case "3":
                        Console.WriteLine(packetQueue.Count == 0
                            ? "-> Hàng đợi đang trống."
                            : "-> Các gói đang chờ: " + string.Join(" -> ", packetQueue.ToArray().Select(packet => $"#{packet.Id}")));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }
    }

    // ==========================================
    // BÀI 6: HÀNG ĐỢI KHÁCH HÀNG / LẤY SỐ (QUEUE)
    // ==========================================
    class Bai6
    {
        record Customer(int TicketNumber, string Name, string Service);

        public static void Run()
        {
            Console.WriteLine("\n--- BÀI 6: HÀNG ĐỢI PHỤC VỤ KHÁCH HÀNG ---");
            Queue<Customer> customerQueue = new();
            int nextTicketNumber = 1;

            while (true)
            {
                Console.WriteLine("\n1. Khách đến lấy số  2. Phục vụ khách tiếp theo  3. Xem hàng đợi  0. Quay lại menu chính");
                Console.Write("Chọn: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Tên khách hàng: ");
                        string? name = Console.ReadLine();
                        Console.Write("Loại dịch vụ: ");
                        string? service = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(service))
                        {
                            Customer customer = new(nextTicketNumber++, name, service);
                            customerQueue.Enqueue(customer);
                            Console.WriteLine($"-> Đã lấy số #{customer.TicketNumber} cho khách {customer.Name}.");
                        }
                        else
                        {
                            Console.WriteLine("Tên khách và loại dịch vụ không được để trống.");
                        }
                        break;
                    case "2":
                        if (customerQueue.Count > 0)
                        {
                            Customer customer = customerQueue.Dequeue();
                            Console.WriteLine($"-> Đang phục vụ số #{customer.TicketNumber}: {customer.Name} ({customer.Service}).");
                        }
                        else
                        {
                            Console.WriteLine("-> Hiện không có khách đang chờ.");
                        }
                        break;
                    case "3":
                        Console.WriteLine(customerQueue.Count == 0
                            ? "-> Hàng đợi đang trống."
                            : "Danh sách khách chờ:\n" + string.Join(Environment.NewLine, customerQueue.ToArray().Select(customer =>
                                $" - Số {customer.TicketNumber}: {customer.Name} - {customer.Service}")));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }
            }
        }
    }

    // ==========================================
    // PROGRAM CHÍNH
    // ==========================================
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n================ BUỔI 03: STACK VÀ QUEUE ================");
                Console.WriteLine("   1. Bài 1 : Kiểm tra cặp ngoặc hợp lệ (Stack)");
                Console.WriteLine("   2. Bài 2 : Lịch sử trình duyệt web (Stack)");
                Console.WriteLine("   3. Bài 3 : Mô phỏng Call Stack lời gọi hàm (Stack)");
                Console.WriteLine("   4. Bài 4 : Hệ thống hàng đợi in ấn (Queue)");
                Console.WriteLine("   5. Bài 5 : Quản lý hàng đợi gói tin dữ liệu (Queue)");
                Console.WriteLine("   6. Bài 6 : Hàng đợi phục vụ khách hàng (Queue)");
                Console.WriteLine("   0. Thoát");
                Console.Write("Chọn số thứ tự bài muốn chạy: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": Bai1.Run(); break;
                    case "2": Bai2.Run(); break;
                    case "3": Bai3.Run(); break;
                    case "4": Bai4.Run(); break;
                    case "5": Bai5.Run(); break;
                    case "6": Bai6.Run(); break;
                    case "0": return;
                    default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
                }
            }
        }
    }
}
